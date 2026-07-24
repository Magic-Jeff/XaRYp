using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Xaryp.Classes;
using Xaryp.Composants;

namespace Xaryp.Interfaces
{
    public partial class frmPrincipale : Form
    {
        public frmPrincipale()
        {
            InitializeComponent();

            //Replacer les menus
            this.pnlMenuXaryp.Location = new Point(90, 0);
            this.pnlMenuRecherche.Location = new Point(90, 85);
            this.pnlMenuEncyclo.Location = new Point(90, 170);
            this.pnlMenuEquipe.Location = new Point(90, 255);
            this.pnlMenuModules.Location = new Point(90, 340);
            this.pnlMenuJeu.Location = new Point(90, 430);

            //Initialiser le jeu choisi
            this.changerJeu();

            //Initialiser le menu jeux
            List<Jeu> resultBD = BDPkmn.OBTENIRINSTANCE().getJeux();
            int currentGen = 0;
            int currentY = 0;
            int maxY = 0;
            int currentX = -200;
            foreach(Jeu itJeu in resultBD)
            {
                if (itJeu.idGeneration > currentGen)
                {
                    currentX += 200;
                    currentY = 0;
                    currentGen = itJeu.idGeneration;
                    Label tmpLbl2 = new Label();
                    tmpLbl2.Text = "Génération " + currentGen.ToString();
                    tmpLbl2.Top = currentY + 3;
                    tmpLbl2.Left = currentX + 60;
                    tmpLbl2.AutoSize = true;
                    tmpLbl2.Parent = this.pnlMenuJeu;

                    currentY += 20;
                }

                Panel tmpPnl = new Panel();
                tmpPnl.Top = currentY;
                tmpPnl.Left = currentX;
                tmpPnl.Width = 200;
                tmpPnl.Height = 34;
                tmpPnl.Tag = "jeu_" + itJeu.id.ToString();
                tmpPnl.Cursor = Cursors.Hand;
                tmpPnl.Parent = this.pnlMenuJeu;
                tmpPnl.Click += this.pnlBtns_Click;
                tmpPnl.MouseEnter += this.pnlBtns_MouseEnter;
                tmpPnl.MouseLeave += this.pnlBtns_MouseLeave;

                Label tmpLbl = new Label();
                tmpLbl.Top = 11;
                tmpLbl.Left = 35;
                tmpLbl.AutoSize = true;
                tmpLbl.Text = itJeu.nom;
                tmpLbl.Click += this.pnlInside_Click;
                tmpLbl.MouseEnter += this.pnlInside_MouseEnter;
                tmpLbl.MouseLeave += this.pnlInside_MouseLeave;
                tmpLbl.Parent = tmpPnl;

                PictureBox tmpImg = new PictureBox();
                tmpImg.Top = 1;
                tmpImg.Left = 1;
                tmpImg.Width = 32;
                tmpImg.Height = 32;
                tmpImg.Image = Outils.getBitmapFromString(itJeu.image,ImagesMeta.ResourceManager);
                tmpImg.SizeMode = PictureBoxSizeMode.StretchImage;
                tmpImg.Click += this.pnlInside_Click;
                tmpImg.MouseEnter += this.pnlInside_MouseEnter;
                tmpImg.MouseLeave += this.pnlInside_MouseLeave;
                tmpImg.Parent = tmpPnl;

                currentY += 34;
                if (currentY > maxY) maxY = currentY;
            }

            this.pnlMenuJeu.Width = currentX + 200;
            this.pnlMenuJeu.Height = maxY + 5;

            //Initialiser l'équipe en cours
            XarypApp.getApp().equipeOuverte.HardChange += EquipeOuverte_HardChange;
            this.actualiseEquipe();

            //Initialiser le menu des modules
            currentX = 3;
            currentY = 96;
            bool itsOK = false;
            foreach (intModule itModule in XarypApp.getApp().getModules())
            {
                foreach(String itMenu in itModule.getItemsMenuPrincipal())
                {
                    if (!itsOK)
                    {
                        this.pnlMenuModules.Height = 185;
                        this.lblModuleNoMenu.Visible = false;
                        itsOK = true;
                    }
                    Bitmap itImageMenu = itModule.getImageItemMenuPrincipal(itMenu);

                    Panel tmpPnl = new Panel();
                    tmpPnl.Top = currentY;
                    tmpPnl.Left = currentX;
                    tmpPnl.Width = 80;
                    tmpPnl.Height = 80;
                    tmpPnl.Tag = "module_" + itModule.getNom() + "_" + itMenu;
                    tmpPnl.Cursor = Cursors.Hand;
                    tmpPnl.Parent = this.pnlMenuModules;
                    tmpPnl.Click += this.pnlBtns_Click;
                    tmpPnl.MouseEnter += this.pnlBtns_MouseEnter;
                    tmpPnl.MouseLeave += this.pnlBtns_MouseLeave;

                    Label tmpLbl = new Label();
                    tmpLbl.Top = 60;
                    tmpLbl.Left = 5;
                    tmpLbl.AutoSize = false;
                    tmpLbl.Width = 70;
                    tmpLbl.Height = 20;
                    tmpLbl.Text = itMenu;
                    tmpLbl.TextAlign = ContentAlignment.MiddleCenter;
                    tmpLbl.Click += this.pnlInside_Click;
                    tmpLbl.MouseEnter += this.pnlInside_MouseEnter;
                    tmpLbl.MouseLeave += this.pnlInside_MouseLeave;
                    tmpLbl.Parent = tmpPnl;

                    PictureBox tmpImg = new PictureBox();
                    tmpImg.Top = 0;
                    tmpImg.Left = 10;
                    tmpImg.Width = 60;
                    tmpImg.Height = 60;
                    tmpImg.Image = itImageMenu;
                    tmpImg.Click += this.pnlInside_Click;
                    tmpImg.MouseEnter += this.pnlInside_MouseEnter;
                    tmpImg.MouseLeave += this.pnlInside_MouseLeave;
                    tmpImg.Parent = tmpPnl;

                    currentX += 87;
                }
            }
        }

