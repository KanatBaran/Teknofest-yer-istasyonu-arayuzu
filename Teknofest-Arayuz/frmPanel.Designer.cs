namespace Teknofest_Arayuz
{
    partial class frmPanel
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
            panelHeader = new Panel();
            labelTitle = new Label();
            panelSol = new Panel();
            panelRoketBilgi = new Panel();
            labelIvme = new Label();
            label12 = new Label();
            labelNem = new Label();
            label8 = new Label();
            labelSicaklik = new Label();
            label7 = new Label();
            labelirtifa = new Label();
            label6 = new Label();
            labelPackageNumber = new Label();
            label4 = new Label();
            label1 = new Label();
            panelSag = new Panel();
            panelOrta = new Panel();
            panelHarita = new Panel();
            panelHaritaOrta = new Panel();
            panel1 = new Panel();
            labelBoylam = new Label();
            label11 = new Label();
            labelEnlem = new Label();
            label10 = new Label();
            gMapControlMain = new GMap.NET.WindowsForms.GMapControl();
            panelHaritBaslik = new Panel();
            label5 = new Label();
            panelHeaderInfo = new Panel();
            label2 = new Label();
            label3 = new Label();
            panelHeader.SuspendLayout();
            panelSol.SuspendLayout();
            panelRoketBilgi.SuspendLayout();
            panelOrta.SuspendLayout();
            panelHarita.SuspendLayout();
            panelHaritaOrta.SuspendLayout();
            panel1.SuspendLayout();
            panelHaritBaslik.SuspendLayout();
            panelHeaderInfo.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(46, 51, 73);
            panelHeader.Controls.Add(labelTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1180, 68);
            panelHeader.TabIndex = 0;
            // 
            // labelTitle
            // 
            labelTitle.Anchor = AnchorStyles.None;
            labelTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            labelTitle.ForeColor = Color.FromArgb(214, 208, 199);
            labelTitle.Location = new Point(0, 0);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(1180, 68);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "BOZDOĞAN ROKET TAKIMI";
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;
            labelTitle.Click += labelTitle_Click;
            // 
            // panelSol
            // 
            panelSol.BackColor = Color.FromArgb(46, 51, 73);
            panelSol.Controls.Add(panelRoketBilgi);
            panelSol.Dock = DockStyle.Left;
            panelSol.Location = new Point(0, 166);
            panelSol.Name = "panelSol";
            panelSol.Padding = new Padding(10);
            panelSol.Size = new Size(306, 577);
            panelSol.TabIndex = 1;
            panelSol.Paint += panelSol_Paint;
            // 
            // panelRoketBilgi
            // 
            panelRoketBilgi.BackColor = Color.FromArgb(37, 42, 64);
            panelRoketBilgi.Controls.Add(labelIvme);
            panelRoketBilgi.Controls.Add(label12);
            panelRoketBilgi.Controls.Add(labelNem);
            panelRoketBilgi.Controls.Add(label8);
            panelRoketBilgi.Controls.Add(labelSicaklik);
            panelRoketBilgi.Controls.Add(label7);
            panelRoketBilgi.Controls.Add(labelirtifa);
            panelRoketBilgi.Controls.Add(label6);
            panelRoketBilgi.Controls.Add(labelPackageNumber);
            panelRoketBilgi.Controls.Add(label4);
            panelRoketBilgi.Controls.Add(label1);
            panelRoketBilgi.Dock = DockStyle.Top;
            panelRoketBilgi.Location = new Point(10, 10);
            panelRoketBilgi.Name = "panelRoketBilgi";
            panelRoketBilgi.Size = new Size(286, 215);
            panelRoketBilgi.TabIndex = 0;
            panelRoketBilgi.Paint += panelRoketBilgi_Paint;
            // 
            // labelIvme
            // 
            labelIvme.AutoSize = true;
            labelIvme.Font = new Font("Segoe UI", 10F);
            labelIvme.ForeColor = Color.White;
            labelIvme.Location = new Point(100, 140);
            labelIvme.Name = "labelIvme";
            labelIvme.Size = new Size(32, 23);
            labelIvme.TabIndex = 7;
            labelIvme.Text = "0.0";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label12.ForeColor = Color.White;
            label12.Location = new Point(10, 140);
            label12.Name = "label12";
            label12.Size = new Size(51, 23);
            label12.TabIndex = 8;
            label12.Text = "Ivme:";
            // 
            // labelNem
            // 
            labelNem.AutoSize = true;
            labelNem.Font = new Font("Segoe UI", 10F);
            labelNem.ForeColor = Color.White;
            labelNem.Location = new Point(100, 115);
            labelNem.Name = "labelNem";
            labelNem.Size = new Size(32, 23);
            labelNem.TabIndex = 5;
            labelNem.Text = "0.0";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label8.ForeColor = Color.White;
            label8.Location = new Point(10, 115);
            label8.Name = "label8";
            label8.Size = new Size(51, 23);
            label8.TabIndex = 6;
            label8.Text = "Nem:";
            // 
            // labelSicaklik
            // 
            labelSicaklik.AutoSize = true;
            labelSicaklik.Font = new Font("Segoe UI", 10F);
            labelSicaklik.ForeColor = Color.White;
            labelSicaklik.Location = new Point(100, 90);
            labelSicaklik.Name = "labelSicaklik";
            labelSicaklik.Size = new Size(32, 23);
            labelSicaklik.TabIndex = 3;
            labelSicaklik.Text = "0.0";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label7.ForeColor = Color.White;
            label7.Location = new Point(10, 90);
            label7.Name = "label7";
            label7.Size = new Size(68, 23);
            label7.TabIndex = 4;
            label7.Text = "Sıcaklık:";
            // 
            // labelirtifa
            // 
            labelirtifa.AutoSize = true;
            labelirtifa.Font = new Font("Segoe UI", 10F);
            labelirtifa.ForeColor = Color.White;
            labelirtifa.Location = new Point(100, 65);
            labelirtifa.Name = "labelirtifa";
            labelirtifa.Size = new Size(32, 23);
            labelirtifa.TabIndex = 1;
            labelirtifa.Text = "0.0";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label6.ForeColor = Color.White;
            label6.Location = new Point(10, 65);
            label6.Name = "label6";
            label6.Size = new Size(49, 23);
            label6.TabIndex = 2;
            label6.Text = "İrtifa:";
            // 
            // labelPackageNumber
            // 
            labelPackageNumber.AutoSize = true;
            labelPackageNumber.Font = new Font("Segoe UI", 10F);
            labelPackageNumber.ForeColor = Color.White;
            labelPackageNumber.Location = new Point(100, 40);
            labelPackageNumber.Name = "labelPackageNumber";
            labelPackageNumber.Size = new Size(32, 23);
            labelPackageNumber.TabIndex = 0;
            labelPackageNumber.Text = "0.0";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label4.ForeColor = Color.White;
            label4.Location = new Point(10, 40);
            label4.Name = "label4";
            label4.Size = new Size(83, 23);
            label4.TabIndex = 0;
            label4.Text = "Paket No:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.White;
            label1.Location = new Point(5, 5);
            label1.Name = "label1";
            label1.Size = new Size(133, 28);
            label1.TabIndex = 0;
            label1.Text = "Roket Verileri";
            // 
            // panelSag
            // 
            panelSag.BackColor = Color.FromArgb(46, 51, 73);
            panelSag.Dock = DockStyle.Right;
            panelSag.Location = new Point(798, 166);
            panelSag.Name = "panelSag";
            panelSag.Size = new Size(382, 577);
            panelSag.TabIndex = 2;
            panelSag.Paint += panelSag_Paint;
            // 
            // panelOrta
            // 
            panelOrta.BackColor = Color.FromArgb(46, 51, 73);
            panelOrta.Controls.Add(panelHarita);
            panelOrta.Dock = DockStyle.Fill;
            panelOrta.Location = new Point(306, 166);
            panelOrta.Name = "panelOrta";
            panelOrta.Padding = new Padding(10);
            panelOrta.Size = new Size(492, 577);
            panelOrta.TabIndex = 3;
            panelOrta.Paint += panelOrta_Paint;
            // 
            // panelHarita
            // 
            panelHarita.BackColor = Color.FromArgb(37, 42, 64);
            panelHarita.Controls.Add(panelHaritaOrta);
            panelHarita.Controls.Add(panelHaritBaslik);
            panelHarita.Dock = DockStyle.Top;
            panelHarita.Location = new Point(10, 10);
            panelHarita.Name = "panelHarita";
            panelHarita.Size = new Size(472, 475);
            panelHarita.TabIndex = 0;
            // 
            // panelHaritaOrta
            // 
            panelHaritaOrta.Controls.Add(panel1);
            panelHaritaOrta.Controls.Add(gMapControlMain);
            panelHaritaOrta.Dock = DockStyle.Fill;
            panelHaritaOrta.Location = new Point(0, 42);
            panelHaritaOrta.Name = "panelHaritaOrta";
            panelHaritaOrta.Padding = new Padding(5);
            panelHaritaOrta.Size = new Size(472, 433);
            panelHaritaOrta.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.Controls.Add(labelBoylam);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(labelEnlem);
            panel1.Controls.Add(label10);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(5, 394);
            panel1.Name = "panel1";
            panel1.Size = new Size(462, 34);
            panel1.TabIndex = 1;
            // 
            // labelBoylam
            // 
            labelBoylam.AutoSize = true;
            labelBoylam.Font = new Font("Segoe UI", 10F);
            labelBoylam.ForeColor = Color.White;
            labelBoylam.Location = new Point(137, 5);
            labelBoylam.Name = "labelBoylam";
            labelBoylam.Size = new Size(32, 23);
            labelBoylam.TabIndex = 9;
            labelBoylam.Text = "0.0";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label11.ForeColor = Color.White;
            label11.Location = new Point(117, 5);
            label11.Name = "label11";
            label11.Size = new Size(23, 23);
            label11.TabIndex = 10;
            label11.Text = "Y:";
            // 
            // labelEnlem
            // 
            labelEnlem.AutoSize = true;
            labelEnlem.Font = new Font("Segoe UI", 10F);
            labelEnlem.ForeColor = Color.White;
            labelEnlem.Location = new Point(25, 5);
            labelEnlem.Name = "labelEnlem";
            labelEnlem.Size = new Size(32, 23);
            labelEnlem.TabIndex = 7;
            labelEnlem.Text = "0.0";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label10.ForeColor = Color.White;
            label10.Location = new Point(5, 5);
            label10.Name = "label10";
            label10.Size = new Size(24, 23);
            label10.TabIndex = 8;
            label10.Text = "X:";
            label10.Click += label10_Click;
            // 
            // gMapControlMain
            // 
            gMapControlMain.Bearing = 0F;
            gMapControlMain.CanDragMap = true;
            gMapControlMain.Dock = DockStyle.Fill;
            gMapControlMain.EmptyTileColor = Color.Navy;
            gMapControlMain.GrayScaleMode = false;
            gMapControlMain.HelperLineOption = GMap.NET.WindowsForms.HelperLineOptions.DontShow;
            gMapControlMain.LevelsKeepInMemory = 5;
            gMapControlMain.Location = new Point(5, 5);
            gMapControlMain.MarkersEnabled = true;
            gMapControlMain.MaxZoom = 2;
            gMapControlMain.MinZoom = 2;
            gMapControlMain.MouseWheelZoomEnabled = true;
            gMapControlMain.MouseWheelZoomType = GMap.NET.MouseWheelZoomType.MousePositionAndCenter;
            gMapControlMain.Name = "gMapControlMain";
            gMapControlMain.NegativeMode = false;
            gMapControlMain.PolygonsEnabled = true;
            gMapControlMain.RetryLoadTile = 0;
            gMapControlMain.RoutesEnabled = true;
            gMapControlMain.ScaleMode = GMap.NET.WindowsForms.ScaleModes.Integer;
            gMapControlMain.SelectedAreaFillColor = Color.FromArgb(33, 65, 105, 225);
            gMapControlMain.ShowTileGridLines = false;
            gMapControlMain.Size = new Size(462, 423);
            gMapControlMain.TabIndex = 0;
            gMapControlMain.Zoom = 0D;
            // 
            // panelHaritBaslik
            // 
            panelHaritBaslik.Controls.Add(label5);
            panelHaritBaslik.Dock = DockStyle.Top;
            panelHaritBaslik.Location = new Point(0, 0);
            panelHaritBaslik.Name = "panelHaritBaslik";
            panelHaritBaslik.Size = new Size(472, 42);
            panelHaritBaslik.TabIndex = 0;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label5.ForeColor = Color.White;
            label5.Location = new Point(5, 5);
            label5.Name = "label5";
            label5.Size = new Size(66, 28);
            label5.TabIndex = 7;
            label5.Text = "Harita";
            // 
            // panelHeaderInfo
            // 
            panelHeaderInfo.BackColor = Color.FromArgb(46, 51, 73);
            panelHeaderInfo.Controls.Add(label2);
            panelHeaderInfo.Controls.Add(label3);
            panelHeaderInfo.Dock = DockStyle.Top;
            panelHeaderInfo.Location = new Point(0, 68);
            panelHeaderInfo.Name = "panelHeaderInfo";
            panelHeaderInfo.Size = new Size(1180, 98);
            panelHeaderInfo.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.ForeColor = Color.White;
            label2.Location = new Point(12, 3);
            label2.Name = "label2";
            label2.Size = new Size(83, 37);
            label2.TabIndex = 1;
            label2.Text = "Panel";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label3.ForeColor = Color.White;
            label3.Location = new Point(12, 40);
            label3.Name = "label3";
            label3.Size = new Size(634, 23);
            label3.TabIndex = 3;
            label3.Text = "Roketimizin hız, sıcaklık, basınç ve konum gibi verileri canlı olarak gösterilmektedir.";
            // 
            // frmPanel
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(46, 51, 73);
            ClientSize = new Size(1180, 743);
            Controls.Add(panelOrta);
            Controls.Add(panelSol);
            Controls.Add(panelSag);
            Controls.Add(panelHeaderInfo);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmPanel";
            Text = "frmPanel";
            Load += frmPanel_Load;
            panelHeader.ResumeLayout(false);
            panelSol.ResumeLayout(false);
            panelRoketBilgi.ResumeLayout(false);
            panelRoketBilgi.PerformLayout();
            panelOrta.ResumeLayout(false);
            panelHarita.ResumeLayout(false);
            panelHaritaOrta.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelHaritBaslik.ResumeLayout(false);
            panelHaritBaslik.PerformLayout();
            panelHeaderInfo.ResumeLayout(false);
            panelHeaderInfo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label labelTitle;
        private Panel panelSol;
        private Panel panelSag;
        private Panel panelOrta;
        private Panel panelRoketBilgi;
        private Label label1;
        private Panel panelHeaderInfo;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label labelPackageNumber;
        private Label labelirtifa;
        private Label label6;
        private Label labelNem;
        private Label label8;
        private Label labelSicaklik;
        private Label label7;
        private Panel panelHarita;
        private Panel panelHaritaOrta;
        private GMap.NET.WindowsForms.GMapControl gMapControlMain;
        private Panel panelHaritBaslik;
        private Label label5;
        private Panel panel1;
        private Label labelEnlem;
        private Label label10;
        private Label labelBoylam;
        private Label label11;
        private Label labelIvme;
        private Label label12;
    }
}