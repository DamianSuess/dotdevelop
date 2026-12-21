using System;
using System.Runtime.InteropServices;

namespace MonoDevelop
{
  // Use GTK's libintl on Windows. The legacy Mono.Unix catalog loads x86 intl.dll.
  internal static class GtkCatalog
  {
    const string Intl = "libintl-8.dll";
    const string Domain = "monodevelop";

    [DllImport (Intl, CallingConvention = CallingConvention.Cdecl)]
    static extern IntPtr libintl_bindtextdomain (string domain, string directory);

    [DllImport (Intl, CallingConvention = CallingConvention.Cdecl)]
    static extern IntPtr libintl_bind_textdomain_codeset (string domain, string codeset);

    [DllImport (Intl, CallingConvention = CallingConvention.Cdecl)]
    static extern IntPtr libintl_dngettext (string domain, IntPtr singular, IntPtr plural, uint count);

    public static void Init (string domain, string directory)
    {
      if (!RuntimeInformation.IsOSPlatform (OSPlatform.Windows)) {
        Mono.Unix.Catalog.Init (domain, directory);
        return;
      }
      libintl_bindtextdomain (domain, directory);
      libintl_bind_textdomain_codeset (domain, "UTF-8");
    }

    public static string GetString (string message)
    {
      if (!RuntimeInformation.IsOSPlatform (OSPlatform.Windows))
        return Mono.Unix.Catalog.GetString (message);
      return GetPluralString (message, message, 1);
    }

    public static string GetPluralString (string singular, string plural, int count)
    {
      if (!RuntimeInformation.IsOSPlatform (OSPlatform.Windows))
        return Mono.Unix.Catalog.GetPluralString (singular, plural, count);

      // The returned pointer can alias either input. Copy it before freeing them.
      var first = GLib.Marshaller.StringToPtrGStrdup (singular);
      var second = singular == plural ? first : GLib.Marshaller.StringToPtrGStrdup (plural);
      try {
        return GLib.Marshaller.Utf8PtrToString (libintl_dngettext (Domain, first, second, (uint)count));
      } finally {
        if (second != first)
          GLib.Marshaller.Free (second);
        GLib.Marshaller.Free (first);
      }
    }
  }
}