        private void pnlBtns_MouseEnter(object sender, EventArgs e)
        {
            Panel tmpPnl = sender as Panel;
            if (tmpPnl.BackColor == Color.AliceBlue) tmpPnl.BackColor = XarypApp.getApp().couleurHover;
        }
        private void pnlBtns_MouseLeave(object sender, EventArgs e)
        {
            Panel tmpPnl = sender as Panel;
            if (tmpPnl.BackColor == XarypApp.getApp().couleurHover) tmpPnl.BackColor = Color.AliceBlue;
        }

        private void pnlBtns_Click(object sender, EventArgs e)
        {
            String leMenu = (sender as Control).Tag.ToString();
            this.activateMenu(leMenu);
        }

        private void menus_Click(object sender, EventArgs e)
        {
            String leMenu = (sender as ToolStripMenuItem).Tag.ToString();
            this.activateMenu(leMenu);
        }

        private void pnlInside_MouseEnter(object sender, EventArgs e)
        {
            Panel tmpPnl = (sender as Control).Parent as Panel;
            pnlBtns_MouseEnter(tmpPnl, e);
        }

        private void pnlInside_MouseLeave(object sender, EventArgs e)
        {
            Panel tmpPnl = (sender as Control).Parent as Panel;
            pnlBtns_MouseLeave(tmpPnl, e);
        }

        private void pnlInside_Click(object sender, EventArgs e)
        {
            Panel tmpPnl = (sender as Control).Parent as Panel;
            pnlBtns_Click(tmpPnl, e);
        }

