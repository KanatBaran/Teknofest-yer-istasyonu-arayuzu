using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;

namespace Teknofest_Arayuz
{
    public partial class frmPanel : Form
    {
        private serialportFuncsitons PORT;
        /* Genel katma haritasi (Start) */
        GMapOverlay o_harita = new GMapOverlay("o");
        /* Genel katma haritasi (End) */

        /* Roket yer işareti (Start) */
        GMapMarker m_rocket = null!;
        PointLatLng p_rocket = new PointLatLng(1, 1);
        /* Roket yer işareti (End) */

        public frmPanel(serialportFuncsitons port)
        {
            InitializeComponent();
            PORT = port;


        }

        private void frmPanel_Load(object sender, EventArgs e)
        {
            /* Renk Ayarlari */
            //Arka plan renk ayarlari
            //BackColor = System.Drawing.Color.FromArgb(46, 51, 73); //Ana panel
            /* ./Renk Ayarlari */

            /**/
            GMap.NET.GMaps.Instance.Mode = GMap.NET.AccessMode.ServerOnly;
            gMapControlMain.MinZoom = 1;
            gMapControlMain.MaxZoom = 20;
            gMapControlMain.Zoom = 15;

            gMapControlMain.ShowCenter = false;
            gMapControlMain.DragButton = MouseButtons.Left;
            gMapControlMain.MapProvider = GMapProviders.GoogleMap;
            gMapControlMain.Position = new GMap.NET.PointLatLng(37.87425528270441, 32.493648881146235);

            /* Rocket işaret oluştur — rocket3.png exe klasöründe ise kullanılır */
            var rocketPath = Path.Combine(AppContext.BaseDirectory, "rocket3.png");
            if (File.Exists(rocketPath))
                m_rocket = new GMarkerGoogle(p_rocket, (Bitmap)Image.FromFile(rocketPath));
            else
                m_rocket = new GMarkerGoogle(p_rocket, GMarkerGoogleType.red_small);
            gMapControlMain.Overlays.Add(o_harita);
            o_harita.Markers.Add(m_rocket);
            gMapControlMain.Invalidate();
            gMapControlMain.Update();
            /* ./Rocket işaret oluştur */


            /**/
        }


        public void UpdateData()
        {
            labelPackageNumber.Text = PORT.getPackageNumber();
            labelirtifa.Text = PORT.getMainHeight();
            labelSicaklik.Text = PORT.getMainSicaklik();
            labelNem.Text = PORT.getMainNem();
            labelEnlem.Text = PORT.getMainEnlem();
            labelBoylam.Text = PORT.getMainBoylam();
            labelIvme.Text = PORT.getMainIvme().ToString();


            PointLatLng yeniKonum = new PointLatLng(PORT.floatMainEnlem(), PORT.floatMainBoylam());
            m_rocket.Position = yeniKonum;
            gMapControlMain.UpdateMarkerLocalPosition(m_rocket);
            gMapControlMain.Refresh();
        }


        private void labelTitle_Click(object sender, EventArgs e)
        {

        }

        private void panelOrta_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelSag_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void panelRoketBilgi_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelSol_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
