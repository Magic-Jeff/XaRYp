using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Xaryp.Classes;
using Xaryp.Interfaces;

namespace Xaryp.Composants
{
    public partial class cmpCapaciteLigne : UserControl
    {
        private Dictionary<int, Panel> _lesChamps = new Dictionary<int, Panel>();
        public cmpCapaciteLigne()
        {
            InitializeComponent();
            this.Cliquable = true;

            this._lesChamps.Add(Capacite.Champ.Nom, pnlNom);
            this._lesChamps.Add(Capacite.Champ.Type, pnlType);
            this._lesChamps.Add(Capacite.Champ.Genre, pnlGenre);
            this._lesChamps.Add(Capacite.Champ.Puissance, pnlPuissance);
            this._lesChamps.Add(Capacite.Champ.Precision, pnlPrecision);
            this._lesChamps.Add(Capacite.Champ.Description, pnlDescription);
            this._lesChamps.Add(Capacite.Champ.Apprentissage, pnlApprentissage);
            this._lesChamps.Add(Capacite.Champ.STAB, pnlSTAB);
            this._lesChamps.Add(Capacite.Champ.Priorité, pnlPriorité);
        }

        private Capacite _capacite = null;
        public Capacite Capacite
        {   get { return this._capacite; }
            set
            {
                if (value != null)
                {
                    this._capacite = value;
                    this.lblNom.Text = value.Nom;
                    this.imgType.Image = Outils.getBitmapFromString(BDPkmn.getStringFromIdType(value.Type), ImagesMeta.ResourceManager);
                    this.imgGenre.Image = Outils.getBitmapFromString(BDPkmn.getStringFromIdGenre(value.Genre), ImagesMeta.ResourceManager);
                    this.lblPuissance.Text = (value.Puissance == 0 ? "---" : Outils.intToStr(value.Puissance, 3, " "));
                    this.lblPriorite.Text = (value.Priorite < 0) ? Outils.intToStr(value.Priorite, 3, " ") : " +" + value.Priorite;
                    this.lblPrecision.Text = (value.Precision == 0 ? "--- " : Outils.intToStr(value.Precision, 3, " ") + "%");
                    this.lblDescription.Text = value.Description;
                    //Apprentissage
                    if (!value.DataApprentissage.Equals(""))
                    {
                        this.lblApprentissage.Top = 7;
                        this.lblApprentissage.Left = 4;
                        this.lblSousEvol.Visible = false;
                        this.imgSSEvo.Visible = false;
                        String aAfficher = value.DataApprentissage;

                        if (value.DataApprentissageSSEvo > 0)
                        {
                            int idForme = value.DataApprentissageSSEvo;
                            Pokemon infosForme = BDPkmn.OBTENIRINSTANCE().getFormeInfos(idForme);
                            this.lblApprentissage.Top = 2;
                            this.lblApprentissage.Left = 24;
                            this.lblSousEvol.Visible = true;
                            this.lblSousEvol.Text = "par " + infosForme.NomForme;
                            this.lblSousEvol.Tag = infosForme;
                            this.imgSSEvo.Visible = true;
                            this.imgSSEvo.Image = infosForme.ImageMiniBmp;
                            this.imgSSEvo.Tag = infosForme;
                        }

                        if (value.DataApprentissageSSerie > 0)
                        {
                            int idSerie = value.DataApprentissageSSerie;
                            SerieJeu laSerie = BDPkmn.OBTENIRINSTANCE().getSerieJeu(idSerie);
                            aAfficher = aAfficher + " (" + laSerie.Sigle + ")";
                        }

                        this.lblApprentissage.Text = aAfficher;
                    }
                    //STAB
                    this.lblSTAB.Text = (value.STAB == 0 ? "---" : Outils.intToStr(value.STAB, 3, " "));
                    if (value.STAB == value.Puissance)
                    {
                        this.lblSTAB.Font = new System.Drawing.Font("OCR A Extended", 11.25F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
                    }

                    this.leToolTip.SetToolTip(this.lblNom, value.Description);
                    this.leToolTip.SetToolTip(this.imgType, value.Description);
                    this.leToolTip.SetToolTip(this.imgGenre, value.Description);
                    this.leToolTip.SetToolTip(this.lblPuissance, value.Description);
                    this.leToolTip.SetToolTip(this.lblPrecision, value.Description);
                    this.leToolTip.SetToolTip(this.lblDescription, value.Description);
                }

                this.pnlNom.Visible = (value != null);
                this.pnlType.Visible = (value != null);
                this.pnlGenre.Visible = (value != null);
                this.pnlPuissance.Visible = (value != null);
                this.pnlPrecision.Visible = (value != null);
                this.pnlPriorité.Visible = (value != null);
            }
        }

        public void setChamps(List<int> lesChamps)
        {
            foreach(Panel it in this._lesChamps.Values)
            {
                it.Visible = false;
            }
            int positionX = 0;
            foreach(int it in lesChamps)
            {
                Panel tmpPnl = this._lesChamps[it];
                tmpPnl.Visible = true;
                tmpPnl.Left = positionX;
                positionX += Capacite.Champ.getTaille(it);
            }
            this.Width = positionX;
        }

        private bool _canBeClick = false;
        public bool Cliquable
        {
            set
            {
                if (value != this._canBeClick)
                {
                    this._canBeClick = value;
                    if (value)
                    {
                        this.Cursor = Cursors.Hand;
                    }
                    else
                    {
                        this.Cursor = Cursors.Default;
                    }
                }
            }
        }

        private void cmpCapaciteAff_MouseEnter(object sender, EventArgs e)
        {
            if (this._canBeClick)
            {
                this.BackColor = XarypApp.getApp().couleurHover;
                this.imgDrag.Image = ImagesMeta.piece_drag;
            }
        }

        private void cmpCapaciteAff_Click(object sender, EventArgs e)
        {
            if (this._canBeClick)
            {
                //Lancer la fenetre frmCapacite
                frmCapacite tmpFrm = new frmCapacite();
                tmpFrm.Capacite = this.Capacite;
                tmpFrm = XarypApp.getApp().fenetre.ajouterFenetre(tmpFrm) as frmCapacite;
                if (this.Capacite.DataApprentissage.Contains("EggMove") && this.Capacite.PkmAssocie != null)
                {
                    tmpFrm.selectionOnglet(2);
                    tmpFrm.setGroupesOeuf(this.Capacite.PkmAssocie.GroupesOeuf);
                }
            }
        }

        private void cmpCapaciteAff_MouseLeave(object sender, EventArgs e)
        {
            if (this._canBeClick)
            {
                this.BackColor = this.Parent.BackColor;
                this.imgDrag.Image = null;
            }
        }

        private void lblSousEvol_MouseEnter(object sender, EventArgs e)
        {
            if (this._canBeClick)
            {
                lblSousEvol.BackColor = XarypApp.getApp().couleurHover;
            }
        }

        private void lblSousEvol_Click(object sender, EventArgs e)
        {
            if (this._canBeClick)
            {
                if (this.lblSousEvol.Tag is Pokemon)
                {
                    //Lancer la fenetre frmPokemon
                    frmPokemon tmpFrm = new frmPokemon();
                    tmpFrm.Pokemon = this.lblSousEvol.Tag as Pokemon;
                    XarypApp.getApp().fenetre.ajouterFenetre(tmpFrm);
                }
                if (this.lblSousEvol.Tag is SerieJeu)
                {
                    //Changer de jeu
                }
            }
        }

        private void lblSousEvol_MouseLeave(object sender, EventArgs e)
        {
            if (this._canBeClick)
            {
                lblSousEvol.BackColor = SystemColors.Control;
            }
        }

        private void lblNom_MouseDown(object sender, MouseEventArgs e)
        {
            lblNom.DoDragDrop(this.Capacite, DragDropEffects.Copy);
        }
    }

}