        String _ancienMenu = "";
        public void activateMenu(String leMenu)
        {
            //Prise en compte du menu déjà ouvert
            if (leMenu.Equals(this._ancienMenu)) leMenu = "";
            this._ancienMenu = leMenu;

            //Retirer le focus à toutes les fenêtres

            //Masquer tous les menus
            this.pnlMenuXaryp.Visible = false;
            this.pnlMenuDebug.Visible = false;
            this.pnlBtnXaryp.BackColor = Color.AliceBlue;
            this.pnlMenuRecherche.Visible = false;
            this.pnlBtnSearch.BackColor = Color.AliceBlue;
            this.pnlMenuEncyclo.Visible = false;
            this.pnlBtnEncyclo.BackColor = Color.AliceBlue;
            this.pnlMenuEquipe.Visible = false;
            this.pnlBtnEquipe.BackColor = Color.AliceBlue;
            this.pnlMenuModules.Visible = false;
            this.pnlBtnModule.BackColor = Color.AliceBlue;
            this.pnlMenuJeu.Visible = false;
            this.pnlBtnJeu.BackColor = Color.AliceBlue;

            //Vérifier s'il s'agit d'un menu ou d'un sous menu
            if (leMenu.Contains("_"))
            {
                intFrmXaryp tmpForm = null;
                if (leMenu.Equals("xaryp_options")) { tmpForm = new frmOptions(); }
                if (leMenu.Equals("xaryp_apropos")) { tmpForm = new frmAbout(); }
                if (leMenu.Equals("search_pk")) { tmpForm = new frmRechercheAvancee(XarypApp.ModePiece.Pokemon); }
                if (leMenu.Equals("search_capa")) { tmpForm = new frmRechercheAvancee(XarypApp.ModePiece.Capacite); }
                if (leMenu.Equals("search_talent")) { tmpForm = new frmRechercheAvancee(XarypApp.ModePiece.Talent); }
                if (leMenu.Equals("search_objet")) { tmpForm = new frmRechercheAvancee(XarypApp.ModePiece.Objet); }
                if (leMenu.Equals("encyclo_carto")) { tmpForm = new frmCartographie(); }
                if (leMenu.Equals("encyclo_elevage")) { tmpForm = new frmElevage(null); }
                if (leMenu.Equals("encyclo_rubans")) { tmpForm = new frmRubans(); }
                if (leMenu.Equals("encyclo_shasse")) { tmpForm = new frmShiny(); }
                if (leMenu.Equals("equipe_avancee")) { tmpForm = new frmEquipe(); }
                if (leMenu.Equals("module_liste")) { tmpForm = new frmModules(); }
                if (leMenu.Equals("equipe_copier")) { XarypApp.getApp().saveTeamToClipboard(); }
                if (leMenu.Equals("equipe_coller")) { XarypApp.getApp().loadTeamFromClipboard(); this.activateMenu("equipe"); }
                if (leMenu.Equals("equipe_ouvrir")) { XarypApp.getApp().loadTeamFromFile(); this.activateMenu("equipe"); }
                //if (leMenu.Equals("equipe_ouvrir")) { tmpForm = new frmDossiersEquipe(); }
                if (leMenu.Equals("equipe_save")) { XarypApp.getApp().saveTeamToFile(); }
                if (leMenu.Equals("xaryp_exit")) this.Close();
                if (leMenu.StartsWith("jeu_"))
                {
                    //Extraire l'id du jeu
                    int idJeu = Int32.Parse(leMenu.Replace("jeu_", ""));

                    //Aller chercher le jeu
                    Jeu tmpJeu = Jeu.getById(idJeu);

                    //Le changer
                    XarypApp.getApp().SelectedJeu = tmpJeu;
                }

                if (leMenu.StartsWith("module_"))
                {
                    String[] elementsMenu = leMenu.Split('_');
                    intModule leModule = XarypApp.getApp().getModuleByName(elementsMenu[1]);
                    if (leModule != null)
                    {
                        tmpForm = leModule.getFormItemMenuPrincipal(elementsMenu[2]);
                    }
                }

                if (tmpForm != null)
                {
                    this.ajouterFenetre(tmpForm);
                }
            }
            else
            {
                if (leMenu.Equals("xaryp"))
                {
                    this.pnlBtnXaryp.BackColor = XarypApp.getApp().couleurSel;
                    this.pnlMenuXaryp.Visible = true;
                    #if DEBUG
                    this.pnlMenuDebug.Visible = true;
                    #endif
                }
                if (leMenu.Equals("recherche"))
                {
                    this.pnlBtnSearch.BackColor = XarypApp.getApp().couleurSel;
                    this.pnlMenuRecherche.Visible = true;
                    this.txtSearchFast.Focus();
                }
                if (leMenu.Equals("encyclo"))
                {
                    this.pnlBtnEncyclo.BackColor = XarypApp.getApp().couleurSel;
                    this.pnlMenuEncyclo.Visible = true;
                }
                if (leMenu.Equals("equipe"))
                {
                    this.pnlBtnEquipe.BackColor = XarypApp.getApp().couleurSel;
                    this.pnlMenuEquipe.Visible = true;
                }
                if (leMenu.Equals("modules"))
                {
                    this.pnlBtnModule.BackColor = XarypApp.getApp().couleurSel;
                    this.pnlMenuModules.Visible = true;
                }
                if (leMenu.Equals("jeu"))
                {
                    this.pnlBtnJeu.BackColor = XarypApp.getApp().couleurSel;
                    this.pnlMenuJeu.Visible = true;
                }
            }
        }

