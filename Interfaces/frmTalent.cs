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
    public partial class frmTalent : Form, intFrmXaryp
    {
        private Random _seed = new Random();

        public frmTalent()
        {
            InitializeComponent();

            #if DEBUG
            this.lblIdTalent.Visible = true;
            #endif

            this.rdoInfos.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoPkmns.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoInfos.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoPkmns.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;

            this.tbcPrincipal.ItemSize = new Size(0, 1);
            this.tbcPrincipal.SizeMode = TabSizeMode.Fixed;

            this.lstPkmn.ModePiece = XarypApp.ModePiece.Pokemon;

            this.cmpTalentMini.Cliquable = false;
        }

        private Talent _talent;
        public Talent Talent { get { return this._talent; } set { this._talent = value; this.afficherEnTete(); } }
        private bool _talentValide = true;

        public void gameChanged()
        {
            //Mettre à jour les infos sur la capa, si possible
            Talent newTalent = BDPkmn.OBTENIRINSTANCE().getTalentInfos(this.Talent.Id);
            this._talentValide = (newTalent != null);
            if (newTalent != null) { this.Talent = newTalent; }
            else { this.afficherEnTete(); }
        }

        public Panel getMiniature()
        {
            if (!frmTalent._talentsOuverts.Contains(this.Talent.Id)) frmTalent._talentsOuverts.Add(this.Talent.Id);
            this.pnlMiniature.Tag = this;
            return this.pnlMiniature;
        }

        private static List<int> _talentsOuverts = new List<int>();
        public bool isUnique()
        {
            return (frmTalent._talentsOuverts.Contains(this.Talent.Id));
        }
        public override bool Equals(object obj)
        {
            if (obj.GetType().Equals(this.GetType()))
            {
                frmTalent tmpFrm = obj as frmTalent;
                return (this.Talent.Id == tmpFrm.Talent.Id);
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

        private void frmPokemon_FormClosed(object sender, FormClosedEventArgs e)
        {
            frmTalent._talentsOuverts.Remove(this.Talent.Id);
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
            this.lblMiniature1.Text = this.Talent.Nom;
            this.lblMiniature2.Text = "";

            //Actualiser le cmpMini
            this.cmpTalentMini.Talent = this.Talent;

            //Modifier le titre de la fenêtre
            this.Text = "Fiche détaillée du talent " + this.Talent.Nom;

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
            if (this._talentValide)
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
            this.lblIdTalent.Text = "(" + this.Talent.Id.ToString() + ")";
            this.lblNomTalent.Text = this.Talent.Nom;
            this.lblTerrain.Text = this.Talent.Terrain;
            this.lblDescription.Text = this.Talent.Description;
            this.webDescription.Navigate("about:blank");
            this.webDescription.Document.OpenNew(false);
            this.webDescription.Document.Write(Outils.obtenirEnteteWeb() + this.Talent.Astuce + Outils.obtenirPiedPageWeb());
            this.webDescription.Refresh();

            this._ongletCharges[1] = true;
            this.tbcPrincipal.SelectedIndex = 1;
        }

        private void chargerOngletPokemon()
        {
            this.lblPkApprendTalent.Text = "Pokémon ayant le talent " + this.Talent.Nom;

            //Lancer la recherche
            this.searchPokemon();

            this._ongletCharges[2] = true;
            this.tbcPrincipal.SelectedIndex = 2;
        }

        #region méthodes sup

        private void searchPokemon()
        {
            //Initialiser la liste des pokemon
            List<int> lesPk = new List<int>();

            if (this.chkTalentCache.Checked || this.chkTalentPasCache.Checked)
            {
                lesPk = BDPkmn.OBTENIRINSTANCE().getAllFormeIds();

                String sql = "(";
                if (this.chkTalentPasCache.Checked)
                {
                    sql += "idTalent1 = " + this.Talent.Id;
                    sql += " OR ";
                    sql += "idTalent2 = " + this.Talent.Id;
                }
                if (this.chkTalentCache.Checked && this.chkTalentPasCache.Checked)
                {
                    sql += " OR ";
                }
                if (this.chkTalentCache.Checked)
                {
                    sql += "idTalentS = " + this.Talent.Id;
                }
                sql += ")";
                lesPk = BDPkmn.OBTENIRINSTANCE().getPokemonsSearch3(lesPk, sql, BDPkmn.tables.Talent);
            }
            this.lstPkmn.setListe(lesPk);
        }

        #endregion

        #region réactions

        private void chkTalents_CheckedChanged(object sender, EventArgs e)
        {
            if (this._ongletCharges[2]) this.searchPokemon();
        }

        #endregion

    }
}
