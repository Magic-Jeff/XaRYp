using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
using System.Security.Permissions;
using System.Security;
using Xaryp.Classes;

namespace Xaryp.Interfaces
{
    public partial class frmAbout : Form, intFrmXaryp
    {
        private int version = 0;
        private bool majBddEnCours = false;
        private bool majTiersEnCours = false;
        private String _basePath;
        public frmAbout()
        {
            InitializeComponent();
            this.version = XarypApp.getApp().version;
            int versionBDD = BDPkmn.OBTENIRINSTANCE().getBDDVersion();
            lblCoreVersion.Text = "XaRYp v" + Outils.intVersionToStr(this.version);
            lblCoreVersionName.Text = "Nom de la version : " + XarypApp.getApp().nomVersion;
            lblBDDVersion.Text = "Version de la base : " + Outils.intVersionToStr(versionBDD);
            versionBDD = BDTiers.OBTENIRINSTANCE().getBDDVersion();
            lblTiersVersion.Text = "Base des tiers : " + Outils.intVersionToStr(versionBDD);
            this._basePath = Outils.getExecutablePath();
            tmrMaj_Tick(this, null);
        }

        private void tmrMaj_Tick(object sender, EventArgs e)
        {
            String textBDD = "";
            String textTiers = "";
            String textCore = "";
            String textHTTP = "";
            FileIOPermission filePermission = new FileIOPermission(PermissionState.None);
            filePermission.AllFiles = FileIOPermissionAccess.Read;
            if (ThreadMAJ.enService)
            {
                lblErreurMAJ.Visible = false;
                if (File.Exists(this._basePath + "\\Xaryp.tmp")) textCore = "Mise à jour en cours...";
                if (File.Exists(this._basePath + "\\Xaryp.new")) textCore = "Mise à jour prête";
                if (File.Exists(this._basePath + "\\XaRYp.tmp2"))
                {
                    textBDD = "Mise à jour en cours...";
                    this.majBddEnCours = true;
                }
                else
                {
                    if (this.majBddEnCours)
                    {
                        this.majBddEnCours = false;
                        int versionBDD = BDPkmn.OBTENIRINSTANCE().getBDDVersion();
                        lblBDDVersion.Text = "Version de la base : " + Outils.intVersionToStr(versionBDD);
                    }
                }
                if (File.Exists(this._basePath + "\\Tiers.tmp"))
                {
                    textTiers = "Mise à jour en cours...";
                    this.majTiersEnCours = true;
                }
                else
                {
                    if (this.majTiersEnCours)
                    {
                        this.majTiersEnCours = false;
                        int versionBDD = BDTiers.OBTENIRINSTANCE().getBDDVersion();
                        lblTiersVersion.Text = "Base des tiers : " + Outils.intVersionToStr(versionBDD);
                    }
                }
            }
            else
            {
                lblErreurMAJ.Visible = true;
            }
            /*if (ThreadHttp.enService)
            {
                textHTTP = "Le module HTTP est opérationnel";
                lblErreurHttp.Visible = false;
            }
            else
            {
                textHTTP = "Le module HTTP n'est pas en service";
                lblErreurHttp.Visible = true;
            }*/
            lblBDDMaj.Text = textBDD;
            lblCoreMaj.Text = textCore;
            lblModuleHTTP.Text = textHTTP;
            lblTiersMaj.Text = textTiers;
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("http://www.rescyou.fr/");
        }

        public void gameChanged()
        {
            
        }

        public void optimalSize()
        {
            
        }

        public Panel getMiniature()
        {
            Panel result = new Panel();

            Label tmpLabel = new Label();
            tmpLabel.Top = 7;
            tmpLabel.Left = 2;
            tmpLabel.Text = "A propos de";
            tmpLabel.ForeColor = Color.Brown;
            tmpLabel.Parent = result;

            result.Tag = this;
            return result;
        }

        public bool isUnique()
        {
            return true;
        }

        private void frmAbout_FormClosed(object sender, FormClosedEventArgs e)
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