        public void changerJeu()
        {
            this.lblBtnJeu.Text = XarypApp.getApp().SelectedJeu.ToString();
            this.imgBtnJeu.Image = Outils.getBitmapFromString(XarypApp.getApp().SelectedJeu.image, ImagesMeta.ResourceManager);

            //Faire gameChanged sur chaque fenêtre ouverte
            this.imgMajOnglets.Visible = true;
            foreach(Panel itPnl in this._miniatures)
            {
                intFrmXaryp itFrm = itPnl.Tag as intFrmXaryp;
                this.imgMajOnglets.Left = 90;
                this.imgMajOnglets.Top = itPnl.Top + this.pnlFenetres.Top;
                Application.DoEvents();
                itFrm.gameChanged();
                Application.DoEvents();
            }
            this.imgMajOnglets.Visible = false;
        }

        #region gestion des fenetres

        private List<intFrmXaryp> _fenetres = new List<intFrmXaryp>();
        private List<Panel> _miniatures = new List<Panel>();
        public intFrmXaryp fenetreActive = null;
        public intFrmXaryp ajouterFenetre(intFrmXaryp laFenetre)
        {
            return this.ajouterFenetre(laFenetre, true);
        }
        public intFrmXaryp ajouterFenetre(intFrmXaryp laFenetre, Boolean directMaj)
        {
            //Vérifier d'abord s'il s'agit d'une fenetre unique
            if (laFenetre.isUnique())
            {
                foreach(intFrmXaryp itFrm in this._fenetres)
                {
                    if (laFenetre.GetType().Equals(itFrm.GetType()) && laFenetre.Equals(itFrm))
                    {
                        //Remettre le focus sur celle déjà ouverte
                        Form tmpForm = itFrm as Form;
                        tmpForm.Focus();
                        Form tmpNouvelleForm = laFenetre as Form;
                        tmpNouvelleForm.Dispose();
                        return tmpForm as intFrmXaryp;
                    }
                }
            }

            //Afficher la fenêtre
            this._fenetres.Add(laFenetre);
            Form laForm = laFenetre as Form;
            this.ajouterFenetreDansListe(laFenetre.getMiniature());
            laForm.MdiParent = this;
            laFenetre.optimalSize();
            if (directMaj) laFenetre.gameChanged();
            laForm.Show();
            return laFenetre;
        }

        public void retirerFenetre(intFrmXaryp laFenetre)
        {
            this._fenetres.Remove(laFenetre);
            Panel tmpPanel = null;
            foreach (Panel itPanel in this._miniatures)
            {
                if (itPanel.Tag == laFenetre)
                {
                    tmpPanel = itPanel;
                    break;
                }
            }
            this._miniatures.Remove(tmpPanel);
            tmpPanel.Dispose();
            this.majFenetres(true);
        }

