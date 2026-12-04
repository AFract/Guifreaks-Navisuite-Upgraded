#region License and Copyright
/*
 
Copyright (c) Guifreaks - Jacob Mesu
All rights reserved.

Redistribution and use in source and binary forms, with or without
modification, are permitted provided that the following conditions are met:
    * Redistributions of source code must retain the above copyright
      notice, this list of conditions and the following disclaimer.
    * Redistributions in binary form must reproduce the above copyright
      notice, this list of conditions and the following disclaimer in the
      documentation and/or other materials provided with the distribution.
    * Neither the name of the Guifreaks nor the
      names of its contributors may be used to endorse or promote products
      derived from this software without specific prior written permission.

THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS "AS IS" AND
ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED
WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE
DISCLAIMED. IN NO EVENT SHALL <COPYRIGHT HOLDER> BE LIABLE FOR ANY
DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES
(INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES;
LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND
ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT
(INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF THIS
SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.

*/
#endregion

using System.ComponentModel;
using Microsoft.DotNet.DesignTools.Designers;
using System.ComponentModel.Design;
using System.Windows.Forms;
using System.Drawing;
using System;
using AFract.Navisuite;
using Microsoft.DotNet.DesignTools.Designers.Behaviors;

namespace AFract.Navisuite.Design
{
   [ToolboxItemFilterAttribute("System.Windows.Forms", ToolboxItemFilterType.Custom)]
   public class NaviBarDesigner : ParentControlDesigner
   {
      #region Fields

      NaviBar designingControl;
      ISelectionService selectionService;
      IComponentChangeService componentChangeService;
      IDesignerHost host;

      #endregion

      #region Constructor
      #endregion

      #region Properties
      #endregion

      #region Methods

      /// <summary>
      /// Sets the value for a given property
      /// </summary>
      /// <param name="propName">The name of the property</param>
      /// <param name="value">The new value of the property</param>
      private void SetValue(string propName, object value)
      {
         PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(designingControl);
         PropertyDescriptor property = properties.Find(propName, true);
         if (property != null)
         {
            property.SetValue(designingControl, value);
         }
      }

      /// <summary>
      /// Gets the value of a given property
      /// </summary>
      /// <param name="propName">The name of the property</param>
      private object GetValue(string propName)
      {
         PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(designingControl);
         PropertyDescriptor property = properties.Find(propName, true);
         if (property != null)
         {
            return property.GetValue(designingControl);
         }
         else
         {
            return null;
         }
      }

      private void InitializeServices()
      {
         selectionService = GetService(typeof(ISelectionService)) as ISelectionService;
         if (selectionService != null)
         {
            selectionService.SelectionChanged += new System.EventHandler(selectionService_SelectionChanged);
         }

         componentChangeService = GetService(typeof(IComponentChangeService))
            as IComponentChangeService;
         if (componentChangeService != null)
         {
            //componentChangeService.ComponentChanged += new ComponentChangedEventHandler(componentChangeService_ComponentChanged);
         }

         host = (IDesignerHost)GetService(typeof(IDesignerHost));
      }

      /// <summary>
      /// Selects the band; <see cref="selectionService_SelectionChanged"/> then activates it.
      /// </summary>
      private void SelectBand(NaviBand band)
      {
         if (selectionService != null)
         {
            selectionService.SetSelectedComponents(new object[] { band });
         }
      }

      #endregion

      #region Overrides

      public override void Initialize(IComponent component)
      {
         base.Initialize(component);
         designingControl = component as NaviBar;
         InitializeServices();
      }

      public override void InitializeNewComponent(System.Collections.IDictionary defaultValues)
      {
         base.InitializeNewComponent(defaultValues);
      }

      public override DesignerVerbCollection Verbs
      {
         get
         {
            DesignerVerb[] verbs = new DesignerVerb[] { 
               new DesignerVerb("Add band..", 
                  new EventHandler(AddBandVerbClicked)) };
            return new DesignerVerbCollection(verbs);
         }
      }

      protected override void Dispose(bool disposing)
      {
         base.Dispose(disposing);

         if (selectionService != null)
         {
            selectionService.SelectionChanged -= new System.EventHandler(selectionService_SelectionChanged);
         }
      }

      /// <summary>
      /// One glyph per visible band button: a click on it selects and activates the band.
      /// </summary>
      public override GlyphCollection GetGlyphs(GlyphSelectionType selectionType)
      {
         GlyphCollection glyphs = base.GetGlyphs(selectionType);
         if ((designingControl != null) && (BehaviorService != null))
         {
            foreach (NaviBand band in designingControl.Bands)
            {
               if ((band.Button != null) && band.Button.Visible && (band.Button.Width > 0) && (band.Button.Height > 0))
               {
                  NaviBand clickedBand = band;
                  Rectangle bounds = BehaviorService.ControlRectInAdornerWindow(band.Button);
                  glyphs.Insert(0, new ClickGlyph(bounds, () => SelectBand(clickedBand)));
               }
            }
         }
         return glyphs;
      }

      #endregion

      #region Event Handling

      void selectionService_SelectionChanged(object sender, System.EventArgs e)
      {
         if (selectionService.PrimarySelection is NaviBand)
         {
            designingControl.SetActiveBand(
               selectionService.PrimarySelection as NaviBand);
				designingControl.PerformLayout();
         }
      }

      void AddBandVerbClicked(object sender, EventArgs e)
      {
         // Transaction and change notifications on Controls: the designer serializes the new band and supports undo.
         using (DesignerTransaction transaction = host.CreateTransaction("Add band"))
         {
            PropertyDescriptor controlsProperty = TypeDescriptor.GetProperties(designingControl)["Controls"];
            RaiseComponentChanging(controlsProperty);
            NaviBand band = host.CreateComponent(typeof(NaviBand)) as NaviBand;
            if (band != null)
            {
               designingControl.Controls.Add(band);
            }
            RaiseComponentChanged(controlsProperty, null, null);
            designingControl.PerformLayout();
            designingControl.Invalidate();
            transaction.Commit();
         }
      }

      #endregion
   }
}