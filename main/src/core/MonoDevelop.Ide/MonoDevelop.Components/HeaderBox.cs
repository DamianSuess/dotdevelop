// 
// HeaderBox.cs
//  
// Author:
//       Lluis Sanchez Gual <lluis@novell.com>
// 
// Copyright (c) 2011 Novell, Inc (http://www.novell.com)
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
using Styles = MonoDevelop.Ide.Gui.Styles;

namespace MonoDevelop.Components
{
  public class HeaderBox: Bin
  {
    Gtk.Widget child;
    int topMargin;
    int bottomMargin;
    int leftMargin;
    int rightMargin;
    
    int topPadding;
    int bottomPadding;
    int leftPadding;
    int rightPadding;
    Gdk.Color? backgroundColor;
    bool showTopShadow;
    bool useChildBackgroundColor;
    int shadowSize = 3;
    double shadowStrengh = 0.1;

    public HeaderBox ()
    {
    }
    
    public HeaderBox (int topMargin, int bottomMargin, int leftMargin, int rightMargin)
    {
      SetMargins (topMargin, bottomMargin, leftMargin, rightMargin);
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

    public bool ShowTopShadow {
      get { return showTopShadow; }
      set {
        showTopShadow = value;
        QueueDraw ();
      }
    }

    public int ShadowSize {
      get {
        return shadowSize;
      }
      set {
        shadowSize = value;
        QueueDraw ();
      }
    }

    public double ShadowStrengh {
      get {
        return shadowStrengh;
      }
      set {
        shadowStrengh = value;
        QueueDraw ();
      }
    }
    
    public bool GradientBackground { get; set; }

    public Gdk.Color? BorderColor { get; set; }

    public Gdk.Color? BackgroundColor {
      get { return backgroundColor; }
      set {
        backgroundColor = value;
        QueueDraw ();
      }
    }

    public bool UseChildBackgroundColor {
      get {
        return useChildBackgroundColor;
      }
      set {
        useChildBackgroundColor = value;
        QueueDraw ();
      }
    }

    protected override void OnAdded (Widget widget)
    {
      base.OnAdded (widget);
      child = widget;
    }

    protected override void OnGetPreferredHeight (out int min_height, out int natural_height)
    {
      if (child != null) {
        min_height = child.SizeRequest ().Height;
        min_height += topMargin + bottomMargin + topPadding + bottomPadding;
      } else {
        min_height = 0;
      }
      natural_height = min_height;
    }

    protected override void OnGetPreferredWidth (out int min_width, out int natural_width)
    {
      if (child != null) {
        min_width = child.SizeRequest ().Width;
        min_width += leftMargin + rightMargin + leftPadding + rightPadding;
      } else {
        min_width = 0;
      }
      natural_width = min_width;
    }

    protected override void OnSizeAllocated (Gdk.Rectangle allocation)
    {
      base.OnSizeAllocated (allocation);
      if (allocation.Width > leftMargin + rightMargin + leftPadding + rightPadding) {
        allocation.X += leftMargin + leftPadding;
        allocation.Width -= leftMargin + rightMargin + leftPadding + rightPadding;
      }
      if (allocation.Height > topMargin + bottomMargin + topPadding + bottomPadding) {
        allocation.Y += topMargin + topPadding;
        allocation.Height -= topMargin + bottomMargin + topPadding + bottomPadding;
      }
      if (child != null)
        child.SizeAllocate (allocation);
    }

    protected override bool OnDrawn (Cairo.Context cr)
    {
      int width = AllocatedWidth;
      int height = AllocatedHeight;
      cr.Save ();
      if (GradientBackground) {
        var color = Styles.BackgroundColor;
        using (var gradient = new Cairo.LinearGradient (0, 0, 0, height)) {
          gradient.AddColorStop (0, color.ToCairoColor ());
          color.Light = Math.Max (0, color.Light - 0.1);
          gradient.AddColorStop (1, color.ToCairoColor ());
          cr.SetSource (gradient);
          cr.Paint ();
        }
      } else if (BackgroundColor.HasValue || (useChildBackgroundColor && Child != null)) {
        cr.SetSourceColor (BackgroundColor?.ToCairoColor () ?? Styles.BaseBackgroundColor.ToCairoColor ());
        cr.Paint ();
      }
      cr.Restore ();

      bool result = base.OnDrawn (cr);
      cr.Save ();
      cr.SetSourceColor (BorderColor?.ToCairoColor () ?? Styles.FrameBoxBorderColor.ToCairoColor ());
      cr.Rectangle (0, 0, width, topMargin);
      cr.Rectangle (0, height - bottomMargin, width, bottomMargin);
      cr.Rectangle (0, 0, leftMargin, height);
      cr.Rectangle (width - rightMargin, 0, rightMargin, height);
      cr.Fill ();

      if (showTopShadow) {
        using (var gradient = new Cairo.LinearGradient (0, 0, 0, shadowSize)) {
          gradient.AddColorStop (0, new Cairo.Color (0, 0, 0, shadowStrengh));
          gradient.AddColorStop (1, new Cairo.Color (0, 0, 0, 0));
          cr.SetSource (gradient);
          cr.Rectangle (0, 0, width, shadowSize);
          cr.Fill ();
        }
      }
      cr.Restore ();
      return result;
    }
  }
}
