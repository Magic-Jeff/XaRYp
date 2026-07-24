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

namespace Xaryp.Interfaces
{
    public partial class frmCartographie : Form, intFrmXaryp
    {
        static private SolidBrush _SELECTION = new SolidBrush(Color.FromArgb(180, 220, 115, 18));
        static private SolidBrush _SELECTION_TICK = new SolidBrush(Color.FromArgb(230, 220, 115, 18));
        static private SolidBrush _PRESENCE = new SolidBrush(Color.FromArgb(180, 255, 60, 0));
        static private SolidBrush _SHINY = new SolidBrush(Color.FromArgb(180, 255, 60, 0));

        List<Lieu> _lesLieux = new List<Lieu>();
        private List<PictureBox> _controlesMethodes = new List<PictureBox>();
        private List<PictureBox> _controlesTemps = new List<PictureBox>();
        private List<Panel> _controlesZones = new List<Panel>();
        private List<Label> _controlesLabelZones = new List<Label>();

        Label _oldSelection = null;

        public frmCartographie()
        {
            InitializeComponent();

            #if DEBUG
                this.txtPolygone.Visible = true;
                this.updHeight.Visible = true;
                this.updLeft.Visible = true;
                this.updTop.Visible = true;
                this.updWidth.Visible = true;
                this.btnModifierZone.Visible = true;
            #endif

            this.rdbSsLieuAll.BackColor = XarypApp.getApp().couleurSel;
        }

        private List<int> _rechercheMethode = new List<int>();
        private List<int> _rechercheTemps = new List<int>();

        private Dictionary<int,Temporalite> _sesTemporalites = new Dictionary<int,Temporalite>();

        private int _zone = 1;

        public void gameChanged()
        {
            //Récupérer les infos sur la série de jeu sélectionnée
            SerieJeu infosSerie = BDPkmn.OBTENIRINSTANCE().getSerieJeu();

            //Changer le nom de la fenêtre
            this.Text = "Carte de la région - " + infosSerie.NomRegion + " - " + infosSerie.Nom;

            //Activation et désactivation du bouton localiser le talent caché
            this.rdbTrouverTC.Visible = (XarypApp.getApp().SelectedSerieJeu != 17 && XarypApp.getApp().SelectedSerieJeu > 10);
            this.rdbLocaliser.Checked = true;

            //Charger la première zone
            if (infosSerie.CarteOK)
            {
                this.imgCarte.Visible = true;
                this.lblPasDispo.Visible = false;

                //Charger les autres zones
                foreach (Label itLabel in this._controlesLabelZones)
                {
                    itLabel.Dispose();
                }
                this._controlesLabelZones.Clear();
                foreach (Panel itPanel in this._controlesZones)
                {
                    itPanel.Dispose();
                }
                this._controlesZones.Clear();

                if (infosSerie.getNbZones() == 1)
                {
                    this.pnlMilieuBas.Top = 413;
                    this.pnlMilieuMilieu.Visible = false;
                }
                else
                {
                    this.pnlMilieuBas.Top = 513;
                    this.pnlMilieuMilieu.Visible = true;

                    for(int itZone = 1; itZone <= infosSerie.getNbZones(); itZone++)
                    {
                        String imageZone = infosSerie.getZoneImg(itZone);
                        String nomZone = infosSerie.getZoneNom(itZone);

                        //Panel
                        Panel tmpPanel = new Panel();
                        tmpPanel.Height = 90;
                        tmpPanel.Width = 120;
                        tmpPanel.Parent = this.pnlMilieuMilieu;
                        tmpPanel.Top = 6;
                        tmpPanel.Left = 120 * itZone - 110;
                        tmpPanel.Cursor = Cursors.Hand;
                        tmpPanel.Tag = itZone;
                        tmpPanel.Click += new EventHandler(pnlZone_Click);

                        //Image
                        PictureBox tmpImage = new PictureBox();
                        tmpImage.Height = 60;
                        tmpImage.Width = 90;
                        tmpImage.Parent = tmpPanel;
                        tmpImage.Top = 5;
                        tmpImage.Left = 15;
                        tmpImage.Cursor = Cursors.Hand;
                        tmpImage.SizeMode = PictureBoxSizeMode.Zoom;
                        tmpImage.Image = Outils.getBitmapFromString(imageZone, ImagesMaps.ResourceManager);
                        tmpImage.Tag = itZone;
                        tmpImage.Click += new EventHandler(pnlZone_Click);

                        //Texte
                        Label tmpLabel = new Label();
                        tmpLabel.AutoSize = false;
                        tmpLabel.Height = 20;
                        tmpLabel.Width = 120;
                        tmpLabel.Parent = tmpPanel;
                        tmpLabel.Top = 70;
                        tmpLabel.Left = 0;
                        tmpLabel.Cursor = Cursors.Hand;
                        tmpLabel.TextAlign = ContentAlignment.MiddleCenter;
                        tmpLabel.Text = nomZone;
                        tmpLabel.Tag = itZone;
                        tmpLabel.Click += new EventHandler(pnlZone_Click);

                        this._controlesLabelZones.Add(tmpLabel);
                        this._controlesZones.Add(tmpPanel);

                    }
                }
            }
            else
            {
                this.imgCarte.Visible = false;
                this.lblPasDispo.Visible = true;
                this.pnlMilieuMilieu.Visible = false;
            }

            //Supprimer les lieux déjà chargés
            foreach (Lieu itLoc in this._lesLieux)
            {
                if (itLoc.LabelLie != null) itLoc.LabelLie.Dispose();
            }
            this._lesLieux.Clear();
            this.lstLieux.Items.Clear();
            this._oldSelection = null;
            this.setSelectedLieu(null);

            //Charger les lieux de la carte
            List<Lieu> lesLocs = BDPkmn.OBTENIRINSTANCE().getLieux();

            foreach (Lieu itLoc in lesLocs)
            {
                this._lesLieux.Add(itLoc);
            }
            this.AfficherZone(1);

            //Trier la liste des lieux
            this._lesLieux.Sort(new Lieu.tri());
            this.lstLieux.Items.AddRange(this._lesLieux.ToArray());

            //Les temporalités
            List<Temporalite> lesTemps = BDPkmn.OBTENIRINSTANCE().getTemporalites();
            foreach(Control it in this._controlesTemps)
            {
                it.Dispose();
            }
            this._controlesTemps.Clear();
            this._rechercheTemps.Clear();
            this._sesTemporalites.Clear();

            int colonne = 0;
            int ligne = 0;

            foreach (Temporalite itTemps in lesTemps)
            {
                PictureBox tmpImg = new PictureBox();
                tmpImg.Width = 30;
                tmpImg.Height = 30;
                tmpImg.Left = colonne * 32 + 3;
                tmpImg.Top = ligne * 32 + 14;
                tmpImg.Parent = grpTemps;
                tmpImg.Tag = itTemps;
                toolTip.SetToolTip(tmpImg, itTemps.Nom);
                tmpImg.Image = Outils.getBitmapFromString(itTemps.Image, ImagesMeta.ResourceManager);
                tmpImg.Image = Outils.ChangeOpacity(tmpImg.Image, 0.2f);
                tmpImg.Click += new EventHandler(this.imgTemps_Click);
                this._controlesTemps.Add(tmpImg);

                this._sesTemporalites.Add(itTemps.Id, itTemps);

                colonne++;
                if (colonne > 5)
                {
                    colonne = 0;
                    ligne++;
                }
            }

            //Les méthodes d'apparition
            List<MethodeApparition> lesMethodes = BDPkmn.OBTENIRINSTANCE().getMethodesApparitions();
            foreach (Control it in this._controlesMethodes)
            {
                it.Dispose();
            }
            this._controlesMethodes.Clear();
            this._rechercheMethode.Clear();

            colonne = 0;
            ligne = 0;

            foreach (MethodeApparition itMethode in lesMethodes)
            {
                PictureBox tmpImg = new PictureBox();
                tmpImg.Width = 30;
                tmpImg.Height = 30;
                tmpImg.Left = colonne * 32 + 6;
                tmpImg.Top = ligne * 32 + 45;
                tmpImg.Parent = grpPkms;
                tmpImg.Tag = itMethode;
                toolTip.SetToolTip(tmpImg, itMethode.Nom);
                tmpImg.Image = Outils.getBitmapFromString(itMethode.Image,ImagesMeta.ResourceManager);
                tmpImg.Image = Outils.ChangeOpacity(tmpImg.Image, 0.2f);
                tmpImg.Click += new EventHandler(this.imgMethode_Click);
                this._controlesMethodes.Add(tmpImg);

                colonne++;
                if (colonne > 5)
                {
                    colonne = 0;
                    ligne++;
                }
            }

            //Ajuster le moteur de recherche
            ligne++;
            if (colonne == 0) ligne--;
            int ancienMaxLignes = (this.btnPageM.Top - 48) / 32;
            int diffTops = (ligne - ancienMaxLignes) * 32;
            this.btnPageM.Top += diffTops;
            this.btnPageP.Top += diffTops;
            this.lblPage.Top += diffTops;
            this.pnlPkmResult.Top += diffTops;
            this.pnlPkmResult.Height = this.grpPkms.Height - (523 - 446) - ligne * 32;
            this.pnlPkmResult.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Bottom;

            //Charger les Pokémon de la région
            this.txtNomPk.Text = "";
            this.rechercher();
        }

