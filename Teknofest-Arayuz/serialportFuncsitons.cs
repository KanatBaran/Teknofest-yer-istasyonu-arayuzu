using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO.Ports;
using System.Windows.Forms;
using System.Globalization;

namespace Teknofest_Arayuz
{
    public class serialportFuncsitons
    {
        CultureInfo culture = CultureInfo.InvariantCulture;
        /* Global Variables */
        SerialPort rootSerialPort;

        //General
        public static String SerialPortName;
        public static int SerialPortBaudrate;


        //Data
        String dataBuffer = "";
        String PackageNumber = "";
        String mainHeight = "";
        String mainEnlem = "";
        String mainBoylam = "";
        String mainSicaklik = "";
        String mainNem = "";
        String mainGate = "";
        String mainIvmeX = "";
        String mainIvmeY = "";
        String mainIvmeZ = "";
        String mainlocaitoinX = "";
        String mainlocaitoinY = "";
        String mainlocaitoinZ = "";

        float mainIvme = 0;
        /* ./Global Variables */
        
        /* Getter And Setter Funcitons (Start) */
        //serialport
        public SerialPort GetSerialPort()
        {
            return rootSerialPort;
        }

        //SerialPort Name
        public void setSerialPortName(String _SerialPortName)
        {
            SerialPortName = _SerialPortName;
        }

        public String getSerialPortName()
        {
            return SerialPortName;
        }

        //SerialPort Baudrate
        public void setSerialPortBaudrate(int _SerialPortBaudrate)
        {
            SerialPortBaudrate = _SerialPortBaudrate;
        }

        public int getSerialPortBaudrate()
        {
            return SerialPortBaudrate;
        }

        //dataBuffer
        public void setDataBuffer(String _DataBuffer)
        {
            dataBuffer = _DataBuffer;
        }

        public String getDatBuffer()
        { return dataBuffer; }


        //Data Package
        public void setPackageNumber(String _PackageNumber)
        {
            PackageNumber = _PackageNumber;
        }

        public String getPackageNumber()
        {
            return PackageNumber;
        }

        //Main Height
        public void setMainHeight(String _MainHeight)
        {
            mainHeight = _MainHeight;
        }

        public String getMainHeight() { return mainHeight; }

        //Enlem
        public void setMainEnlem(String _Enlem)
        {
            mainEnlem = _Enlem;
        }

        public String getMainEnlem() { return mainEnlem; }

        //Boylam
        public void setMainBoylam(String _MainBoylam)
        {
            mainBoylam = _MainBoylam;
        }

        public String getMainBoylam() {  return mainBoylam; }

        //Sıcaklık
        public void setMainSicaklik(String _MainSicaklik)
        {
            mainSicaklik = _MainSicaklik;
        }

        public String getMainSicaklik() { return mainSicaklik; }

        //Nem
        public void setMainNem(String _MainNem)
        {
            mainNem = _MainNem;
        }

        public String getMainNem() { return mainNem; }

        //MainGate
        public void setMainGate(String _MainGate)
        {
            mainGate = _MainGate;
        }

        public String getMainGate() { return mainGate; }

        //MainIvmeX
        public void setMainIvmeX(String _MainIvmeX)
        {
            mainIvmeX = _MainIvmeX;
        }

        public String getMainIvmeX() { return mainIvmeX; }

        //MainIvmeY
        public void setMainIvmeY(String _MainIvmeY)
        {
            mainIvmeY = _MainIvmeY;
        }

        public String getMainIvmeY() { return mainIvmeY; }

        //MainIvmeZ
        public void setMainIvmeZ(String _MainIvmeZ)
        {
            mainIvmeZ = _MainIvmeZ;
        }

        public String getMainIvmeZ() { return mainIvmeZ; }


        //MainlocaitoinX
        public void setMainlocaitoinX(String _MainlocaitoinX)
        {
            mainlocaitoinX = _MainlocaitoinX;
        }

        public String getMainlocaitoinX() { return mainlocaitoinX; }

        //MainlocaitoinY
        public void setMainlocaitoinY(String _MainlocaitoinY)
        {
            mainlocaitoinY = _MainlocaitoinY;
        }

        public String getMainlocaitoinY() { return mainlocaitoinY; }

        //MainlocaitoinZ
        public void setMainlocaitoinZ(String _MainlocaitoinZ)
        {
            mainlocaitoinZ = _MainlocaitoinZ;
        }

        public String getMainlocaitoinZ() { return mainlocaitoinZ; }

        //MainIvme
        public void setMainIvme(float _MainIvme) 
        {
            mainIvme = _MainIvme;
        }

        public float getMainIvme() {  return mainIvme; }
        /* Getter And Setter Funcitons (END) */

        /* CONVERT (START) */
        //PackageNumber: string to int
        public int intPackageNumber()
        {
            int result;

            if (int.TryParse(PackageNumber, out result))
            {
                return result;
            }
            else
            {
                return -1;
            }
        }

        //MainEnlem: string to float
        public float floatMainEnlem()
        {
            string value = getMainEnlem();

            float result;
            if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
            {
                return result;
            }
            else
            {
                return 0.0f;
            }
        }

        //MainBoylam: string to float
        public float floatMainBoylam()
        {
            string value = getMainBoylam();

            float result;
            if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
            {
                return result;
            }
            else
            {
                return 0.0f;
            }
        }

        //MainIvmeX: string to float
        public float floatMainIvmeX()
        {
            string value = getMainIvmeX();

            float result;
            if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
            {
                return result;
            }
            else
            {
                return 0.0f;
            }
        }

        //MainIvmeY: string to float
        public float floatMainIvmeY()
        {
            string value = getMainIvmeY();

            float result;
            if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
            {
                return result;
            }
            else
            {
                return 0.0f;
            }
        }

        //MainIvmeZ: string to float
        public float floatMainIvmeZ()
        {
            string value = getMainIvmeZ();

            float result;
            if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
            {
                return result;
            }
            else
            {
                return 0.0f;
            }
        }
        /* CONVERT (END) */

        /* OTHER FUNCTIONS (START) */
        //Calculate MainIvme from MainIvmeX, MainIvmeY, MainIvmeZ
        public void calculateMainIvme()
        {
            float ivmeX = floatMainIvmeX()* floatMainIvmeX();
            float ivmeY = floatMainIvmeY()* floatMainIvmeY();
            float ivmeZ = floatMainIvmeZ()* floatMainIvmeZ();

            float dataIvme = (float)Math.Sqrt(ivmeX + ivmeY + ivmeZ);

            setMainIvme(dataIvme);
        }
        /* OTHER FUNCTIONS (END) */


        /* SerialPort Settings Functions (START) */
        public void start()
        {
            rootSerialPort = new SerialPort(getSerialPortName(), getSerialPortBaudrate());
        }
        /* SerialPort Settings Functions (START) */

        /* MAİN */
        /* MAİN */

    }
}
