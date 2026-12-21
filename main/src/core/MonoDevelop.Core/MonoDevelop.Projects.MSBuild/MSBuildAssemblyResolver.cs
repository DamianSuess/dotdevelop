using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;

namespace MonoDevelop.Projects.MSBuild
{
  static class MSBuildAssemblyResolver
  {
    public static void Install (string path)
    {
      if (Environment.OSVersion.Platform != PlatformID.Win32NT || Type.GetType ("Mono.Runtime") != null)
        return;

      // Neither host inherits the installed toolset's binding redirects.
      var configPath = Path.GetFullPath (Path.Combine (path, "MSBuild.exe.config"));
      var directory = Path.GetDirectoryName (configPath);
      var config = File.Exists (configPath) ? XDocument.Load (configPath) : null;
      AppDomain.CurrentDomain.AssemblyResolve += (sender, args) => ResolveMSBuildAssembly (args, directory, config);
    }

    static Assembly ResolveMSBuildAssembly (ResolveEventArgs args, string msbuildDirectory, XDocument config)
    {
      if (args.Name == null)
        return null;

      if (args.Name.StartsWith ("Microsoft.Build", StringComparison.OrdinalIgnoreCase)) {
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies ()) {
          if (string.Equals (assembly.FullName, args.Name, StringComparison.OrdinalIgnoreCase)) {
            return assembly;
          }
        }
      }

      // The CLR can omit the requester. In that case, require an explicit toolset redirect.
      var requester = args.RequestingAssembly;
      if (requester != null && (requester.IsDynamic || !string.Equals (
        Path.GetDirectoryName (requester.Location), msbuildDirectory, StringComparison.OrdinalIgnoreCase)))
        return null;

      var requested = new AssemblyName (args.Name);
      if (requested.Name != Path.GetFileName (requested.Name) || !string.IsNullOrEmpty (requested.CultureName))
        return null;

      var candidatePath = Path.Combine (msbuildDirectory, requested.Name + ".dll");
      if (!File.Exists (candidatePath))
        return null;

      var candidate = AssemblyName.GetAssemblyName (candidatePath);
      var requestedToken = requested.GetPublicKeyToken () ?? Array.Empty<byte> ();
      if (!string.Equals (requested.Name, candidate.Name, StringComparison.OrdinalIgnoreCase) ||
        !string.IsNullOrEmpty (candidate.CultureName) ||
        !requestedToken.SequenceEqual (candidate.GetPublicKeyToken () ?? Array.Empty<byte> ()))
        return null;

      if ((requester == null || requested.Version != candidate.Version) &&
        !HasMSBuildBindingRedirect (config, requested, candidate, requestedToken))
        return null;

      return Assembly.LoadFrom (candidatePath);
    }

    static bool HasMSBuildBindingRedirect (XDocument config, AssemblyName requested, AssemblyName candidate, byte[] requestedToken)
    {
      if (config == null || requested.Version == null)
        return false;

      XNamespace ns = "urn:schemas-microsoft-com:asm.v1";
      var token = BitConverter.ToString (requestedToken).Replace ("-", "");
      foreach (var dependency in config.Descendants (ns + "dependentAssembly")) {
        var identity = dependency.Element (ns + "assemblyIdentity");
        if (!string.Equals ((string)identity?.Attribute ("name"), requested.Name, StringComparison.OrdinalIgnoreCase) ||
          !string.Equals ((string)identity?.Attribute ("publicKeyToken"), token, StringComparison.OrdinalIgnoreCase))
          continue;

        foreach (var redirect in dependency.Elements (ns + "bindingRedirect")) {
          var range = ((string)redirect.Attribute ("oldVersion") ?? "").Split ('-');
          if (Version.TryParse (range [0], out var lower) &&
            Version.TryParse (range [range.Length - 1], out var upper) &&
            Version.TryParse ((string)redirect.Attribute ("newVersion"), out var replacement) &&
            requested.Version >= lower && requested.Version <= upper && replacement == candidate.Version)
            return true;
        }
      }

      return false;
    }
  }
}
