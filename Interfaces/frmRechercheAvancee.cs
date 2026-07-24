using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Xaryp.Classes;
using Xaryp.Composants;

namespace Xaryp.Interfaces
{
    public partial class frmRechercheAvancee : Form, intFrmXaryp
    {
        private int _sonMode;
        public int ModePiece { get { return this._sonMode; } }

        public frmRechercheAvancee(int mode)
        {
            InitializeComponent();

            this._sonMode = mode;
            this.listePkmns1.ModePiece = mode;
            switch (this._sonMode)
            {
                case XarypApp.ModePiece.Pokemon: { this.Text = "Recherche avancée de Pokémon"; this.lblMiniature2.Text = "Pokémon"; break; }
                case XarypApp.ModePiece.Capacite: { this.Text = "Recherche avancée de Capacité"; this.lblMiniature2.Text = "Capacité"; break; }
                case XarypApp.ModePiece.Talent: { this.Text = "Recherche avancée de Talent"; this.lblMiniature2.Text = "Talent"; break; }
                case XarypApp.ModePiece.Objet: { this.Text = "Recherche avancée d'Objet"; this.lblMiniature2.Text = "Objet"; break; }
            }

            tbcPrincipal.ItemSize = new Size(0, 1);
            tbcPrincipal.SizeMode = TabSizeMode.Fixed;

            this.majPiecesHaut();
        }

