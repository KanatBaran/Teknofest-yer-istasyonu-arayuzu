namespace Teknofest_Arayuz
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panelMenu = new Panel();
            panelSerialPort = new Panel();
            groupBoxSerialPort = new GroupBox();
            buttonConnect = new Button();
            buttonDisconnect = new Button();
            label2 = new Label();
            comboBoxBaudrateList = new ComboBox();
            buttonRefresh = new Button();
            comboBoxPortList = new ComboBox();
            label1 = new Label();
            panelYanMenuCizgi = new Panel();
            buttonSettings = new Button();
            buttonLog = new Button();
            buttonPanel = new Button();
            panelLogoAlt = new Panel();
            panelLogo = new Panel();
            pictureBoxLogo = new PictureBox();
            panelMain = new Panel();
            panelMenu.SuspendLayout();
            panelSerialPort.SuspendLayout();
            groupBoxSerialPort.SuspendLayout();
            panelLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.BackColor = SystemColors.ActiveCaption;
            panelMenu.Controls.Add(panelSerialPort);
            panelMenu.Controls.Add(panelYanMenuCizgi);
            panelMenu.Controls.Add(buttonSettings);
            panelMenu.Controls.Add(buttonLog);
            panelMenu.Controls.Add(buttonPanel);
            panelMenu.Controls.Add(panelLogoAlt);
            panelMenu.Controls.Add(panelLogo);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.ForeColor = SystemColors.ButtonHighlight;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(250, 732);
            panelMenu.TabIndex = 0;
            // 
            // panelSerialPort
            // 
            panelSerialPort.BackColor = SystemColors.ActiveCaption;
            panelSerialPort.Controls.Add(groupBoxSerialPort);
            panelSerialPort.Dock = DockStyle.Bottom;
            panelSerialPort.Location = new Point(0, 456);
            panelSerialPort.Name = "panelSerialPort";
            panelSerialPort.Padding = new Padding(10);
            panelSerialPort.Size = new Size(250, 276);
            panelSerialPort.TabIndex = 1;
            // 
            // groupBoxSerialPort
            // 
            groupBoxSerialPort.Controls.Add(buttonConnect);
            groupBoxSerialPort.Controls.Add(buttonDisconnect);
            groupBoxSerialPort.Controls.Add(label2);
            groupBoxSerialPort.Controls.Add(comboBoxBaudrateList);
            groupBoxSerialPort.Controls.Add(buttonRefresh);
            groupBoxSerialPort.Controls.Add(comboBoxPortList);
            groupBoxSerialPort.Controls.Add(label1);
            groupBoxSerialPort.Dock = DockStyle.Fill;
            groupBoxSerialPort.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupBoxSerialPort.ForeColor = SystemColors.ButtonHighlight;
            groupBoxSerialPort.ImeMode = ImeMode.NoControl;
            groupBoxSerialPort.Location = new Point(10, 10);
            groupBoxSerialPort.Name = "groupBoxSerialPort";
            groupBoxSerialPort.Size = new Size(230, 256);
            groupBoxSerialPort.TabIndex = 1;
            groupBoxSerialPort.TabStop = false;
            groupBoxSerialPort.Text = "Seri Port Ayarları";
            // 
            // buttonConnect
            // 
            buttonConnect.Cursor = Cursors.Hand;
            buttonConnect.FlatAppearance.BorderSize = 2;
            buttonConnect.FlatStyle = FlatStyle.Flat;
            buttonConnect.Font = new Font("Segoe UI", 7.20000029F, FontStyle.Bold, GraphicsUnit.Point, 162);
            buttonConnect.ForeColor = SystemColors.ActiveCaptionText;
            buttonConnect.Image = Properties.Resources.login_green;
            buttonConnect.Location = new Point(22, 180);
            buttonConnect.Name = "buttonConnect";
            buttonConnect.Size = new Size(55, 55);
            buttonConnect.TabIndex = 11;
            buttonConnect.UseVisualStyleBackColor = true;
            buttonConnect.Click += buttonConnect_Click;
            // 
            // buttonDisconnect
            // 
            buttonDisconnect.Cursor = Cursors.Hand;
            buttonDisconnect.FlatAppearance.BorderSize = 2;
            buttonDisconnect.FlatStyle = FlatStyle.Flat;
            buttonDisconnect.Font = new Font("Segoe UI", 7.20000029F, FontStyle.Bold, GraphicsUnit.Point, 162);
            buttonDisconnect.ForeColor = SystemColors.ActiveCaptionText;
            buttonDisconnect.Image = Properties.Resources.close_bold_red;
            buttonDisconnect.Location = new Point(144, 180);
            buttonDisconnect.Name = "buttonDisconnect";
            buttonDisconnect.Size = new Size(55, 55);
            buttonDisconnect.TabIndex = 10;
            buttonDisconnect.UseVisualStyleBackColor = true;
            buttonDisconnect.Click += buttonDisconnect_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 92);
            label2.Name = "label2";
            label2.Size = new Size(121, 20);
            label2.TabIndex = 9;
            label2.Text = "Baudrate Listesi";
            // 
            // comboBoxBaudrateList
            // 
            comboBoxBaudrateList.FlatStyle = FlatStyle.Flat;
            comboBoxBaudrateList.FormattingEnabled = true;
            comboBoxBaudrateList.Items.AddRange(new object[] { "300", "1200", "2400", "4800", "9600", "19200", "38400", "57600", "115200 " });
            comboBoxBaudrateList.Location = new Point(35, 118);
            comboBoxBaudrateList.Name = "comboBoxBaudrateList";
            comboBoxBaudrateList.Size = new Size(151, 28);
            comboBoxBaudrateList.TabIndex = 8;
            comboBoxBaudrateList.SelectedIndexChanged += comboBoxBaudrateList_SelectedIndexChanged;
            // 
            // buttonRefresh
            // 
            buttonRefresh.Cursor = Cursors.Hand;
            buttonRefresh.FlatAppearance.BorderSize = 2;
            buttonRefresh.FlatStyle = FlatStyle.Flat;
            buttonRefresh.Font = new Font("Segoe UI", 7.20000029F, FontStyle.Bold, GraphicsUnit.Point, 162);
            buttonRefresh.ForeColor = SystemColors.ActiveCaptionText;
            buttonRefresh.Image = Properties.Resources.refresh_blue;
            buttonRefresh.Location = new Point(83, 180);
            buttonRefresh.Name = "buttonRefresh";
            buttonRefresh.Size = new Size(55, 55);
            buttonRefresh.TabIndex = 7;
            buttonRefresh.UseVisualStyleBackColor = true;
            buttonRefresh.Click += buttonRefresh_Click;
            // 
            // comboBoxPortList
            // 
            comboBoxPortList.FlatStyle = FlatStyle.Flat;
            comboBoxPortList.FormattingEnabled = true;
            comboBoxPortList.Location = new Point(35, 49);
            comboBoxPortList.Name = "comboBoxPortList";
            comboBoxPortList.Size = new Size(151, 28);
            comboBoxPortList.TabIndex = 2;
            comboBoxPortList.SelectedIndexChanged += comboBoxPortList_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(35, 26);
            label1.Name = "label1";
            label1.Size = new Size(125, 20);
            label1.TabIndex = 1;
            label1.Text = "SerialPort Listesi";
            // 
            // panelYanMenuCizgi
            // 
            panelYanMenuCizgi.Location = new Point(0, 252);
            panelYanMenuCizgi.Name = "panelYanMenuCizgi";
            panelYanMenuCizgi.Size = new Size(3, 150);
            panelYanMenuCizgi.TabIndex = 4;
            // 
            // buttonSettings
            // 
            buttonSettings.Dock = DockStyle.Top;
            buttonSettings.FlatAppearance.BorderSize = 0;
            buttonSettings.FlatStyle = FlatStyle.Flat;
            buttonSettings.Font = new Font("Nirmala UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSettings.ForeColor = SystemColors.ActiveCaptionText;
            buttonSettings.Image = (Image)resources.GetObject("buttonSettings.Image");
            buttonSettings.ImageAlign = ContentAlignment.MiddleRight;
            buttonSettings.Location = new Point(0, 345);
            buttonSettings.Name = "buttonSettings";
            buttonSettings.Padding = new Padding(10, 0, 15, 0);
            buttonSettings.Size = new Size(250, 50);
            buttonSettings.TabIndex = 3;
            buttonSettings.Text = "Ayarlar";
            buttonSettings.TextAlign = ContentAlignment.MiddleLeft;
            buttonSettings.TextImageRelation = TextImageRelation.TextBeforeImage;
            buttonSettings.UseVisualStyleBackColor = true;
            // 
            // buttonLog
            // 
            buttonLog.Dock = DockStyle.Top;
            buttonLog.FlatAppearance.BorderSize = 0;
            buttonLog.FlatStyle = FlatStyle.Flat;
            buttonLog.Font = new Font("Nirmala UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonLog.ForeColor = SystemColors.ActiveCaptionText;
            buttonLog.Image = (Image)resources.GetObject("buttonLog.Image");
            buttonLog.ImageAlign = ContentAlignment.MiddleRight;
            buttonLog.Location = new Point(0, 295);
            buttonLog.Name = "buttonLog";
            buttonLog.Padding = new Padding(10, 0, 15, 0);
            buttonLog.Size = new Size(250, 50);
            buttonLog.TabIndex = 2;
            buttonLog.Text = "Log";
            buttonLog.TextAlign = ContentAlignment.MiddleLeft;
            buttonLog.TextImageRelation = TextImageRelation.TextBeforeImage;
            buttonLog.UseVisualStyleBackColor = true;
            buttonLog.Click += buttonLog_Click;
            // 
            // buttonPanel
            // 
            buttonPanel.Dock = DockStyle.Top;
            buttonPanel.FlatAppearance.BorderSize = 0;
            buttonPanel.FlatStyle = FlatStyle.Flat;
            buttonPanel.Font = new Font("Nirmala UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonPanel.ForeColor = SystemColors.ActiveCaptionText;
            buttonPanel.Image = Properties.Resources.home_color_blue;
            buttonPanel.ImageAlign = ContentAlignment.MiddleRight;
            buttonPanel.Location = new Point(0, 245);
            buttonPanel.Name = "buttonPanel";
            buttonPanel.Padding = new Padding(10, 0, 15, 0);
            buttonPanel.Size = new Size(250, 50);
            buttonPanel.TabIndex = 1;
            buttonPanel.Text = "Panel";
            buttonPanel.TextAlign = ContentAlignment.MiddleLeft;
            buttonPanel.TextImageRelation = TextImageRelation.TextBeforeImage;
            buttonPanel.UseVisualStyleBackColor = true;
            buttonPanel.Click += buttonPanel_Click;
            // 
            // panelLogoAlt
            // 
            panelLogoAlt.BackColor = SystemColors.ActiveCaption;
            panelLogoAlt.Dock = DockStyle.Top;
            panelLogoAlt.Location = new Point(0, 230);
            panelLogoAlt.Name = "panelLogoAlt";
            panelLogoAlt.Padding = new Padding(15);
            panelLogoAlt.Size = new Size(250, 15);
            panelLogoAlt.TabIndex = 1;
            // 
            // panelLogo
            // 
            panelLogo.Controls.Add(pictureBoxLogo);
            panelLogo.Dock = DockStyle.Top;
            panelLogo.Location = new Point(0, 0);
            panelLogo.Name = "panelLogo";
            panelLogo.Padding = new Padding(5, 10, 5, 5);
            panelLogo.Size = new Size(250, 230);
            panelLogo.TabIndex = 1;
            // 
            // pictureBoxLogo
            // 
            pictureBoxLogo.Dock = DockStyle.Fill;
            pictureBoxLogo.Image = (Image)resources.GetObject("pictureBoxLogo.Image");
            pictureBoxLogo.Location = new Point(5, 10);
            pictureBoxLogo.Name = "pictureBoxLogo";
            pictureBoxLogo.Padding = new Padding(10, 10, 10, 0);
            pictureBoxLogo.Size = new Size(240, 215);
            pictureBoxLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxLogo.TabIndex = 1;
            pictureBoxLogo.TabStop = false;
            // 
            // panelMain
            // 
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(250, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1197, 732);
            panelMain.TabIndex = 1;
            panelMain.Paint += panelMain_Paint;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1447, 732);
            Controls.Add(panelMain);
            Controls.Add(panelMenu);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            panelMenu.ResumeLayout(false);
            panelSerialPort.ResumeLayout(false);
            groupBoxSerialPort.ResumeLayout(false);
            groupBoxSerialPort.PerformLayout();
            panelLogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMenu;
        private Panel panelLogo;
        private PictureBox pictureBoxLogo;
        private Panel panelLogoAlt;
        private Button buttonLog;
        private Button buttonSettings;
        private Panel panelYanMenuCizgi;
        private Panel panelSerialPort;
        private GroupBox groupBoxSerialPort;
        private Button buttonPanel;
        private Label label1;
        private ComboBox comboBoxPortList;
        private Label label2;
        private ComboBox comboBoxBaudrateList;
        private Button buttonRefresh;
        private Button buttonDisconnect;
        private Button buttonConnect;
        private Panel panelMain;
    }
}
