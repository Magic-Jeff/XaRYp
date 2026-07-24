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
    public partial class frmPokemon : Form, intFrmXaryp
    {
        private Random _seed = new Random();

        public frmPokemon()
        {
            InitializeComponent();

            #if DEBUG
            this.lblIdForme.Visible = true;
            #endif

            this.cmpPkMini.Cliquable = false;

            this.rdoInfos.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoCapas.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoStrat.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoOutils.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoInfos.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoCapas.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoStrat.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoOutils.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;

            this.tbcPrincipal.ItemSize = new Size(0, 1);
            this.tbcPrincipal.SizeMode = TabSizeMode.Fixed;

            this.cmpTalent1.BorderStyle = BorderStyle.None;
            this.cmpTalent2.BorderStyle = BorderStyle.None;
            this.cmpTalentC.BorderStyle = BorderStyle.None;

            this.lstCapacites.Pagination = false;
            this.lstCapacites.Separations = true;
            this.lstCapacites.ModePiece = XarypApp.ModePiece.Capacite;
            this.lstCapacites.ChampsAffiches = true;
            this.lstCapacites.ChampsModifiables = false;
            List<int> lesChamps = new List<int>();
            lesChamps.Add(Capacite.Champ.Apprentissage);
            lesChamps.Add(Capacite.Champ.Nom);
            lesChamps.Add(Capacite.Champ.Type);
            lesChamps.Add(Capacite.Champ.Genre);
            lesChamps.Add(Capacite.Champ.Puissance);
            lesChamps.Add(Capacite.Champ.STAB);
            lesChamps.Add(Capacite.Champ.Precision);
            lesChamps.Add(Capacite.Champ.Description);
            this.lstCapacites.Champs = lesChamps;
            List<KeyValuePair<int, bool>> lesTris = new List<KeyValuePair<int, bool>>();
            lesTris.Add(new KeyValuePair<int, bool>(Capacite.Champ.Apprentissage, false));
            this.lstCapacites.Tris = lesTris;
            
            this.lstEvoTempsCapa.Pagination = false;
            this.lstEvoTempsCapa.Separations = false;
            this.lstEvoTempsCapa.ModePiece = XarypApp.ModePiece.Capacite;
            this.lstEvoTempsCapa.ChampsAffiches = true;
            this.lstEvoTempsCapa.ChampsModifiables = false;
            lesChamps = new List<int>();
            lesChamps.Add(Capacite.Champ.Apprentissage);
            lesChamps.Add(Capacite.Champ.Nom);
            lesChamps.Add(Capacite.Champ.Type);
            lesChamps.Add(Capacite.Champ.Genre);
            lesChamps.Add(Capacite.Champ.Puissance);
            lesChamps.Add(Capacite.Champ.STAB);
            lesChamps.Add(Capacite.Champ.Precision);
            lesChamps.Add(Capacite.Champ.Description);
            this.lstEvoTempsCapa.Champs = lesChamps;
            lesTris = new List<KeyValuePair<int, bool>>();
            lesTris.Add(new KeyValuePair<int, bool>(Capacite.Champ.Type, false));
            lesTris.Add(new KeyValuePair<int, bool>(Capacite.Champ.Puissance, true));
            this.lstEvoTempsCapa.Tris = lesTris;
        }

        private Pokemon _pokemon;
        public Pokemon Pokemon { get { return this._pokemon; } set { this._pokemon = value; this.afficherEnTete(); } }
        private bool _pokemonValide = true;

        private List<int> _listeIdSource = null;
        public List<int> ListeIdSource { set { this._listeIdSource = value; } }

        public void gameChanged()
        {
            //Supprimer la liste des id source
            this.ListeIdSource = null;

            //Mettre à jour les infos sur le poké, si possible
            Pokemon newPk = BDPkmn.OBTENIRINSTANCE().getFormeInfos(this.Pokemon.IdForme);
            this._pokemonValide = (newPk != null);
            if (newPk != null) { this.Pokemon = newPk; }
            else { this.afficherEnTete(); }
        }

        public Panel getMiniature()
        {
            if (!frmPokemon._formesOuvertes.Contains(this._pokemon.IdForme)) frmPokemon._formesOuvertes.Add(this._pokemon.IdForme);
            this.pnlMiniature.Tag = this;
            return this.pnlMiniature;
        }

        private static List<int> _formesOuvertes = new List<int>();
        public bool isUnique()
        {
            return (frmPokemon._formesOuvertes.Contains(this._pokemon.IdForme));
        }
        public override bool Equals(object obj)
        {
            if (obj.GetType().Equals(this.GetType()))
            {
                frmPokemon tmpFrm = obj as frmPokemon;
                return (this.Pokemon.IdForme == tmpFrm.Pokemon.IdForme);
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
            frmPokemon._formesOuvertes.Remove(this._pokemon.IdForme);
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
            this._ongletCharges.Add(3, false);
            this._ongletCharges.Add(4, false);

            //Actualiser la miniature
            this.imgMiniature.Image = this.Pokemon.ImageMiniBmp;
            this.lblMiniature1.Text = this.Pokemon.Nom;
            this.lblMiniature2.Text = this.Pokemon.NomForme.Replace(this.Pokemon.Nom, "").Replace("  ", " ").Trim();

            //Actualiser le cmpMini
            this.cmpPkMini.Pokemon = this.Pokemon;

            //Actualiser les pk suivant et pk précédent
            if (this._listeIdSource != null && this._listeIdSource.Count > 1)
            {
                this.lblPkPrecedent.Visible = true;
                this.lblPkSuivant.Visible = true;
                this.imgPkPrecedent.Visible = true;
                this.imgPkSuivant.Visible = true;
                int key = this._listeIdSource.IndexOf(this.Pokemon.IdForme);
                int idSuivant = this._listeIdSource[key == this._listeIdSource.Count - 1 ? 0 : key + 1];
                int idPrecedent = this._listeIdSource[key == 0 ? this._listeIdSource.Count - 1 : key - 1];
                Pokemon tmpPk = BDPkmn.OBTENIRINSTANCE().getFormeInfos(idSuivant);
                this.lblPkSuivant.Tag = tmpPk;
                this.imgPkSuivant.Tag = tmpPk;
                this.imgPkSuivant.Image = tmpPk.ImageMiniBmp;
                tmpPk = BDPkmn.OBTENIRINSTANCE().getFormeInfos(idPrecedent);
                this.lblPkPrecedent.Tag = tmpPk;
                this.imgPkPrecedent.Tag = tmpPk;
                this.imgPkPrecedent.Image = tmpPk.ImageMiniBmp;
            }
            else
            {
                this.lblPkPrecedent.Visible = false;
                this.lblPkSuivant.Visible = false;
                this.imgPkPrecedent.Visible = false;
                this.imgPkSuivant.Visible = false;
            }

            //Modifier le titre de la fenêtre
            this.Text = "Fiche détaillée de " + this.Pokemon.NomForme;

            this.afficherOnglet(this._currentOnglet);
        }

        private void afficherOnglet(int numOnglet)
        {
            if (this._pokemonValide)
            {
                if (this._ongletCharges[numOnglet])
                {
                    tbcPrincipal.SelectedIndex = numOnglet;
                }
                else
                {
                    if (numOnglet == 1) this.chargerOngletInformations();
                    if (numOnglet == 2) this.chargerOngletCapacites();
                    if (numOnglet == 3) this.chargerOngletStrategie();
                    if (numOnglet == 4) this.chargerOngletOutils();
                    if (numOnglet > 4) { /* modules */ }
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
        private List<Control> _controlesObjets = new List<Control>();
        private void chargerOngletInformations()
        {
            int idGeneration = XarypApp.getApp().SelectedGeneration;

            //Les informations de base
            this.imgForme.Image = this.Pokemon.ImageBmp;
            this.lblNomPk.Text = this.Pokemon.Nom;
            this.lblNomForme.Text = this.Pokemon.NomForme;
            this.lblNbrDex.Text = Outils.intToStr(this.Pokemon.IdNational, 3, "0");
            this.lblIdForme.Text = "(" + this.Pokemon.IdForme + ")";
            this.imgType1.Image = Outils.getBitmapFromString(BDPkmn.getStringFromIdType(this.Pokemon.Type1), ImagesMeta.ResourceManager);
            this.imgType2.Image = Outils.getBitmapFromString(BDPkmn.getStringFromIdType(this.Pokemon.Type2), ImagesMeta.ResourceManager);
            this.lblDenomination.Text = "Pokémon " + (this.Pokemon.Denomination.Equals("")?"???":this.Pokemon.Denomination);
            this.lblCouleur.Text = this.Pokemon.Couleur;
            this.lblPoidsTaille.Text = this.Pokemon.Poids + " kg / " + this.Pokemon.Taille + " m";

            //Répartition mâle femelle
            if (this.Pokemon.Genre > 1000 || idGeneration < 2)
            {
                this.lblGenrePrc.Text = "Asexué";
                this.lblGenreBarreF.BackColor = Color.White;
                this.lblGenreBarreF.Width = 100;
                this.lblGenreBarreM.Visible = false;
            }
            else
            {
                double prcRepart = this.Pokemon.Genre / 10.0;
                this.lblGenrePrc.Text = prcRepart.ToString() + " %";
                this.lblGenreBarreF.BackColor = Color.HotPink;
                this.lblGenreBarreF.Width = this.Pokemon.Genre / 10;
                this.lblGenreBarreM.Width = 100 - this.Pokemon.Genre / 10;
                this.lblGenreBarreM.Left = 296 - this.lblGenreBarreM.Width;
                this.lblGenreBarreM.Visible = true;
            }

            //Afficher les BS
            if (idGeneration < 2)
            {
                this.lblBSDfS.Visible = false;
                this.lblBSTDfS.Visible = false;
                this.lblEVDfS.Visible = false;
                this.lblBSAtS.Text = "Spécial";
                this.lblBSVit.Top = 130;
                this.lblBSTVit.Top = 127;
                this.lblEVVit.Top = 130;
            }
            else
            {
                this.lblBSDfS.Visible = true;
                this.lblBSTDfS.Visible = true;
                this.lblEVDfS.Visible = true;
                this.lblBSAtS.Text = "Attaque Spé.";
                this.lblBSVit.Top = 154;
                this.lblBSTVit.Top = 151;
                this.lblEVVit.Top = 154;
            }

            this.setBS(this.Pokemon.BsPV, this.lblBSTPV);
            this.setBS(this.Pokemon.BsAttaque, this.lblBSTAtt);
            this.setBS(this.Pokemon.BsDefense, this.lblBSTDef);
            this.setBS(this.Pokemon.BsAttSpe, this.lblBSTAtS);
            this.setBS(this.Pokemon.BsDefSpe, this.lblBSTDfS);
            this.setBS(this.Pokemon.BsVitesse, this.lblBSTVit);

            this.lblEVPV.Text = "+ " + this.Pokemon.EvPV + " en EV";
            this.lblEVAtt.Text = "+ " + this.Pokemon.EvAttaque + " en EV";
            this.lblEVDef.Text = "+ " + this.Pokemon.EvDefense + " en EV";
            this.lblEVAtS.Text = "+ " + this.Pokemon.EvAttSpe + " en EV";
            this.lblEVDfS.Text = "+ " + this.Pokemon.EvDefSpe + " en EV";
            this.lblEVVit.Text = "+ " + this.Pokemon.EvVitesse + " en EV";

            this.lblEVPV.Visible = (this.Pokemon.EvPV > 0);
            this.lblEVAtt.Visible = (this.Pokemon.EvAttaque > 0);
            this.lblEVDef.Visible = (this.Pokemon.EvDefense > 0);
            this.lblEVAtS.Visible = (this.Pokemon.EvAttSpe > 0);
            this.lblEVDfS.Visible = (this.Pokemon.EvDefSpe > 0);
            this.lblEVVit.Visible = (this.Pokemon.EvVitesse > 0);

            //Afficher les Talents
            this.tbcTalents.TabPages.Clear();

            //Définir si les talents doivent être affichés
            Boolean peutTalent = (XarypApp.getApp().SelectedSerieJeu != 17 && XarypApp.getApp().SelectedGeneration>1);

            if (this.Pokemon.Talent1 != null && peutTalent)
            {
                this.tbcTalents.TabPages.Add(tabTalent1);
                this.cmpTalent1.Talent = this.Pokemon.Talent1;
            }

            if (this.Pokemon.Talent2 != null && peutTalent)
            {
                this.tbcTalents.TabPages.Add(tabTalent2);
                this.cmpTalent2.Talent = this.Pokemon.Talent2;
            }

            if (this.Pokemon.TalentC != null && peutTalent)
            {
                this.tbcTalents.TabPages.Add(tabTalentC);
                this.cmpTalentC.Talent = this.Pokemon.TalentC;
            }

            if (this.Pokemon.TalentI != null && peutTalent)
            {
                this.tbcTalents.TabPages.Add(tabTalentI);
                this.cmpTalentI.Talent = this.Pokemon.TalentI;
            }

            //Afficher les sensibilités
            this.majSensibilites(this.Pokemon.Talent1);

            //Reset les objets affichés
            foreach (Control itControl in this._controlesObjets)
            {
                itControl.Dispose();
            }
            this._controlesObjets.Clear();

            //Afficher la carte et la localisation
            SerieJeu infosSerie = BDPkmn.OBTENIRINSTANCE().getSerieJeu();
            if (infosSerie.CarteOK)
            {
                this.imgCarte.Visible = true;
                this.imgCarte.Image = Outils.getBitmapFromString(infosSerie.getZoneImg(1), ImagesMaps.ResourceManager);

                List<Localisation> tmpLocs = BDPkmn.OBTENIRINSTANCE().getLocalisationsPokemon(this.Pokemon.IdForme);
                List<int> tmpIdObjets = new List<int>();
                int locCeJeu = 0;
                int locAutreJeu = 0;
                int idAutreJeu = 0;
                bool talentCachePossible = false;
                List<String> lieuxPresence = new List<String>();
                foreach (Localisation itInfoLoc in tmpLocs)
                {
                    if (itInfoLoc.IdJeuExclusif == 0 || itInfoLoc.IdJeuExclusif == XarypApp.getApp().SelectedJeu.id)
                    {
                        locCeJeu++;
                        if (!lieuxPresence.Contains(itInfoLoc.NomLieu)) lieuxPresence.Add(itInfoLoc.NomLieu);
                        if (itInfoLoc.TalentCache) talentCachePossible = true;
                        if (itInfoLoc.IdObjet != 0 && !tmpIdObjets.Contains(itInfoLoc.IdObjet)) tmpIdObjets.Add(itInfoLoc.IdObjet);
                    }
                    else
                    {
                        locAutreJeu++;
                        if (locAutreJeu == 1)
                        {
                            idAutreJeu = itInfoLoc.IdJeuExclusif;
                        }
                    }
                }

                if (locCeJeu == 0)
                {
                    this.btnLocaliser.Enabled = false;
                    this.imgCarte.Enabled = false;
                    this.lblLoc2.Visible = false;
                    this.lblLoc3.Visible = false;
                    this.lblLoc1.Text = "Ce Pokémon n'est pas présent à l'état sauvage dans le jeu sélectionné (par contre, une sous-évolution, évolution ou une autre forme peuvent être présents)";
                    if (locAutreJeu > 0)
                    {
                        this.lblLoc2.Visible = true;
                        this.lblLoc2.Text = "Ce Pokémon est disponible dans le jeu complémentaire " + BDPkmn.OBTENIRINSTANCE().getJeu(idAutreJeu).nom;
                    }
                }
                else
                {
                    this.btnLocaliser.Enabled = true;
                    this.imgCarte.Enabled = true;
                    this.lblLoc2.Visible = true;
                    this.lblLoc1.Text = "Présence : " + String.Join(", ", lieuxPresence.ToArray());
                    this.lblLoc2.Text = "Talent caché " + (talentCachePossible ? "possible à capturer" : "impossible à capturer dans ce jeu");
                    this.lblLoc3.Visible = (tmpIdObjets.Count > 0);

                    //Afficher les objets
                    int left = 163;
                    foreach(int itObjet in tmpIdObjets)
                    {
                        Objet tmpObj = BDPkmn.OBTENIRINSTANCE().getObjetInfos(itObjet);
                        cmpObjetLigne tmpObjAff = new cmpObjetLigne();
                        List<int> tmpLst = new List<int>();
                        tmpLst.Add(Objet.Champ.Nom);
                        tmpObjAff.setChamps(tmpLst);
                        tmpObjAff.Objet = tmpObj;
                        tmpObjAff.Left = left;
                        tmpObjAff.Top = 86;
                        tmpObjAff.Parent = grpLocalisation;
                        this._controlesObjets.Add(tmpObjAff);

                        left += 190;
                    }
                }
            }
            else
            {
                this.imgCarte.Visible = false;
                this.btnLocaliser.Enabled = false;
                this.lblLoc2.Visible = false;
                this.lblLoc3.Visible = false;
                this.lblLoc1.Text = "Les localisations pour cette série de jeux ne sont pas disponibles";
            }

            //Déterminer si le Poké peut se reproduire
            Boolean peutOeuf = (this.Pokemon.GroupesOeuf.Count > 0 && XarypApp.getApp().SelectedSerieJeu > 2 && XarypApp.getApp().SelectedSerieJeu != 17);

            //Groupe d'oeuf et pas avant éclosion
            if (peutOeuf)
            {
                this.lblReproduction.Text = "Groupes d'oeuf : " + String.Join(" et ", this.Pokemon.GroupesOeuf) + " (Les oeufs de ce Pokémon nécessiteront " + this.Pokemon.PasAvantEclosion + " pas pour éclore)";
            }
            else
            {
                this.lblReproduction.Text = "Ce Pokémon ne peut pas se reproduire !";
            }

            foreach(Control itControl in this._controlesEvol)
            {
                itControl.Dispose();
            }
            this._controlesEvol.Clear();

            //Poké qui sortent de l'oeuf
            if (peutOeuf)
            {
                //Aller chercher les Sorties d'oeuf
                List<Evolution> lesOeufs = BDPkmn.OBTENIRINSTANCE().getEvolutions(this.Pokemon.IdForme, true, Evolution.TypeEvolution.Reproduction);

                //Placer le bébé du haut
                int maxHeight = 0;
                int firstTop = 35;
                cmpEvolution tmpCmp = new cmpEvolution();
                tmpCmp.setEvolution(lesOeufs[0]);
                maxHeight += tmpCmp.Height;
                tmpCmp.Parent = this.pnlFamille;
                tmpCmp.Top = firstTop;
                tmpCmp.Left = 30;
                this._controlesEvol.Add(tmpCmp);

                //Placer le bébé du bas
                if (lesOeufs.Count > 1)
                {
                    tmpCmp = new cmpEvolution();
                    tmpCmp.setEvolution(lesOeufs[1]);
                    tmpCmp.Parent = this.pnlFamille;
                    tmpCmp.Top = firstTop + maxHeight;
                    maxHeight += tmpCmp.Height;
                    tmpCmp.Left = 30;
                    this._controlesEvol.Add(tmpCmp);
                }

                //Placer l'oeuf
                PictureBox tmpImg = new PictureBox();
                tmpImg.Image = ImagesFormes.__0000_oeuf_small;
                tmpImg.Left = 1;
                tmpImg.Top = (maxHeight / 2) - 17 + firstTop;
                tmpImg.Parent = this.pnlFamille;
                this._controlesEvol.Add(tmpImg);

                //Placer la séparation
                this.lblTraitFamille.Top = maxHeight + firstTop + 10;
            }

            //Famille !!

            //Aller cherche le poké de niveau 0
            int idStade0 = this.Pokemon.IdForme;
            List<Evolution> tmpEvols = BDPkmn.OBTENIRINSTANCE().getEvolutions(idStade0, false, Evolution.TypeEvolution.Evolution);
            while(tmpEvols.Count > 0)
            {
                idStade0 = tmpEvols[0].IdBase;
                tmpEvols = BDPkmn.OBTENIRINSTANCE().getEvolutions(idStade0, false, Evolution.TypeEvolution.Evolution);
            }

            int tailleTotale = 0;
            int topEnCours = this.lblTraitFamille.Top + 12;
            List<Evolution> lesEvols = BDPkmn.OBTENIRINSTANCE().getEvolutions(idStade0, true, Evolution.TypeEvolution.Evolution);
            foreach (Evolution itEvol in lesEvols)
            {
                tailleTotale += this.placerEvolutions(itEvol, 0, topEnCours + tailleTotale, true);
            }

            if (lesEvols.Count > 0)
            {
                cmpPokemonMini tmpCmpPk = new cmpPokemonMini();
                tmpCmpPk.Pokemon = BDPkmn.OBTENIRINSTANCE().getFormeInfos(idStade0);
                tailleTotale = (tailleTotale < tmpCmpPk.Height ? tmpCmpPk.Height : tailleTotale);
                tmpCmpPk.Top = topEnCours + (tailleTotale / 2) - (tmpCmpPk.Height / 2);
                tmpCmpPk.Left = 1;
                tmpCmpPk.Parent = this.pnlFamille;
                this._controlesEvol.Add(tmpCmpPk);
            }
            this.lblTraitFamille2.Visible = (lesEvols.Count > 0);

            this.lblTraitFamille2.Top = topEnCours + tailleTotale + 10;

            //Les formes
            tailleTotale = 0;
            topEnCours = this.lblTraitFamille2.Top + 12;
            lesEvols = BDPkmn.OBTENIRINSTANCE().getEvolutions(this.Pokemon.IdForme, true, Evolution.TypeEvolution.ChangementForme);
            foreach (Evolution itEvol in lesEvols)
            {
                tailleTotale += this.placerEvolutions(itEvol, 0, topEnCours + tailleTotale, false);
            }

            if (lesEvols.Count > 0)
            {
                cmpPokemonMini tmpCmpPk = new cmpPokemonMini();
                tmpCmpPk.Pokemon = this.Pokemon;
                tailleTotale = (tailleTotale < tmpCmpPk.Height ? tmpCmpPk.Height : tailleTotale);
                tmpCmpPk.Top = topEnCours + (tailleTotale / 2) - (tmpCmpPk.Height / 2);
                tmpCmpPk.Left = 1;
                tmpCmpPk.Parent = this.pnlFamille;
                this._controlesEvol.Add(tmpCmpPk);
            }
            this.lblTraitFamille2.Visible = (lesEvols.Count > 0);

            //Fin préparation
            this._ongletCharges[1] = true;
            this.tbcPrincipal.SelectedIndex = 1;
        }

        private void chargerOngletCapacites()
        {
            List<Capacite> lesCapas = BDPkmn.OBTENIRINSTANCE().getCapacitesForForme(this.Pokemon, this.txtFiltreCapa.Text);
            this.lstCapacites.setDirectlyCapas(lesCapas);

            this._ongletCharges[2] = true;
            this.tbcPrincipal.SelectedIndex = 2;
        }

        private Dictionary<int, int> _sesFaiblesses = new Dictionary<int, int>();
        private List<Control> _controlesStrat = new List<Control>();
        private void chargerOngletStrategie()
        {
            //Enlever les controles strats
            foreach(Control it in this._controlesStrat)
            {
                it.Dispose();
            }
            this._controlesStrat.Clear();

            //Charger les types à droite
            lsbFaiblesses.Items.Clear();
            lsbFaiblesses.Items.Add("Aléatoire");
            lsbFaiblesses.SetItemChecked(0, true);
            this._sesFaiblesses.Clear();
            for (int it = 1; it <= 18; it++)
            {
                double tmpSens = BDPkmn.OBTENIRINSTANCE().applySensibility(it,this.Pokemon.Type1);
                if (this.Pokemon.Type2 != 0) tmpSens *= BDPkmn.OBTENIRINSTANCE().applySensibility(it, this.Pokemon.Type2);
                if (tmpSens > 1)
                {
                    lsbFaiblesses.Items.Add(BDPkmn.OBTENIRINSTANCE().getNomType(it));
                    this._sesFaiblesses.Add(lsbFaiblesses.Items.Count - 1, it);
                }
            }

            //Aller chercher les lignées
            List<Lignee> lesLignees = BDTiers.OBTENIRINSTANCE().getLignees();

            //Réorganiser les lignées par écoles
            Dictionary<String,List<Lignee>> tmpDico = new Dictionary<string, List<Lignee>>();
            foreach(Lignee itLignee in lesLignees)
            {
                if (!tmpDico.Keys.Contains(itLignee.Ecole)) tmpDico.Add(itLignee.Ecole, new List<Lignee>());
                tmpDico[itLignee.Ecole].Add(itLignee);
            }

            int topEnCours = 7;
            //Pour chaque école
            foreach(String itEcole in tmpDico.Keys)
            {
                lesLignees = tmpDico[itEcole];

                //Créer le label principal
                Label tmpLabel = new Label();
                tmpLabel.BackColor = System.Drawing.SystemColors.ActiveBorder;
                tmpLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                tmpLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                tmpLabel.Size = new System.Drawing.Size(799, 23);
                tmpLabel.Text = itEcole;
                tmpLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
                tmpLabel.Left = 7;
                tmpLabel.Top = topEnCours;
                tmpLabel.Parent = tabStrat;
                this._controlesStrat.Add(tmpLabel);

                //Créer le groupbox principal
                GroupBox grpLignee = new GroupBox();
                grpLignee.Text = "";
                grpLignee.Left = 7;
                grpLignee.Top = topEnCours + 12;
                grpLignee.Width = 799;
                grpLignee.Height = 11 + 88 * lesLignees.Count;
                grpLignee.Parent = tabStrat;
                grpLignee.SendToBack();
                this._controlesStrat.Add(grpLignee);

                int ligneeTop = 18;
                //Pour chaque lignée
                foreach(Lignee itLignee in lesLignees)
                {
                    //Le trait de séparation
                    if (ligneeTop != 18)
                    {
                        tmpLabel = new Label();
                        tmpLabel.Text = "";
                        tmpLabel.AutoSize = false;
                        tmpLabel.BackColor = SystemColors.ButtonShadow;
                        tmpLabel.Left = 7;
                        tmpLabel.Top = ligneeTop - 7;
                        tmpLabel.Size = new Size(786, 2);
                        tmpLabel.Parent = grpLignee;
                    }

                    //Le libellé de la Lignée
                    tmpLabel = new Label();
                    tmpLabel.AutoSize = true;
                    tmpLabel.Font = new System.Drawing.Font("MS Reference Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    tmpLabel.Left = 7;
                    tmpLabel.Top = ligneeTop + 2;
                    tmpLabel.Text = itLignee.Nom;
                    tmpLabel.Parent = grpLignee;

                    //Libellé alliés possibles
                    tmpLabel = new Label();
                    tmpLabel.AutoSize = true;
                    tmpLabel.Left = 13;
                    tmpLabel.Top = ligneeTop + 31;
                    tmpLabel.Text = "Alliés possibles :";
                    tmpLabel.Parent = grpLignee;

                    //Les 3 Pokémon
                    List<cmpPokemonMini> lesPokeLignee = new List<cmpPokemonMini>();
                    int leftEnCours = 0;
                    for(leftEnCours = 99;leftEnCours < 566;leftEnCours += 233)
                    {
                        cmpPokemonMini tmpCmp = new cmpPokemonMini();
                        tmpCmp.Left = leftEnCours;
                        tmpCmp.Top = ligneeTop + 28;
                        tmpCmp.Width = 227;
                        tmpCmp.Height = 45;
                        tmpCmp.Pokemon = null;
                        tmpCmp.Parent = grpLignee;
                        tmpCmp.Cliquable = false;
                        lesPokeLignee.Add(tmpCmp);
                    }

                    //Le libellé de rang
                    Tier leTier = this.Pokemon.getTiersByLignee(itLignee);
                    tmpLabel = new Label();
                    tmpLabel.AutoSize = true;
                    tmpLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    tmpLabel.ForeColor = (leTier != null ? (leTier.Jouable ? Color.Green : Color.Red) : Color.Gray);
                    tmpLabel.Text = (leTier != null ? leTier.Nom : "Inconnu");
                    tmpLabel.Left = 175;
                    tmpLabel.Top = ligneeTop + 3;
                    tmpLabel.Parent = grpLignee;

                    //Les labels de Tiers
                    List<Tier> lesTiers = BDTiers.OBTENIRINSTANCE().getTiersByLignee(itLignee, true);
                    leftEnCours = 292;
                    foreach(Tier itTier in lesTiers)
                    {
                        tmpLabel = new Label();
                        if (leTier != null)
                        {
                            if (itLignee.Progressive) tmpLabel.BackColor = (leTier.Ordre >= itTier.Ordre ? Color.Green : Color.Red);
                            if (!itLignee.Progressive) tmpLabel.BackColor = (leTier.Ordre == itTier.Ordre ? Color.Green : Color.Gray);
                        }
                        else
                        {
                            tmpLabel.BackColor = Color.Red;
                        }
                        tmpLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                        tmpLabel.ForeColor = System.Drawing.SystemColors.Control;
                        tmpLabel.Left = leftEnCours;
                        tmpLabel.Top = ligneeTop;
                        tmpLabel.AutoSize = false;
                        tmpLabel.Size = new System.Drawing.Size(40, 18);
                        tmpLabel.Text = itTier.Sigle;
                        tmpLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
                        tmpLabel.Parent = grpLignee;

                        leftEnCours += 40;
                    }

                    //Le bouton recalculer
                    Button tmpBtn = new Button();
                    tmpBtn.Left = 10;
                    tmpBtn.Top = ligneeTop + 50;
                    tmpBtn.Size = new System.Drawing.Size(83, 23);
                    Dictionary<Lignee, List<cmpPokemonMini>> tmpDico2 = new Dictionary<Lignee, List<cmpPokemonMini>>();
                    tmpDico2.Add(itLignee, lesPokeLignee);
                    tmpBtn.Tag = tmpDico2;
                    tmpBtn.Text = "Recalculer";
                    tmpBtn.Enabled = (leTier != null && leTier.Jouable);
                    tmpBtn.Click += new System.EventHandler(this.btnCalcAllies_Click);
                    tmpBtn.Parent = grpLignee;
                    this.btnCalcAllies_Click(tmpBtn, null);

                    ligneeTop += 87;
                }

                topEnCours += 25 + grpLignee.Height;
            }

            this._ongletCharges[3] = true;
            this.tbcPrincipal.SelectedIndex = 3;
        }

        private Dictionary<int, cmpCapaciteLigne> _controlesTypes = new Dictionary<int, cmpCapaciteLigne>();
        private Dictionary<int, PictureBox> _controlesImgTypes = new Dictionary<int, PictureBox>();
        private void chargerOngletOutils()
        {
            int idGeneration = XarypApp.getApp().SelectedGeneration;

            //Onglet calculateur IV/EV/Stat
            this.cmbNature.Items.Clear();
            this.cmbNature.Items.AddRange(Nature.getAllNatures().ToArray());
            this.cmbNature.SelectedIndex = 0;

            this.cmpIVEV1.gameChanged();

            //Onglet couverture
            int top = 44;
            int left = 85;
            //Parcourir les types
            for(int itType = 1; itType<19; itType++)
            {
                //Effacer l'ancien si existant
                if (this._controlesTypes.ContainsKey(itType))
                {
                    this._controlesTypes[itType].Dispose();
                    this._controlesTypes.Remove(itType);
                    this._controlesImgTypes[itType].Dispose();
                    this._controlesImgTypes.Remove(itType);
                }

                //Sauter suivant la génération
                if (idGeneration < 2 && itType == 1) continue;
                if (idGeneration < 2 && itType == 17) continue;
                if (idGeneration < 6 && itType == 6) continue;

                //L'image du type
                PictureBox tmpImg = new PictureBox();
                tmpImg.SizeMode = PictureBoxSizeMode.StretchImage;
                tmpImg.Width = 50;
                tmpImg.Height = 24;
                tmpImg.Top = top;
                tmpImg.Left = left;
                tmpImg.Image = Outils.getBitmapFromString(BDPkmn.getStringFromIdType(itType), ImagesMeta.ResourceManager);
                tmpImg.Parent = this.tbpCouvOff;
                this._controlesImgTypes.Add(itType, tmpImg);

                //La capacité associée
                cmpCapaciteLigne tmpCmp = new cmpCapaciteLigne();
                tmpCmp.Capacite = null;
                tmpCmp.Cliquable = false;
                tmpCmp.Width = 362;
                tmpCmp.Top = top - 1;
                tmpCmp.Left = left + 51;
                tmpCmp.Parent = this.tbpCouvOff;
                this._controlesTypes.Add(itType, tmpCmp);

                //Iteration
                top += 25;
                if (top > 244) top = 44;
                if (top == 44) left += 418;
            }

            //Onglet Evolution dans le temps
            bool affichageEvoTemps = false;
            int idSerie = XarypApp.getApp().SelectedSerieJeu;
            int idSerieDepuis = idSerie - 1;
            Pokemon lePokeAvant = BDPkmn.OBTENIRINSTANCE().getFormeInfos(this.Pokemon.IdForme, idSerieDepuis);
            while (lePokeAvant == null && idSerieDepuis > 0)
            {
                idSerieDepuis--;
                lePokeAvant = BDPkmn.OBTENIRINSTANCE().getFormeInfos(this.Pokemon.IdForme, idSerieDepuis);
            }
            if (idSerieDepuis != 0)
            {
                this.lblEvoTempsTitre.Text = "Evolution par rapport à " + BDPkmn.OBTENIRINSTANCE().getSerieJeu(idSerieDepuis).Nom;
                this.fillEvoTempsCapas(idSerie, idSerieDepuis);
                affichageEvoTemps = true;
            }
            else
            {
                this.lblEvoTempsTitre.Text = "Forme inexistante dans un jeu précédent";
            }
            this.grpEvoTempsCapas.Visible = affichageEvoTemps;

            //Onglet Compteurs de PP
            List<Capacite> lesCapa = BDPkmn.OBTENIRINSTANCE().getCapacitesForForme(this.Pokemon);
            this.lstPPEggMove.Items.Clear();
            foreach(Capacite itCapa in lesCapa)
            {
                if (itCapa.DataApprentissage.Contains("EggMove")) this.lstPPEggMove.Items.Add(itCapa);
            }

            this._ongletCharges[4] = true;
            this.tbcPrincipal.SelectedIndex = 4;
        }

        private void fillEvoTempsCapas(int idSerieCible,int idSerieDepuis)
        {
            List<Capacite> lesCapas = BDPkmn.OBTENIRINSTANCE().getCapacitesForForme(idSerieCible, this.Pokemon);
            List<Capacite> capasPlus = new List<Capacite>();
            List<Capacite> lesCapasAnciennes = BDPkmn.OBTENIRINSTANCE().getCapacitesForForme(idSerieDepuis,this.Pokemon);
            List<int> idsCapaDepuis = new List<int>();

            foreach(Capacite itCapa in lesCapasAnciennes)
            {
                if (!idsCapaDepuis.Contains(itCapa.Id)) idsCapaDepuis.Add(itCapa.Id);
            }

            foreach(Capacite itCapa in lesCapas)
            {
                if (!idsCapaDepuis.Contains(itCapa.Id)) capasPlus.Add(itCapa);
            }

            this.lstEvoTempsCapa.setDirectlyCapas(capasPlus);

        }

        #region méthodes sup

        private void setBS(int bs, Label leLabel)
        {

            leLabel.Text = bs.ToString();
            if (bs > 160) bs = 160;
            if (bs < 30) bs = 30;
            leLabel.Size = new Size(bs, 18);
            if (bs > 49) leLabel.BackColor = Color.Orange;
            if (bs > 99) leLabel.BackColor = Color.Green;
            if (bs < 50) leLabel.BackColor = Color.Red;
        }

        private int placerEvolutions(Evolution uneEvolution,int stade,int top, bool recursif)
        {
            int tailleTotale = 0;

            if (recursif)
            {
                List<Evolution> lesEvols = BDPkmn.OBTENIRINSTANCE().getEvolutions(uneEvolution.IdCible, true, Evolution.TypeEvolution.Evolution);
                foreach (Evolution itEvol in lesEvols)
                {
                    tailleTotale += this.placerEvolutions(itEvol, stade + 1, top + tailleTotale, recursif);
                }
            }
            cmpEvolution tmpCmp = new cmpEvolution();
            tmpCmp.setEvolution(uneEvolution);
            tmpCmp.Parent = this.pnlFamille;
            tailleTotale = (tailleTotale < tmpCmp.Height ? tmpCmp.Height : tailleTotale);
            tmpCmp.Left = 390 * stade + 221;
            tmpCmp.Top = top + (tailleTotale / 2) - (tmpCmp.Height / 2);
            this._controlesEvol.Add(tmpCmp);

            return tailleTotale;
        }

        private void majSensibilites(Talent unTalent)
        {
            int idGeneration = XarypApp.getApp().SelectedGeneration;

            //Annuler le talent si Let's GO
            if (XarypApp.getApp().SelectedSerieJeu == 17) unTalent = null;

            this.lblInfoSens.Text = "Ces sensibilités ne prennent pas en compte les talents";
            if (unTalent != null) this.lblInfoSens.Text = "Ces sensibilités prennent en compte le talent " + unTalent.Nom;

            foreach (Control it in this._controlesSens)
            {
                it.Dispose();
            }
            this._controlesSens.Clear();

            List<int> types = new List<int>();
            for (int it = 1; it < 19; it++)
            {
                bool itsOK = true;
                if (it == 6 && idGeneration < 6) itsOK = false;
                if (it == 1 && idGeneration < 2) itsOK = false;
                if (it == 17 && idGeneration < 2) itsOK = false;
                if (itsOK) types.Add(it);
            }

            int currentX = -68;
            int currentY = 35;
            foreach (int itType in types)
            {
                //On passe au suivant
                currentX += 73;
                if (currentX + 73 > this.grpSensibilites.Width)
                {
                    currentX = 5;
                    currentY += 25;
                }

                //L'image
                PictureBox tmpImg = new PictureBox();
                tmpImg.Size = new Size(32, 14);
                tmpImg.Location = new Point(currentX, currentY);
                tmpImg.Image = Outils.getBitmapFromString(BDPkmn.getStringFromIdType(itType), ImagesMeta.ResourceManager);
                tmpImg.Parent = this.grpSensibilites;
                this._controlesSens.Add(tmpImg);

                //Le texte
                double resultSens = BDPkmn.OBTENIRINSTANCE().applySensibility(itType, this.Pokemon.Type1);
                resultSens = resultSens * BDPkmn.OBTENIRINSTANCE().applySensibility(itType, this.Pokemon.Type2);
                resultSens = BDPkmn.OBTENIRINSTANCE().applySensibilityTalent(itType, unTalent, resultSens);
                Label tmpLbl = new Label();
                tmpLbl.AutoSize = true;
                tmpLbl.Location = new Point(currentX + 38, currentY);
                if (resultSens == 0)
                {
                    tmpLbl.Text = "x0";
                    tmpLbl.BackColor = Color.Black;
                    tmpLbl.ForeColor = Color.White;
                }
                if (resultSens == 0.25)
                {
                    tmpLbl.Text = "x1/4";
                    tmpLbl.BackColor = Color.Green;
                    tmpLbl.ForeColor = Color.Black;
                }
                if (resultSens == 0.5)
                {
                    tmpLbl.Text = "x1/2";
                    tmpLbl.BackColor = Color.Cyan;
                    tmpLbl.ForeColor = Color.Black;
                }
                if (resultSens == 1)
                {
                    tmpLbl.Text = "x1";
                    tmpLbl.BackColor = Color.Transparent;
                    tmpLbl.ForeColor = Color.Black;
                }
                if (resultSens == 2)
                {
                    tmpLbl.Text = "x2";
                    tmpLbl.BackColor = Color.Orange;
                    tmpLbl.ForeColor = Color.Black;
                }
                if (resultSens == 4)
                {
                    tmpLbl.Text = "x4";
                    tmpLbl.BackColor = Color.Red;
                    tmpLbl.ForeColor = Color.White;
                }
                tmpLbl.Parent = this.grpSensibilites;
                this._controlesSens.Add(tmpLbl);
            }
        }

        #endregion

        #region réactions

        private void tbcTalents_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tbcTalents.SelectedIndex != -1)
            {
                String idTalent = tbcTalents.SelectedTab.Tag.ToString();

                if (idTalent.Equals("1")) this.majSensibilites(this.Pokemon.Talent1);
                if (idTalent.Equals("2")) this.majSensibilites(this.Pokemon.Talent2);
                if (idTalent.Equals("C")) this.majSensibilites(this.Pokemon.TalentC);
                if (idTalent.Equals("I")) this.majSensibilites(this.Pokemon.TalentI);
            }
            else
            {
                this.majSensibilites(null);
            }
        }

        private void btnPkSuivantPrecedent_Click(object sender, EventArgs e)
        {
            Pokemon tmpPk = ((sender as Control).Tag) as Pokemon;
            this.Pokemon = tmpPk;
        }
        private void btnLocaliser_Click(object sender, EventArgs e)
        {
            frmCartographie tmpForm = new frmCartographie();
            tmpForm = XarypApp.getApp().fenetre.ajouterFenetre(tmpForm) as frmCartographie;
            tmpForm.setSelectedPkGauche(this.Pokemon);
        }

        private void btnCalcAllies_Click(object sender, EventArgs e)
        {
            Control tmpCtn = sender as Control;
            if (tmpCtn.Enabled && tmpCtn.Tag != null)
            {
                Dictionary<Lignee, List<cmpPokemonMini>> leTag = tmpCtn.Tag as Dictionary<Lignee, List<cmpPokemonMini>>;
                Lignee laLignee = leTag.Keys.First();
                List<cmpPokemonMini> lesCmpPoke = leTag[laLignee];

                //On va chercher les Pokémon qui sont dans le même tiers
                List<int> formes = BDTiers.OBTENIRINSTANCE().getFormesByTier(this.Pokemon.getTiersByLignee(laLignee),this.chkOptCalcAllie3.Checked,false);

                //Vérification sur les faiblesses
                if (chkOptCalcAllie1.Checked)
                {
                    if (this._sesFaiblesses.Count > 0)
                    {
                        pcPkResistance tmpPc = new pcPkResistance();
                        List<int> checkedFaiblesses = new List<int>();
                        if (lsbFaiblesses.CheckedIndices.Contains(0))
                        {
                            int idFaiblesse = _seed.Next(this._sesFaiblesses.Count);
                            checkedFaiblesses.Add(this._sesFaiblesses[idFaiblesse + 1]);
                        }
                        foreach (int itIndice in lsbFaiblesses.CheckedIndices)
                        {
                            if (itIndice != 0) checkedFaiblesses.Add(this._sesFaiblesses[itIndice]);
                        }

                        foreach(int itType in checkedFaiblesses)
                        {
                            String laSave = itType.ToString() + ":1:0";
                            tmpPc.loadFromString(laSave, XarypApp.getApp().version);
                            formes = tmpPc.applySql(formes);
                        }

                    }
                }

                //Vérification sur les BS
                String conditionBS = "";
                if (chkOptCalcAllie2.Checked)
                {
                    int totalBS = this.Pokemon.BsPV + this.Pokemon.BsAttaque + this.Pokemon.BsDefense + this.Pokemon.BsAttSpe + this.Pokemon.BsDefSpe + this.Pokemon.BsVitesse;
                    conditionBS = "(t.bsPV + t.bsAttaque + t.bsDefense + t.bsAttSpe + t.bsDefSpe + t.bsVitesse) > (" + totalBS.ToString() + " - 51)";
                    formes = BDPkmn.OBTENIRINSTANCE().getPokemonsSearch3(formes, conditionBS, BDPkmn.tables.BS);
                }

                //On en choisit 3 au hasard
                lesCmpPoke[0].Pokemon = null;lesCmpPoke[0].Cliquable = false;
                lesCmpPoke[1].Pokemon = null;lesCmpPoke[1].Cliquable = false;
                lesCmpPoke[2].Pokemon = null;lesCmpPoke[2].Cliquable = false;

                if (formes.Count > 0)
                {
                    int id1 = _seed.Next(formes.Count);
                    lesCmpPoke[0].Pokemon = BDPkmn.OBTENIRINSTANCE().getFormeInfos(formes[id1]);
                    lesCmpPoke[0].Cliquable = true;

                    if (formes.Count > 1)
                    {
                        int id2 = _seed.Next(formes.Count);
                        while (id1 == id2) id2 = _seed.Next(formes.Count);
                        lesCmpPoke[1].Pokemon = BDPkmn.OBTENIRINSTANCE().getFormeInfos(formes[id2]);
                        lesCmpPoke[1].Cliquable = true;

                        if (formes.Count > 2)
                        {
                            int id3 = _seed.Next(formes.Count);
                            while (id3 == id1 || id3 == id2) id3 = _seed.Next(formes.Count);
                            lesCmpPoke[2].Pokemon = BDPkmn.OBTENIRINSTANCE().getFormeInfos(formes[id3]);
                            lesCmpPoke[2].Cliquable = true;
                        }
                    }

                }
            }
        }
        
        private void chkOptCalcAllie1_CheckedChanged(object sender, EventArgs e)
        {
            this.lsbFaiblesses.Enabled = this.chkOptCalcAllie1.Checked;
        }

        private void lsbFaiblesses_SelectedValueChanged(object sender, EventArgs e)
        {
            CheckedListBox tmpLSB = sender as CheckedListBox;
            if (tmpLSB.SelectedIndex == 0)
            {
                if (tmpLSB.CheckedIndices.Contains(0))
                {
                    foreach (int itIndice in tmpLSB.CheckedIndices)
                    {
                        if (itIndice != 0) tmpLSB.SetItemChecked(itIndice, false);
                    }
                }
            }
            else
            {
                if (tmpLSB.CheckedIndices.Contains(0))
                {
                    tmpLSB.SetItemChecked(0, false);
                }
            }
        }

        #endregion

        private void btnFiltreCapa_Click(object sender, EventArgs e)
        {
            this.chargerOngletCapacites();
        }

        private void txtFiltreCapa_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.btnFiltreCapa_Click(btnFiltreCapa, null);
            }
        }

        private void btnCouverture_Click(object sender, EventArgs e)
        {
            int selGenre = 1;
            if (rdoGenreCouvertureSpe.Checked) selGenre = 2;
            List<Capacite> lesAttaques = BDPkmn.OBTENIRINSTANCE().getCapacitesForForme(this.Pokemon);

            for (int itType = 1; itType < 19; itType++)
            {
                int idGeneration = XarypApp.getApp().SelectedGeneration;

                //Sauter suivant la génération
                if (idGeneration < 2 && itType == 1) continue;
                if (idGeneration < 2 && itType == 17) continue;
                if (idGeneration < 6 && itType == 6) continue;

                Capacite trouve = null;
                double maxPuissanceTrouve = 0;
                foreach (Capacite itCapa in lesAttaques)
                {
                    bool itsOK = true;
                    //On exclu suivant la liste de l'utilisateur
                    foreach (Capacite itCapa2 in lstCouverture.Items)
                    {
                        if (itCapa.Id == itCapa2.Id)
                        {
                            itsOK = false;
                            break;
                        }
                    }
                    if (!itsOK) continue;
                    if (itCapa.Genre == selGenre)
                    {
                        double puissance = itCapa.Puissance;
                        if (itCapa.Type == this.Pokemon.Type1 || itCapa.Type == this.Pokemon.Type2)
                        {
                            puissance = puissance * 1.5;
                        }
                        puissance = puissance * BDPkmn.OBTENIRINSTANCE().applySensibility(itCapa.Type, itType);
                        if (puissance > maxPuissanceTrouve)
                        {
                            trouve = itCapa;
                            maxPuissanceTrouve = puissance;
                        }
                    }
                }
                cmpCapaciteLigne capaEnCours = this._controlesTypes[itType];
                capaEnCours.Capacite = trouve;
                capaEnCours.Cliquable = (trouve != null);
            }
        }

        private void btnLstCouverture_Click(object sender, EventArgs e)
        {
            lstCouverture.Items.Clear();
        }

        private void lstCouverture_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(Capacite)))
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;
        }

        private void lstCouverture_DragDrop(object sender, DragEventArgs e)
        {
            Capacite tmpCapacite = (e.Data.GetData(typeof(Capacite)) as Capacite);

            //Ajouter l'attaque
            bool itsOK = true;
            foreach (Capacite itCapa in lstCouverture.Items)
            {
                if (itCapa.Id == tmpCapacite.Id)
                {
                    itsOK = false;
                    break;
                }
            }
            if (itsOK) lstCouverture.Items.Add(tmpCapacite);
        }

        private void cmbNature_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.cmbNature.SelectedItem != null)
            {
                Nature tmpNature = this.cmbNature.SelectedItem as Nature;
                this.cmpIVEV1.Nature = tmpNature;
            }

        }

        private void btnCalcEV_Click(object sender, EventArgs e)
        {
            bool first = true;
            String result = "";
            Dictionary<int,int> lesIV = cmpIVEV1.lesIV;
            foreach (int itStat in lesIV.Keys)
            {
                if (!first) result += ", ";
                if (itStat == PkmEquipe.Statistiques.PointsDeVie) result += "PV : ";
                if (itStat == PkmEquipe.Statistiques.Attaque) result += "Att : ";
                if (itStat == PkmEquipe.Statistiques.Defense) result += "Déf : ";
                if (itStat == PkmEquipe.Statistiques.AttaqueSpeciale) result += "AttSpé : ";
                if (itStat == PkmEquipe.Statistiques.DefenseSpeciale) result += "DéfSpé : ";
                if (itStat == PkmEquipe.Statistiques.Vitesse) result += "Vit : ";
                int evMin = -1;
                int evMax = -1;
                int tmpBS = 0;
                if (itStat == PkmEquipe.Statistiques.PointsDeVie) tmpBS = this.Pokemon.BsPV;
                if (itStat == PkmEquipe.Statistiques.Attaque) tmpBS = this.Pokemon.BsAttaque;
                if (itStat == PkmEquipe.Statistiques.Defense) tmpBS = this.Pokemon.BsDefense;
                if (itStat == PkmEquipe.Statistiques.AttaqueSpeciale) tmpBS = this.Pokemon.BsAttSpe;
                if (itStat == PkmEquipe.Statistiques.DefenseSpeciale) tmpBS = this.Pokemon.BsDefSpe;
                if (itStat == PkmEquipe.Statistiques.Vitesse) tmpBS = this.Pokemon.BsVitesse;

                for (int itEV = 0; itEV < 253; itEV++)
                {
                    int statCalc = BDPkmn.OBTENIRINSTANCE().calculStat(lesIV[itStat], itEV, Convert.ToInt16(updNiveau.Value), itStat, this.cmbNature.SelectedItem as Nature, tmpBS);

                    if (statCalc == this.cmpIVEV1.lesStats[itStat])
                    {
                        if (evMin == -1) evMin = itEV;
                        evMax = itEV;
                    }
                }

                if (evMin == evMax)
                {
                    if (evMax == -1)
                    {
                        result += "?";
                    }
                    else
                    {
                        result += evMin.ToString();
                    }
                }
                else
                {
                    result += evMin.ToString() + "/" + evMax.ToString();
                }
                first = false;
            }

            this.txtCalcResultat.Text = result;
        }

        private void btnCalcStat_Click(object sender, EventArgs e)
        {
            bool first = true;
            String result = "";
            Dictionary<int, int> lesIV = cmpIVEV1.lesIV;
            Dictionary<int, int> lesEV = cmpIVEV1.lesEV;
            foreach (int itStat in lesIV.Keys)
            {
                if (!first) result += ", ";
                if (itStat == PkmEquipe.Statistiques.PointsDeVie) result += "PV : ";
                if (itStat == PkmEquipe.Statistiques.Attaque) result += "Att : ";
                if (itStat == PkmEquipe.Statistiques.Defense) result += "Déf : ";
                if (itStat == PkmEquipe.Statistiques.AttaqueSpeciale) result += "AttSpé : ";
                if (itStat == PkmEquipe.Statistiques.DefenseSpeciale) result += "DéfSpé : ";
                if (itStat == PkmEquipe.Statistiques.Vitesse) result += "Vit : ";
                int tmpBS = 0;
                if (itStat == PkmEquipe.Statistiques.PointsDeVie) tmpBS = this.Pokemon.BsPV;
                if (itStat == PkmEquipe.Statistiques.Attaque) tmpBS = this.Pokemon.BsAttaque;
                if (itStat == PkmEquipe.Statistiques.Defense) tmpBS = this.Pokemon.BsDefense;
                if (itStat == PkmEquipe.Statistiques.AttaqueSpeciale) tmpBS = this.Pokemon.BsAttSpe;
                if (itStat == PkmEquipe.Statistiques.DefenseSpeciale) tmpBS = this.Pokemon.BsDefSpe;
                if (itStat == PkmEquipe.Statistiques.Vitesse) tmpBS = this.Pokemon.BsVitesse;
                result += BDPkmn.OBTENIRINSTANCE().calculStat(lesIV[itStat], lesEV[itStat], Convert.ToInt16(this.updNiveau.Value), itStat, this.cmbNature.SelectedItem as Nature, tmpBS);
                first = false;
            }

            this.txtCalcResultat.Text = result;
        }

        private void btnCalcIV_Click(object sender, EventArgs e)
        {
            bool first = true;
            String result = "";
            Dictionary<int, int> lesEV = cmpIVEV1.lesEV;
            foreach (int itStat in lesEV.Keys)
            {
                if (!first) result += ", ";
                if (itStat == PkmEquipe.Statistiques.PointsDeVie) result += "PV : ";
                if (itStat == PkmEquipe.Statistiques.Attaque) result += "Att : ";
                if (itStat == PkmEquipe.Statistiques.Defense) result += "Déf : ";
                if (itStat == PkmEquipe.Statistiques.AttaqueSpeciale) result += "AttSpé : ";
                if (itStat == PkmEquipe.Statistiques.DefenseSpeciale) result += "DéfSpé : ";
                if (itStat == PkmEquipe.Statistiques.Vitesse) result += "Vit : ";
                int ivMin = -1;
                int ivMax = -1;
                int tmpBS = 0;
                if (itStat == PkmEquipe.Statistiques.PointsDeVie) tmpBS = this.Pokemon.BsPV;
                if (itStat == PkmEquipe.Statistiques.Attaque) tmpBS = this.Pokemon.BsAttaque;
                if (itStat == PkmEquipe.Statistiques.Defense) tmpBS = this.Pokemon.BsDefense;
                if (itStat == PkmEquipe.Statistiques.AttaqueSpeciale) tmpBS = this.Pokemon.BsAttSpe;
                if (itStat == PkmEquipe.Statistiques.DefenseSpeciale) tmpBS = this.Pokemon.BsDefSpe;
                if (itStat == PkmEquipe.Statistiques.Vitesse) tmpBS = this.Pokemon.BsVitesse;

                for (int itIV = 0; itIV < 32; itIV++)
                {
                    int statCalc = BDPkmn.OBTENIRINSTANCE().calculStat(itIV, lesEV[itStat], Convert.ToInt16(this.updNiveau.Value), itStat, this.cmbNature.SelectedItem as Nature, tmpBS);

                    if (statCalc == this.cmpIVEV1.lesStats[itStat])
                    {
                        if (ivMin == -1) ivMin = itIV;
                        ivMax = itIV;
                    }
                }

                if (ivMin == ivMax)
                {
                    if (ivMin == -1)
                    {
                        result += "?";
                    }
                    else
                    {
                        result += ivMin.ToString();
                    }
                }
                else
                {
                    result += ivMin.ToString() + "/" + ivMax.ToString();
                }
                first = false;
            }

            this.txtCalcResultat.Text = result;
        }

        #region Outils Compteur de PP

        private int _currentIdCompteur = 0;
        private Dictionary<int,List<int>> _lesCompteurs = new Dictionary<int, List<int>>();
        private Dictionary<int, Label> _lesLabelsTotauxPP = new Dictionary<int, Label>();
        private List<Panel> _lesControlesCompteurs = new List<Panel>();

        private void btnPPAjouterCompteur_Click(object sender, EventArgs e)
        {
            //Obtenir toutes les attaques de ce poké par niveau
            List<Capacite> lesCapa = BDPkmn.OBTENIRINSTANCE().getCapacitesForForme(this.Pokemon, 1);

            //Ne prendre que les 4 dernières selon le niveau
            int leNiveau = Convert.ToInt16(this.updPPNiveau.Value);
            List<Capacite> lesCapaDuSauvage = new List<Capacite>();
            foreach(Capacite itCapa in lesCapa)
            {
                int niveauApprentissage = Int16.Parse(itCapa.DataApprentissage.Replace("Nv", "").Trim());
                if (niveauApprentissage <= leNiveau) lesCapaDuSauvage.Add(itCapa);
                if (lesCapaDuSauvage.Count > 4) lesCapaDuSauvage.RemoveAt(0);
            }

            //Ajouter EggMove si nécessaire
            if (this.chkPPEggmove.Checked && this.lstPPEggMove.SelectedIndex > -1)
            {
                lesCapaDuSauvage[0] = this.lstPPEggMove.SelectedItem as Capacite;
            }

            //Construire le compteur
            Panel tmpPanel = new Panel();
            tmpPanel.Width = 500;
            tmpPanel.Height = 90;
            tmpPanel.Top = this._lesControlesCompteurs.Count * 100 + 20;
            tmpPanel.Left = 6;
            tmpPanel.BorderStyle = BorderStyle.FixedSingle;
            tmpPanel.BackColor = SystemColors.Control;

            Label tmpLabel;
            Button tmpButton;
            List<int> lesPP = new List<int>();
            foreach(Capacite itCapa in lesCapaDuSauvage)
            {
                tmpLabel = new Label();
                tmpLabel.Text = itCapa.Nom;
                tmpLabel.Left = 100 * lesPP.Count + 5;
                tmpLabel.Top = 10;
                tmpLabel.AutoSize = false;
                tmpLabel.Width = 90;
                tmpLabel.Height = 20;
                tmpLabel.TextAlign = ContentAlignment.MiddleCenter;
                tmpLabel.Parent = tmpPanel;

                tmpLabel = new Label();
                tmpLabel.Text = itCapa.PP.ToString();
                tmpLabel.Left = 100 * lesPP.Count + 5;
                tmpLabel.Top = 30;
                tmpLabel.AutoSize = false;
                tmpLabel.Width = 90;
                tmpLabel.Height = 20;
                tmpLabel.TextAlign = ContentAlignment.MiddleCenter;
                tmpLabel.Tag = this._currentIdCompteur + ";" + lesPP.Count;
                tmpLabel.Parent = tmpPanel;

                tmpButton = new Button();
                tmpButton.Text = "-";
                tmpButton.Left = 100 * lesPP.Count + 35;
                tmpButton.Top = 55;
                tmpButton.AutoSize = false;
                tmpButton.Width = 30;
                tmpButton.Height = 30;
                tmpButton.Tag = tmpLabel;
                tmpButton.Click += new System.EventHandler(this.btnPPCompteurMoins_Click);
                tmpButton.Parent = tmpPanel;

                lesPP.Add(itCapa.PP);
            }
            while (lesPP.Count < 4) lesPP.Add(0);

            tmpLabel = new Label();
            tmpLabel.Left = 405;
            tmpLabel.Top = 5;
            tmpLabel.AutoSize = false;
            tmpLabel.Width = 90;
            tmpLabel.Height = 20;
            tmpLabel.TextAlign = ContentAlignment.MiddleCenter;
            tmpLabel.Parent = tmpPanel;
            this._lesLabelsTotauxPP.Add(this._currentIdCompteur, tmpLabel);
            this._lesCompteurs.Add(this._currentIdCompteur, lesPP);

            tmpButton = new Button();
            tmpButton.Text = "Supprimer";
            tmpButton.Left = 410;
            tmpButton.Top = 35;
            tmpButton.AutoSize = false;
            tmpButton.Width = 80;
            tmpButton.Height = 30;
            tmpButton.Tag = this._currentIdCompteur;
            tmpButton.Click += new System.EventHandler(this.btnPPCompteurSuppr_Click);
            tmpButton.Parent = tmpPanel;

            this.actualiserCompteurTotalPP(this._currentIdCompteur);

            tmpPanel.Tag = this._currentIdCompteur;
            tmpPanel.Parent = this.grpPPCompteurs;
            this._lesControlesCompteurs.Add(tmpPanel);
            this._currentIdCompteur++;
        }

        private void btnPPCompteurMoins_Click(object sender, EventArgs e)
        {
            Button tmpButton = sender as Button;
            Label tmpLabel = tmpButton.Tag as Label;
            String lesIds = tmpLabel.Tag.ToString();
            String[] lesIdsSplit = lesIds.Split(';');
            int idCompteur = Int16.Parse(lesIdsSplit[0]);
            int idCapa = Int16.Parse(lesIdsSplit[1]);
            int ppRestants = this._lesCompteurs[idCompteur][idCapa] - 1;

            this._lesCompteurs[idCompteur][idCapa] = ppRestants;
            if (ppRestants == 0) tmpButton.Enabled = false;
            tmpLabel.Text = ppRestants.ToString();

            this.actualiserCompteurTotalPP(idCompteur);
        }

        private void btnPPCompteurSuppr_Click(object sender, EventArgs e)
        {
            Button tmpButton = sender as Button;
            int idCompteur = Int16.Parse(tmpButton.Tag.ToString());

            Panel lePanel = null;
            int it = 0;

            foreach(Panel itPanel in this._lesControlesCompteurs)
            {
                int idCompteurPanel = Int16.Parse(itPanel.Tag.ToString());

                if (idCompteur == idCompteurPanel)
                {
                    lePanel = itPanel;
                }
                else
                {
                    itPanel.Top = 100 * it + 20;
                    it++;
                }
            }

            if (lePanel != null)
            {
                this._lesControlesCompteurs.Remove(lePanel);
                lePanel.Dispose();
                this._lesCompteurs.Remove(idCompteur);
                this._lesLabelsTotauxPP.Remove(idCompteur);
            }
        }

        private void actualiserCompteurTotalPP(int idCompteur)
        {
            int total = 0;
            foreach(int pp in this._lesCompteurs[idCompteur])
            {
                total += pp;
            }
            this._lesLabelsTotauxPP[idCompteur].Text = "Total : " + total;
        }

        private void chkPPEggmove_CheckedChanged(object sender, EventArgs e)
        {
            this.lstPPEggMove.Enabled = this.chkPPEggmove.Checked;
        }
        #endregion


    }
}
