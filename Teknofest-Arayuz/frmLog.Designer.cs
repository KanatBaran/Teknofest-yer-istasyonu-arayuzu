namespace Teknofest_Arayuz
{
    partial class frmLog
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
            label2 = new Label();
            panelHeaderInfo = new Panel();
            label1 = new Label();
            panel2 = new Panel();
            richTextBoxLog = new RichTextBox();
            panelHeader.SuspendLayout();
            panelHeaderInfo.SuspendLayout();
            panel2.SuspendLayout();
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
            panelHeader.TabIndex = 1;
            // 
            // labelTitle
            // 
            labelTitle.Anchor = AnchorStyles.None;
            labelTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            labelTitle.ForeColor = Color.FromArgb(214, 208, 199);
            labelTitle.Location = new Point(0, 0);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(1180, 68);
            labelTitle.TabIndex = 2;
            labelTitle.Text = "BOZDOĞAN ROKET TAKIMI";
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label2.ForeColor = Color.White;
            label2.Location = new Point(12, 40);
            label2.Name = "label2";
            label2.Size = new Size(548, 23);
            label2.TabIndex = 3;
            label2.Text = "Yer İstayonundan gelen verileri ayrıştırma yapılmadan gösterilmektedir.";
            // 
            // panelHeaderInfo
            // 
            panelHeaderInfo.Controls.Add(label1);
            panelHeaderInfo.Controls.Add(label2);
            panelHeaderInfo.Dock = DockStyle.Top;
            panelHeaderInfo.Location = new Point(0, 68);
            panelHeaderInfo.Name = "panelHeaderInfo";
            panelHeaderInfo.Size = new Size(1180, 98);
            panelHeaderInfo.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.White;
            label1.Location = new Point(12, 3);
            label1.Name = "label1";
            label1.Size = new Size(62, 37);
            label1.TabIndex = 1;
            label1.Text = "Log";
            // 
            // panel2
            // 
            panel2.Controls.Add(richTextBoxLog);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 166);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(10);
            panel2.Size = new Size(1180, 577);
            panel2.TabIndex = 5;
            // 
            // richTextBoxLog
            // 
            richTextBoxLog.BackColor = SystemColors.Info;
            richTextBoxLog.BorderStyle = BorderStyle.None;
            richTextBoxLog.Dock = DockStyle.Fill;
            richTextBoxLog.Location = new Point(10, 10);
            richTextBoxLog.Name = "richTextBoxLog";
            richTextBoxLog.Size = new Size(1160, 557);
            richTextBoxLog.TabIndex = 0;
            richTextBoxLog.Text = "";
            // 
            // frmLog
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(46, 51, 73);
            ClientSize = new Size(1180, 743);
            Controls.Add(panel2);
            Controls.Add(panelHeaderInfo);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmLog";
            Text = "frmLog";
            Load += frmLog_Load;
            panelHeader.ResumeLayout(false);
            panelHeaderInfo.ResumeLayout(false);
            panelHeaderInfo.PerformLayout();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label labelTitle;
        private Label label2;
        private Panel panelHeaderInfo;
        private Panel panel2;
        private RichTextBox richTextBoxLog;
        private Label label1;
    }
}