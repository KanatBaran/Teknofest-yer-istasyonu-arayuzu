using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO.Ports;

namespace Teknofest_Arayuz
{
    public partial class frmLog : Form
    {

        private serialportFuncsitons PORT;

        public frmLog(serialportFuncsitons port)
        {
            InitializeComponent();
            PORT = port;
        }

        private void frmLog_Load(object sender, EventArgs e)
        {

        }

        public void UpdateData()
        {
            AppendTextToRichTextBox(PORT.getDatBuffer() + "\n");
        }

        private void AppendTextToRichTextBox(string text)
        {
            if (richTextBoxLog.InvokeRequired)
            {
                richTextBoxLog.Invoke(new Action<string>(AppendTextToRichTextBox), new object[] { text });
            }
            else
            {
                richTextBoxLog.AppendText(text);
            }
        }
    }
}
