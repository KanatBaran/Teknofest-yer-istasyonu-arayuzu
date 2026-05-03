using System.IO.Ports; //Serial Port

namespace Teknofest_Arayuz
{
    public partial class Form1 : Form
    {
        /* SerialPort */
        serialportFuncsitons PORT = new serialportFuncsitons();
        frmPanel Panel;
        frmLog Log;


        /* ./SerialPort */

        public Form1()
        {
            InitializeComponent();

            /* Serial Port Buton Tasarýmlarý */
            buttonConnect.MouseEnter += buttonConnect_MouseEnter;
            buttonConnect.MouseLeave += buttonConnect_MouseLeave;
            buttonRefresh.MouseEnter += buttonRefresh_MouseEnter;
            buttonRefresh.MouseLeave += buttonRefresh_MouseLeave;
            buttonDisconnect.MouseEnter += buttonDisconnect_MouseEnter;
            buttonDisconnect.MouseLeave += buttonDisconnect_MouseLeave;
            /* ./Serial Port Buton Tasarýmlarý */
            
            /* ./Sayfa Atamalarý */
            Panel = new frmPanel(PORT) { Dock = DockStyle.Fill, TopLevel = false, TopMost = true };
            Log = new frmLog(PORT) { Dock = DockStyle.Fill, TopLevel = false, TopMost = true };
            /* ./Sayfa Atamalarý */
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            /* Renk Ayarlari */
            //Arka plan renk ayarlari
            BackColor = System.Drawing.Color.FromArgb(46, 51, 73); //Ana panel
            panelMenu.BackColor = Color.FromArgb(24, 30, 54); //Yan menü
            panelLogoAlt.BackColor = Color.FromArgb(24, 30, 54); // Logo Alti Cizgi arkasi
            panelYanMenuCizgi.BackColor = Color.FromArgb(0, 126, 249); //Panel yan menu cizgi
            panelSerialPort.BackColor = Color.FromArgb(24, 30, 54); //seri Port

            //Menu buton renkleri
            buttonPanel.ForeColor = Color.FromArgb(0, 126, 249); //Panel
            buttonLog.ForeColor = Color.FromArgb(0, 126, 249); //Log
            buttonSettings.ForeColor = Color.FromArgb(0, 126, 249); //Settings

            //Serial Port Renkleri
            buttonConnect.FlatAppearance.BorderColor = Color.FromArgb(13, 131, 35);
            buttonRefresh.FlatAppearance.BorderColor = Color.FromArgb(0, 125, 250);
            buttonDisconnect.FlatAppearance.BorderColor = Color.Red;
            /* ./Renk Ayarlari */

            /* Ana Sayfa Ayarý */
            this.panelMain.Controls.Clear();
            Panel.FormBorderStyle = FormBorderStyle.None;
            this.panelMain.Controls.Add(Panel);
            Panel.Show();
            /* ./Ana Sayfa Ayarý */

            /* Serial Port Baþlangýç Ayarlarý */
            //Serial Port Listesi içeriðini doldurur.
            foreach (var seriPort in SerialPort.GetPortNames())
            {
                comboBoxPortList.Items.Add(seriPort);
            }

            //Port seçimleri için ilk deðer atamasý
            comboBoxPortList.SelectedIndex = 0;
            comboBoxBaudrateList.SelectedIndex = 0;
            /* ./Serial Port Baþlangýç Ayarlarý */


        }

        /* SERIAL PORT BUTTON TASARIMLARI (START) */
        private void buttonConnect_MouseEnter(object sender, EventArgs e)
        {
            buttonConnect.FlatAppearance.BorderSize = 0;
            buttonConnect.BackColor = Color.White;
        }

        private void buttonConnect_MouseLeave(object sender, EventArgs e)
        {
            buttonConnect.FlatAppearance.BorderSize = 2;
            buttonConnect.BackColor = Color.Transparent;
        }