        public void ajouterFenetreDansListe(Panel tmpPanel)
        {
            tmpPanel.Left = 0;
            tmpPanel.Width = 72;
            tmpPanel.Height = 30;
            tmpPanel.BorderStyle = BorderStyle.FixedSingle;
            tmpPanel.Top = this._miniatures.Count * (tmpPanel.Height + 1);
            tmpPanel.Parent = this.pnlFenetres;
            tmpPanel.Cursor = Cursors.Hand;
            tmpPanel.Click += pnlMiniature_Click;
            foreach(Control itControl in tmpPanel.Controls)
            {
                itControl.Click += pnlInsideMiniature_Click;
            }
            this._miniatures.Add(tmpPanel);
        }

        public frmRechercheAvancee obtenirFenetreRecherche(int leMode)
        {
            frmRechercheAvancee result = null;

            foreach(intFrmXaryp itFenetre in this._fenetres)
            {
                if (itFenetre is frmRechercheAvancee)
                {
                    frmRechercheAvancee tmpFenetre = itFenetre as frmRechercheAvancee;
                    if (tmpFenetre.ModePiece == leMode)
                    {
                        result = tmpFenetre;
                        break;
                    }
                }
            }

            return result;
        }

        public void majFenetres(bool refresh)
        {
            //Si refresh, on remet à la bonne place chaque fenetre
            if (refresh)
            {
                for(int it=0 ; it<this._miniatures.Count ; it++)
                {
                    this._miniatures[it].Top = it * (this._miniatures[it].Height + 1);
                }
            }

            //Remettre la fenetre active en bleu
            foreach(Panel tmpPanel in this._miniatures)
            {
                if (tmpPanel.Tag == this.fenetreActive)
                {
                    tmpPanel.BackColor = XarypApp.getApp().couleurSel;
                }
                else
                {
                    tmpPanel.BackColor = SystemColors.Control;
                }
            }

            //On ferme tout menu ouvert
            this.activateMenu("");
        }

        private void pnlMiniature_Click(object sender, EventArgs e)
        {
            Panel tmpPnl = sender as Panel;
            Form tmpForm = tmpPnl.Tag as Form;
            tmpForm.Focus();
        }

        private void pnlInsideMiniature_Click(object sender, EventArgs e)
        {
            Panel tmpPnl = (sender as Control).Parent as Panel;
            pnlMiniature_Click(tmpPnl, e);
        }

        private void frmPrincipale_MdiChildActivate(object sender, EventArgs e)
        {
            XarypApp.getApp().fenetre.fenetreActive = this.ActiveMdiChild as intFrmXaryp;
            XarypApp.getApp().fenetre.majFenetres(false);
        }

        public delegate void threadAddChangelogForm(String uneInfo, String uneUrl);
        public void addChangelogForm(String uneInfo, String uneUrl)
        {
            frmChangelog tmpForm = new frmChangelog();
            tmpForm.setInfo(uneInfo);
            tmpForm.setURL(uneUrl);
            this.ajouterFenetre(tmpForm);
        }

#endregion

        public frmRechercheSimple fenetreRechercheSimple = null;
        private void btnSearchFast_Click(object sender, EventArgs e)
        {
            bool wasNull = false;
            if (this.fenetreRechercheSimple == null)
            {
                fenetreRechercheSimple = new frmRechercheSimple();
                wasNull = true;
            }
            fenetreRechercheSimple.Texte = this.txtSearchFast.Text;
            if (wasNull)
            {
                this.ajouterFenetre(fenetreRechercheSimple);
            }
            else
            {
                this.activateMenu("");
                this.fenetreRechercheSimple.Focus();
            }
        }

