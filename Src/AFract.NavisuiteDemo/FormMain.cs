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

using System;
using System.Drawing;
using System.Windows.Forms;
using AFract.Navisuite;
using System.IO;
using System.Reflection;
using System.Xml;
using System.Xml.Serialization;

namespace AFract.NavisuiteDemo
{
   public partial class FormMain : Form
   {
      public FormMain()
      {
         InitializeComponent();
         LoadImageLists();
         BuildPopupFocusDemo();

         checkBox1.DataBindings.Add(new Binding("Checked", naviBand1, "Visible",
            true, DataSourceUpdateMode.OnPropertyChanged));
         textBoxButtonHeight.DataBindings.Add(new Binding("Text", naviBar1,
            "ButtonHeight", true, DataSourceUpdateMode.OnPropertyChanged));
         textBoxHeaderHeight.DataBindings.Add(new Binding("Text", naviBar1,
            "HeaderHeight", true, DataSourceUpdateMode.OnPropertyChanged));
         textBoxVisibleButtons.DataBindings.Add(new Binding("Text", naviBar1,
            "VisibleLargeButtons", true, DataSourceUpdateMode.OnValidation));
         textBoxSmallButtonsHeight.DataBindings.Add(new Binding("Text", naviBar1,
            "MinimizedPanelHeight", true, DataSourceUpdateMode.OnValidation));
         textBoxPopupHeight.DataBindings.Add(new Binding("Text", naviBar1,
            "PopupHeight", true, DataSourceUpdateMode.OnValidation));


         checkBoxMoreOptions.DataBindings.Add(new Binding("Checked", naviBar1, "ShowMoreOptionsButton",
            true, DataSourceUpdateMode.OnPropertyChanged));
         checkBoxCollapsed.DataBindings.Add(new Binding("Checked", naviBar1, "Collapsed",
            true, DataSourceUpdateMode.OnPropertyChanged));
         checkBoxShowCollapseButton.DataBindings.Add(new Binding("Checked", naviBar1,
            "ShowCollapseButton", true, DataSourceUpdateMode.OnPropertyChanged));
         checkBoxGroupExpanded.DataBindings.Add(new Binding("Checked", naviGroup1,
            "Expanded", true, DataSourceUpdateMode.OnPropertyChanged));

         naviGroup1.LayoutStyle = naviBar1.LayoutStyle;
         naviGroup2.LayoutStyle = naviBar1.LayoutStyle;
      }

      /// <summary>
      /// Cas de démonstration du focus clavier dans le popup de bande (migration .NET 10).
      /// <para>Quand la barre est réduite, un clic sur la zone réduite ouvre la bande active
      /// dans un popup (PopupWindowHelper). Le focus est alors placé sur le premier contrôle
      /// du popup par SelectNextControl, au lieu de la simulation de touches keybd_event.</para>
      /// <para>Pour tester : activer la bande « Colors (B2) », réduire la barre, cliquer sur la
      /// zone réduite. Le champ « First field » doit avoir le focus ; Tab parcourt les contrôles
      /// du popup ; l'indicateur affiche le contrôle qui a le focus.</para>
      /// </summary>
      private void BuildPopupFocusDemo()
      {
         Label title = new Label { Text = "Popup focus test", AutoSize = true, Location = new Point(8, 8) };
         TextBox first = new TextBox { Name = "textBoxPopupFirst", Text = "First field", Location = new Point(8, 32), Width = 200, TabIndex = 0 };
         TextBox second = new TextBox { Name = "textBoxPopupSecond", Text = "Second field", Location = new Point(8, 60), Width = 200, TabIndex = 1 };
         Button ok = new Button { Name = "buttonPopupOk", Text = "OK", Location = new Point(8, 88), TabIndex = 2 };
         Label focusIndicator = new Label { Name = "labelPopupFocus", Text = "Focus: (none)", AutoSize = true, Location = new Point(8, 120) };

         foreach (Control control in new Control[] { first, second, ok })
         {
            control.Enter += (sender, e) => focusIndicator.Text = "Focus: " + ((Control)sender).Name;
         }
         ok.Click += (sender, e) => MessageBox.Show(this, "First field: " + first.Text + Environment.NewLine + "Second field: " + second.Text, "Popup focus test");

         naviBand2.ClientArea.Controls.AddRange(new Control[] { title, first, second, ok, focusIndicator });
      }

