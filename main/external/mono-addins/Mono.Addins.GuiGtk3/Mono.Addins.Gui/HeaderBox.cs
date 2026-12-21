// 
// HeaderBox.cs
//  
// Author:
//       Lluis Sanchez Gual <lluis@novell.com>
//       Robert Nordan <rpvn@robpvn.net> (Ported to GTK#3)
// 
// Copyright (c) 2011 Novell, Inc (http://www.novell.com)
// Copyright (c) 2013 Robert Nordan
// 
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
// 
// The above copyright notice and this permission notice shall be included in
// all copies or substantial portions of the Software.
// 
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
// THE SOFTWARE.
using System;
using Gtk;

namespace Mono.Addins.GuiGtk3
{
  class HeaderBox: Bin
  {
    int topMargin;
    int bottomMargin;
    int leftMargin;
    int rightMargin;
    
    int topPadding;
    int bottomPadding;
    int leftPadding;
    int rightPadding;
    
    bool useCustomColor;
    Gdk.Color customColor;
    
    public HeaderBox (int topMargin, int bottomMargin, int leftMargin, int rightMargin)
    {
      SetMargins (topMargin, bottomMargin, leftMargin, rightMargin);
    }
    
    public void Replace (Gtk.Bin parent)
    {
      Gtk.Widget c = parent.Child;
      parent.Remove (c);
      Add (c);
      parent.Add (this);
    }
    
    public void SetMargins (int topMargin, int bottomMargin, int leftMargin, int rightMargin)
    {
      this.topMargin = topMargin;
      this.bottomMargin = bottomMargin;
      this.leftMargin = leftMargin;
      this.rightMargin = rightMargin;
    }
    
    public void SetPadding (int topPadding, int bottomPadding, int leftPadding, int rightPadding)
    {
      this.topPadding = topPadding;
      this.bottomPadding = bottomPadding;
      this.leftPadding = leftPadding;
      this.rightPadding = rightPadding;
    }
    
    public bool GradientBackground { get; set; }
    
    public Gdk.Color BackgroundColor {
      get { return customColor; }
      set { customColor = value; useCustomColor = true; QueueDraw (); }
    }
    
    public void ResetBackgroundColor ()
    {
      useCustomColor = false;
      QueueDraw ();
    }

    protected override void OnAdded (Widget widget)
    {
      // Let GTK include the insets in both fixed and height-for-width requests.
      widget.MarginTop = topMargin + topPadding;
      widget.MarginBottom = bottomMargin + bottomPadding;
      widget.MarginStart = leftMargin + leftPadding;
      widget.MarginEnd = rightMargin + rightPadding;
      base.OnAdded (widget);
    }

    protected override bool OnDrawn (Cairo.Context cr)
    {
      int width = AllocatedWidth;
      int height = AllocatedHeight;
      cr.Save ();
      if (GradientBackground) {
        Gdk.RGBA color;
        if (!StyleContext.LookupColor ("theme_bg_color", out color))
          color = Toplevel.StyleContext.GetBackgroundColor (StateFlags.Normal);
        if (useCustomColor) {
          color.Red = customColor.Red / 65535.0;
          color.Green = customColor.Green / 65535.0;
          color.Blue = customColor.Blue / 65535.0;
        }
        using (var gradient = new Cairo.LinearGradient (0, 0, 0, height)) {
          gradient.AddColorStop (0, new Cairo.Color (color.Red, color.Green, color.Blue));
          gradient.AddColorStop (1, new Cairo.Color (Math.Max (0, color.Red - 0.1),
            Math.Max (0, color.Green - 0.1), Math.Max (0, color.Blue - 0.1)));
          cr.SetSource (gradient);
          cr.Paint ();
        }
      }

      Gdk.RGBA border;
      if (!StyleContext.LookupColor ("md_addin_border", out border))
        border = StyleContext.GetBorderColor (StateFlags.Normal);
      Gdk.CairoHelper.SetSourceRgba (cr, border);
      cr.Rectangle (0, 0, width, topMargin);
      cr.Rectangle (0, height - bottomMargin, width, bottomMargin);
      cr.Rectangle (0, 0, leftMargin, height);
      cr.Rectangle (width - rightMargin, 0, rightMargin, height);
      cr.Fill ();
      cr.Restore ();
      return base.OnDrawn (cr);
    }
  }
}