        private void AfficherZone(int numeroZone)
        {
            this.AfficherZone(numeroZone, true);
        }
        private void AfficherZone(int numeroZone, bool resetSelection)
        {
            SerieJeu infosSerie = BDPkmn.OBTENIRINSTANCE().getSerieJeu();

            //Reset la sélection
            if (resetSelection)
            {
                this._oldSelection = null;
                this.setSelectedLieu(null);
            }

            //Afficher la carte
            this.imgCarte.Image = Outils.getBitmapFromString(infosSerie.getZoneImg(numeroZone), ImagesMaps.ResourceManager);
            this._zone = numeroZone;

            //Mettre en surbrillance le panel de zone
            foreach(Panel itPanel in this._controlesZones)
            {
                itPanel.BackColor = SystemColors.Control;
            }
            if (this._controlesZones.Count > 0) this._controlesZones[this._zone - 1].BackColor = XarypApp.getApp().couleurSel;

            this._lesLieux.Sort(new Lieu.triPriorite());

            //Afficher les lieux sur la carte
            foreach (Lieu itLoc in this._lesLieux)
            {
                if (itLoc.LabelLie != null) itLoc.LabelLie.Dispose();
                itLoc.LabelLie = null;
                itLoc.Selection = false;
                if (itLoc.Zone == this._zone)
                {
                    Label tmpLabel = new Label();
                    tmpLabel.Tag = itLoc;
                    tmpLabel.AutoSize = false;
                    tmpLabel.Text = "";
                    String[] emplacement = itLoc.Emplacement.Split(';');
                    tmpLabel.Left = Int32.Parse(emplacement[0]);
                    tmpLabel.Top = Int32.Parse(emplacement[1]);
                    tmpLabel.Width = Int32.Parse(emplacement[2]);
                    tmpLabel.Height = Int32.Parse(emplacement[3]);
                    tmpLabel.BackColor = Color.Transparent;
                    tmpLabel.Parent = this.imgCarte;
                    //tmpLabel.BorderStyle = BorderStyle.FixedSingle;
                    tmpLabel.Cursor = Cursors.Hand;
                    tmpLabel.Click += new EventHandler(lieux_Click);
                    tmpLabel.Paint += new PaintEventHandler(lieux_Paint);
                    itLoc.LabelLie = tmpLabel;
                }
            }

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

        public void optimalSize()
        {
            int optimalHeight = this.ParentForm.Height - 43;
            if (optimalHeight < 580) optimalHeight = 580;
            this.Height = optimalHeight;

            //int optimalWidth = this.ParentForm.Width - 111;
            //if (optimalWidth < 300) optimalWidth = 300;
            //this.Width = optimalWidth;
            this.Width = 1355;

            this.Left = 0;

            Application.DoEvents();
        }

        private void frmCartographie_FormClosed(object sender, FormClosedEventArgs e)
        {
            XarypApp.getApp().fenetre.retirerFenetre(this);
        }

        public override bool Equals(object obj)
        {
            if (obj.GetType().Equals(this.GetType())) return true;
            return base.Equals(obj);
        }

        List<Pokemon> _lesPkmPresents;
        int _pageAffichee;
        List<Control> _pkmPresentsControles = new List<Control>();
        private void rechercher()
        {
            int idSerie = XarypApp.getApp().SelectedSerieJeu;
            int idJeu = XarypApp.getApp().SelectedJeu.id;

            List<int> lesIdPk = BDPkmn.OBTENIRINSTANCE().getAllFormeIds();

            //Noms
            if (this.txtNomPk.Text != "")
            {
                lesIdPk = BDPkmn.OBTENIRINSTANCE().getPokemonsSearch3(lesIdPk, "t.Nom LIKE '%" + this.txtNomPk.Text + "%'", BDPkmn.tables.Forme);
            }

            //Localisation
            String sql = "(t.idJeuExclusif=0 OR t.idJeuExclusif=" + idJeu.ToString() + ")";
            if (this._rechercheMethode.Count > 0)
            {
                sql += " AND t.idMethode IN (" + String.Join(",", this._rechercheMethode.ToArray()) + ")";
            }

            //Temporalités
            if (this._rechercheTemps.Count > 0)
            {
                if (!this._rechercheTemps.Contains(0))
                {
                    sql += " AND (t.idsTemporalites LIKE '%;0;%' OR ";
                    foreach(int itTemps in this._rechercheTemps)
                    {
                        sql += "t.idsTemporalites LIKE '%;" + itTemps.ToString() + ";%'";
                    }
                    sql += ")";
                }
            }

            lesIdPk = BDPkmn.OBTENIRINSTANCE().getPokemonsSearch3(lesIdPk, sql, BDPkmn.tables.Localisation);

            this._lesPkmPresents = BDPkmn.OBTENIRINSTANCE().getFormesInfos(lesIdPk);

            this.setSelectedPkGauche(null);

            //Les afficher
            this.afficherPage(1);
        }

        private void afficherPage(int numPage)
        {
            this._pageAffichee = numPage;
            //Compter le maxPages
            //6 par lignes
            //un nombre de lignes = height / 30
            int nbrLignes = pnlPkmResult.Height / 30;
            if (nbrLignes == 0) nbrLignes = 1;
            int nbrPkAffiches = nbrLignes * 6;
            int nbrPages = this._lesPkmPresents.Count / nbrPkAffiches + 1;
            if (this._lesPkmPresents.Count % nbrPkAffiches == 0) nbrPages--;

            this.btnPageM.Enabled = true;
            this.btnPageP.Enabled = true;
            if (numPage == 1) this.btnPageM.Enabled = false;
            if (numPage >= nbrPages) this.btnPageP.Enabled = false;
            this.lblPage.Text = "Page " + numPage + " / " + nbrPages;
            if (nbrPages == 0) this.lblPage.Text = "Aucun résultat !";

            //Appliquer le suspendDrawing
            Outils.SuspendDrawing(this.pnlPkmResult);

            //On efface la page
            foreach (Control itControl in this._pkmPresentsControles)
            {
                itControl.Dispose();
            }
            this._pkmPresentsControles.Clear();

            //On affiche les pk
            int colonne = 0;
            int ligne = 0;
            int premierPk = nbrPkAffiches * (numPage - 1);

            for (int itPk = 0; itPk + premierPk < this._lesPkmPresents.Count && itPk < nbrPkAffiches; itPk++)
            {
                Pokemon tmpInfoPk = this._lesPkmPresents[itPk + premierPk];

                PictureBox tmpImage = new PictureBox();
                tmpImage.Width = 30;
                tmpImage.Height = 30;
                tmpImage.Top = 30 * ligne;
                tmpImage.Left = 30 * colonne + 2;
                tmpImage.Image = tmpInfoPk.ImageMiniBmp;
                if (tmpInfoPk.ImageMiniBmp.Size.Height > 32) tmpImage.SizeMode = PictureBoxSizeMode.Zoom;
                this.toolTip.SetToolTip(tmpImage, tmpInfoPk.NomForme);
                tmpImage.Cursor = Cursors.Hand;
                tmpImage.Tag = tmpInfoPk;
                tmpImage.Click += new EventHandler(imgPkPourGauche_Click);
                tmpImage.Parent = this.pnlPkmResult;
                this._pkmPresentsControles.Add(tmpImage);

                colonne++;
                if (colonne == 6)
                {
                    colonne = 0;
                    ligne++;
                }
            }

            //Appliquer le resumeDrawing
            Outils.ResumeDrawing(this.pnlPkmResult);
        }

        private void imgPkPourGauche_Click(object sender, EventArgs e)
        {
            PictureBox tmpImage = sender as PictureBox;
            Pokemon tmpPk = tmpImage.Tag as Pokemon;
            this.setSelectedPkGauche(tmpPk);
        }

        private void pnlZone_Click(object sender, EventArgs e)
        {
            int numeroZone = 1;
            int.TryParse((sender as Control).Tag.ToString(), out numeroZone);
            this.AfficherZone(numeroZone);
        }

        List<Control> _lieuSelectionControles = new List<Control>();
        List<Control> _SsLieuControles = new List<Control>();
        private void setSelectedLieu(Lieu leLieu)
        {
            //Supprimer l'ancienne sélection
            if (this._oldSelection != null)
            {
                Lieu oldLieuSelection = this._oldSelection.Tag as Lieu;
                if (leLieu != null && oldLieuSelection.IdLieu == leLieu.IdLieu)
                {
                    return;
                }
                oldLieuSelection.Selection = false;
            }

            //Changer la zone si pertinent
            if (leLieu != null && this._zone != leLieu.Zone)
            {
                this.AfficherZone(leLieu.Zone, false);
                /*foreach(Lieu itLieu in this._lesLieux)
                {
                    if (itLieu.IdLieu == leLieu.IdLieu) leLieu.LabelLie = itLieu.LabelLie;
                }*/
            }

            //Réinitialiser
            lblNomLieu.Text = "";
            this.setSelectedPkDroite(null);
            this.time_clignote.Enabled = false;

            if (leLieu == null)
            {
                this.lstLieux.ClearSelected();
                this.Width = 819;
                imgCarte.Refresh();
                this._oldSelection = null;
                return;
            }

            //Enregistrer la nouvelle sélection
            this._oldSelection = leLieu.LabelLie;
            leLieu.Selection = true;
            imgCarte.Refresh();
            this.time_clignote.Enabled = true;
            this.Width = 1352;

            //Sélectionner dans lstLieux la nouvelle sélection
            Lieu tmpLieu = null;
            foreach (Lieu itLieu in this.lstLieux.Items)
            {
                if (itLieu.IdLieu == leLieu.IdLieu) tmpLieu = itLieu;
            }
            if (tmpLieu != null) this.lstLieux.SelectedItem = tmpLieu;

            //Placer les infos
            lblNomLieu.Text = leLieu.Nom;

            //Afficher les sous-localisations
            List<Localisation> lesPokeTrouvables = BDPkmn.OBTENIRINSTANCE().getLocalisationsLieu(leLieu.IdLieu);
            Dictionary<int, String> lesSousLieux = new Dictionary<int, string>();
            foreach(Localisation itLocPk in lesPokeTrouvables)
            {
                if (!lesSousLieux.ContainsKey(itLocPk.IdSousLieu) && itLocPk.IdSousLieu != 0)
                {
                    lesSousLieux.Add(itLocPk.IdSousLieu, BDPkmn.OBTENIRINSTANCE().getNomSousLieu(itLocPk.IdSousLieu));
                }
            }
            foreach(Control itControl in this._SsLieuControles)
            {
                itControl.Dispose();
            }
            this._SsLieuControles.Clear();

            int currentLeft = 110;
            foreach(int itIdSsLieu in lesSousLieux.Keys)
            {
                String itNomSsLieu = lesSousLieux[itIdSsLieu];

                RadioButton tmpRdb = new RadioButton();

                tmpRdb.Appearance = System.Windows.Forms.Appearance.Button;
                tmpRdb.Checked = false;
                tmpRdb.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
                tmpRdb.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                tmpRdb.Location = new System.Drawing.Point(currentLeft, 51);
                tmpRdb.Size = new System.Drawing.Size(80, 23);
                tmpRdb.Tag = itIdSsLieu;
                tmpRdb.Text = itNomSsLieu;
                tmpRdb.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
                tmpRdb.UseVisualStyleBackColor = false;
                tmpRdb.CheckedChanged += new System.EventHandler(this.rdbSsLieuAll_CheckedChanged);
                tmpRdb.Parent = this.grpLieu;
                this._SsLieuControles.Add(tmpRdb);

                currentLeft += 82;
            }

            //Afficher la sous-localisation par défaut
            if (!rdbSsLieuAll.Checked)
            {
                rdbSsLieuAll.Checked = true;
            }
            else
            {
                this._selectedSousLieu = -1;
                this.setSelectedSousLieu(0);
            }
        }

        private int _selectedSousLieu = -1;
        private void setSelectedSousLieu(int idSousLieu)
        {
            if (idSousLieu == this._selectedSousLieu) return;
            this._selectedSousLieu = idSousLieu;

            Outils.SuspendDrawing(this.pnlPkmnsLoca);
            //Réinitialiser
            this.setSelectedPkDroite(null);
            foreach (Control itControle in this._lieuSelectionControles)
            {
                itControle.Dispose();
            }
            this._lieuSelectionControles.Clear();

            Lieu leLieu = this._oldSelection.Tag as Lieu;

            List<Localisation> lesPokeTrouvables = BDPkmn.OBTENIRINSTANCE().getLocalisationsLieu(leLieu.IdLieu, idSousLieu, this._rechercheTemps);
            Dictionary<int, List<int>> lesPokeParMethode = new Dictionary<int, List<int>>();
            Dictionary<int, String> lesMethodes = new Dictionary<int, string>();
            Dictionary<int, String> lesImagesMethodes = new Dictionary<int, string>();

            foreach (Localisation itLocPk in lesPokeTrouvables)
            {
                if (itLocPk.IdJeuExclusif == 0 || itLocPk.IdJeuExclusif == XarypApp.getApp().SelectedJeu.id)
                {

                    if (!lesPokeParMethode.ContainsKey(itLocPk.IdMethodeApparition))
                    {
                        List<int> tmpLst = new List<int>();
                        lesPokeParMethode.Add(itLocPk.IdMethodeApparition, tmpLst);
                        lesMethodes.Add(itLocPk.IdMethodeApparition, itLocPk.NomMethode);
                        lesImagesMethodes.Add(itLocPk.IdMethodeApparition, itLocPk.ImageMethode);
                    }

                    lesPokeParMethode[itLocPk.IdMethodeApparition].Add(itLocPk.IdForme);
                }
            }

            int topEnCours = 5;
            foreach (int itIdMethode in lesPokeParMethode.Keys)
            {
                List<int> pkDejaVus = new List<int>();

                if (topEnCours > 5)
                {
                    Label tmpTrait = new Label();
                    tmpTrait.Left = 0;
                    tmpTrait.Top = topEnCours;
                    tmpTrait.AutoSize = false;
                    tmpTrait.Text = "";
                    tmpTrait.BackColor = Color.LightGray;
                    tmpTrait.Height = 2;
                    tmpTrait.Width = pnlPkmnsLoca.Width - 30;
                    tmpTrait.Parent = pnlPkmnsLoca;
                    this._lieuSelectionControles.Add(tmpTrait);

                    //Trait de séparation
                    topEnCours += 3;
                }

                //L'image de la méthode
                PictureBox tmpImg = new PictureBox();
                tmpImg.Left = 13;
                tmpImg.Top = topEnCours;
                tmpImg.Height = 30;
                tmpImg.Width = 30;
                tmpImg.Image = Outils.getBitmapFromString(lesImagesMethodes[itIdMethode],ImagesMeta.ResourceManager);
                this.pnlPkmnsLoca.Controls.Add(tmpImg);
                this._lieuSelectionControles.Add(tmpImg);

                //Texte de la méthode
                Label tmpLabel = new Label();
                tmpLabel.Left = 47;
                tmpLabel.Top = topEnCours + 5;
                tmpLabel.Text = lesMethodes[itIdMethode];
                tmpLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                tmpLabel.AutoSize = true;
                this.pnlPkmnsLoca.Controls.Add(tmpLabel);
                this._lieuSelectionControles.Add(tmpLabel);

                //Les Pokémon
                topEnCours += 35;
                int colonne = 0;
                foreach (int itIdForme in lesPokeParMethode[itIdMethode])
                {
                    if (pkDejaVus.Contains(itIdForme)) continue;
                    pkDejaVus.Add(itIdForme);
                    colonne++;
                    if (colonne == 13)
                    {
                        colonne = 1;
                        topEnCours += 40;
                    }
                    PictureBox tmpImage = new PictureBox();
                    tmpImage.Left = colonne * 40 - 39;
                    tmpImage.Top = topEnCours;
                    tmpImage.Width = 32;
                    tmpImage.Height = 32;
                    Pokemon infoPk = BDPkmn.OBTENIRINSTANCE().getFormeInfos(itIdForme);
                    tmpImage.Image = infoPk.ImageMiniBmp;
                    if (infoPk.ImageMiniBmp.Size.Height > 32) tmpImage.SizeMode = PictureBoxSizeMode.Zoom;
                    tmpImage.Tag = infoPk;
                    tmpImage.Cursor = Cursors.Hand;
                    tmpImage.Click += new EventHandler(imgPkPourDroite_Click);
                    this.pnlPkmnsLoca.Controls.Add(tmpImage);
                    this._lieuSelectionControles.Add(tmpImage);
                }
                topEnCours += 40;
            }
            Outils.ResumeDrawing(this.pnlPkmnsLoca);
        }

        private void imgPkPourDroite_Click(object sender, EventArgs e)
        {
            PictureBox tmpImg = sender as PictureBox;
            Pokemon infoPk = tmpImg.Tag as Pokemon;

            this.setSelectedPkDroite(infoPk);
        }

        public void setSelectedPkGauche(Pokemon infosForme)
        {
            int tmpIdForme = 0;
            if (infosForme != null) tmpIdForme = infosForme.IdForme;
            if (tmpIdForme == this._idSelectionPkGauche) return;

            //Réinitialiser
            grpPkmGauche.Visible = false;
            this.effacerLocalisation();

            this._idSelectionPkGauche = tmpIdForme;

            if (tmpIdForme == 0)
            {
                return;
            }

            //Placer les infos
            grpPkmGauche.Visible = true;
            this.pkmMiniSelGauche.Pokemon = infosForme;
            this.pkmMiniSelGauche.Cliquable = true;

            //Activer la recherche de localisation
            //rdbLocaliser.Checked = true;
            this.afficherLocalisation();
        }

        private void effacerLocalisation()
        {
            foreach (Lieu tmpLieu in this._lesLieux)
            {
                tmpLieu.Localiser = false;
            }
            foreach (Label itLabel in this._controlesLabelZones)
            {
                itLabel.ForeColor = SystemColors.ControlText;
                itLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            }

            this.imgCarte.Refresh();
            this.lblPasDeLoc.Visible = false;
        }

        private void lieux_Click(object sender, EventArgs e)
        {
            Label tmpLabel = sender as Label;
            Lieu tmpLieu = tmpLabel.Tag as Lieu;

            this.txtPolygone.Text = tmpLieu.Polygone;
            this.updLeft.Value = tmpLieu.LabelLie.Left;
            this.updTop.Value = tmpLieu.LabelLie.Top;
            this.updHeight.Value = tmpLieu.LabelLie.Height;
            this.updWidth.Value = tmpLieu.LabelLie.Width;

            this.setSelectedLieu(tmpLieu);


        }

        private bool clignote = false;
        private void time_clignote_Tick(object sender, EventArgs e)
        {
            this.clignote = !this.clignote;
            this.imgCarte.Refresh();
        }

        private void lieux_Paint(object sender, PaintEventArgs e)
        {
            Label tmpLabel = sender as Label;
            Lieu tmpLieu = tmpLabel.Tag as Lieu;

            String[] points = tmpLieu.Polygone.Split(';');
            //points = textBox1.Text.Split(';');
            Point[] lesPoints = new Point[points.Length];
            int itIntPt = 0;
            foreach (String itPoint in points)
            {
                String[] point = itPoint.Split(',');
                lesPoints[itIntPt] = new Point(Int16.Parse(point[0]), Int16.Parse(point[1]));
                itIntPt++;
            }
            if (tmpLieu.Selection)
            {
                if (!this.clignote) e.Graphics.FillPolygon(frmCartographie._SELECTION, lesPoints);
                if (this.clignote) e.Graphics.FillPolygon(frmCartographie._SELECTION_TICK, lesPoints);
            }
            else if (tmpLieu.Localiser)
            {
                e.Graphics.FillPolygon(frmCartographie._PRESENCE, lesPoints);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Lieu tmpLieu = this._oldSelection.Tag as Lieu;
            tmpLieu.Polygone = txtPolygone.Text;
            tmpLieu.LabelLie.Left = Decimal.ToInt32(updLeft.Value);
            tmpLieu.LabelLie.Top = Decimal.ToInt32(updTop.Value);
            tmpLieu.LabelLie.Height = Decimal.ToInt32(updHeight.Value);
            tmpLieu.LabelLie.Width = Decimal.ToInt32(updWidth.Value);
            imgCarte.Refresh();
        }

        private void lstLieux_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.lstLieux.SelectedItem != null)
            {
                Lieu tmpLieu = this.lstLieux.SelectedItem as Lieu;
                this.setSelectedLieu(tmpLieu);
            }
        }