      /// <summary>
      /// Remplit les ImageList depuis les PNG intégrés à l'assembly.
      /// Remplace les ImageStream du resx (sérialisés par BinaryFormatter) depuis la migration .NET 10.
      /// L'ordre des images détermine les index utilisés par les NaviBand.
      /// </summary>
      private void LoadImageLists()
      {
         AddImages(imageListLarge, "ImgLarge", "bookmark.png", "colorize.png", "history.png", "klipper.png", "wizard.png");
         AddImages(imageListSmall, "ImgSmall", "bookmark.png", "colorize.png", "history.png", "klipper_dock.png", "wizard.png");
      }

      private static void AddImages(ImageList imageList, string folder, params string[] fileNames)
      {
         Assembly assembly = typeof(FormMain).Assembly;
         foreach (string fileName in fileNames)
         {
            string resourceName = typeof(FormMain).Namespace + "." + folder + "." + fileName;
            using (Stream stream = assembly.GetManifestResourceStream(resourceName)
               ?? throw new InvalidOperationException("Ressource introuvable : " + resourceName))
            {
               // Copie en mémoire : Image.FromStream exige que le flux reste ouvert.
               using (Image image = Image.FromStream(stream))
               {
                  imageList.Images.Add(fileName, new Bitmap(image));
               }
            }
         }
      }

      private void naviGroup2_Click(object sender, EventArgs e)
      {

      }

      private void naviBar1_ActiveBandChanged(object sender, EventArgs e)
      {
         textBoxBarLog.AppendText("BandChanged" + Environment.NewLine);
      }

      /// <summary>
      /// Démonstration de l'annulation d'un changement de bande (ActiveBandChanging), désactivable par
      /// « Block opening of band Colors (B2) » : la bande doit pouvoir être réactivée pour le test du focus dans le popup.
      /// </summary>
      private void naviBar1_ActiveBandChanging(object sender, AFract.Navisuite.NaviBandEventArgs e)
      {
			if (checkBoxBlockBand2.Checked && (e.NewActiveBand == naviBand2))
			{
				MessageBox.Show(this, "Opening of band Colors (B2) cancelled by the ActiveBandChanging event."
					+ Environment.NewLine + "Uncheck \"Block opening of band Colors (B2)\" to allow it.", "ActiveBandChanging");
				e.Canceled = true;
			}
					
			
			//textBoxBarLog.AppendText("BandChanging" + Environment.NewLine);
         //if (e.NewActiveBand == naviBand2)
         //{
			//   if (MessageBox.Show("Do you want to change to Band 2?", "Confirm",
			//      MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.No)
			//   {
			//      e.Canceled = true;
			//   }
			//}
      }

      private void naviBar1_BandAdded(object sender, ControlEventArgs e)
      {
         textBoxBarLog.AppendText("BandAdded" + Environment.NewLine);
      }

      private void button1_Click(object sender, EventArgs e)
      {
         if (naviBar1.NaviLayoutEngine is NaviLayoutEngineOffice)
         {
									naviBar1.VisibleLargeButtons++;         
         }
      }

      private void ButtonActivateBand_Click(object sender, EventArgs e)
      {
         naviBar1.ActiveBand = naviBar1.Bands[0];
      }

      private void buttonSaveSettings_Click(object sender, EventArgs e)
      {
         if (saveFileDialogSettings.ShowDialog() == DialogResult.OK)
         {
            try
            {
               string fileName = saveFileDialogSettings.FileName;
               XmlSerializer serial = new XmlSerializer(typeof(NaviBarSettings));
               using (TextWriter w = new StreamWriter(fileName))
               {
                  serial.Serialize(w, naviBar1.Settings);
               }
            }
            catch (Exception ex)
            {
               MessageBox.Show(ex.Message);
            }
         }

      }