        private void buttonRefresh_MouseEnter(object sender, EventArgs e)
        {
            buttonRefresh.FlatAppearance.BorderSize = 0;
            buttonRefresh.BackColor = Color.White;
        }

        private void buttonRefresh_MouseLeave(object sender, EventArgs e)
        {
            buttonRefresh.FlatAppearance.BorderSize = 2;
            buttonRefresh.BackColor = Color.Transparent;
        }

        private void buttonDisconnect_MouseEnter(object sender, EventArgs e)
        {
            buttonDisconnect.FlatAppearance.BorderSize = 0;
            buttonDisconnect.BackColor = Color.White;
        }

        private void buttonDisconnect_MouseLeave(object sender, EventArgs e)
        {
            buttonDisconnect.FlatAppearance.BorderSize = 2;
            buttonDisconnect.BackColor = Color.Transparent;
        }
        /* SERIAL PORT BUTTON TASARIMLARI (END) */

        
        private void buttonPanel_Click(object sender, EventArgs e)
        {
            this.panelMain.Controls.Clear();
            Panel.FormBorderStyle = FormBorderStyle.None;
            this.panelMain.Controls.Add(Panel);
            Panel.Show();
        }

        string dataBuffer = "";
        private void serialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            string receivedData = PORT.GetSerialPort().ReadExisting();
            dataBuffer += receivedData;

            if (dataBuffer.Contains("|"))
            {
                string[] dataArray;
                PORT.setDataBuffer(dataBuffer);

                dataArray = dataBuffer.Split("*");

                //Direkt Bilgi Gönderimi
                
                PORT.setPackageNumber(dataArray[0]);
                PORT.setMainHeight(dataArray[1]);
                PORT.setMainEnlem(dataArray[2]);
                PORT.setMainBoylam(dataArray[3]);
                PORT.setMainSicaklik(dataArray[4]);
                PORT.setMainNem(dataArray[5]);
                PORT.setMainGate(dataArray[6]);
                PORT.setMainIvmeX(dataArray[7]);
                PORT.setMainIvmeY(dataArray[8]);
                PORT.setMainIvmeZ(dataArray[9]);
                PORT.setMainlocaitoinX(dataArray[10]);
                PORT.setMainlocaitoinY(dataArray[11]);
                PORT.setMainlocaitoinZ(dataArray[12]);

                //Dolayli Bilgi Gönderimi
                PORT.calculateMainIvme();



                this.Invoke(new Action(() =>
                {
                    Panel.UpdateData();
                    Log.UpdateData();
                }));

                dataBuffer = "";
            }
            else
            {
                // 
            }



        }

        private void buttonLog_Click(object sender, EventArgs e)
        {
            this.panelMain.Controls.Clear();
            Log.FormBorderStyle = FormBorderStyle.None;
            this.panelMain.Controls.Add(Log);
            Log.Show();
        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }


        private void comboBoxPortList_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void comboBoxBaudrateList_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void buttonConnect_Click(object sender, EventArgs e)
        {

            PORT.setSerialPortName(comboBoxPortList.SelectedItem.ToString());
            PORT.setSerialPortBaudrate(int.Parse(comboBoxBaudrateList.SelectedItem.ToString()));

            PORT.start();

            PORT.GetSerialPort().DataReceived += new SerialDataReceivedEventHandler(serialPort_DataReceived);

            PORT.GetSerialPort().Open();

            if (PORT.GetSerialPort().IsOpen)
            {
                buttonConnect.Enabled = false;
                buttonDisconnect.Enabled = true;
            }


        }

        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            comboBoxPortList.Items.Clear();

            string[] portNames = SerialPort.GetPortNames();

            comboBoxPortList.Items.AddRange(portNames);

            comboBoxPortList.SelectedIndex = 0;
        }

        private void buttonDisconnect_Click(object sender, EventArgs e)
        {
             PORT.GetSerialPort().Close();
            if (PORT.GetSerialPort().IsOpen) { }
            else
            {
                buttonDisconnect.Enabled = false;
                buttonConnect.Enabled = true;
            }

        }
    }
}
