using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.DotNet.DesignTools.Designers.Behaviors;

namespace AFract.Navisuite.Design
{
   /// <summary>
   /// Runs an action on a left click on its <see cref="ClickGlyph"/>.
   /// </summary>
   internal class ClickBehavior : Behavior
   {
      private readonly Action onClick;

      public ClickBehavior(Action onClick)
      {
         this.onClick = onClick;
      }

      // Mouse down is consumed too, so that the designer does not start a selection or a drag of the control.
      public override bool OnMouseDown(Glyph g, MouseButtons button, Point mouseLoc)
      {
         return button == MouseButtons.Left;
      }

      public override bool OnMouseUp(Glyph g, MouseButtons button, Point mouseLoc)
      {
         if (button != MouseButtons.Left)
         {
            return false;
         }
         onClick();
         return true;
      }
   }
}
