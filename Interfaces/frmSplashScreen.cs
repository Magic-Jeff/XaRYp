using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Xaryp.Classes;

namespace Xaryp.Interfaces
{
    public partial class frmSplashScreen : Form
    {
        public frmSplashScreen()
        {
            InitializeComponent();
        }

        public void setAvancement(int prc)
        {
            this.barAvancement.Value = prc;
            Application.DoEvents();
        }

        public void setInfo(String info)
        {
            this.lstInfos.Items.Add(info);
            Application.DoEvents();
        }

        public void setVersion(int version, String nomVersion)
        {
            this.lblVersion.Text = "version " + Outils.intVersionToStr(version) + " \"" + nomVersion + "\"";
            Application.DoEvents();
        }
    }
}
