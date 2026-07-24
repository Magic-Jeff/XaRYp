using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using Xaryp.Classes;
using Xaryp.Composants;
using Xaryp.Composants.Pieces;

namespace Xaryp.Interfaces
{
    public partial class frmDossiersEquipe : Form, intFrmXaryp
    {
        private ImageList _saListeImages;
        public frmDossiersEquipe()
        {
            InitializeComponent();

            #if DEBUG
            #endif

            this._saListeImages = new ImageList();
            this._saListeImages.Images.Add("dossier", Outils.getBitmapFromString("menu_equipe_avancee", ImagesMeta.ResourceManager));
            this.lstDossierCourant.LargeImageList = this._saListeImages;

            String folder = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            if (XarypApp.getApp().configurationGet("core.savelastfolder") != null && XarypApp.getApp().configurationGet("core.savelastfolder").Equals("oui"))
            {
                String newFolder = XarypApp.getApp().configurationGet("core.lastfolder");
                if (Directory.Exists(newFolder)) folder = newFolder;
            }
            this.chargerDossier(folder);
        }


        public void gameChanged()
        {
        }

        public Panel getMiniature()
        {
            this.pnlMiniature.Tag = this;
            return this.pnlMiniature;
        }

        public bool isUnique()
        {
            return true;
        }

        public override bool Equals(object obj)
        {
            return base.Equals(obj);
        }

        public void optimalSize()
        {
            int optimalHeight = this.ParentForm.Height - 43;
            if (optimalHeight < 580) optimalHeight = 580;
            this.Height = optimalHeight;

            //int optimalWidth = this.ParentForm.Width - 111;
            //if (optimalWidth < 300) optimalWidth = 300;
            //this.Width = optimalWidth;
            this.Width = 1000;

            int optimalLeft = 0;
            this.Left = optimalLeft;

            Application.DoEvents();
        }

        private void frmShiny_FormClosed(object sender, FormClosedEventArgs e)
        {
            XarypApp.getApp().fenetre.retirerFenetre(this);
        }

        #region méthodes sup

        private String _dossier;
        private List<Panel> _controlesEry = new List<Panel>();
        private void chargerDossier(String pathDossier)
        {
            this._dossier = pathDossier;
            this.lblDossierCourant.Text = pathDossier;

            this.lstDossierCourant.Items.Clear();

            String[] dossiers = Directory.GetDirectories(pathDossier);
            foreach(String itDossier in dossiers)
            {
                string fileName = Path.GetFileNameWithoutExtension(itDossier);
                ListViewItem item = new ListViewItem(fileName);
                item.ImageKey = "dossier";
                item.Tag = itDossier;

                this.lstDossierCourant.Items.Add(item);
            }

            foreach(Panel itPanel in this._controlesEry)
            {
                itPanel.Dispose();
            }
            this._controlesEry.Clear();

            String[] fichiers = Directory.GetFiles(pathDossier, "*.ery");
            int itEquipe = -1;
            foreach(String itEry in fichiers)
            {
                itEquipe++;
                Equipe tmpEquipe = new Equipe();
                string[] lines = System.IO.File.ReadAllLines(itEry);
                List<String> lesDatas = new List<string>();
                lesDatas.AddRange(lines);
                tmpEquipe.fromStringRY(lesDatas,true);

                //Panel
                Panel tmpPanel = new Panel();
                tmpPanel.Top = 3 + itEquipe * 95;
                tmpPanel.Left = 3;
                tmpPanel.Width = 750;
                tmpPanel.Height = 90;

                //tmpEquipe.
                int itNbPk = -1;
                foreach(PkmEquipe itPk in tmpEquipe.Pokemons)
                {
                    itNbPk++;
                    PictureBox tmpImage = new PictureBox();
                    tmpImage.Parent = tmpPanel;
                    tmpImage.Left = 25 + 83 * itNbPk;
                    tmpImage.Top = 10;
                    tmpImage.Width = 80;
                    tmpImage.Height = 80;
                    tmpImage.SizeMode = PictureBoxSizeMode.Zoom;
                    tmpImage.Image = itPk.Pokemon.ImageBmp;
                }

                tmpPanel.Parent = this.pnlEquipes;

                this._controlesEry.Add(tmpPanel);
            }
        }

        #endregion

        #region réactions

        #endregion

        private void button1_Click(object sender, EventArgs e)
        {
            XarypApp.getApp().loadTeamFromFile();
            XarypApp.getApp().fenetre.activateMenu("equipe");
        }

        private void lblDossierParent_Click(object sender, EventArgs e)
        {
            this.chargerDossier(Directory.GetParent(this._dossier).FullName);
        }

        private void lstDossierCourant_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            this.chargerDossier(this.lstDossierCourant.SelectedItems[0].Tag.ToString());
        }
    }
}