        private void btnPageM_Click(object sender, EventArgs e)
        {
            this.afficherPage(this._pageAffichee - 1);
        }

        private void btnPageP_Click(object sender, EventArgs e)
        {
            this.afficherPage(this._pageAffichee + 1);
        }

        private void btnLocaliser_Click(object sender, EventArgs e)
        {
            this.afficherLocalisation();
        }

        private int _idSelectionPkGauche;
        private void imgMethode_Click(object sender, EventArgs e)
        {
            PictureBox tmpImg = sender as PictureBox;
            MethodeApparition args = tmpImg.Tag as MethodeApparition;

            if (!this._rechercheMethode.Contains(args.Id))
            {
                tmpImg.Image = Outils.getBitmapFromString(args.Image, ImagesMeta.ResourceManager);
                this._rechercheMethode.Add(args.Id);
            }
            else
            {
                tmpImg.Image = Outils.ChangeOpacity(tmpImg.Image, 0.2f);
                this._rechercheMethode.Remove(args.Id);
            }

            if (this._idSelectionPkGauche != 0)
            {
                this.afficherLocalisation();
            }
        }

        private void imgTemps_Click(object sender, EventArgs e)
        {
            PictureBox tmpImg = sender as PictureBox;
            Temporalite args = tmpImg.Tag as Temporalite;

            if (!this._rechercheTemps.Contains(args.Id))
            {
                tmpImg.Image = Outils.getBitmapFromString(args.Image, ImagesMeta.ResourceManager);
                this._rechercheTemps.Add(args.Id);
            }
            else
            {
                tmpImg.Image = Outils.ChangeOpacity(tmpImg.Image, 0.2f);
                this._rechercheTemps.Remove(args.Id);
            }

            if (this._oldSelection != null)
            {
                Lieu oldLieuSelection = this._oldSelection.Tag as Lieu;
                this.setSelectedLieu(null);
                this.setSelectedLieu(oldLieuSelection);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            this.rechercher();
        }

        private void labels_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13) this.btnSearch_Click(sender, e);
        }