        public void gameChanged()
        {
            foreach (intPiece it in this._lesPiecesDispo)
            {
                it.gameChanged();
            }
            foreach (List<intPiece> tmpList in this._lesPiecesHaut)
            {
                foreach (intPiece it in tmpList)
                {
                    it.gameChanged();
                }
            }
            if (this._enRecherche) this.rechercher();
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

        public void optimalSize()
        {
            int optimalHeight = this.ParentForm.Height - 43;
            if (optimalHeight < 580) optimalHeight = 580;
            this.Height = optimalHeight;

            int optimalWidth = this.ParentForm.Width - 111;
            if (optimalWidth < 300) optimalWidth = 300;
            this.Width = optimalWidth;

            this.loadPiecesBas();
            Application.DoEvents();
            this.listePkmns1.optimalSize();
        }

        private void frmRecherchePk_FormClosed(object sender, FormClosedEventArgs e)
        {
            XarypApp.getApp().fenetre.retirerFenetre(this);
        }

        #region Pieces

        private List<List<intPiece>> _lesPiecesHaut = new List<List<intPiece>>();
        private List<Control> _controlsPiecesHaut = new List<Control>();
        private List<intPiece> _lesPiecesDispo = new List<intPiece>();

        private void majPiecesHaut()
        {
            this.pnlPieces.VerticalScroll.Value = 0;
            this.pnlPieces.HorizontalScroll.Value = 0;

            foreach (Control itControl in this._controlsPiecesHaut)
            {
                itControl.Dispose();
            }
            this._controlsPiecesHaut.Clear();

            bool firstList = true;
            int currentX = 1;
            int currentY = 1;
            Panel tmpPanel;
            Label tmpLabel;
            foreach (List<intPiece> itList in this._lesPiecesHaut)
            {
                //Si c'est pas la première, placer la barre verticale ET à gauche
                if (!firstList)
                {
                    tmpPanel = new Panel();
                    tmpPanel.Left = currentX;
                    tmpPanel.Top = 26;
                    tmpPanel.Width = 20;
                    tmpPanel.Height = 150;
                    tmpPanel.BackColor = Color.Gray;
                    tmpLabel = new Label();
                    tmpLabel.Text = "ET";
                    tmpLabel.TextAlign = ContentAlignment.MiddleCenter;
                    tmpLabel.Dock = DockStyle.Fill;
                    tmpLabel.Parent = tmpPanel;
                    tmpPanel.Parent = this.pnlPieces;
                    this._controlsPiecesHaut.Add(tmpPanel);
                    currentX += 25;
                }
                firstList = false;

                //Placer la barre horizontale drop OU
                tmpPanel = new Panel();
                tmpPanel.Left = currentX;
                tmpPanel.Top = currentY;
                tmpPanel.Width = 200;
                tmpPanel.Height = 20;
                tmpPanel.BackColor = Color.White;
                tmpPanel.BackgroundImage = ImagesMeta.piece_OUvide;
                tmpPanel.Tag = itList;
                tmpPanel.AllowDrop = true;
                tmpPanel.DragDrop += barreOU_DragDrop;
                tmpPanel.DragEnter += barres_DragEnter;
                tmpPanel.DragOver += barres_DragOver;
                tmpPanel.DragLeave += barres_DragLeave;
                tmpPanel.Parent = this.pnlPieces;
                this._controlsPiecesHaut.Add(tmpPanel);
                currentY += 25;

                //Placer chaque piece
                bool firstPiece = true;
                foreach (intPiece itPiece in itList)
                {
                    //Si c'est pas la première, placer la barre horizontale OU
                    if (!firstPiece)
                    {
                        tmpPanel = new Panel();
                        tmpPanel.Left = currentX;
                        tmpPanel.Top = currentY;
                        tmpPanel.Width = 200;
                        tmpPanel.Height = 20;
                        tmpPanel.BackColor = Color.Gray;
                        tmpLabel = new Label();
                        tmpLabel.Text = "OU";
                        tmpLabel.TextAlign = ContentAlignment.MiddleCenter;
                        tmpLabel.Dock = DockStyle.Fill;
                        tmpLabel.Parent = tmpPanel;
                        tmpPanel.Parent = this.pnlPieces;
                        this._controlsPiecesHaut.Add(tmpPanel);
                        currentY += 25;
                    }
                    firstPiece = false;


                    //Placer la pièce
                    UserControl tmpControl = itPiece as UserControl;
                    tmpControl.Parent = this.pnlPieces;
                    tmpControl.Left = currentX;
                    tmpControl.Top = currentY;
                    currentY += 155;
                }

                currentY = 1;
                currentX += 205;

            }

            //Placer la barre verticale drop ET
            tmpPanel = new Panel();
            tmpPanel.Left = currentX;
            tmpPanel.Top = 26;
            tmpPanel.Width = 20;
            tmpPanel.Height = 150;
            tmpPanel.BackColor = Color.White;
            tmpPanel.BackgroundImage = ImagesMeta.piece_ETvide;
            tmpPanel.Tag = "ET";
            tmpPanel.AllowDrop = true;
            tmpPanel.DragDrop += barreET_DragDrop;
            tmpPanel.DragEnter += barres_DragEnter;
            tmpPanel.DragOver += barres_DragOver;
            tmpPanel.DragLeave += barres_DragLeave;
            tmpPanel.Parent = this.pnlPieces;
            this._controlsPiecesHaut.Add(tmpPanel);
        }

        private void barreET_DragDrop(object sender, DragEventArgs e)
        {
            intPiece tmpPiece = (e.Data.GetData(e.Data.GetFormats()[0]) as intPiece).duplicate();
            tmpPiece.CrossClick += pieces_CrossClick;
            tmpPiece.Change += pieces_Change;
            tmpPiece.toggleHaut();

            //Ajouter la pièce dans les listes
            List<intPiece> tmpList = new List<intPiece>();
            UserControl tmpControl = tmpPiece as UserControl;
            tmpList.Add(tmpPiece);
            tmpControl.Tag = tmpList;
            this._lesPiecesHaut.Add(tmpList);
            this.majPiecesHaut();
        }

        private void barreOU_DragDrop(object sender, DragEventArgs e)
        {
            intPiece tmpPiece = (e.Data.GetData(e.Data.GetFormats()[0]) as intPiece).duplicate();
            tmpPiece.CrossClick += pieces_CrossClick;
            tmpPiece.Change += pieces_Change;
            tmpPiece.toggleHaut();

            //Ajouter la pièce dans les listes
            Panel tmpPanel = sender as Panel;
            List<intPiece> tmpList = tmpPanel.Tag as List<intPiece>;
            UserControl tmpControl = tmpPiece as UserControl;
            tmpList.Insert(0, tmpPiece);
            tmpControl.Tag = tmpList;
            this.majPiecesHaut();
        }

        private void barres_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Copy;
        }

        private void barres_DragOver(object sender, DragEventArgs e)
        {
            if (e.Effect != DragDropEffects.None)
            {
                Panel tmpPnl = sender as Panel;
                tmpPnl.BackColor = XarypApp.getApp().couleurHover;
            }
        }

        private void barres_DragLeave(object sender, EventArgs e)
        {
            Panel tmpPnl = sender as Panel;
            tmpPnl.BackColor = Color.White;
        }

