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
    public partial class frmElevage : Form, intFrmXaryp
    {
        private PkmEquipe _sonPokemon = null;
        private int _jeuEnCours = -1;
        private List<int> _pokeAEviter = new List<int>();
        public frmElevage(PkmEquipe unPokemon)
        {
            InitializeComponent();

            #if DEBUG
            #endif

            this.rdoCapacite.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoCapacite.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoNature.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoNature.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoIV.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoIV.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoTalent.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoTalent.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoEV.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoEV.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;

            this._sonPokemon = unPokemon;
            this.actualiserOnglets(true);

            this.tbcPrincipal.ItemSize = new Size(0, 1);
            this.tbcPrincipal.SizeMode = TabSizeMode.Fixed;

            this._jeuEnCours = XarypApp.getApp().SelectedJeu.id;
        }

        private void actualiserOnglets(bool selectFirst)
        {
            //Ordre des boutons
            List<RadioButton> lesBoutonsAAfficher = new List<RadioButton>();
            if (this._sonPokemon != null) lesBoutonsAAfficher.Add(this.rdoCapacite); else this.rdoCapacite.Visible = false;
            if (XarypApp.getApp().SelectedGeneration > 2) lesBoutonsAAfficher.Add(this.rdoNature); else this.rdoNature.Visible = false;
            lesBoutonsAAfficher.Add(rdoIV);
            if (XarypApp.getApp().SelectedGeneration > 2) lesBoutonsAAfficher.Add(this.rdoTalent); else this.rdoTalent.Visible = false;
            lesBoutonsAAfficher.Add(rdoEV);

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

            if (this._currentOnglet == 2 && XarypApp.getApp().SelectedGeneration < 3) this._currentOnglet = 3;
            if (this._currentOnglet == 4 && XarypApp.getApp().SelectedGeneration < 3) this._currentOnglet = 3;
        }

        public void gameChanged()
        {
            if (XarypApp.getApp().SelectedJeu.id != this._jeuEnCours && this._sonPokemon != null) this.Close();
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
            return false;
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

        private void frmPokemon_FormClosed(object sender, FormClosedEventArgs e)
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

            //Actualiser la miniature
            this.lblMiniature1.Text = (this._sonPokemon != null ? "Elevage" : "Documentation");
            this.lblMiniature2.Text = (this._sonPokemon == null ? "Elevage" : this._sonPokemon.Surnom);

            //Actualiser le cmpMini

            //Modifier le titre de la fenêtre
            this.Text = "Elevage d" + (this._sonPokemon == null ? "e" : "u") + " Pokémon " + (this._sonPokemon == null ? "" : this._sonPokemon.Surnom);

            this.afficherOnglet(this._currentOnglet);
        }

        public void selectionOnglet(int numOnglet)
        {
            switch(numOnglet)
            {
                case 1: { this.rdoCapacite.Checked = true; break; }
                case 2: { this.rdoNature.Checked = true; break; }
                case 3: { this.rdoIV.Checked = true; break; }
                case 4: { this.rdoTalent.Checked = true; break; }
                case 5: { this.rdoEV.Checked = true; break; }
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
                if (numOnglet == 1) this.chargerOngletCapacites();
                if (numOnglet == 2) this.chargerOngletNature();
                if (numOnglet == 3) this.chargerOngletIV();
                if (numOnglet == 4) this.chargerOngletTalent();
                if (numOnglet == 5) this.chargerOngletEV();
                if (numOnglet > 5) { /* modules */ }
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
        private void chargerOngletCapacites()
        {
            //Remplir le résumé
            this.pkmRecap.Pokemon = this._sonPokemon.Pokemon;
            if (this._sonPokemon.Capacites.Count > 0) this.capa1.Capacite = this._sonPokemon.Capacites[0];
            if (this._sonPokemon.Capacites.Count > 1) this.capa2.Capacite = this._sonPokemon.Capacites[1];
            if (this._sonPokemon.Capacites.Count > 2) this.capa3.Capacite = this._sonPokemon.Capacites[2];
            if (this._sonPokemon.Capacites.Count > 3) this.capa4.Capacite = this._sonPokemon.Capacites[3];
            this.capa1.Visible = (this._sonPokemon.Capacites.Count > 0);
            this.capa2.Visible = (this._sonPokemon.Capacites.Count > 1);
            this.capa3.Visible = (this._sonPokemon.Capacites.Count > 2);
            this.capa4.Visible = (this._sonPokemon.Capacites.Count > 3);

            //Pour chaque capacité, la classer dans une catégorie d'apprentissage
            Dictionary<int, Dictionary<int, List<Capacite>>> leBigTableauCapa = new Dictionary<int, Dictionary<int, List<Capacite>>>();

            //Définir la priorité des apprentissages
            List<int> prioriteApprentissage = new List<int>();
            prioriteApprentissage.Add(10);//Pendant l'évolution
            if (XarypApp.getApp().SelectedSerieJeu > 17) prioriteApprentissage.Add(1);//Par montée de niveau
            prioriteApprentissage.Add(4);//Par CT/CS
            if (XarypApp.getApp().SelectedSerieJeu < 18) prioriteApprentissage.Add(1);//Par montée de niveau
            prioriteApprentissage.Add(3);//Par MT
            prioriteApprentissage.Add(2);//Par reproduction
            prioriteApprentissage.Add(5);//Par une sous évolution
            prioriteApprentissage.Add(6);//Par une méthode spéciale
            prioriteApprentissage.Add(7);//Par une distribution
            prioriteApprentissage.Add(8);//Par une autre forme
            prioriteApprentissage.Add(9);//Par un jeu plus ancien

            foreach (Capacite tmpCapa in this._sonPokemon.Capacites)
            {
                this.fillBigTableau(leBigTableauCapa, tmpCapa, this._sonPokemon.Pokemon, prioriteApprentissage);
            }

            //Si le tableau contient des capa par sous-évolution, les extraire et les décomposer
            if (leBigTableauCapa[this._sonPokemon.Pokemon.IdForme].ContainsKey(5))
            {
                foreach (Capacite tmpCapa in leBigTableauCapa[this._sonPokemon.Pokemon.IdForme][5])
                {
                    Pokemon tmpPoke = BDPkmn.OBTENIRINSTANCE().getFormeInfos(tmpCapa.DataApprentissageSSEvo);
                    this.fillBigTableau(leBigTableauCapa, tmpCapa, tmpPoke, prioriteApprentissage);
                }
                leBigTableauCapa[this._sonPokemon.Pokemon.IdForme].Remove(5);
            }

            bool itsOK = true;

            //Vérifier les conditions
            if (this.countInBigTableauMethode(leBigTableauCapa, 9) > 0)
            {
                itsOK = false; this.lblImpossible2.Text = "Une capacité doit être apprise dans un ancien jeu";
            }
            if (this.countInBigTableauMethode(leBigTableauCapa, 8) > 0)
            {
                itsOK = false; this.lblImpossible2.Text = "Une capacité doit être apprise par une autre forme";
            }
            if (this.countInBigTableauMethode(leBigTableauCapa, 7) > 0)
            {
                itsOK = false; this.lblImpossible2.Text = "Une capacité doit être apprise par distribution";
            }
            if (this.countInBigTableauMethode(leBigTableauCapa, 6) > 0)
            {
                itsOK = false; this.lblImpossible2.Text = "Une capacité doit être apprise par une méthode spéciale";
            }

            //Réinitialisation des contrôles
            foreach(Control it in this._ongletCapaControles)
            {
                it.Dispose();
            }
            this._ongletCapaControles.Clear();

            if (itsOK)
            {
                this.grpResultat.Visible = true;

                //Obtenir la lignée d'évolution
                List<int> laLignee = new List<int>();
                laLignee.Add(this._sonPokemon.Pokemon.IdForme);
                int ssEvol = this._sonPokemon.Pokemon.IdForme;
                while (ssEvol != -1)
                {
                    List<Evolution> lesSsEvols = BDPkmn.OBTENIRINSTANCE().getEvolutions(ssEvol, false, 1);
                    if (lesSsEvols.Count > 0)
                    {
                        ssEvol = lesSsEvols[0].IdBase;
                        laLignee.Add(ssEvol);
                    }
                    else
                    {
                        ssEvol = -1;
                    }
                }
                laLignee.Reverse();

                bool first = true;

                int top = 20;
                Label tmpLbl = null;
                cmpPokemonLigne tmpPk = null;

                foreach(int idEnCours in laLignee)
                {
                    Pokemon lePokeEnCours = BDPkmn.OBTENIRINSTANCE().getFormeInfos(idEnCours);
                    Dictionary<int, List<Capacite>> lesCapasDuPokeEnCours = (leBigTableauCapa.ContainsKey(idEnCours)?leBigTableauCapa[idEnCours]:new Dictionary<int, List<Capacite>>());

                    if (first)
                    {
                        //Obtenir
                        tmpLbl = new Label();
                        tmpLbl.AutoSize = true;
                        tmpLbl.Top = top + 9;
                        tmpLbl.Left = 20;
                        tmpLbl.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
                        tmpLbl.Text = "Obtenir le Pokémon";
                        tmpLbl.Parent = grpResultat;
                        this._ongletCapaControles.Add(tmpLbl);

                        tmpPk = new cmpPokemonLigne();
                        List<int> tmpChamps = new List<int>();tmpChamps.Add(Pokemon.Champ.Nom);
                        tmpPk.setChamps(tmpChamps);
                        tmpPk.Pokemon = lePokeEnCours;
                        tmpPk.Top = top;
                        tmpPk.Left = tmpLbl.Width + 20;
                        tmpPk.Parent = grpResultat;
                        this._ongletCapaControles.Add(tmpPk);

                        top += 35;
                    }
                    else
                    {
                        //Faire évoluer
                        tmpLbl = new Label();
                        tmpLbl.AutoSize = true;
                        tmpLbl.Top = top + 9;
                        tmpLbl.Left = 20;
                        tmpLbl.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
                        tmpLbl.Text = "Faire évoluer en";
                        tmpLbl.Parent = grpResultat;
                        this._ongletCapaControles.Add(tmpLbl);

                        tmpPk = new cmpPokemonLigne();
                        List<int> tmpChamps = new List<int>(); tmpChamps.Add(Pokemon.Champ.Nom);
                        tmpPk.setChamps(tmpChamps);
                        tmpPk.Pokemon = lePokeEnCours;
                        tmpPk.Top = top;
                        tmpPk.Left = tmpLbl.Width + 20;
                        tmpPk.Parent = grpResultat;
                        this._ongletCapaControles.Add(tmpPk);

                        top += 35;
                    }

                    //Capacités par reproduction
                    if (lesCapasDuPokeEnCours.ContainsKey(2))
                    {
                        foreach (Capacite tmpCapa in lesCapasDuPokeEnCours[2])
                        {
                            this.afficherCapacite("Lui apprendre", tmpCapa, "par", "reproduction", 30, top);
                            top += 35;
                            List<int> tmpIdAEviter = new List<int>();
                            tmpIdAEviter.AddRange(this._pokeAEviter.ToArray());

                            List<Evolution> lesEvo;
                            List<GroupeOeuf> lesGO = this._sonPokemon.Pokemon.GroupesOeuf;
                            if (lesGO.Count == 0)
                            {
                                //Chercher une évolution
                                lesEvo = BDPkmn.OBTENIRINSTANCE().getEvolutions(this._sonPokemon.Pokemon.IdForme, true, 1);
                                if (lesEvo.Count > 0) lesGO = lesEvo[0].PkCible.GroupesOeuf;
                            }
                            //Obtenir tous les bébés et les ajouter dans Id à éviter
                            lesEvo = BDPkmn.OBTENIRINSTANCE().getEvolutions(this._sonPokemon.Pokemon.IdForme, true, 3);
                            foreach (Evolution itEvo in lesEvo)
                            {
                                if (!tmpIdAEviter.Contains(itEvo.IdCible)) tmpIdAEviter.Add(itEvo.IdCible);
                            }

                            top = this.chercherCapaReproduction(idEnCours, tmpIdAEviter, tmpCapa.Id, 40, top, 0, lesGO);
                        }
                    }

                    //Capacités par Evolution
                    if (lesCapasDuPokeEnCours.ContainsKey(10))
                    {
                        foreach (Capacite tmpCapa in lesCapasDuPokeEnCours[10])
                        {
                            this.afficherCapacite("Lui apprendre", tmpCapa, "pendant", "l'évolution", 30, top);
                            top += 35;
                        }
                    }

                    //Capacités par CT/CS
                    if (lesCapasDuPokeEnCours.ContainsKey(4))
                    {
                        foreach (Capacite tmpCapa in lesCapasDuPokeEnCours[4])
                        {
                            this.afficherCapacite("Lui apprendre", tmpCapa, "avec la", tmpCapa.DataApprentissage,30,top);
                            top += 35;
                        }
                    }

                    //Capacités par MT
                    if (lesCapasDuPokeEnCours.ContainsKey(3))
                    {
                        foreach (Capacite tmpCapa in lesCapasDuPokeEnCours[3])
                        {
                            this.afficherCapacite("Lui apprendre", tmpCapa, "par", "maitre des capacités", 30, top);
                            top += 35;
                        }
                    }

                    //Capacités par montée de niveau
                    if (lesCapasDuPokeEnCours.ContainsKey(1))
                    {
                        foreach (Capacite tmpCapa in lesCapasDuPokeEnCours[1])
                        {
                            this.afficherCapacite("Lui apprendre", tmpCapa, "au", tmpCapa.DataApprentissage, 30, top);
                            top += 35;
                        }
                    }

                    first = false;
                }
                this.listBox1.Top = top;
            }
            else
            {
                this.grpResultat.Visible = false;
            }

            this._ongletCharges[1] = true;
            this.tbcPrincipal.SelectedIndex = 1;
        }

        private void chargerOngletNature()
        {
            //Initialiser la navigation
            this.naviNature.delTitres();
            this.naviNature.setPanel(pnlNature);
            this.naviNature.addTitre(lblNatureTitre1);
            this.naviNature.addTitre(lblNatureTitre2);
            this.naviNature.addTitre(lblNatureTitre3);
            this.naviNature.setBasPage(lblNatureBasPage);

            //Afficher les baies
            Objet tmpBaie = BDPkmn.OBTENIRINSTANCE().getObjetInfos(1004);
            this.objBaieEpicee.Objet = tmpBaie;
            tmpBaie = BDPkmn.OBTENIRINSTANCE().getObjetInfos(814);
            this.objBaieSeche.Objet = tmpBaie;
            tmpBaie = BDPkmn.OBTENIRINSTANCE().getObjetInfos(1206);
            this.objBaieSucree.Objet = tmpBaie;
            tmpBaie = BDPkmn.OBTENIRINSTANCE().getObjetInfos(905);
            this.objBaieAmere.Objet = tmpBaie;
            tmpBaie = BDPkmn.OBTENIRINSTANCE().getObjetInfos(1107);
            this.objBaieAcide.Objet = tmpBaie;

            this._ongletCharges[2] = true;
            this.tbcPrincipal.SelectedIndex = 2;
        }

        private void chargerOngletIV()
        {

            this._ongletCharges[3] = true;
            this.tbcPrincipal.SelectedIndex = 3;
        }

        private void chargerOngletTalent()
        {

            this._ongletCharges[4] = true;
            this.tbcPrincipal.SelectedIndex = 4;
        }

        private void chargerOngletEV()
        {

            this._ongletCharges[5] = true;
            this.tbcPrincipal.SelectedIndex = 5;
        }

        #region méthodes sup

        private void afficherPokeRepro(String texte1,Pokemon lePoke,String texte2,String texte3,int left,int top)
        {
            Label tmpLbl = null;
            Label tmpLbl2 = null;
            cmpPokemonLigne tmpPoke = null;

            tmpLbl = new Label();
            tmpLbl.AutoSize = true;
            tmpLbl.Top = top + 9;
            tmpLbl.Left = left;
            tmpLbl.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Italic, GraphicsUnit.Point, ((byte)(0)));
            tmpLbl.Text = texte1;
            tmpLbl.Parent = grpResultat;
            this._ongletCapaControles.Add(tmpLbl);

            tmpPoke = new cmpPokemonLigne();
            List<int> tmpChamps = new List<int>(); tmpChamps.Add(Pokemon.Champ.Nom);
            tmpPoke.setChamps(tmpChamps);
            tmpPoke.Pokemon = lePoke;
            tmpPoke.Top = top;
            tmpPoke.Left = left + tmpLbl.Width;
            tmpPoke.Parent = grpResultat;
            this._ongletCapaControles.Add(tmpPoke);

            tmpLbl = new Label();
            tmpLbl.AutoSize = true;
            tmpLbl.Top = top + 9;
            tmpLbl.Left = tmpPoke.Left + tmpPoke.Width;
            tmpLbl.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Italic, GraphicsUnit.Point, ((byte)(0)));
            tmpLbl.Text = texte2;
            tmpLbl.Parent = grpResultat;
            this._ongletCapaControles.Add(tmpLbl);

            tmpLbl2 = new Label();
            tmpLbl2.AutoSize = true;
            tmpLbl2.Top = top + 9;
            tmpLbl2.Left = tmpLbl.Left + tmpLbl.Width;
            tmpLbl2.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            tmpLbl2.Text = texte3;
            tmpLbl2.Parent = grpResultat;
            this._ongletCapaControles.Add(tmpLbl2);
        }

        private void afficherCapacite(String texte1,Capacite laCapa,String texte2,String texte3, int left, int top)
        {
            Label tmpLbl = null;
            Label tmpLbl2 = null;
            cmpCapaciteLigne tmpCapa = null;

            tmpLbl = new Label();
            tmpLbl.AutoSize = true;
            tmpLbl.Top = top + 6;
            tmpLbl.Left = left;
            tmpLbl.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Italic, GraphicsUnit.Point, ((byte)(0)));
            tmpLbl.Text = texte1;
            tmpLbl.Parent = grpResultat;
            this._ongletCapaControles.Add(tmpLbl);

            tmpCapa = new cmpCapaciteLigne();
            List<int> tmpChamps = new List<int>(); tmpChamps.Add(Capacite.Champ.Nom);
            tmpCapa.setChamps(tmpChamps);
            tmpCapa.Capacite = laCapa;
            tmpCapa.Top = top;
            tmpCapa.Left = left + tmpLbl.Width;
            tmpCapa.Parent = grpResultat;
            this._ongletCapaControles.Add(tmpCapa);

            tmpLbl = new Label();
            tmpLbl.AutoSize = true;
            tmpLbl.Top = top + 6;
            tmpLbl.Left = tmpCapa.Left + tmpCapa.Width;
            tmpLbl.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Italic, GraphicsUnit.Point, ((byte)(0)));
            tmpLbl.Text = texte2;
            tmpLbl.Parent = grpResultat;
            this._ongletCapaControles.Add(tmpLbl);

            tmpLbl2 = new Label();
            tmpLbl2.AutoSize = true;
            tmpLbl2.Top = top + 6;
            tmpLbl2.Left = tmpLbl.Left + tmpLbl.Width;
            tmpLbl2.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            tmpLbl2.Text = texte3;
            tmpLbl2.Parent = grpResultat;
            this._ongletCapaControles.Add(tmpLbl2);
        }

        private void fillBigTableau(Dictionary<int, Dictionary<int, List<Capacite>>> leBigTableau,Capacite laCapa,Pokemon lePoke, List<int> prioriteApprentissage)
        {
            List<Capacite> lesCapaDuPoke = BDPkmn.OBTENIRINSTANCE().getCapacitesForForme(lePoke);

            //Aller chercher comment le poké apprend cette capacité
            List<Capacite> trouve = new List<Capacite>();
            foreach (Capacite capaApprise in lesCapaDuPoke)
            {
                if (capaApprise.Id == laCapa.Id) trouve.Add(capaApprise);
            }

            //S'il l'apprend de plusieurs manière, ne garder que la meilleure
            Capacite capaSelect = null;
            if (trouve.Count > 1)
            {
                foreach (int itMethode in prioriteApprentissage)
                {
                    if (capaSelect != null) break;
                    foreach (Capacite tmpCapa2 in trouve)
                    {
                        if (tmpCapa2.TypeApprentissage == itMethode)
                        {
                            capaSelect = tmpCapa2;
                            break;
                        }
                    }
                }
            }
            else
            {
                capaSelect = trouve[0];
            }

            int tmpIdForme = lePoke.IdForme;

            if (!leBigTableau.ContainsKey(tmpIdForme))
            {
                leBigTableau.Add(tmpIdForme, new Dictionary<int, List<Capacite>>());
            }
            if (!leBigTableau[tmpIdForme].ContainsKey(capaSelect.TypeApprentissage))
            {
                leBigTableau[tmpIdForme].Add(capaSelect.TypeApprentissage, new List<Capacite>());
            }
            leBigTableau[tmpIdForme][capaSelect.TypeApprentissage].Add(capaSelect);
        }

        private int countInBigTableauMethode(Dictionary<int, Dictionary<int, List<Capacite>>> leBigTableau, int laMethode)
        {
            int result = 0;

            foreach(int key in leBigTableau.Keys)
            {
                if (leBigTableau[key].ContainsKey(laMethode)) result += leBigTableau[key][laMethode].Count;
            }

            return result;
        }

        int chercherCapaReproduction(int idForme,List<int> formesAEviter,int idCapacite, int left, int top, int occurence, List<GroupeOeuf> lesGO)
        {
            int result = top + 35;
            if (!formesAEviter.Contains(idForme)) formesAEviter.Add(idForme);

            //Il faut un pokémon qui n'est pas dans la liste à éviter
            List<int> lesIdsPoke = BDPkmn.OBTENIRINSTANCE().getAllFormeIds();
            foreach(int it in formesAEviter)
            {
                lesIdsPoke.Remove(it);
            }

            //Qui apprend la capacité
            lesIdsPoke = BDPkmn.OBTENIRINSTANCE().getPokemonsSearch3(lesIdsPoke, "t.idAttaque = " + idCapacite, BDPkmn.tables.Capacite);

            //Qui est du même groupe d'oeuf
            Pokemon tmpPk = BDPkmn.OBTENIRINSTANCE().getFormeInfos(idForme);
            String lesGroupes = "(" + lesGO[0].Id;
            if (lesGO.Count > 1) lesGroupes += "," + lesGO[1].Id;
            lesGroupes += ")";
            lesIdsPoke = BDPkmn.OBTENIRINSTANCE().getPokemonsSearch3(lesIdsPoke, "(t.idGroupe1 IN " + lesGroupes + " OR t.idGroupe2 IN " + lesGroupes + ")", BDPkmn.tables.GroupeOeuf);

            //Qui peut être mâle
            lesIdsPoke = BDPkmn.OBTENIRINSTANCE().getPokemonsSearch3(lesIdsPoke, "t.Genre < 1000", BDPkmn.tables.Forme);

            //Aller chercher les infos de tous ces Pokémon
            List<Pokemon> lesPokes = BDPkmn.OBTENIRINSTANCE().getFormesInfos(lesIdsPoke);

            bool itsOK = false;
            Pokemon pkARepro = null;

            //Pour chaque Poké
            foreach(Pokemon itPk in lesPokes)
            {
                //Aller chercher comment il apprend cette capacité
                List<Capacite> lesCapas = BDPkmn.OBTENIRINSTANCE().getCapacitesForForme(itPk);

                //Ne prendre que la capa qui nous intéresse
                List<Capacite> apprentissageCapa = new List<Capacite>();
                foreach(Capacite itCapa in lesCapas)
                {
                    if (itCapa.Id == idCapacite) apprentissageCapa.Add(itCapa);
                }

                //Initialiser la condition "que reproduction"
                bool trouveRepro = false;
                bool trouveNonRepro = false;

                foreach(Capacite itCapa in apprentissageCapa)
                {
                    if (itCapa.TypeApprentissage == 2) trouveRepro = true;
                    if (itCapa.TypeApprentissage == 5) continue;
                    if (itCapa.TypeApprentissage == 6) continue;
                    if (itCapa.TypeApprentissage == 7) continue;
                    if (itCapa.TypeApprentissage == 8) continue;
                    if (itCapa.TypeApprentissage == 9) continue;
                    if (itCapa.TypeApprentissage == 1) trouveNonRepro = true;
                    if (itCapa.TypeApprentissage == 3) trouveNonRepro = true;
                    if (itCapa.TypeApprentissage == 4) trouveNonRepro = true;
                    if (itCapa.TypeApprentissage == 10) trouveNonRepro = true;

                    if (trouveNonRepro)
                    {
                        String texte = "";
                        if (itCapa.TypeApprentissage == 1) texte = "au " + itCapa.DataApprentissage;
                        if (itCapa.TypeApprentissage == 3) texte = "par maître des capacités";
                        if (itCapa.TypeApprentissage == 4) texte = "avec la " + itCapa.DataApprentissage;
                        if (itCapa.TypeApprentissage == 10) texte = "pendant l'évolution";

                        this.afficherPokeRepro("grâce à", itPk, "qui l'apprend", texte, left, top);

                        itsOK = true;
                        break;
                    }
                }

                if (trouveNonRepro) break;

                if (trouveRepro && !trouveNonRepro)
                {
                    if (itPk.GroupesOeuf.Count > 1) pkARepro = itPk;
                }
            }

            if (!itsOK && pkARepro != null)
            {
                this.afficherPokeRepro("grâce à", pkARepro, "qui l'apprend", "par reproduction", left, top);
                result = this.chercherCapaReproduction(pkARepro.IdForme, formesAEviter, idCapacite, left + 10, top + 35, occurence + 1, pkARepro.GroupesOeuf);
            }

            return result;
        }

        #endregion

        #region réactions

        #endregion

    }
}
