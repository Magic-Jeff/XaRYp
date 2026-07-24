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
    public partial class frmRubans : Form, intFrmXaryp
    {
        public frmRubans()
        {
            InitializeComponent();

            #if DEBUG
            #endif

            this.rdoRubans.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoRubans.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoLigue.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoLigue.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoCombat.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoCombat.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoBattleRoyale.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoBattleRoyale.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoConcours.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoConcours.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoPayant.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoPayant.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoJours.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoJours.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoEffort.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoEffort.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoSPV.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoSPV.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoEmpreinte.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoEmpreinte.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoAmitie.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoAmitie.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;

            this.actualiserOnglets(true);

            this.tbcPrincipal.ItemSize = new Size(0, 1);
            this.tbcPrincipal.SizeMode = TabSizeMode.Fixed;

        }

        private void actualiserOnglets(bool selectFirst)
        {
            //Ordre des boutons
            List<RadioButton> lesBoutonsAAfficher = new List<RadioButton>();
            lesBoutonsAAfficher.Add(this.rdoRubans);
            if (XarypApp.getApp().SelectedGeneration > 2 && XarypApp.getApp().SelectedGeneration != 5 && XarypApp.getApp().SelectedSerieJeu != 17) lesBoutonsAAfficher.Add(this.rdoLigue); else this.rdoLigue.Visible = false;
            if (XarypApp.getApp().SelectedGeneration > 5 && XarypApp.getApp().SelectedSerieJeu != 17) lesBoutonsAAfficher.Add(this.rdoCombat); else this.rdoCombat.Visible = false;
            if (XarypApp.getApp().SelectedGeneration == 7) lesBoutonsAAfficher.Add(this.rdoBattleRoyale); else this.rdoBattleRoyale.Visible = false;
            if (XarypApp.getApp().SelectedSerieJeu == 14) lesBoutonsAAfficher.Add(this.rdoConcours); else this.rdoConcours.Visible = false;
            if (XarypApp.getApp().SelectedSerieJeu == 14) lesBoutonsAAfficher.Add(this.rdoPayant); else this.rdoPayant.Visible = false;
            if (XarypApp.getApp().SelectedGeneration == 6) lesBoutonsAAfficher.Add(this.rdoJours); else this.rdoJours.Visible = false;
            if (XarypApp.getApp().SelectedGeneration > 5 && XarypApp.getApp().SelectedSerieJeu != 17) lesBoutonsAAfficher.Add(this.rdoEffort); else this.rdoEffort.Visible = false;
            if (XarypApp.getApp().SelectedGeneration == 6) lesBoutonsAAfficher.Add(this.rdoSPV); else this.rdoSPV.Visible = false;
            if (XarypApp.getApp().SelectedGeneration == 6 || XarypApp.getApp().SelectedGeneration == 7) lesBoutonsAAfficher.Add(this.rdoEmpreinte); else this.rdoEmpreinte.Visible = false;
            if (XarypApp.getApp().SelectedGeneration > 5 && XarypApp.getApp().SelectedSerieJeu != 17) lesBoutonsAAfficher.Add(this.rdoAmitie); else this.rdoAmitie.Visible = false;

            int left = 0;
            foreach (RadioButton itRdo in lesBoutonsAAfficher)
            {
                itRdo.Visible = true;
                itRdo.Left = left;
                if (left == 0 && selectFirst)
                {
                    itRdo.Checked = true;
                    this._currentOnglet = Int16.Parse(itRdo.Tag.ToString());
                }
                left += 100;
            }

            if (this._currentOnglet > 1 && XarypApp.getApp().SelectedSerieJeu == 17) this._currentOnglet = 1;
            if (this._currentOnglet == 2 && (XarypApp.getApp().SelectedGeneration < 3 || XarypApp.getApp().SelectedGeneration == 5)) this._currentOnglet = 1;
            if (this._currentOnglet == 3 && XarypApp.getApp().SelectedGeneration < 6) this._currentOnglet = 1;
            if (this._currentOnglet == 4 && XarypApp.getApp().SelectedSerieJeu != 15) this._currentOnglet = 1;
            if (this._currentOnglet == 5 && XarypApp.getApp().SelectedSerieJeu != 14) this._currentOnglet = 1;
            if (this._currentOnglet == 6 && XarypApp.getApp().SelectedSerieJeu != 14) this._currentOnglet = 1;
            if (this._currentOnglet == 7 && XarypApp.getApp().SelectedGeneration != 6) this._currentOnglet = 1;
            if (this._currentOnglet == 8 && XarypApp.getApp().SelectedGeneration < 6) this._currentOnglet = 1;
            if (this._currentOnglet == 9 && XarypApp.getApp().SelectedGeneration != 6) this._currentOnglet = 1;
            if (this._currentOnglet == 10 && XarypApp.getApp().SelectedGeneration < 6) this._currentOnglet = 1;
            if (this._currentOnglet == 11 && XarypApp.getApp().SelectedGeneration < 6) this._currentOnglet = 1;
        }

        public void gameChanged()
        {
            if (XarypApp.getApp().SelectedSerieJeu == 13) this.rdoLigue.Image = ImagesEncyclo.ruban_maitre_kalos;
            if (XarypApp.getApp().SelectedSerieJeu == 14) this.rdoLigue.Image = ImagesEncyclo.ruban_maitre_hoenn2;
            if (XarypApp.getApp().SelectedGeneration == 7) this.rdoLigue.Image = ImagesEncyclo.ruban_maitre_alola;
            if (XarypApp.getApp().SelectedSerieJeu == 18) this.rdoLigue.Image = ImagesEncyclo.ruban_maitre_galar;
            if (XarypApp.getApp().SelectedGeneration == 6) this.rdoCombat.Image = ImagesEncyclo.ruban_combat_maison2;
            if (XarypApp.getApp().SelectedGeneration == 7) this.rdoCombat.Image = ImagesEncyclo.ruban_combat_arbre2;
            if (XarypApp.getApp().SelectedGeneration == 8) this.rdoCombat.Image = ImagesEncyclo.ruban_combat_arbre2;
            if (XarypApp.getApp().SelectedSerieJeu == 18) this.rdoCombat.Image = ImagesEncyclo.ruban_combat_tour;
            if (XarypApp.getApp().SelectedSerieJeu == 13) this.rdoLigue.Text = "Maître de Kalos";
            if (XarypApp.getApp().SelectedSerieJeu == 14) this.rdoLigue.Text = "Maître d'Hoenn";
            if (XarypApp.getApp().SelectedGeneration == 7) this.rdoLigue.Text = "Maitre d'Alola";
            if (XarypApp.getApp().SelectedSerieJeu == 18) this.rdoLigue.Text = "Maître de Galar";
            if (XarypApp.getApp().SelectedGeneration == 6) this.rdoCombat.Text = "Maison combat";
            if (XarypApp.getApp().SelectedGeneration == 7) this.rdoCombat.Text = "Arbre de combat";
            if (XarypApp.getApp().SelectedSerieJeu == 18) this.rdoCombat.Text = "Tour de combat";
            this.actualiserOnglets(false);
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

        private void frmShiny_FormClosed(object sender, FormClosedEventArgs e)
        {
            XarypApp.getApp().fenetre.retirerFenetre(this);
        }

        private int _currentOnglet = -1;
        private Dictionary<int, bool> _ongletCharges = new Dictionary<int, bool>();
        private void afficherEnTete()
        {
            this._ongletCharges.Clear();
            this._ongletCharges.Add(0, false);
            this._ongletCharges.Add(1, false);
            this._ongletCharges.Add(2, false);
            this._ongletCharges.Add(3, false);
            this._ongletCharges.Add(4, false);
            this._ongletCharges.Add(5, false);
            this._ongletCharges.Add(6, false);
            this._ongletCharges.Add(7, false);
            this._ongletCharges.Add(8, false);
            this._ongletCharges.Add(9, false);
            this._ongletCharges.Add(10, false);
            this._ongletCharges.Add(11, false);

            //Actualiser le cmpMini

            //Modifier le titre de la fenêtre
            this.Text = "Liste des rubans";

            this.afficherOnglet(this._currentOnglet);
        }

        public void selectionOnglet(int numOnglet)
        {
            switch(numOnglet)
            {
                case 1: { this.rdoRubans.Checked = true; break; }
                case 2: { this.rdoLigue.Checked = true; break; }
                case 3: { this.rdoCombat.Checked = true; break; }
                case 4: { this.rdoBattleRoyale.Checked = true; break; }
                case 5: { this.rdoConcours.Checked = true; break; }
                case 6: { this.rdoPayant.Checked = true; break; }
                case 7: { this.rdoJours.Checked = true; break; }
                case 8: { this.rdoEffort.Checked = true; break; }
                case 9: { this.rdoSPV.Checked = true; break; }
                case 10: { this.rdoEmpreinte.Checked = true; break; }
                case 11: { this.rdoAmitie.Checked = true; break; }
            }
        }

        private void afficherOnglet(int numOnglet)
        {
            if (this._ongletCharges[numOnglet])
            {
                tbcPrincipal.SelectedIndex = numOnglet;
            }
            else
            {
                if (numOnglet == 1) this.chargetOngletRubans();
                if (numOnglet == 2) this.chargerOngletLigue();
                if (numOnglet == 3) this.chargerOngletCombat();
                if (numOnglet == 4) this.chargerOngletBattleRoyale();
                if (numOnglet == 5) this.chargerOngletConcours();
                if (numOnglet == 6) this.chargerOngletPayants();
                if (numOnglet == 7) this.chargerOngletJours();
                if (numOnglet == 8) this.chargerOngletEffort();
                if (numOnglet == 9) this.chargerOngletSPV();
                if (numOnglet == 10) this.chargerOngletEmpreinte();
                if (numOnglet == 11) this.chargerOngletAmitie();
                if (numOnglet > 11) { /* modules */ }
            }
            this._currentOnglet = numOnglet;
            this.selectionOnglet(numOnglet);
        }

        private void rdos_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton tmpRdb = (RadioButton)sender;
            if (tmpRdb.Checked && this._currentOnglet != -1)
            {
                Object tmpObj = tmpRdb.Tag;
                int tmpId = Int16.Parse(tmpObj.ToString());
                this.afficherOnglet(tmpId);
            }
        }

        private List<Control> _ongletCapaControles = new List<Control>();
        private void chargetOngletRubans()
        {
            //Initialiser la navigation
            this.naviRubans.delTitres();
            this.naviRubans.setPanel(pnlRubans);
            this.naviRubans.addTitre(lblRubansTitre1);
            this.naviRubans.setBasPage(lblRubansBasPage);

            this._ongletCharges[1] = true;
            this.tbcPrincipal.SelectedIndex = 1;
        }

        private void chargerOngletLigue()
        {
            //Modifier la localisation
            this.lblLigueLoc.Text = "Dans les jeux " + BDPkmn.OBTENIRINSTANCE().getSerieJeu().Nom + ", ce ruban est obtenu après le combat contre ";
            if (XarypApp.getApp().SelectedSerieJeu == 13) this.lblLigueLoc.Text += "Dianthéa à la ligue Pokémon";
            if (XarypApp.getApp().SelectedSerieJeu == 14) this.lblLigueLoc.Text += "Pierre à la ligue Pokémon";
            if (XarypApp.getApp().SelectedSerieJeu == 15) this.lblLigueLoc.Text += "le professeur Euphorbe la première fois, et un challenger aléatoire les autres fois à la ligue Pokémon";
            if (XarypApp.getApp().SelectedSerieJeu == 16) this.lblLigueLoc.Text += "Tili la première fois, et un challenger aléatoire les autres fois à la ligue Pokémon";
            if (XarypApp.getApp().SelectedSerieJeu == 18) this.lblLigueLoc.Text += "Tarak la première fois, et un challenger aléatoire les autres fois aux Pokémasters à Winscor";
            this.lblLigueLoc.Text += " à tous les Pokémon de l'équipe au moment de la victoire (même si le jeu ne le signale pas).";

            //Initialiser la navigation
            this.naviLigue.delTitres();
            this.naviLigue.setPanel(pnlLigue);
            this.naviLigue.addTitre(lblLigueTitre1);
            this.naviLigue.addTitre(lblLigueTitre2);
            this.naviLigue.setBasPage(lblLigueBasPage);

            this._ongletCharges[2] = true;
            this.tbcPrincipal.SelectedIndex = 2;
        }

        private void chargerOngletCombat()
        {

            this._ongletCharges[3] = true;
            this.tbcPrincipal.SelectedIndex = 3;
        }

        private void chargerOngletBattleRoyale()
        {
            //Modifier la localisation
            this.lblBRLoc.Text = "Dans les jeux " + BDPkmn.OBTENIRINSTANCE().getSerieJeu().Nom + ", ce ruban est offert par ";
            if (XarypApp.getApp().SelectedSerieJeu == 15) this.lblBRLoc.Text += "l'hôtesse du Dôme Royal sur l'île Akala";
            this.lblBRLoc.Text += " à tous les Pokémon de l'équipe au moment de la victoire (même si le jeu ne le signale pas).";

            //Initialiser la navigation
            this.naviBR.delTitres();
            this.naviBR.setPanel(pnlBR);
            this.naviBR.addTitre(lblBRTitre1);
            this.naviBR.addTitre(lblBRTitre2);
            this.naviBR.setBasPage(lblBRBasPage);

            this._ongletCharges[4] = true;
            this.tbcPrincipal.SelectedIndex = 4;
        }

        private void chargerOngletConcours()
        {

            this._ongletCharges[5] = true;
            this.tbcPrincipal.SelectedIndex = 5;
        }

        private void chargerOngletPayants()
        {
            //Initialiser la navigation
            this.naviPayant.delTitres();
            this.naviPayant.setPanel(pnlPayant);
            this.naviPayant.addTitre(lblPayantTitre1);
            this.naviPayant.addTitre(lblPayantTitre2);
            this.naviPayant.setBasPage(lblPayantBasPage);

            this._ongletCharges[6] = true;
            this.tbcPrincipal.SelectedIndex = 6;
        }

        private void chargerOngletJours()
        {

            this._ongletCharges[7] = true;
            this.tbcPrincipal.SelectedIndex = 7;
        }

        private void chargerOngletEffort()
        {
            //Modifier la localisation
            this.lblEffortLoc.Text = "Dans les jeux " + BDPkmn.OBTENIRINSTANCE().getSerieJeu().Nom + ", ce ruban est offert par ";
            if (XarypApp.getApp().SelectedSerieJeu == 13) this.lblEffortLoc.Text += "le président du fan-club dans une maison au nord-ouest de Romant-sous-Bois";
            if (XarypApp.getApp().SelectedSerieJeu == 14) this.lblEffortLoc.Text += "une femme dans le marché en plein air de Poivressel";
            if (XarypApp.getApp().SelectedGeneration == 7) this.lblEffortLoc.Text += "une femme à l'intérieur du Dôme Royal sur l'île Akala";
            if (XarypApp.getApp().SelectedSerieJeu == 18) this.lblEffortLoc.Text += "une fille dans la maison à droite du premier centre Pokémon de Kickenham";
            if (XarypApp.getApp().SelectedSerieJeu < 18) this.lblEffortLoc.Text += " au premier Pokémon de l'équipe s'il respecte les conditions.";
            if (XarypApp.getApp().SelectedSerieJeu > 17) this.lblEffortLoc.Text += " à un Pokémon au choix s'il respecte les conditions.";

            //Initialiser la navigation
            this.naviEffort.delTitres();
            this.naviEffort.setPanel(pnlEffort);
            this.naviEffort.addTitre(lblEffortTitre1);
            this.naviEffort.addTitre(lblEffortTitre2);
            this.naviEffort.setBasPage(lblEffortBasPage);

            this._ongletCharges[8] = true;
            this.tbcPrincipal.SelectedIndex = 8;
        }

        private void chargerOngletSPV()
        {
            //Modifier la localisation
            this.lblSPVLoc.Text = "Dans les jeux " + BDPkmn.OBTENIRINSTANCE().getSerieJeu().Nom + ", ce ruban est offert par ";
            if (XarypApp.getApp().SelectedSerieJeu == 13) this.lblSPVLoc.Text += "une fille au comptoir du café Ultimate d'Illumis";
            if (XarypApp.getApp().SelectedSerieJeu == 14) this.lblSPVLoc.Text += "un karatéka devant le centre Pokémon de Myokara";
            this.lblSPVLoc.Text += " au premier Pokémon de l'équipe s'il respecte les conditions.";

            //Initialiser la navigation
            this.naviSPV.delTitres();
            this.naviSPV.setPanel(pnlSPV);
            this.naviSPV.addTitre(lblSPVTitre1);
            this.naviSPV.addTitre(lblSPVTitre2);
            this.naviSPV.setBasPage(lblSPVBasPage);

            this._ongletCharges[9] = true;
            this.tbcPrincipal.SelectedIndex = 9;
        }

        private void chargerOngletEmpreinte()
        {
            //Modifier la localisation
            this.lblEmpreinteLoc.Text = "Dans les jeux " + BDPkmn.OBTENIRINSTANCE().getSerieJeu().Nom + ", ce ruban est offert par ";
            if (XarypApp.getApp().SelectedSerieJeu == 13) this.lblEmpreinteLoc.Text += "un garçon dans la maison tout à gauche de Yantreizh";
            if (XarypApp.getApp().SelectedSerieJeu == 14) this.lblEmpreinteLoc.Text += "un collectionneur dans une maison sur pilotis à droite dans l'Atoll de combat";
            if (XarypApp.getApp().SelectedGeneration == 7) this.lblEmpreinteLoc.Text += "un fermier dans le club Hano-Hano sur l'île Akala";
            this.lblEmpreinteLoc.Text += " au Pokémon montré s'il respecte les conditions.";

            //Initialiser la navigation
            this.naviEmpreinte.delTitres();
            this.naviEmpreinte.setPanel(pnlEmpreinte);
            this.naviEmpreinte.addTitre(lblEmpreinteTitre1);
            this.naviEmpreinte.addTitre(lblEmpreinteTitre2);
            this.naviEmpreinte.setBasPage(lblEmpreinteBasPage);

            this._ongletCharges[10] = true;
            this.tbcPrincipal.SelectedIndex = 10;
        }

        private void chargerOngletAmitie()
        {
            //Modif PokéRécré PokéDétente
            this.lblAmitieCondition.Text = this.lblAmitieCondition.Text.Substring(0, this.lblAmitieCondition.Text.IndexOf("Pokémon qui") + 12);
            if (XarypApp.getApp().SelectedGeneration == 6) this.lblAmitieCondition.Text += "a obtenu les 5 coeurs à la PokéRécré.";
            if (XarypApp.getApp().SelectedGeneration == 7) this.lblAmitieCondition.Text += "a obtenu les 5 coeurs à la PokéDétente.";
            if (XarypApp.getApp().SelectedGeneration == 8) this.lblAmitieCondition.Text += "a participé à la cuisine de beaucoup de currys.";

            //Modifier la localisation
            this.lblAmitieLoc.Text = "Dans les jeux " + BDPkmn.OBTENIRINSTANCE().getSerieJeu().Nom + ", ce ruban est offert par ";
            if (XarypApp.getApp().SelectedSerieJeu == 13) this.lblAmitieLoc.Text += "Clem, la soeur du champion d'arène Lem, au pied de la Tour Prismatique à Illumis";
            if (XarypApp.getApp().SelectedSerieJeu == 14) this.lblAmitieLoc.Text += "une vieille dame dans un appartement au premier étage de Lavandia";
            if (XarypApp.getApp().SelectedGeneration == 7) this.lblAmitieLoc.Text += "une petite fille dans le centre culturel de Malié sur l'île Ula-Ula";
            if (XarypApp.getApp().SelectedSerieJeu == 18) this.lblAmitieLoc.Text += "un garçon dans la maison à droite du premier centre Pokémon de Kickenham";
            if (XarypApp.getApp().SelectedSerieJeu < 18) this.lblAmitieLoc.Text += " au premier Pokémon de l'équipe s'il respecte les conditions.";
            if (XarypApp.getApp().SelectedSerieJeu > 17) this.lblAmitieLoc.Text += " à un Pokémon au choix s'il respecte les conditions.";

            //Initialiser la navigation
            this.naviAmitie.delTitres();
            this.naviAmitie.setPanel(pnlAmitie);
            this.naviAmitie.addTitre(lblAmitieTitre1);
            this.naviAmitie.addTitre(lblAmitieTitre2);
            this.naviAmitie.setBasPage(lblAmitieBasPage);

            this._ongletCharges[11] = true;
            this.tbcPrincipal.SelectedIndex = 11;
        }

        #region méthodes sup

        #endregion

        #region réactions

        #endregion

    }
}