        private void pieces_CrossClick(object sender, EventArgs e)
        {
            UserControl tmpControl = sender as UserControl;
            intPiece tmpPiece = sender as intPiece;
            List<intPiece> tmpList = tmpControl.Tag as List<intPiece>;
            tmpList.Remove(tmpPiece);
            if (tmpList.Count == 0)
            {
                this._lesPiecesHaut.Remove(tmpList);
            }
            tmpControl.Dispose();

            if (this._enRecherche)
            {
                this.btnSearch_Click(sender, e);
            }
            else
            {
                this.majPiecesHaut();
            }
        }

        private void pieces_Change(object sender, EventArgs e)
        {
            if (this._enRecherche) this.rechercher();
        }

        private void loadPiecesBas()
        {
            if (this._lesPiecesDispo.Count == 0)
            {
                this._lesPiecesDispo = XarypApp.getApp().getPieces(this._sonMode);
            }

            int currentY = 1;
            int currentX = 1;
            foreach (UserControl itControl in this._lesPiecesDispo)
            {
                itControl.Top = currentY;
                itControl.Left = currentX;
                itControl.Parent = tabPieces;

                currentX += 205;
                if (currentX + 200 > this.Width)
                {
                    currentX = 1;
                    currentY += 155;
                }
            }
        }

        #endregion

        private bool _enRecherche = false;
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!this._enRecherche)
            {
                this.rechercher();
                this.tbcPrincipal.SelectedIndex = 1;
                this.btnSearch.Text = "Modifier la recherche";
                this.lblSearch.Text = "Modifiez les éléments de votre recherche, ou redéfinissez-la complètement en cliquant ici ";
            }
            else
            {
                this.tbcPrincipal.SelectedIndex = 0;
                this.majPiecesHaut();
                this.btnSearch.Text = "Rechercher !";
                this.lblSearch.Text = "Glissez-déposez des éléments de recherche pour affiner votre recherche et ensuite cliquez ";
            }

            this._enRecherche = !this._enRecherche;
        }

        private List<Label> _lesLabelsHaut = new List<Label>();
        private void rechercher()
        {
            //Initialiser la liste des identifiants
            List<int> previousList = new List<int>();
            switch (this._sonMode)
            {
                case XarypApp.ModePiece.Pokemon:
                    {
                        previousList = BDPkmn.OBTENIRINSTANCE().getAllFormeIds();
                        break;
                    }
                case XarypApp.ModePiece.Capacite:
                    {
                        previousList = BDPkmn.OBTENIRINSTANCE().getAllCapaciteIds();
                        break;
                    }
                case XarypApp.ModePiece.Talent:
                    {
                        previousList = BDPkmn.OBTENIRINSTANCE().getAllTalentIds();
                        break;
                    }
                case XarypApp.ModePiece.Objet:
                    {
                        previousList = BDPkmn.OBTENIRINSTANCE().getAllObjetIds();
                        break;
                    }
            }

            //Préparer l'affichage des listes
            foreach (Control it in this._controlsPiecesHaut)
            {
                if (it.Tag != null)
                {
                    if ("ET".Equals(it.Tag.ToString()))
                    {
                        it.Visible = false;
                    }
                }
            }
            foreach (Label it in this._lesLabelsHaut)
            {
                it.Dispose();
            }
            this._lesLabelsHaut.Clear();

            //Pour chaque liste
            foreach (List<intPiece> itList in this._lesPiecesHaut)
            {
                List<int> interList = new List<int>();

                foreach (intPiece itPiece in itList)
                {
                    List<int> resultList = itPiece.applySql(previousList);
                    foreach (int it in resultList)
                    {
                        if (!interList.Contains(it)) interList.Add(it);
                    }
                }

                previousList = interList;

                foreach (Control it in this._controlsPiecesHaut)
                {
                    if (it.Tag == itList)
                    {
                        (it as Panel).BackgroundImage = null;
                        Label tmpLabel = new Label();
                        tmpLabel.Dock = DockStyle.Fill;
                        tmpLabel.Parent = it;
                        tmpLabel.TextAlign = ContentAlignment.MiddleCenter;
                        tmpLabel.Text = previousList.Count.ToString() + " résultat" + (previousList.Count == 1 ? "" : "s");
                        this._lesLabelsHaut.Add(tmpLabel);
                    }
                }
            }

            this.listePkmns1.setListe(previousList);
            this._lastRecherche = previousList;
        }

        private void pnlPieces_MouseHover(object sender, EventArgs e)
        {
            pnlPieces.Focus();
        }

        private List<int> _lastRecherche = new List<int>();

        public List<int> DerniereRecherche { get { return this._lastRecherche; } }
    }
}