        private void txtSearchFast_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSearchFast_Click(btnSearchFast, null);
            }
        }

        private void btnSQLFile_Click(object sender, EventArgs e)
        {
            //Demander quel fichier lire
            OpenFileDialog openFileDialog = new OpenFileDialog();
            String executablePath = Application.ExecutablePath.Replace('/', '\\');
            String path = executablePath.Substring(0, executablePath.LastIndexOf('\\'));
            openFileDialog.InitialDirectory = path;
            openFileDialog.Filter = "Fichiers SQL (*.sql)|*.sql|Tous les fichiers (*.*)|*.*";
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = openFileDialog.FileName;
                //Le transmettre à une fenêtre
                this.ajouterFenetre(new frmSQL(FileName));
            }

        }

        #region Equipe

        private void pnlBtnEquipe_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(Capacite)) || e.Data.GetDataPresent(typeof(Pokemon)) || e.Data.GetDataPresent(typeof(Objet)))
                this.activateMenu(pnlBtnEquipe.Tag.ToString());
        }

        private void EquipeOuverte_HardChange(object sender, EventArgs e)
        {
            this.actualiseEquipe();
        }

        private List<Control> _sesControlsEquipe = new List<Control>();
        private void actualiseEquipe()
        {
            if (this.pnlMenuEquipe.Visible) Outils.SuspendDrawing(this.pnlMenuEquipe);

            //Tout effacer
            foreach(Control it in this._sesControlsEquipe)
            {
                it.Dispose();
            }
            this._sesControlsEquipe.Clear();

            int currentTop = 5;
            int initialLeft = 95;
            int currentLeft = initialLeft;
            int delaiLeft = 260;
            int delaiTop = 180;
            foreach(PkmEquipe itPk in XarypApp.getApp().equipeOuverte.Pokemons)
            {
                //cmpPokeMini
                cmpPokemonMini tmpCmp = new cmpPokemonMini();
                tmpCmp.Left = currentLeft;
                tmpCmp.Top = currentTop;
                tmpCmp.Pokemon = itPk.Pokemon;
                tmpCmp.Parent = this.pnlMenuEquipe;
                this._sesControlsEquipe.Add(tmpCmp);

                //la croix pour enlever le poké
                PictureBox tmpImg = new PictureBox();
                tmpImg.Image = ImagesMeta.piece_suppr;
                tmpImg.SizeMode = PictureBoxSizeMode.StretchImage;
                tmpImg.Width = 15;
                tmpImg.Height = 15;
                tmpImg.Left = currentLeft + 220;
                tmpImg.Top = currentTop + 1;
                tmpImg.Cursor = Cursors.Hand;
                tmpImg.Tag = itPk.Pokemon;
                tmpImg.Click += enleverPokeImg_Click;
                tmpImg.Parent = this.pnlMenuEquipe;
                this._sesControlsEquipe.Add(tmpImg);

                //Définir le panel qui contiendra les capas et l'objet
                Panel tmpPnl = new Panel();
                tmpPnl.Tag = itPk;
                tmpPnl.Left = currentLeft;
                tmpPnl.Top = currentTop + 45;
                tmpPnl.Width = delaiLeft;
                tmpPnl.Height = 126;
                tmpPnl.Parent = this.pnlMenuEquipe;
                this._sesControlsEquipe.Add(tmpPnl);

                if (XarypApp.getApp().SelectedGeneration > 1)
                {
                    //Y inscrire l'objet
                    if (itPk.Objet != null)
                    {
                        cmpObjetLigne tmpObjetCmp = new cmpObjetLigne();
                        tmpObjetCmp.Objet = itPk.Objet;
                        tmpObjetCmp.Parent = tmpPnl;
                        tmpObjetCmp.Left = 0;
                        tmpObjetCmp.Top = 96;
                        tmpObjetCmp.AllowDrop = true;
                        tmpObjetCmp.Tag = 1;
                        tmpObjetCmp.DragEnter += objetCmp_DragEnter;
                        tmpObjetCmp.DragLeave += objetCmp_DragLeave;
                        tmpObjetCmp.DragDrop += objetCmp_DragDrop;
                    }
                    else
                    {
                        //Label ou drop l'objet
                        Label tmpLabel = new Label();
                        tmpLabel.AutoSize = false;
                        tmpLabel.Height = 30;
                        tmpLabel.Width = delaiLeft - 5;
                        tmpLabel.Top = 96;
                        tmpLabel.Left = 0;
                        tmpLabel.TextAlign = ContentAlignment.MiddleCenter;
                        tmpLabel.Text = "Glisser ici un Objet";
                        tmpLabel.BackColor = Color.White;
                        tmpLabel.AllowDrop = true;
                        tmpLabel.DragEnter += objetCmp_DragEnter;
                        tmpLabel.DragLeave += objetCmp_DragLeave;
                        tmpLabel.DragDrop += objetCmp_DragDrop;
                        tmpLabel.Parent = tmpPnl;
                        tmpLabel.Tag = null;
                    }
                }

                int currentTopInPnl = 0;
                foreach(Capacite itCapa in itPk.Capacites)
                {
                    cmpCapaciteLigne tmpObjetCmp = new cmpCapaciteLigne();
                    tmpObjetCmp.Capacite = itCapa;
                    tmpObjetCmp.Parent = tmpPnl;
                    tmpObjetCmp.Left = 0;
                    tmpObjetCmp.Top = currentTopInPnl;
                    tmpObjetCmp.AllowDrop = true;
                    tmpObjetCmp.Tag = itCapa;
                    tmpObjetCmp.DragEnter += capaciteCmp_DragEnter;
                    tmpObjetCmp.DragLeave += capaciteCmp_DragLeave;
                    tmpObjetCmp.DragDrop += capaciteCmp_DragDrop;

                    currentTopInPnl += 24;
                }
                if (itPk.Capacites.Count < 4)
                {
                    Label tmpLabel = new Label();
                    tmpLabel.AutoSize = false;
                    tmpLabel.Height = 24;
                    tmpLabel.Width = delaiLeft - 5;
                    tmpLabel.Top = currentTopInPnl;
                    tmpLabel.Left = 0;
                    tmpLabel.TextAlign = ContentAlignment.MiddleCenter;
                    tmpLabel.Text = "Glisser ici une Capacité";
                    tmpLabel.BackColor = Color.White;
                    tmpLabel.AllowDrop = true;
                    tmpLabel.DragEnter += capaciteCmp_DragEnter;
                    tmpLabel.DragLeave += capaciteCmp_DragLeave;
                    tmpLabel.DragDrop += capaciteCmp_DragDrop;
                    tmpLabel.Parent = tmpPnl;
                    tmpLabel.Tag = null;
                }

                //Préparation itération suivante
                currentLeft += delaiLeft;
                if (currentLeft > initialLeft + 2 * delaiLeft)
                {
                    currentTop += delaiTop;
                    currentLeft = initialLeft;
                }
            }

            if (XarypApp.getApp().equipeOuverte.Pokemons.Count < 6)
            {
                //Label ou drop les poké
                Label tmpLabel = new Label();
                tmpLabel.AutoSize = false;
                tmpLabel.Height = delaiTop - 5;
                tmpLabel.Width = delaiLeft - 5;
                tmpLabel.Top = currentTop;
                tmpLabel.Left = currentLeft;
                tmpLabel.TextAlign = ContentAlignment.MiddleCenter;
                tmpLabel.Text = "Glisser ici un Pokémon pour l'ajouter à l'équipe";
                tmpLabel.BackColor = Color.White;
                tmpLabel.AllowDrop = true;
                tmpLabel.DragEnter += addPokeLabel_DragEnter;
                tmpLabel.DragLeave += addPokeLabel_DragLeave;
                tmpLabel.DragDrop += addPokeLabel_DragDrop;
                tmpLabel.Parent = this.pnlMenuEquipe;
                this._sesControlsEquipe.Add(tmpLabel);
            }

            if (this.pnlMenuEquipe.Visible) Outils.ResumeDrawing(this.pnlMenuEquipe);
        }

        private void capaciteCmp_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(Capacite)))
            {
                Capacite tmpObj = (e.Data.GetData(typeof(Capacite)) as Capacite);
                Control tmpCmp = sender as Control;
                Panel tmpPnl = tmpCmp.Parent as Panel;
                PkmEquipe tmpPk = tmpPnl.Tag as PkmEquipe;
                if (tmpCmp.Tag == null)
                {
                    tmpPk.ajouterCapacite(tmpObj);
                }
                else
                {
                    tmpPk.remplacerCapacite(tmpObj, tmpCmp.Tag as Capacite);
                }
            }
        }

        private void capaciteCmp_DragLeave(object sender, EventArgs e)
        {
            Control tmpCmp = sender as Control;
            Panel tmpPnl = tmpCmp.Parent as Panel;
            tmpCmp.BackColor = (tmpCmp.Tag == null ? Color.White : tmpPnl.BackColor);
        }

        private void capaciteCmp_DragEnter(object sender, DragEventArgs e)
        {
            Control tmpCtl = sender as Control;
            if (e.Data.GetDataPresent(typeof(Capacite)))
            {
                tmpCtl.BackColor = XarypApp.getApp().couleurHover;
                e.Effect = DragDropEffects.Copy;
            }
        }

        private void objetCmp_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(Objet)))
            {
                Objet tmpObj = (e.Data.GetData(typeof(Objet)) as Objet);
                Control tmpCmp = sender as Control;
                Panel tmpPnl = tmpCmp.Parent as Panel;
                PkmEquipe tmpPk = tmpPnl.Tag as PkmEquipe;
                tmpPk.Objet = tmpObj;
            }
        }

        private void objetCmp_DragLeave(object sender, EventArgs e)
        {
            Control tmpCmp = sender as Control;
            Panel tmpPnl = tmpCmp.Parent as Panel;
            tmpCmp.BackColor = (tmpCmp.Tag == null ? Color.White : tmpPnl.BackColor);
        }

        private void objetCmp_DragEnter(object sender, DragEventArgs e)
        {
            Control tmpCtl = sender as Control;
            if (e.Data.GetDataPresent(typeof(Objet)))
            {
                tmpCtl.BackColor = XarypApp.getApp().couleurHover;
                e.Effect = DragDropEffects.Copy;
            }
        }

        private void enleverPokeImg_Click(object sender, EventArgs e)
        {
            PictureBox tmpImg = sender as PictureBox;
            Pokemon lePoke = tmpImg.Tag as Pokemon;
            XarypApp.getApp().equipeOuverte.supprimerPoke(lePoke);
        }

        private void addPokeLabel_DragLeave(object sender, EventArgs e)
        {
            Label tmpLabel = sender as Label;
            tmpLabel.BackColor = Color.White;
        }

        private void addPokeLabel_DragEnter(object sender, DragEventArgs e)
        {
            Label tmpLabel = sender as Label;
            if (e.Data.GetDataPresent(typeof(Pokemon)))
            {
                tmpLabel.BackColor = XarypApp.getApp().couleurHover;
                e.Effect = DragDropEffects.Copy;
            }
        }

        private void addPokeLabel_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(Pokemon)))
            {
                Pokemon tmpPk = (e.Data.GetData(typeof(Pokemon)) as Pokemon);
                XarypApp.getApp().equipeOuverte.ajouterPoke(tmpPk);
            }
        }

        #endregion

        private void btnSSCapa_Click(object sender, EventArgs e)
        {
            this.ajouterFenetre(new frmSousCapacite());
        }

        private void btnActuTiers_Click(object sender, EventArgs e)
        {
            this.ajouterFenetre(new frmTiers());
        }

        private void btn2G_Click(object sender, EventArgs e)
        {
            this.ajouterFenetre(new frmSerebii());
        }

        private void btnActuStem_Click(object sender, EventArgs e)
        {
            this.ajouterFenetre(new frmStem());
        }
    }
}
