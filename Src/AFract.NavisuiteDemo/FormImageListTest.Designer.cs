namespace AFract.NavisuiteDemo
{
    partial class FormImageListTest
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormImageListTest));
            imageListLarge = new System.Windows.Forms.ImageList(components);
            imageListSmall = new System.Windows.Forms.ImageList(components);
            naviBar1 = new AFract.Navisuite.NaviBar(components);
            naviBand1 = new AFract.Navisuite.NaviBand(components);
            naviBand2 = new AFract.Navisuite.NaviBand(components);
            naviBand3 = new AFract.Navisuite.NaviBand(components);
            naviBar1.SuspendLayout();
            naviBand1.SuspendLayout();
            naviBand2.SuspendLayout();
            naviBand3.SuspendLayout();
            SuspendLayout();
            // 
            // imageListLarge
            // 
            imageListLarge.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            imageListLarge.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("imageListLarge.ImageStream");
            imageListLarge.TransparentColor = System.Drawing.Color.Transparent;
            imageListLarge.Images.SetKeyName(0, "bookmark.png");
            imageListLarge.Images.SetKeyName(1, "colorize.png");
            imageListLarge.Images.SetKeyName(2, "contents.png");
            imageListLarge.Images.SetKeyName(3, "history.png");
            imageListLarge.Images.SetKeyName(4, "klipper.png");
            imageListLarge.Images.SetKeyName(5, "wizard.png");
            // 
            // imageListSmall
            // 
            imageListSmall.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            imageListSmall.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("imageListSmall.ImageStream");
            imageListSmall.TransparentColor = System.Drawing.Color.Transparent;
            imageListSmall.Images.SetKeyName(0, "bookmark.png");
            imageListSmall.Images.SetKeyName(1, "colorize.png");
            imageListSmall.Images.SetKeyName(2, "history.png");
            imageListSmall.Images.SetKeyName(3, "klipper_dock.png");
            imageListSmall.Images.SetKeyName(4, "wizard.png");
            // 
            // naviBar1
            // 
            naviBar1.ActiveBand = naviBand3;
            naviBar1.Controls.Add(naviBand1);
            naviBar1.Controls.Add(naviBand2);
            naviBar1.Controls.Add(naviBand3);
            naviBar1.LargeImages = imageListLarge;
            naviBar1.Location = new System.Drawing.Point(12, 12);
            naviBar1.Name = "naviBar1";
            naviBar1.Size = new System.Drawing.Size(260, 420);
            naviBar1.SmallImages = imageListSmall;
            naviBar1.TabIndex = 0;
            naviBar1.Text = "naviBar1";
            naviBar1.VisibleLargeButtons = 2;
            // 
            // naviBand1
            // 
            // 
            // naviBand1.ClientArea
            // 
            naviBand1.ClientArea.LayoutStyle = Navisuite.NaviLayoutStyle.StyleFromOwner;
            naviBand1.ClientArea.Location = new System.Drawing.Point(0, 0);
            naviBand1.ClientArea.Name = "ClientArea";
            naviBand1.ClientArea.Size = new System.Drawing.Size(1, 1);
            naviBand1.ClientArea.TabIndex = 0;
            naviBand1.LargeImageIndex = 2;
            naviBand1.LayoutStyle = Navisuite.NaviLayoutStyle.StyleFromOwner;
            naviBand1.Location = new System.Drawing.Point(1, 27);
            naviBand1.Name = "naviBand1";
            naviBand1.Size = new System.Drawing.Size(0, 0);
            naviBand1.SmallImageIndex = 0;
            naviBand1.TabIndex = 1;
            naviBand1.Text = "Band 1";
            // 
            // naviBand2
            // 
            // 
            // naviBand2.ClientArea
            // 
            naviBand2.ClientArea.LayoutStyle = Navisuite.NaviLayoutStyle.StyleFromOwner;
            naviBand2.ClientArea.Location = new System.Drawing.Point(0, 0);
            naviBand2.ClientArea.Name = "ClientArea";
            naviBand2.ClientArea.Size = new System.Drawing.Size(1, 1);
            naviBand2.ClientArea.TabIndex = 0;
            naviBand2.LargeImageIndex = 3;
            naviBand2.LayoutStyle = Navisuite.NaviLayoutStyle.StyleFromOwner;
            naviBand2.Location = new System.Drawing.Point(1, 27);
            naviBand2.Name = "naviBand2";
            naviBand2.Size = new System.Drawing.Size(0, 0);
            naviBand2.SmallImageIndex = 0;
            naviBand2.TabIndex = 2;
            naviBand2.Text = "Band 2";
            // 
            // naviBand3
            // 
            // 
            // naviBand3.ClientArea
            // 
            naviBand3.ClientArea.LayoutStyle = Navisuite.NaviLayoutStyle.StyleFromOwner;
            naviBand3.ClientArea.Location = new System.Drawing.Point(0, 0);
            naviBand3.ClientArea.Name = "ClientArea";
            naviBand3.ClientArea.Size = new System.Drawing.Size(258, 289);
            naviBand3.ClientArea.TabIndex = 0;
            naviBand3.LargeImageIndex = 4;
            naviBand3.LayoutStyle = Navisuite.NaviLayoutStyle.StyleFromOwner;
            naviBand3.Location = new System.Drawing.Point(1, 27);
            naviBand3.Name = "naviBand3";
            naviBand3.Size = new System.Drawing.Size(258, 289);
            naviBand3.SmallImageIndex = 4;
            naviBand3.TabIndex = 3;
            naviBand3.Text = "Band 3";
            // 
            // FormTest
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(291, 450);
            Controls.Add(naviBar1);
            Name = "FormTest";
            Text = "FormTest";
            naviBar1.ResumeLayout(false);
            naviBand1.ResumeLayout(false);
            naviBand2.ResumeLayout(false);
            naviBand3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.ImageList imageListLarge;
        private System.Windows.Forms.ImageList imageListSmall;
        private Navisuite.NaviBar naviBar1;
        private Navisuite.NaviBand naviBand1;
        private Navisuite.NaviBand naviBand2;
        private Navisuite.NaviBand naviBand3;
    }
}
