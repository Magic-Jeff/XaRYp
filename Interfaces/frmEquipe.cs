using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Xaryp.Classes;
using Xaryp.Composants;
using Xaryp.Composants.Pieces;

namespace Xaryp.Interfaces
{
    public partial class frmEquipe : Form, intFrmXaryp
    {
        private Random _seed = new Random();

        public frmEquipe()
        {
            InitializeComponent();

            #if DEBUG
            #endif

            this.rdoInfos.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoPkmns.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoInfos.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoPkmns.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;

            this.tbcPrincipal.ItemSize = new Size(0, 1);
            this.tbcPrincipal.SizeMode = TabSizeMode.Fixed;

            XarypApp.getApp().equipeOuverte.HardChange += EquipeOuverte_HardChange;
        }

        private void EquipeOuverte_HardChange(object sender, EventArgs e)
        {
            this.afficherEnTete();
        }

        public void gameChanged()
        {
            this.afficherEnTete();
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
            if (obj.GetType().Equals(this.GetType())) return true;
            return base.Equals(obj);
        }

        public void optimalSize()
        {
            int optimalHeight = this.ParentForm.Height - 43;
            if (optimalHeight < 580) optimalHeight = 580;
            this.Height = optimalHeight;

            int optimalWidth = this.ParentForm.Width - 111;
            if (optimalWidth < 300) optimalWidth = 300;
            this.Width = optimalWidth;

            Application.DoEvents();
        }

        private void frmEquipe_FormClosed(object sender, FormClosedEventArgs e)
        {
            XarypApp.getApp().fenetre.retirerFenetre(this);
        }

        private int _currentOnglet = 1;
        private Dictionary<int, bool> _ongletCharges = new Dictionary<int, bool>();
        private void afficherEnTete()
        {
            this._ongletCharges.Clear();
            this._ongletCharges.Add(0, false);
            this._ongletCharges.Add(1, false);
            this._ongletCharges.Add(2, false);

            this.afficherOnglet(this._currentOnglet);
        }

        public void selectionOnglet(int numOnglet)
        {
            switch(numOnglet)
            {
                case 2: { this.rdoPkmns.Checked = true; break; }
                default: { this.rdoInfos.Checked = true; break; }
            }
        }

        private void afficherOnglet(int numOnglet)
        {
            if (!XarypApp.getApp().EquipeVierge)
            {
                if (this._ongletCharges[numOnglet])
                {
                    tbcPrincipal.SelectedIndex = numOnglet;
                }
                else
                {
                    if (numOnglet == 1) this.chargerOngletPokemons();
                    if (numOnglet == 2) this.chargerOngletCouverture();
                    if (numOnglet > 2) { /* modules */ }
                }
            }
            else
            {
                tbcPrincipal.SelectedIndex = 0;
            }
            this._currentOnglet = numOnglet;
        }

        private void rdos_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton tmpRdb = (RadioButton)sender;
            if (tmpRdb.Checked)
            {
                Object tmpObj = tmpRdb.Tag;
                int tmpId = Int16.Parse(tmpObj.ToString());
                this.afficherOnglet(tmpId);
            }
        }

        private List<Control> _sesControlsPokemons = new List<Control>();
        private void chargerOngletPokemons()
        {
            Outils.SuspendDrawing(this.tabPkmns);

            foreach(Control itControl in this._sesControlsPokemons)
            {
                itControl.Dispose();
            }
            this._sesControlsPokemons.Clear();

            int currentLeft = 0;
            foreach(PkmEquipe itPk in XarypApp.getApp().equipeOuverte.Pokemons)
            {
                cmpPkmEquipeAff tmpCmp = new cmpPkmEquipeAff();
                tmpCmp.Pokemon = itPk;
                tmpCmp.Left = currentLeft;
                tmpCmp.Top = 0;
                tmpCmp.Parent = this.tabPkmns;
                this._sesControlsPokemons.Add(tmpCmp);
                currentLeft += 355;
            }

            Outils.ResumeDrawing(this.tabPkmns);

            this._ongletCharges[1] = true;
            this.tbcPrincipal.SelectedIndex = 1;
        }

