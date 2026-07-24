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
    public partial class frmCapacite : Form, intFrmXaryp
    {
        private Random _seed = new Random();

        public frmCapacite()
        {
            InitializeComponent();

            #if DEBUG
            this.lblIdCapa.Visible = true;
            #endif

            this.rdoInfos.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoPkmns.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoInfos.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoPkmns.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;

            this.tbcPrincipal.ItemSize = new Size(0, 1);
            this.tbcPrincipal.SizeMode = TabSizeMode.Fixed;

            this.lstPkmn.ModePiece = XarypApp.ModePiece.Pokemon;

            this.cmpCapaMini.Cliquable = false;

        }

        private Capacite _capacite;
        public Capacite Capacite { get { return this._capacite; } set { this._capacite = value; this.afficherEnTete(); } }
        private bool _capaciteValide = true;

        public void gameChanged()
        {
            //Mettre à jour les infos sur la capa, si possible
            Capacite newCapa = BDPkmn.OBTENIRINSTANCE().getCapaciteInfos(this.Capacite.Id);
            this._capaciteValide = (newCapa != null);
            if (newCapa != null) { this.Capacite = newCapa; }
            else { this.afficherEnTete(); }
        }

        public Panel getMiniature()
        {
            if (!frmCapacite._capasOuvertes.Contains(this.Capacite.Id)) frmCapacite._capasOuvertes.Add(this.Capacite.Id);
            this.pnlMiniature.Tag = this;
            return this.pnlMiniature;
        }

        private static List<int> _capasOuvertes = new List<int>();
        public bool isUnique()
        {
            return (frmCapacite._capasOuvertes.Contains(this.Capacite.Id));
        }
        public override bool Equals(object obj)
        {
            if (obj.GetType().Equals(this.GetType()))
            {
                frmCapacite tmpFrm = obj as frmCapacite;
                return (this.Capacite.Id == tmpFrm.Capacite.Id);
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
            frmCapacite._capasOuvertes.Remove(this.Capacite.Id);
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
            this.lblMiniature1.Text = this.Capacite.Nom;
            this.lblMiniature2.Text = "";

            //Actualiser le cmpMini
            this.cmpCapaMini.Capacite = this.Capacite;

            //Modifier le titre de la fenêtre
            this.Text = "Fiche détaillée de la capacité " + this.Capacite.Nom;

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
            if (this._capaciteValide)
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
            this.lblNomCapa.Text = this.Capacite.Nom;
            this.lblIdCapa.Text = "(" + this.Capacite.Id.ToString() + ")";
            this.webDescription.Navigate("about:blank");
            this.webDescription.Document.OpenNew(false);
            this.webDescription.Document.Write(Outils.obtenirEnteteWeb() + this.Capacite.DescriptionLongue + Outils.obtenirPiedPageWeb());
            this.webDescription.Refresh();
            this.imgType.Image = Outils.getBitmapFromString(BDPkmn.getStringFromIdType(this.Capacite.Type), ImagesMeta.ResourceManager);
            this.imgGenre.Image = Outils.getBitmapFromString(BDPkmn.getStringFromIdGenre(this.Capacite.Genre), ImagesMeta.ResourceManager);
            this.lblPuissance.Text = (this.Capacite.Puissance == 0 ? "---" : Outils.intToStr(this.Capacite.Puissance, 3, " "));
            this.lblPrecision.Text = (this.Capacite.Precision == 0 ? "--- " : Outils.intToStr(this.Capacite.Precision, 3, " ") + "%");
            this.lblPriorité.Text = (this.Capacite.Priorite < 0) ? Outils.intToStr(this.Capacite.Priorite, 3, " ") : " +" + Capacite.Priorite;
            this.lblPrioriteText.Text = (this.Capacite.Priorite == 0) ? "(normale)" : (this.Capacite.Priorite > 0) ? "(rapide)" : "(lente)";
            this.lblCategorie.Text = ("".Equals(this.Capacite.Categorie) ? "---" : this.Capacite.Categorie);
            this.lblPP.Text = Outils.intToStr(this.Capacite.PP, 3, " ");
            this.lblPPMax.Text = "(" + this.Capacite.PPMax.ToString() + " si PP max utilisé)";
            if (this.Capacite.Effets.Count != 0)
            {
                this.lblEffets.Text = "";
                bool first = true;
                foreach (int itEffet in this.Capacite.Effets)
                {
                    if (!first) this.lblEffets.Text += "\net ";
                    this.lblEffets.Text += BDPkmn.OBTENIRINSTANCE().getCapaciteEffet(itEffet).Nom;
                    first = false;
                }
            }
            else
            {
                this.lblEffets.Text = "aucun";
            }
            if (this.Capacite.EffetSup.Count != 0)
            {
                this.lblEffetSup.Text = "";
                bool first = true;
                foreach (int itEffet in this.Capacite.EffetSup)
                {
                    if (!first) this.lblEffetSup.Text += "\nou ";
                    this.lblEffetSup.Text += BDPkmn.OBTENIRINSTANCE().getCapaciteEffet(itEffet).Nom;
                    first = false;
                }
            }
            else
            {
                this.lblEffetSup.Text = "aucun";
            }
            this.lblChanceSup.Text = (this.Capacite.EffetSup.Count != 0 ? Outils.intToStr(this.Capacite.ChanceEffetSup, 3, " ") + "%" : "---");

            this.grpZ.Visible = false;
            if (XarypApp.getApp().SelectedGeneration == 7)
            {
                this.lstZObjets.Items.Clear();
                foreach(CapaciteZ itCapaZ in this.Capacite.CapacitesZ)
                {
                    this.lstZObjets.Items.Add(itCapaZ.Objet);
                }
                if (this.lstZObjets.Items.Count > 0) this.lstZObjets.SelectedIndex = 0;
                this.grpZ.Visible = this.lstZObjets.Items.Count > 0;
            }

            this._ongletCharges[1] = true;
            this.tbcPrincipal.SelectedIndex = 1;
        }

        private void chargerOngletPokemon()
        {
            this.lblPkApprendCapa.Text = "Pokémon apprenant la capacité " + this.Capacite.Nom;
            this.cmbApprentissage.SelectedIndex = 0;

            //Remplir les groupes d'oeuf
            List<GroupeOeuf> tmpLst = BDPkmn.OBTENIRINSTANCE().getAllGroupesOeuf();
            this.cmbGroupeOeuf1.Items.Clear();
            this.cmbGroupeOeuf1.Items.Add("(Indifférent)");
            this.cmbGroupeOeuf1.Items.AddRange(tmpLst.ToArray());
            this.cmbGroupeOeuf1.SelectedIndex = 0;
            this.cmbGroupeOeuf2.Items.Clear();
            this.cmbGroupeOeuf2.Items.Add("(Indifférent)");
            this.cmbGroupeOeuf2.Items.AddRange(tmpLst.ToArray());
            this.cmbGroupeOeuf2.SelectedIndex = 0;

            //Lancer la recherche
            this.searchPokemon();

            this._ongletCharges[2] = true;
            this.tbcPrincipal.SelectedIndex = 2;
        }

        #region méthodes sup
        
        private void searchPokemon()
        {
            //Initialiser la liste des pokemon
            List<int> lesPk = BDPkmn.OBTENIRINSTANCE().getAllFormeIds();

            //Recherche sur le mode d'apprentissage
            lesPk = BDPkmn.OBTENIRINSTANCE().getPokemonsSearch3(lesPk, "t.idAttaque = " + this.Capacite.Id + " AND t.apprentissage=" + (cmbApprentissage.SelectedIndex + 1).ToString(), BDPkmn.tables.Capacite);

            List<int> tmpLst1 = null;
            List<int> tmpLst2 = null;
            //Recherche sur les Groupe d'oeuf
            if (this.cmbGroupeOeuf1.SelectedIndex > 0)
            {
                pcPkGroupeOeuf tmpPc = new pcPkGroupeOeuf();
                tmpPc.gameChanged();
                tmpPc.loadFromString((this.cmbGroupeOeuf1.SelectedItem as GroupeOeuf).Id.ToString(),XarypApp.getApp().version);
                tmpLst1 = tmpPc.applySql(lesPk);
            }
            if (this.cmbGroupeOeuf2.SelectedIndex > 0)
            {
                pcPkGroupeOeuf tmpPc = new pcPkGroupeOeuf();
                tmpPc.gameChanged();
                tmpPc.loadFromString((this.cmbGroupeOeuf2.SelectedItem as GroupeOeuf).Id.ToString(), XarypApp.getApp().version);
                tmpLst2 = tmpPc.applySql(lesPk);
            }

            if (tmpLst1 != null)
            {
                lesPk.Clear();
                lesPk.AddRange(tmpLst1.ToArray());
            }
            if (tmpLst2 != null)
            {
                if (tmpLst1 == null)
                {
                    lesPk.Clear();
                    lesPk.AddRange(tmpLst2.ToArray());
                }
                else
                {
                    foreach(int itId in tmpLst2)
                    {
                        if (!lesPk.Contains(itId)) lesPk.Add(itId);
                    }
                }
            }

            this.lstPkmn.setListe(lesPk);
        }

        public void setGroupesOeuf(List<GroupeOeuf> lesGroupes)
        {
            if (lesGroupes.Count > 0)
            {
                int tmpId = 0;
                for (int it = 1; it<this.cmbGroupeOeuf1.Items.Count; it++)
                {
                    GroupeOeuf tmpGO = this.cmbGroupeOeuf1.Items[it] as GroupeOeuf;
                    if (lesGroupes[0].Id.Equals(tmpGO.Id)) tmpId = it;
                }
                this.cmbGroupeOeuf1.SelectedIndex = tmpId;
            }
            if (lesGroupes.Count > 1)
            {
                int tmpId = 0;
                for (int it = 1; it < this.cmbGroupeOeuf2.Items.Count; it++)
                {
                    GroupeOeuf tmpGO = this.cmbGroupeOeuf2.Items[it] as GroupeOeuf;
                    if (lesGroupes[1].Id.Equals(tmpGO.Id)) tmpId = it;
                }
                this.cmbGroupeOeuf2.SelectedIndex = tmpId;
            }
        }

        #endregion

        #region réactions

        private void cmbsPokemon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this._ongletCharges[2]) this.searchPokemon();
        }

        private void lstZObjets_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.lstZObjets.SelectedIndex > -1)
            {
                Objet selObjet = this.lstZObjets.SelectedItem as Objet;
                foreach(CapaciteZ itCapaZ in this.Capacite.CapacitesZ)
                {
                    if (itCapaZ.IdObjet == selObjet.Id)
                    {
                        //Nom
                        this.lblZNom.Text = itCapaZ.Nom;

                        //Image
                        this.imgZGenre.Image = this.imgGenre.Image;

                        //Puissance
                        this.lblZPuissance.Text = (itCapaZ.Puissance == 0 ? "---" : Outils.intToStr(itCapaZ.Puissance,3," "));

                        //Effet
                        this.lblZEffet.Text = itCapaZ.Effet;
                    }
                }
            }
        }

        #endregion

    }
}