      private void button2_Click(object sender, EventArgs e)
      {
         if (naviBar1.NaviLayoutEngine is NaviLayoutEngineOffice)
         {
				if (naviBar1.VisibleLargeButtons > 0)
					naviBar1.VisibleLargeButtons--;
         }
      }

      private void buttonImageListTest_Click(object sender, EventArgs e)
      {
         using (FormImageListTest form = new FormImageListTest())
         {
            form.ShowDialog(this);
         }
      }

      private void ButtonAddBand_Click(object sender, EventArgs e)
      {
         naviBar1.SuspendLayout();
         NaviBand band = new NaviBand();

         band.Text = "NaviBand" + (naviBar1.Bands.Count + 1).ToString();
         band.Name = "NaviBand" + (naviBar1.Bands.Count + 1).ToString();
         band.LargeImageIndex = 2;
         band.SmallImageIndex = 2;

         naviBar1.Controls.Add(band);
         naviBar1.ResumeLayout();
         naviBar1.PerformLayout();
      }

      private void buttonLoadSettings_Click(object sender, EventArgs e)
      {
         if (openFileDialogSettings.ShowDialog() == DialogResult.OK)
         {
            try
            {
               string fileName = openFileDialogSettings.FileName;
               XmlSerializer serial = new XmlSerializer(typeof(NaviBarSettings));
               using (StreamReader reader = new StreamReader(fileName))
               {
                  // XmlReader avec les paramètres par défaut : DTD interdites (DtdProcessing.Prohibit), pas de résolution externe.
                  using XmlReader xmlReader = XmlReader.Create(reader);
                  NaviBarSettings settings = serial.Deserialize(xmlReader) as NaviBarSettings;
                  if (settings != null)
                  {
                     naviBar1.Settings = settings;
                     naviBar1.ApplySettings();
                  }
               }
            }
            catch (Exception ex)
            {
               MessageBox.Show(ex.Message);
            }
         }

      }

      private void checkBoxRightToLeft_CheckedChanged(object sender, EventArgs e)
      {
         if (checkBoxRightToLeft.Checked)
            RightToLeft = RightToLeft.Yes;
         else
            RightToLeft = RightToLeft.No;
      }

      private void ComboBoxLayoutBar_SelectedIndexChanged(object sender, EventArgs e)
      {
         switch (ComboBoxLayoutBar.SelectedItem.ToString())
         {
            case "Office 2003 Blue":
               naviBar1.LayoutStyle = NaviLayoutStyle.Office2003Blue;
               break;
            case "Office 2003 Green":
               naviBar1.LayoutStyle = NaviLayoutStyle.Office2003Green;
               break;
            case "Office 2003 Silver":
               naviBar1.LayoutStyle = NaviLayoutStyle.Office2003Silver;
               break;
            case "Office 2007 Blue":
               naviBar1.LayoutStyle = NaviLayoutStyle.Office2007Blue;
               break;
            case "Office 2007 Black":
               naviBar1.LayoutStyle = NaviLayoutStyle.Office2007Black;
               break;
            case "Office 2007 Silver":
               naviBar1.LayoutStyle = NaviLayoutStyle.Office2007Silver;
               break;
            case "Office 2010 Blue":
               naviBar1.LayoutStyle = NaviLayoutStyle.Office2010Blue;
               break;
            case "Office 2010 Black":
               naviBar1.LayoutStyle = NaviLayoutStyle.Office2010Black;
               break;
            case "Office 2010 Silver":
               naviBar1.LayoutStyle = NaviLayoutStyle.Office2010Silver;
               break;
            case "Office Guifreaks":
               break;
         }
         naviGroup1.LayoutStyle = naviBar1.LayoutStyle;
         naviGroup2.LayoutStyle = naviBar1.LayoutStyle;
      }

      private void naviGroup1_Click(object sender, EventArgs e)
      {

      }

		private void naviBar1_CollapsedBandClick(object sender, EventArgs e)
		{
			textBoxBarLog.AppendText("CollapsedBandClick" + Environment.NewLine);
		}

		private void naviBar1_CollapsedChanged(object sender, EventArgs e)
		{
			textBoxBarLog.AppendText("CollapsedChanged" + Environment.NewLine);
		}
   }
}
