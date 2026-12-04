namespace AFract.NavisuiteDemo
{
   partial class FormMain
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
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("Node4");
            System.Windows.Forms.TreeNode treeNode2 = new System.Windows.Forms.TreeNode("Node5");
            System.Windows.Forms.TreeNode treeNode3 = new System.Windows.Forms.TreeNode("Node0", new System.Windows.Forms.TreeNode[] { treeNode1, treeNode2 });
            System.Windows.Forms.TreeNode treeNode4 = new System.Windows.Forms.TreeNode("Node1");
            System.Windows.Forms.TreeNode treeNode5 = new System.Windows.Forms.TreeNode("Node8");
            System.Windows.Forms.TreeNode treeNode6 = new System.Windows.Forms.TreeNode("Node9");
            System.Windows.Forms.TreeNode treeNode7 = new System.Windows.Forms.TreeNode("Node6", new System.Windows.Forms.TreeNode[] { treeNode5, treeNode6 });
            System.Windows.Forms.TreeNode treeNode8 = new System.Windows.Forms.TreeNode("Node7");
            System.Windows.Forms.TreeNode treeNode9 = new System.Windows.Forms.TreeNode("Node2", new System.Windows.Forms.TreeNode[] { treeNode7, treeNode8 });
            System.Windows.Forms.TreeNode treeNode10 = new System.Windows.Forms.TreeNode("Node3");
            imageListLarge = new System.Windows.Forms.ImageList(components);
            imageListSmall = new System.Windows.Forms.ImageList(components);
            labelPopupHeight = new System.Windows.Forms.Label();
            textBoxPopupHeight = new System.Windows.Forms.TextBox();
            buttonLoadSettings = new System.Windows.Forms.Button();
            buttonSaveSettings = new System.Windows.Forms.Button();
            ButtonAddBand = new System.Windows.Forms.Button();
            checkBoxGroupExpanded = new System.Windows.Forms.CheckBox();
            ButtonActivateBand = new System.Windows.Forms.Button();
            label4 = new System.Windows.Forms.Label();
            ComboBoxLayoutBar = new System.Windows.Forms.ComboBox();
            checkBoxRightToLeft = new System.Windows.Forms.CheckBox();
            checkBoxShowCollapseButton = new System.Windows.Forms.CheckBox();
            checkBoxCollapsed = new System.Windows.Forms.CheckBox();
            checkBoxMoreOptions = new System.Windows.Forms.CheckBox();
            labelSmallButtonsHeight = new System.Windows.Forms.Label();
            textBoxSmallButtonsHeight = new System.Windows.Forms.TextBox();
            label3 = new System.Windows.Forms.Label();
            textBoxVisibleButtons = new System.Windows.Forms.TextBox();
            labelHeaderHeight = new System.Windows.Forms.Label();
            textBoxHeaderHeight = new System.Windows.Forms.TextBox();
            label1 = new System.Windows.Forms.Label();
            textBoxButtonHeight = new System.Windows.Forms.TextBox();
            checkBox1 = new System.Windows.Forms.CheckBox();
            button2 = new System.Windows.Forms.Button();
            buttonImageListTest = new System.Windows.Forms.Button();
            checkBoxBlockBand2 = new System.Windows.Forms.CheckBox();
            button1 = new System.Windows.Forms.Button();
            textBoxBarLog = new System.Windows.Forms.TextBox();
            openFileDialogSettings = new System.Windows.Forms.OpenFileDialog();
            saveFileDialogSettings = new System.Windows.Forms.SaveFileDialog();
            menuStrip1 = new System.Windows.Forms.MenuStrip();
            restToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            naviBar1 = new AFract.Navisuite.NaviBar(components);
            naviBand2 = new AFract.Navisuite.NaviBand(components);
            naviBand3 = new AFract.Navisuite.NaviBand(components);
            naviGroup2 = new AFract.Navisuite.NaviGroup(components);
            naviGroup1 = new AFract.Navisuite.NaviGroup(components);
            treeView1 = new System.Windows.Forms.TreeView();
            naviBand1 = new AFract.Navisuite.NaviBand(components);
            menuStrip1.SuspendLayout();
            naviBar1.SuspendLayout();
            naviBand2.SuspendLayout();
            naviBand3.ClientArea.SuspendLayout();
            naviBand3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)naviGroup2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)naviGroup1).BeginInit();
            naviGroup1.SuspendLayout();
            naviBand1.SuspendLayout();
            SuspendLayout();
            // 
            // imageListLarge
            // 
            imageListLarge.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            imageListLarge.ImageSize = new System.Drawing.Size(22, 22);
            imageListLarge.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // imageListSmall
            // 
            imageListSmall.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            imageListSmall.ImageSize = new System.Drawing.Size(16, 16);
            imageListSmall.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // labelPopupHeight
            // 
            labelPopupHeight.AutoSize = true;
            labelPopupHeight.Location = new System.Drawing.Point(367, 446);
            labelPopupHeight.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelPopupHeight.Name = "labelPopupHeight";
            labelPopupHeight.Size = new System.Drawing.Size(93, 20);
            labelPopupHeight.TabIndex = 54;
            labelPopupHeight.Text = "Popupheight";
            // 
            // textBoxPopupHeight
            // 
            textBoxPopupHeight.Location = new System.Drawing.Point(509, 442);
            textBoxPopupHeight.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            textBoxPopupHeight.Name = "textBoxPopupHeight";
            textBoxPopupHeight.Size = new System.Drawing.Size(169, 27);
            textBoxPopupHeight.TabIndex = 53;
            // 
            // buttonLoadSettings
            // 
            buttonLoadSettings.Location = new System.Drawing.Point(652, 63);
            buttonLoadSettings.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            buttonLoadSettings.Name = "buttonLoadSettings";
            buttonLoadSettings.Size = new System.Drawing.Size(135, 35);
            buttonLoadSettings.TabIndex = 52;
            buttonLoadSettings.Text = "Load settings";
            buttonLoadSettings.UseVisualStyleBackColor = true;
            buttonLoadSettings.Click += buttonLoadSettings_Click;
            // 
            // buttonSaveSettings
            // 
            buttonSaveSettings.Location = new System.Drawing.Point(652, 18);
            buttonSaveSettings.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            buttonSaveSettings.Name = "buttonSaveSettings";
            buttonSaveSettings.Size = new System.Drawing.Size(135, 35);
            buttonSaveSettings.TabIndex = 51;
            buttonSaveSettings.Text = "Save settings";
            buttonSaveSettings.UseVisualStyleBackColor = true;
            buttonSaveSettings.Click += buttonSaveSettings_Click;
            // 
            // ButtonAddBand
            // 
            ButtonAddBand.Location = new System.Drawing.Point(509, 63);
            ButtonAddBand.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            ButtonAddBand.Name = "ButtonAddBand";
            ButtonAddBand.Size = new System.Drawing.Size(135, 35);
            ButtonAddBand.TabIndex = 50;
            ButtonAddBand.Text = "Add band";
            ButtonAddBand.UseVisualStyleBackColor = true;
            ButtonAddBand.Click += ButtonAddBand_Click;
            // 
            // checkBoxGroupExpanded
            // 
            checkBoxGroupExpanded.AutoSize = true;
            checkBoxGroupExpanded.Location = new System.Drawing.Point(593, 97);
            checkBoxGroupExpanded.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            checkBoxGroupExpanded.Name = "checkBoxGroupExpanded";
            checkBoxGroupExpanded.Size = new System.Drawing.Size(188, 44);
            checkBoxGroupExpanded.TabIndex = 49;
            checkBoxGroupExpanded.Text = "Personal tasks (in tasks) \r\nexpanded";
            checkBoxGroupExpanded.UseVisualStyleBackColor = true;
            // 
            // ButtonActivateBand
            // 
            ButtonActivateBand.Location = new System.Drawing.Point(509, 18);
            ButtonActivateBand.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            ButtonActivateBand.Name = "ButtonActivateBand";
            ButtonActivateBand.Size = new System.Drawing.Size(135, 35);
            ButtonActivateBand.TabIndex = 48;
            ButtonActivateBand.Text = "Activate band 0";
            ButtonActivateBand.UseVisualStyleBackColor = true;
            ButtonActivateBand.Click += ButtonActivateBand_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(367, 492);
            label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(53, 20);
            label4.TabIndex = 47;
            label4.Text = "Layout";
            // 
            // ComboBoxLayoutBar
            // 
            ComboBoxLayoutBar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            ComboBoxLayoutBar.FormattingEnabled = true;
            ComboBoxLayoutBar.Items.AddRange(new object[] { "Office 2003 Blue", "Office 2003 Green", "Office 2003 Silver", "Office 2007 Blue", "Office 2007 Black", "Office 2007 Silver", "Office 2010 Blue", "Office 2010 Black", "Office 2010 Silver" });
            ComboBoxLayoutBar.Location = new System.Drawing.Point(509, 488);
            ComboBoxLayoutBar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            ComboBoxLayoutBar.Name = "ComboBoxLayoutBar";
            ComboBoxLayoutBar.Size = new System.Drawing.Size(324, 28);
            ComboBoxLayoutBar.TabIndex = 46;
            ComboBoxLayoutBar.SelectedIndexChanged += ComboBoxLayoutBar_SelectedIndexChanged;
            // 
            // checkBoxRightToLeft
            // 
            checkBoxRightToLeft.AutoSize = true;
            checkBoxRightToLeft.Location = new System.Drawing.Point(371, 249);
            checkBoxRightToLeft.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            checkBoxRightToLeft.Name = "checkBoxRightToLeft";
            checkBoxRightToLeft.Size = new System.Drawing.Size(110, 24);
            checkBoxRightToLeft.TabIndex = 45;
            checkBoxRightToLeft.Text = "Right to left";
            checkBoxRightToLeft.UseVisualStyleBackColor = true;
            checkBoxRightToLeft.CheckedChanged += checkBoxRightToLeft_CheckedChanged;
            // 
            // checkBoxShowCollapseButton
            // 
            checkBoxShowCollapseButton.AutoSize = true;
            checkBoxShowCollapseButton.Location = new System.Drawing.Point(371, 214);
            checkBoxShowCollapseButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            checkBoxShowCollapseButton.Name = "checkBoxShowCollapseButton";
            checkBoxShowCollapseButton.Size = new System.Drawing.Size(174, 24);
            checkBoxShowCollapseButton.TabIndex = 44;
            checkBoxShowCollapseButton.Text = "Show collapse button";
            checkBoxShowCollapseButton.UseVisualStyleBackColor = true;
            // 
            // checkBoxCollapsed
            // 
            checkBoxCollapsed.AutoSize = true;
            checkBoxCollapsed.Location = new System.Drawing.Point(371, 178);
            checkBoxCollapsed.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            checkBoxCollapsed.Name = "checkBoxCollapsed";
            checkBoxCollapsed.Size = new System.Drawing.Size(97, 24);
            checkBoxCollapsed.TabIndex = 43;
            checkBoxCollapsed.Text = "Collapsed";
            checkBoxCollapsed.UseVisualStyleBackColor = true;
            // 
            // checkBoxMoreOptions
            // 
            checkBoxMoreOptions.AutoSize = true;
            checkBoxMoreOptions.Location = new System.Drawing.Point(371, 143);
            checkBoxMoreOptions.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            checkBoxMoreOptions.Name = "checkBoxMoreOptions";
            checkBoxMoreOptions.Size = new System.Drawing.Size(208, 24);
            checkBoxMoreOptions.TabIndex = 42;
            checkBoxMoreOptions.Text = "Show more options button";
            checkBoxMoreOptions.UseVisualStyleBackColor = true;
            // 
            // labelSmallButtonsHeight
            // 
            labelSmallButtonsHeight.AutoSize = true;
            labelSmallButtonsHeight.Location = new System.Drawing.Point(367, 286);
            labelSmallButtonsHeight.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelSmallButtonsHeight.Name = "labelSmallButtonsHeight";
            labelSmallButtonsHeight.Size = new System.Drawing.Size(147, 20);
            labelSmallButtonsHeight.TabIndex = 41;
            labelSmallButtonsHeight.Text = "Height small buttons";
            // 
            // textBoxSmallButtonsHeight
            // 
            textBoxSmallButtonsHeight.Location = new System.Drawing.Point(509, 282);
            textBoxSmallButtonsHeight.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            textBoxSmallButtonsHeight.Name = "textBoxSmallButtonsHeight";
            textBoxSmallButtonsHeight.Size = new System.Drawing.Size(169, 27);
            textBoxSmallButtonsHeight.TabIndex = 40;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(367, 326);
            label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(145, 20);
            label3.TabIndex = 39;
            label3.Text = "Visible large buttons";
            // 
            // textBoxVisibleButtons
            // 
            textBoxVisibleButtons.Location = new System.Drawing.Point(509, 322);
            textBoxVisibleButtons.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            textBoxVisibleButtons.Name = "textBoxVisibleButtons";
            textBoxVisibleButtons.Size = new System.Drawing.Size(169, 27);
            textBoxVisibleButtons.TabIndex = 38;
            // 
            // labelHeaderHeight
            // 
            labelHeaderHeight.AutoSize = true;
            labelHeaderHeight.Location = new System.Drawing.Point(367, 406);
            labelHeaderHeight.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelHeaderHeight.Name = "labelHeaderHeight";
            labelHeaderHeight.Size = new System.Drawing.Size(107, 20);
            labelHeaderHeight.TabIndex = 37;
            labelHeaderHeight.Text = "Header Height";
            // 
            // textBoxHeaderHeight
            // 
            textBoxHeaderHeight.Location = new System.Drawing.Point(509, 402);
            textBoxHeaderHeight.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            textBoxHeaderHeight.Name = "textBoxHeaderHeight";
            textBoxHeaderHeight.Size = new System.Drawing.Size(169, 27);
            textBoxHeaderHeight.TabIndex = 36;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(367, 366);
            label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(99, 20);
            label1.TabIndex = 35;
            label1.Text = "Button height";
            // 
            // textBoxButtonHeight
            // 
            textBoxButtonHeight.Location = new System.Drawing.Point(509, 362);
            textBoxButtonHeight.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            textBoxButtonHeight.Name = "textBoxButtonHeight";
            textBoxButtonHeight.Size = new System.Drawing.Size(169, 27);
            textBoxButtonHeight.TabIndex = 34;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new System.Drawing.Point(371, 108);
            checkBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new System.Drawing.Size(123, 24);
            checkBox1.TabIndex = 33;
            checkBox1.Text = "Band 1 visible";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new System.Drawing.Point(365, 63);
            button2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            button2.Name = "button2";
            button2.Size = new System.Drawing.Size(135, 35);
            button2.TabIndex = 32;
            button2.Text = "Less buttons";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // buttonImageListTest
            // 
            buttonImageListTest.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            buttonImageListTest.Location = new System.Drawing.Point(701, 716);
            buttonImageListTest.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            buttonImageListTest.Name = "buttonImageListTest";
            buttonImageListTest.Size = new System.Drawing.Size(135, 35);
            buttonImageListTest.TabIndex = 58;
            buttonImageListTest.Text = "ImageList test";
            buttonImageListTest.UseVisualStyleBackColor = true;
            buttonImageListTest.Click += buttonImageListTest_Click;
            // 
            // checkBoxBlockBand2
            // 
            checkBoxBlockBand2.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            checkBoxBlockBand2.AutoSize = true;
            checkBoxBlockBand2.Checked = true;
            checkBoxBlockBand2.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxBlockBand2.Location = new System.Drawing.Point(371, 721);
            checkBoxBlockBand2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            checkBoxBlockBand2.Name = "checkBoxBlockBand2";
            checkBoxBlockBand2.Size = new System.Drawing.Size(273, 24);
            checkBoxBlockBand2.TabIndex = 59;
            checkBoxBlockBand2.Text = "Block opening of band Colors (B2)";
            checkBoxBlockBand2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new System.Drawing.Point(365, 18);
            button1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(135, 35);
            button1.TabIndex = 31;
            button1.Text = "More buttons";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textBoxBarLog
            // 
            textBoxBarLog.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            textBoxBarLog.Location = new System.Drawing.Point(365, 529);
            textBoxBarLog.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            textBoxBarLog.Multiline = true;
            textBoxBarLog.Name = "textBoxBarLog";
            textBoxBarLog.Size = new System.Drawing.Size(471, 176);
            textBoxBarLog.TabIndex = 30;
            // 
            // openFileDialogSettings
            // 
            openFileDialogSettings.DefaultExt = "xml";
            openFileDialogSettings.FileName = "settings.xml";
            openFileDialogSettings.Filter = "XML Files|*.xml";
            openFileDialogSettings.Title = "Select a settings file";
            // 
            // saveFileDialogSettings
            // 
            saveFileDialogSettings.DefaultExt = "xml";
            saveFileDialogSettings.FileName = "settings.xml";
            saveFileDialogSettings.Filter = "XML Files|*.xml";
            saveFileDialogSettings.Title = "Save settings file as:";
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { restToolStripMenuItem });
            menuStrip1.Location = new System.Drawing.Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new System.Windows.Forms.Padding(8, 3, 0, 3);
            menuStrip1.Size = new System.Drawing.Size(883, 30);
            menuStrip1.TabIndex = 55;
            menuStrip1.Text = "menuStrip1";
            // 
            // restToolStripMenuItem
            // 
            restToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { toolStripMenuItem1 });
            restToolStripMenuItem.Name = "restToolStripMenuItem";
            restToolStripMenuItem.Size = new System.Drawing.Size(47, 24);
            restToolStripMenuItem.Text = "rest";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new System.Drawing.Size(71, 6);
            // 
            // naviBar1
            // 
            naviBar1.ActiveBand = naviBand2;
            naviBar1.Controls.Add(naviBand3);
            naviBar1.Controls.Add(naviBand2);
            naviBar1.Controls.Add(naviBand1);
            naviBar1.LargeImages = imageListLarge;
            naviBar1.LayoutStyle = Navisuite.NaviLayoutStyle.Office2010Blue;
            naviBar1.Location = new System.Drawing.Point(16, 34);
            naviBar1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            naviBar1.Name = "naviBar1";
            naviBar1.Size = new System.Drawing.Size(309, 648);
            naviBar1.SmallImages = imageListSmall;
            naviBar1.TabIndex = 0;
            naviBar1.Text = "naviBar1";
            naviBar1.VisibleLargeButtons = 3;
            naviBar1.ActiveBandChanging += naviBar1_ActiveBandChanging;
            naviBar1.ActiveBandChanged += naviBar1_ActiveBandChanged;
            naviBar1.BandAdded += naviBar1_BandAdded;
            naviBar1.CollapsedBandClick += naviBar1_CollapsedBandClick;
            naviBar1.CollapsedChanged += naviBar1_CollapsedChanged;
            // 
            // naviBand2
            // 
            // 
            // naviBand2.ClientArea
            // 
            naviBand2.ClientArea.LayoutStyle = Navisuite.NaviLayoutStyle.StyleFromOwner;
            naviBand2.ClientArea.Location = new System.Drawing.Point(0, 0);
            naviBand2.ClientArea.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            naviBand2.ClientArea.Name = "ClientArea";
            naviBand2.ClientArea.Size = new System.Drawing.Size(307, 487);
            naviBand2.ClientArea.TabIndex = 0;
            naviBand2.LargeImageIndex = 1;
            naviBand2.LayoutStyle = Navisuite.NaviLayoutStyle.StyleFromOwner;
            naviBand2.Location = new System.Drawing.Point(1, 27);
            naviBand2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            naviBand2.Name = "naviBand2";
            naviBand2.Size = new System.Drawing.Size(307, 487);
            naviBand2.SmallImageIndex = 1;
            naviBand2.TabIndex = 5;
            naviBand2.Text = "Colors (B2)";
            // 
            // naviBand3
            // 
            // 
            // naviBand3.ClientArea
            // 
            naviBand3.ClientArea.Controls.Add(naviGroup2);
            naviBand3.ClientArea.Controls.Add(naviGroup1);
            naviBand3.ClientArea.LayoutStyle = Navisuite.NaviLayoutStyle.StyleFromOwner;
            naviBand3.ClientArea.Location = new System.Drawing.Point(0, 0);
            naviBand3.ClientArea.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            naviBand3.ClientArea.Name = "ClientArea";
            naviBand3.ClientArea.Size = new System.Drawing.Size(1, 2);
            naviBand3.ClientArea.TabIndex = 0;
            naviBand3.LargeImageIndex = 2;
            naviBand3.LayoutStyle = Navisuite.NaviLayoutStyle.StyleFromOwner;
            naviBand3.Location = new System.Drawing.Point(1, 27);
            naviBand3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            naviBand3.Name = "naviBand3";
            naviBand3.Size = new System.Drawing.Size(0, 0);
            naviBand3.SmallImageIndex = 3;
            naviBand3.TabIndex = 7;
            naviBand3.Text = "History (B3)";
            // 
            // naviGroup2
            // 
            naviGroup2.Caption = "Yesterday";
            naviGroup2.Dock = System.Windows.Forms.DockStyle.Top;
            naviGroup2.ExpandedHeight = 231;
            naviGroup2.HeaderContextMenuStrip = null;
            naviGroup2.Height = 231;
            naviGroup2.LayoutStyle = Navisuite.NaviLayoutStyle.Office2003Blue;
            naviGroup2.Location = new System.Drawing.Point(0, 231);
            naviGroup2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            naviGroup2.Name = "naviGroup2";
            naviGroup2.Padding = new System.Windows.Forms.Padding(1, 22, 1, 2);
            naviGroup2.Size = new System.Drawing.Size(1, 231);
            naviGroup2.TabIndex = 56;
            naviGroup2.Text = "naviGroup2";
            naviGroup2.Click += naviGroup2_Click;
            // 
            // naviGroup1
            // 
            naviGroup1.Caption = "Today";
            naviGroup1.Controls.Add(treeView1);
            naviGroup1.Dock = System.Windows.Forms.DockStyle.Top;
            naviGroup1.ExpandedHeight = 231;
            naviGroup1.HeaderContextMenuStrip = null;
            naviGroup1.Height = 231;
            naviGroup1.LayoutStyle = Navisuite.NaviLayoutStyle.Office2003Blue;
            naviGroup1.Location = new System.Drawing.Point(0, 0);
            naviGroup1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            naviGroup1.Name = "naviGroup1";
            naviGroup1.Padding = new System.Windows.Forms.Padding(1, 22, 1, 2);
            naviGroup1.Size = new System.Drawing.Size(1, 231);
            naviGroup1.TabIndex = 55;
            naviGroup1.Text = "naviGroup1";
            naviGroup1.Click += naviGroup1_Click;
            // 
            // treeView1
            // 
            treeView1.Dock = System.Windows.Forms.DockStyle.Fill;
            treeView1.Location = new System.Drawing.Point(1, 22);
            treeView1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            treeView1.Name = "treeView1";
            treeNode1.Name = "Node4";
            treeNode1.Text = "Node4";
            treeNode2.Name = "Node5";
            treeNode2.Text = "Node5";
            treeNode3.Name = "Node0";
            treeNode3.Text = "Node0";
            treeNode4.Name = "Node1";
            treeNode4.Text = "Node1";
            treeNode5.Name = "Node8";
            treeNode5.Text = "Node8";
            treeNode6.Name = "Node9";
            treeNode6.Text = "Node9";
            treeNode7.Name = "Node6";
            treeNode7.Text = "Node6";
            treeNode8.Name = "Node7";
            treeNode8.Text = "Node7";
            treeNode9.Name = "Node2";
            treeNode9.Text = "Node2";
            treeNode10.Name = "Node3";
            treeNode10.Text = "Node3";
            treeView1.Nodes.AddRange(new System.Windows.Forms.TreeNode[] { treeNode3, treeNode4, treeNode9, treeNode10 });
            treeView1.Size = new System.Drawing.Size(0, 207);
            treeView1.TabIndex = 57;
            // 
            // naviBand1
            // 
            // 
            // naviBand1.ClientArea
            // 
            naviBand1.ClientArea.LayoutStyle = Navisuite.NaviLayoutStyle.StyleFromOwner;
            naviBand1.ClientArea.Location = new System.Drawing.Point(0, 0);
            naviBand1.ClientArea.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            naviBand1.ClientArea.Name = "ClientArea";
            naviBand1.ClientArea.Size = new System.Drawing.Size(1, 2);
            naviBand1.ClientArea.TabIndex = 0;
            naviBand1.ClientArea.Text = "Naviband1";
            naviBand1.LargeImageIndex = 0;
            naviBand1.LayoutStyle = Navisuite.NaviLayoutStyle.StyleFromOwner;
            naviBand1.Location = new System.Drawing.Point(1, 27);
            naviBand1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            naviBand1.Name = "naviBand1";
            naviBand1.Size = new System.Drawing.Size(0, 0);
            naviBand1.SmallImageIndex = 0;
            naviBand1.TabIndex = 0;
            naviBand1.Text = "Favorites (B1)";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(883, 770);
            Controls.Add(naviBar1);
            Controls.Add(labelPopupHeight);
            Controls.Add(textBoxPopupHeight);
            Controls.Add(buttonLoadSettings);
            Controls.Add(buttonSaveSettings);
            Controls.Add(ButtonAddBand);
            Controls.Add(checkBoxGroupExpanded);
            Controls.Add(ButtonActivateBand);
            Controls.Add(label4);
            Controls.Add(ComboBoxLayoutBar);
            Controls.Add(checkBoxRightToLeft);
            Controls.Add(checkBoxShowCollapseButton);
            Controls.Add(checkBoxCollapsed);
            Controls.Add(checkBoxMoreOptions);
            Controls.Add(labelSmallButtonsHeight);
            Controls.Add(textBoxSmallButtonsHeight);
            Controls.Add(label3);
            Controls.Add(textBoxVisibleButtons);
            Controls.Add(labelHeaderHeight);
            Controls.Add(textBoxHeaderHeight);
            Controls.Add(label1);
            Controls.Add(textBoxButtonHeight);
            Controls.Add(checkBox1);
            Controls.Add(button2);
            Controls.Add(buttonImageListTest);
            Controls.Add(checkBoxBlockBand2);
            Controls.Add(button1);
            Controls.Add(textBoxBarLog);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            Name = "FormMain";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            naviBar1.ResumeLayout(false);
            naviBand2.ResumeLayout(false);
            naviBand3.ClientArea.ResumeLayout(false);
            naviBand3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)naviGroup2).EndInit();
            ((System.ComponentModel.ISupportInitialize)naviGroup1).EndInit();
            naviGroup1.ResumeLayout(false);
            naviBand1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private AFract.Navisuite.NaviBar naviBar1;
      private AFract.Navisuite.NaviBand naviBand1;
      private AFract.Navisuite.NaviBand naviBand2;
      private AFract.Navisuite.NaviBand naviBand3;
      private System.Windows.Forms.Label labelPopupHeight;
      private System.Windows.Forms.TextBox textBoxPopupHeight;
      private System.Windows.Forms.Button buttonLoadSettings;
      private System.Windows.Forms.Button buttonSaveSettings;
      private System.Windows.Forms.Button ButtonAddBand;
      private System.Windows.Forms.CheckBox checkBoxGroupExpanded;
      private System.Windows.Forms.Button ButtonActivateBand;
      private System.Windows.Forms.Label label4;
      private System.Windows.Forms.ComboBox ComboBoxLayoutBar;
      private System.Windows.Forms.CheckBox checkBoxRightToLeft;
      private System.Windows.Forms.CheckBox checkBoxShowCollapseButton;
      private System.Windows.Forms.CheckBox checkBoxCollapsed;
      private System.Windows.Forms.CheckBox checkBoxMoreOptions;
      private System.Windows.Forms.Label labelSmallButtonsHeight;
      private System.Windows.Forms.TextBox textBoxSmallButtonsHeight;
      private System.Windows.Forms.Label label3;
      private System.Windows.Forms.TextBox textBoxVisibleButtons;
      private System.Windows.Forms.Label labelHeaderHeight;
      private System.Windows.Forms.TextBox textBoxHeaderHeight;
      private System.Windows.Forms.Label label1;
      private System.Windows.Forms.TextBox textBoxButtonHeight;
      private System.Windows.Forms.CheckBox checkBox1;
      private System.Windows.Forms.Button button2;
      private System.Windows.Forms.Button buttonImageListTest;
      private System.Windows.Forms.CheckBox checkBoxBlockBand2;
      private System.Windows.Forms.Button button1;
      private System.Windows.Forms.TextBox textBoxBarLog;
      private System.Windows.Forms.ImageList imageListSmall;
      private System.Windows.Forms.ImageList imageListLarge;
      private AFract.Navisuite.NaviGroup naviGroup2;
      private AFract.Navisuite.NaviGroup naviGroup1;
      private System.Windows.Forms.OpenFileDialog openFileDialogSettings;
      private System.Windows.Forms.SaveFileDialog saveFileDialogSettings;
      private System.Windows.Forms.MenuStrip menuStrip1;
      private System.Windows.Forms.ToolStripMenuItem restToolStripMenuItem;
      private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
      private System.Windows.Forms.TreeView treeView1;
   }
}

