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
    public partial class frmObjet : Form, intFrmXaryp
    {
        private Random _seed = new Random();

        public frmObjet()
        {
            InitializeComponent();

            #if DEBUG
            this.lblIdObjet.Visible = true;
            #endif

            this.rdoInfos.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoInfos.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoPokemon.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoPokemon.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;

            this.lstPkmPorte.ModePiece = XarypApp.ModePiece.Pokemon;
            this.lstPkmPorte.ModeVue = 2;

            this.tbcPrincipal.ItemSize = new Size(0, 1);
            this.tbcPrincipal.SizeMode = TabSizeMode.Fixed;

            this.cmpObjetMini.Cliquable = false;
        }

        private Objet _objet;
        public Objet Objet { get { return this._objet; } set { this._objet = value; this.afficherEnTete(); } }
        private bool _objetValide = true;

        public void gameChanged()
        {
            //Mettre à jour les infos sur la capa, si possible
            Objet newObjet = BDPkmn.OBTENIRINSTANCE().getObjetInfos(this.Objet.Id);
            this._objetValide = (newObjet != null);
            if (newObjet != null) { this.Objet = newObjet; }
            else { this.afficherEnTete(); }
        }

        public Panel getMiniature()
        {
            if (!frmObjet._objetsOuverts.Contains(this.Objet.Id)) frmObjet._objetsOuverts.Add(this.Objet.Id);
            this.pnlMiniature.Tag = this;
            return this.pnlMiniature;
        }

        private static List<int> _objetsOuverts = new List<int>();
        public bool isUnique()
        {
            return (frmObjet._objetsOuverts.Contains(this.Objet.Id));
        }
        public override bool Equals(object obj)
        {
            if (obj.GetType().Equals(this.GetType()))
            {
                frmObjet tmpFrm = obj as frmObjet;
                return (this.Objet.Id == tmpFrm.Objet.Id);
            }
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
            this.Width = 1029;

            int optimalLeft = this.ParentForm.Width - this.Width - 111;
            if (optimalLeft < 0) optimalLeft = 0;
            this.Left = optimalLeft;

            Application.DoEvents();
        }

        private void frmObjet_FormClosed(object sender, FormClosedEventArgs e)
        {
            frmObjet._objetsOuverts.Remove(this.Objet.Id);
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

            //Actualiser la miniature
            this.lblMiniature1.Text = this.Objet.Nom;
            this.lblMiniature2.Text = "";
            this.imgMiniature.Image = this.Objet.ImageBmp;

            //Actualiser le cmpMini
            this.cmpObjetMini.Objet = this.Objet;

            //Modifier le titre de la fenêtre
            this.Text = "Fiche détaillée de l'objet " + this.Objet.Nom;

            this.afficherOnglet(this._currentOnglet);
        }

        public void selectionOnglet(int numOnglet)
        {
            switch(numOnglet)
            {
                default: { this.rdoInfos.Checked = true; break; }
            }
        }

        private void afficherOnglet(int numOnglet)
        {
            if (this._objetValide)
            {
                if (this._ongletCharges[numOnglet])
                {
                    tbcPrincipal.SelectedIndex = numOnglet;
                }
                else
                {
                    if (numOnglet == 1) this.chargerOngletInformations();
                    if (numOnglet == 2) this.chargerOngletPokemon();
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

        private List<Control> _controlesSens = new List<Control>();
        private List<Control> _controlesEvol = new List<Control>();
        private void chargerOngletInformations()
        {
            this.lblIdObjet.Text = "(" + Outils.intToStr(this.Objet.Id,4,"0") + ")";
            this.lblNomObjet.Text = this.Objet.Nom;
            this.imgObjet.Image = this.Objet.ImageBmp;
            this.lblCategories.Text = this.Objet.Categories.Replace(" - ", Environment.NewLine);
            this.webDescription.DocumentText = Outils.obtenirEnteteWeb() + this.Objet.Description + Outils.obtenirPiedPageWeb();

            this._ongletCharges[1] = true;
            this.tbcPrincipal.SelectedIndex = 1;
        }

        private void chargerOngletPokemon()
        {
            String sql = "t.idObjet=" + this.Objet.Id + " AND (t.idJeuExclusif = 0 OR t.idJeuExclusif = " + XarypApp.getApp().SelectedJeu.id + ")";
            List<int> result = BDPkmn.OBTENIRINSTANCE().getPokemonsSearch3(BDPkmn.OBTENIRINSTANCE().getAllFormeIds(), sql, BDPkmn.tables.Localisation);

            this.lstPkmPorte.setListe(result);

            this._ongletCharges[2] = true;
            this.tbcPrincipal.SelectedIndex = 2;
        }

        #region méthodes sup

        #endregion

        #region réactions

        #endregion

    }
}