        private void lblFermerPkGauche_Click(object sender, EventArgs e)
        {
            this.setSelectedPkGauche(null);
        }

        private void lblFermerPkDroite_Click(object sender, EventArgs e)
        {
            this.setSelectedPkDroite(null);
        }

        private void lblFermerLieu_Click(object sender, EventArgs e)
        {
            this.setSelectedLieu(null);
        }

        private int _idSelectionPkDroite = 0;
        List<Control> _pkSelectionDroiteControles = new List<Control>();
        private void setSelectedPkDroite(Pokemon infosForme)
        {
            int tmpIdForme = 0;
            if (infosForme != null) tmpIdForme = infosForme.IdForme;
            if (tmpIdForme == this._idSelectionPkDroite) return;

            //Réinitialiser
            grpPkmDroite.Visible = false;
            foreach (Control itControle in this._pkSelectionDroiteControles)
            {
                itControle.Dispose();
            }
            this._pkSelectionDroiteControles.Clear();

            this._idSelectionPkDroite = tmpIdForme;

            if (tmpIdForme == 0)
            {
                return;
            }

            //Placer les infos
            grpPkmDroite.Visible = true;
            this.pkmMiniSelDroite.Pokemon = infosForme;

            Lieu selectionLieu = this._oldSelection.Tag as Lieu;
            List<Localisation> lesLocs = BDPkmn.OBTENIRINSTANCE().getLocalisationsPokemon(infosForme.IdForme, selectionLieu.IdLieu);

            int topEnCours = 0;
            foreach (Localisation itLoc in lesLocs)
            {
                if (itLoc.IdJeuExclusif == 0 || itLoc.IdJeuExclusif == XarypApp.getApp().SelectedJeu.id)
                {
                    if (this._selectedSousLieu == 0 || this._selectedSousLieu == itLoc.IdSousLieu || itLoc.IdSousLieu == 0)
                    {
                        int topPlus = 30;

                        //L'image de la méthode
                        PictureBox tmpImg = new PictureBox();
                        tmpImg.Left = 0;
                        tmpImg.Top = topEnCours;
                        tmpImg.Height = 30;
                        tmpImg.Width = 30;
                        tmpImg.Image = Outils.getBitmapFromString(itLoc.ImageMethode, ImagesMeta.ResourceManager);
                        tmpImg.Parent = pnlPkSelDroite;
                        this._pkSelectionDroiteControles.Add(tmpImg);

                        //L'image du temps si pertinent
                        int left = 0;
                        /*if (itLoc.IdTemporalite != 0)
                        {
                            tmpImg = new PictureBox();
                            tmpImg.Left = 32;
                            tmpImg.Top = topEnCours;
                            tmpImg.Height = 30;
                            tmpImg.Width = 30;
                            tmpImg.Image = Outils.getBitmapFromString(itLoc.ImageTemporalite, ImagesMeta.ResourceManager);
                            tmpImg.Parent = pnlPkSelDroite;
                            this._pkSelectionDroiteControles.Add(tmpImg);
                            left = 32;
                        }*/

                        Label tmpLabel;
                        //Si talent caché ou pas
                        if (itLoc.TalentCache)
                        {
                            tmpLabel = new Label();
                            tmpLabel.Left = 114 + left;
                            tmpLabel.Top = topEnCours + 4;
                            tmpLabel.AutoSize = true;
                            tmpLabel.Text = "TC";
                            tmpLabel.ForeColor = System.Drawing.Color.Green;
                            tmpLabel.Parent = pnlPkSelDroite;
                            tmpLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                            this._pkSelectionDroiteControles.Add(tmpLabel);
                        }

                        //Fréquence d'apparition
                        tmpLabel = new Label();
                        tmpLabel.Text = itLoc.Frequence;
                        tmpLabel.Top = topEnCours + 3;
                        tmpLabel.Left = 30 + left;
                        tmpLabel.Parent = pnlPkSelDroite;
                        tmpLabel.AutoSize = true;
                        this._pkSelectionDroiteControles.Add(tmpLabel);

                        //Indication de niveau
                        tmpLabel = new Label();
                        if (itLoc.NvMin != 0)
                        {
                            if (itLoc.NvMin == itLoc.NvMax)
                            {
                                tmpLabel.Text = "au niveau " + itLoc.NvMin.ToString();
                            }
                            else
                            {
                                tmpLabel.Text = "du nv" + itLoc.NvMin.ToString() + " au nv" + itLoc.NvMax.ToString();
                            }
                        }
                        else
                        {
                            tmpLabel.Text = "niveau inconnu";
                            tmpLabel.ForeColor = System.Drawing.Color.Gray;
                        }
                        tmpLabel.Top = topEnCours + 16;
                        tmpLabel.Left = 30 + left;
                        tmpLabel.Parent = pnlPkSelDroite;
                        tmpLabel.AutoSize = true;
                        this._pkSelectionDroiteControles.Add(tmpLabel);

                        //L'objet tenu
                        if (itLoc.PrcObjet != 0)
                        {
                            tmpLabel = new Label();
                            tmpLabel.Left = 150 + left;
                            tmpLabel.Top = topEnCours + 10;
                            tmpLabel.AutoSize = true;
                            tmpLabel.Text = itLoc.PrcObjet.ToString() + "%";
                            tmpLabel.ForeColor = System.Drawing.Color.Gray;
                            tmpLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                            tmpLabel.Parent = pnlPkSelDroite;
                            this._pkSelectionDroiteControles.Add(tmpLabel);

                            cmpObjetLigne tmpObjet = new cmpObjetLigne();
                            tmpObjet.Objet = BDPkmn.OBTENIRINSTANCE().getObjetInfos(itLoc.IdObjet);
                            tmpObjet.Cliquable = true;
                            tmpObjet.Left = 180 + left;
                            tmpObjet.Top = topEnCours + 2;
                            tmpObjet.Width = 90;
                            tmpObjet.Parent = pnlPkSelDroite;
                            this._pkSelectionDroiteControles.Add(tmpObjet);
                        }

                        //Le commentaire
                        if (itLoc.Commentaire.Length > 0)
                        {
                            tmpLabel = new Label();
                            tmpLabel.Left = 0;
                            tmpLabel.Top = topEnCours + topPlus;
                            tmpLabel.AutoSize = false;
                            tmpLabel.Width = 250;
                            tmpLabel.Height = 12;
                            tmpLabel.TextAlign = ContentAlignment.TopLeft;
                            tmpLabel.Text = itLoc.Commentaire;
                            tmpLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                            tmpLabel.Parent = pnlPkSelDroite;
                            this._pkSelectionDroiteControles.Add(tmpLabel);
                            topPlus += 12;
                        }

                        //SousLocalisation si pertinent
                        if (this._selectedSousLieu == 0 && itLoc.IdSousLieu > 0)
                        {
                            tmpLabel = new Label();
                            tmpLabel.Left = 0;
                            tmpLabel.Top = topEnCours + topPlus;
                            tmpLabel.AutoSize = false;
                            tmpLabel.Width = 250;
                            tmpLabel.Height = 12;
                            tmpLabel.TextAlign = ContentAlignment.TopLeft;
                            
                            tmpLabel.Text = BDPkmn.OBTENIRINSTANCE().getNomSousLieu(itLoc.IdSousLieu);
                            tmpLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                            tmpLabel.Parent = pnlPkSelDroite;
                            this._pkSelectionDroiteControles.Add(tmpLabel);
                            topPlus += 12;
                        }

                        //Temporalité si pertinent
                        if (!itLoc.IdsTemporalites.Equals(";0;"))
                        {
                            String[] lesIdsTemporalites = itLoc.IdsTemporalites.Split(';');
                            int colonne = 0;
                            foreach (String itTemporalite in lesIdsTemporalites)
                            {
                                if (!"".Equals(itTemporalite))
                                {
                                    int idTemporalite = 0;
                                    int.TryParse(itTemporalite, out idTemporalite);

                                    tmpImg = new PictureBox();
                                    tmpImg.Left = 25 * colonne;
                                    tmpImg.Top = topEnCours + topPlus;
                                    tmpImg.Height = 24;
                                    tmpImg.Width = 24;
                                    tmpImg.SizeMode = PictureBoxSizeMode.StretchImage;
                                    tmpImg.Image = Outils.getBitmapFromString(this._sesTemporalites[idTemporalite].Image, ImagesMeta.ResourceManager);
                                    toolTip.SetToolTip(tmpImg, this._sesTemporalites[idTemporalite].Nom);
                                    tmpImg.Parent = pnlPkSelDroite;
                                    this._pkSelectionDroiteControles.Add(tmpImg);

                                    colonne++;
                                }
                            }
                            topPlus += 25;
                        }

                        //Le trait séparateur
                        tmpLabel = new Label();
                        tmpLabel.Left = 0;
                        tmpLabel.Top = topEnCours + topPlus + 2;
                        tmpLabel.AutoSize = false;
                        tmpLabel.Width = 250;
                        tmpLabel.Height = 2;
                        tmpLabel.BackColor = Color.Gray;
                        tmpLabel.Parent = pnlPkSelDroite;
                        this._pkSelectionDroiteControles.Add(tmpLabel);
                        topPlus += 6;

                        topEnCours += topPlus;
                    }
                }
            }
        }
        private void afficherLocalisation()
        {
            SerieJeu laSerieJeu = BDPkmn.OBTENIRINSTANCE().getSerieJeu(XarypApp.getApp().SelectedSerieJeu);
            this.effacerLocalisation();
            if (this._idSelectionPkGauche != 0)
            {
                String conditionLoc = "";

                if (this._rechercheMethode.Count > 0)
                {
                    conditionLoc += " AND fl.idMethode IN (" + String.Join(",", this._rechercheMethode.ToArray()) + ")";
                }
                if (this._rechercheTemps.Count > 0)
                {
                    if (!this._rechercheTemps.Contains(0))
                    {
                        conditionLoc += " AND (fl.idsTemporalites LIKE '%;0;%' OR ";
                        foreach (int itTemps in this._rechercheTemps)
                        {
                            conditionLoc += "fl.idsTemporalites LIKE '%;" + itTemps.ToString() + ";%'";
                        }
                        conditionLoc += ")";
                    }
                }
                List<Localisation> lesLocs = null;
                if (rdbLocaliser.Checked)
                {
                    lesLocs = BDPkmn.OBTENIRINSTANCE().getLocalisationsPokemon(this._idSelectionPkGauche, 0, conditionLoc);
                }
                if (rdbTrouverTC.Checked)
                {
                    conditionLoc += " AND talentCache = 1";
                    lesLocs = BDPkmn.OBTENIRINSTANCE().getLocalisationsPokemon(this._idSelectionPkGauche, 0, conditionLoc);
                }

                if (lesLocs != null)
                {
                    if (lesLocs.Count > 0)
                    {
                        int idJeu = XarypApp.getApp().SelectedJeu.id;
                        foreach (Localisation itLoc in lesLocs)
                        {
                            if (itLoc.IdJeuExclusif == 0 || itLoc.IdJeuExclusif == idJeu)
                            {
                                foreach (Lieu tmpLieu in this._lesLieux)
                                {
                                    if (itLoc.IdLieu == tmpLieu.IdLieu)
                                    {
                                        tmpLieu.Localiser = true;
                                        if (laSerieJeu.getNbZones() > 1)
                                        {
                                            Label itLabel = this._controlesLabelZones[tmpLieu.Zone - 1];
                                            itLabel.ForeColor = Color.FromArgb(180, 255, 60, 0);
                                            itLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        this.lblPasDeLoc.Visible = true;
                    }

                    this.imgCarte.Refresh();
                }
            }
        }

        private void rdbSsLieuAll_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton tmpRdb = sender as RadioButton;
            if (tmpRdb.Checked)
            {
                int idSousLieu = Int16.Parse(tmpRdb.Tag.ToString());
                this.setSelectedSousLieu(idSousLieu);
                tmpRdb.BackColor = XarypApp.getApp().couleurSel;
            }
            else
            {
                tmpRdb.BackColor = SystemColors.Control;
            }
        }
    }
}