        List<Control> _controlesCouverture = new List<Control>();
        private void chargerOngletCouverture()
        {
            int idGeneration = XarypApp.getApp().SelectedGeneration;
            Dictionary<int, double> lesTypes = new Dictionary<int, double>();

            for(int itType = 1;itType < 19;itType++)
            {
                if (itType == 6 && idGeneration < 6) continue;
                if (itType == 1 && idGeneration < 2) continue;
                if (itType == 17 && idGeneration < 2) continue;

                double sensibiliteTypeEquipe = 0;

                foreach(PkmEquipe itPk in XarypApp.getApp().equipeOuverte.Pokemons)
                {
                    double sensibiliteTypePkm = 1;

                    sensibiliteTypePkm = sensibiliteTypePkm * BDPkmn.OBTENIRINSTANCE().applySensibility(itType, itPk.Pokemon.Type1);
                    if (itPk.Pokemon.Type2 > 0) sensibiliteTypePkm = sensibiliteTypePkm * BDPkmn.OBTENIRINSTANCE().applySensibility(itType, itPk.Pokemon.Type2);
                    sensibiliteTypePkm = BDPkmn.OBTENIRINSTANCE().applySensibilityTalent(itType, itPk.Talent, sensibiliteTypePkm);

                    //Dans le cas d'une immunité, on met -4
                    if (sensibiliteTypePkm == 0) sensibiliteTypePkm = 0.25;
                    //On modifie la sensibilite pour faire efficace = 0
                    if (sensibiliteTypePkm <= 1) sensibiliteTypePkm = sensibiliteTypePkm - 1;
                    //Pour les résistances, on inverse pour que 1/2 = -2 et 1/4 = -4
                    if (sensibiliteTypePkm < 0) sensibiliteTypePkm = 1 / (-1 - sensibiliteTypePkm);

                    sensibiliteTypeEquipe = sensibiliteTypeEquipe + sensibiliteTypePkm;
                }

                lesTypes.Add(itType, sensibiliteTypeEquipe);
            }

            //Retrier les types
            Dictionary<int, double> lesTypesTri = new Dictionary<int, double>();
            List<KeyValuePair<int, double>> tmpList = new List<KeyValuePair<int, double>>();
            foreach (int itType in lesTypes.Keys)
            {
                tmpList.Add(new KeyValuePair<int, double>(itType, lesTypes[itType]));
            }

            tmpList.Sort(
                delegate (KeyValuePair<int, double> pair1,
                KeyValuePair<int, double> pair2)
                {
                    return pair2.Value.CompareTo(pair1.Value);
                }
            );
            foreach(KeyValuePair<int,double> itPair in tmpList)
            {
                lesTypesTri.Add(itPair.Key, itPair.Value);
            }

            //Définir la taille de H1 et H2
            this.lblTraitH1.Width = lesTypesTri.Count * 51;
            this.lblTraitH2.Width = lesTypesTri.Count * 51;

            //Définir la taille de V1
            this.lblTraitV1.Height = XarypApp.getApp().equipeOuverte.Pokemons.Count * 40;

            //Définir la position de H2
            this.lblTraitH2.Top = this.lblTraitH1.Top + this.lblTraitV1.Height;

            //Effacer tout l'onglet
            foreach(Control itControl in this._controlesCouverture)
            {
                itControl.Dispose();
            }
            this._controlesCouverture.Clear();

            int currentLeft = this.lblTraitV1.Left;
            //Afficher les différents types
            foreach(int itType in lesTypesTri.Keys)
            {
                //Créer l'image du haut et la placer
                PictureBox tmpImg = new PictureBox();
                tmpImg.SizeMode = PictureBoxSizeMode.AutoSize;
                tmpImg.Image = Outils.getBitmapFromString(BDPkmn.getStringFromIdType(itType), ImagesMeta.ResourceManager);
                tmpImg.Top = this.lblTraitH1.Top - 20;
                tmpImg.Left = currentLeft + 11;
                tmpImg.Parent = this.tabCouverture;
                this._controlesCouverture.Add(tmpImg);

                //Créer l'image du bas et la placer
                tmpImg = new PictureBox();
                tmpImg.SizeMode = PictureBoxSizeMode.AutoSize;
                tmpImg.Image = Outils.getBitmapFromString(BDPkmn.getStringFromIdType(itType), ImagesMeta.ResourceManager);
                tmpImg.Top = this.lblTraitH2.Top + 150;
                tmpImg.Left = currentLeft + 11;
                tmpImg.Parent = this.tabCouverture;
                this._controlesCouverture.Add(tmpImg);

                //Créer le label en bas
                Label tmpLbl = new Label();
                tmpLbl.AutoSize = false;
                tmpLbl.Text = "";
                tmpLbl.Width = 20;
                tmpLbl.Left = currentLeft + 17;
                tmpLbl.BackColor = (lesTypesTri[itType] < 0 ? Color.Green : Color.Red);
                tmpLbl.Height = Convert.ToInt32(Math.Abs(lesTypesTri[itType]) * 15);
                if (tmpLbl.Height > 120) tmpLbl.Height = 120;
                tmpLbl.Top = (lesTypesTri[itType] > 0 ? this.lblTraitH2.Top + 163:this.lblTraitH2.Top + 150 - tmpLbl.Height);
                tmpLbl.Parent = this.tabCouverture;
                this._controlesCouverture.Add(tmpLbl);

                int currentTop = this.lblTraitH1.Top;
                foreach (PkmEquipe itPk in XarypApp.getApp().equipeOuverte.Pokemons)
                {
                    double sensibiliteTypePkm = 1;

                    sensibiliteTypePkm = sensibiliteTypePkm * BDPkmn.OBTENIRINSTANCE().applySensibility(itType, itPk.Pokemon.Type1);
                    if (itPk.Pokemon.Type2 > 0) sensibiliteTypePkm = sensibiliteTypePkm * BDPkmn.OBTENIRINSTANCE().applySensibility(itType, itPk.Pokemon.Type2);
                    sensibiliteTypePkm = BDPkmn.OBTENIRINSTANCE().applySensibilityTalent(itType, itPk.Talent, sensibiliteTypePkm);

                    //Afficher l'image du poké
                    if (currentLeft == this.lblTraitV1.Left)
                    {
                        tmpImg = new PictureBox();
                        tmpImg.SizeMode = PictureBoxSizeMode.Zoom;
                        tmpImg.Width = 32;
                        tmpImg.Height = 32;
                        tmpImg.Image = itPk.Pokemon.ImageMiniBmp;
                        tmpImg.Left = currentLeft - 57;
                        tmpImg.Top = currentTop + 4;
                        tmpImg.Parent = tabCouverture;
                        this._controlesCouverture.Add(tmpImg);
                    }

                    //Afficher le label
                    tmpLbl = new Label();
                    tmpLbl.AutoSize = false;
                    tmpLbl.Width = 51;
                    tmpLbl.Height = 40;
                    tmpLbl.Left = currentLeft;
                    tmpLbl.Top = currentTop;
                    tmpLbl.TextAlign = ContentAlignment.MiddleCenter;
                    if (sensibiliteTypePkm == 1)
                    {
                        tmpLbl.Text = "Efficace";
                    }
                    if (sensibiliteTypePkm == 0)
                    {
                        tmpLbl.Text = "Immunité";
                        tmpLbl.ForeColor = Color.White;
                        tmpLbl.BackColor = Color.Black;
                    }
                    if (sensibiliteTypePkm > 1 && sensibiliteTypePkm <= 2)
                    {
                        tmpLbl.Text = "Très efficace";
                        tmpLbl.BackColor = Color.Orange;
                    }
                    if (sensibiliteTypePkm > 2)
                    {
                        tmpLbl.Text = "Très très efficace";
                        tmpLbl.BackColor = Color.Red;
                    }
                    if (sensibiliteTypePkm < 1 && sensibiliteTypePkm >= 0.5)
                    {
                        tmpLbl.Text = "Résistant";
                        tmpLbl.BackColor = Color.Cyan;
                    }
                    if (sensibiliteTypePkm < 0.5 && sensibiliteTypePkm > 0)
                    {
                        tmpLbl.Text = "Très résistant";
                        tmpLbl.BackColor = Color.Green;
                    }
                    tmpLbl.Parent = tabCouverture;
                    this._controlesCouverture.Add(tmpLbl);

                    //Passer au poké suivant
                    currentTop += 40;
                }

                //Passer au type suivant
                currentLeft += 51;
            }

            this._ongletCharges[2] = true;
            this.tbcPrincipal.SelectedIndex = 2;
        }

        #region méthodes sup
        
        #endregion

        #region réactions

        #endregion

    }
}
