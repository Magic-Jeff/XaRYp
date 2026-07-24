using System;
using System.Drawing;
using System.Windows.Forms;
using Xaryp.Classes;

namespace Xaryp.Interfaces
{
    public partial class frmOptions : Form, intFrmXaryp
    {
        public frmOptions()
        {
            InitializeComponent();

            this.chkGarderJeu.Checked = true;
            if (XarypApp.getApp().configurationGet("core.saveselectedgame") != null) this.chkGarderJeu.Checked = (XarypApp.getApp().configurationGet("core.saveselectedgame").Equals("oui"));

            this.chkGarderModeAffPk.Checked = false;
            if (XarypApp.getApp().configurationGet("core.saveselectedmodeaffpk") != null) this.chkGarderModeAffPk.Checked = (XarypApp.getApp().configurationGet("core.saveselectedmodeaffpk").Equals("oui"));

            this.chkFolder.Checked = false;
            if (XarypApp.getApp().configurationGet("core.savelastfolder") != null) this.chkFolder.Checked = (XarypApp.getApp().configurationGet("core.savelastfolder").Equals("oui"));
        }

        public void gameChanged()
        {
            
        }

        public Panel getMiniature()
        {
            Panel result = new Panel();

            Label tmpLabel = new Label();
            tmpLabel.Top = 7;
            tmpLabel.Left = 2;
            tmpLabel.Text = "Options";
            tmpLabel.ForeColor = Color.Brown;
            tmpLabel.Parent = result;

            result.Tag = this;
            return result;
        }

        public bool isUnique()
        {
            return true;
        }

        public void optimalSize()
        {
            
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            XarypApp.getApp().configurationSet("core.saveselectedgame", (this.chkGarderJeu.Checked ? "oui" : "non"));

            XarypApp.getApp().configurationSet("core.saveselectedmodeaffpk", (this.chkGarderModeAffPk.Checked ? "oui" : "non"));

            XarypApp.getApp().configurationSet("core.savelastfolder", (this.chkFolder.Checked ? "oui" : "non"));

            this.Close();
        }

        private void frmOptions_FormClosed(object sender, FormClosedEventArgs e)
        {
            XarypApp.getApp().fenetre.retirerFenetre(this);
        }

        public override bool Equals(object obj)
        {
            if (obj.GetType().Equals(this.GetType())) return true;
            return base.Equals(obj);
        }

    }
}