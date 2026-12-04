using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.DotNet.DesignTools.Designers.Behaviors;

namespace AFract.Navisuite.Design
{
   /// <summary>
   /// Clickable area of the design surface, in adorner window coordinates.
   /// </summary>
   /// <remarks>
   /// The out-of-process designer handles the mouse in its BehaviorService and does not route clicks to the control's window:
   /// a designer can only react to a click on part of its control through a glyph.
   /// </remarks>
   internal class ClickGlyph : Glyph
   {
      public ClickGlyph(Rectangle bounds, Action onClick) : base(new ClickBehavior(onClick))
      {
         Bounds = bounds;
      }

      public override Cursor GetHitTest(Point p)
      {
         if (Bounds.Contains(p))
         {
            return Cursors.Hand;
         }
         return null;
      }

      public override void Paint(PaintEventArgs pe)
      {
         // Nothing to draw: the control paints itself.
      }
   }
}
