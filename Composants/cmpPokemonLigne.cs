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
    public partial class cmpPokemonLigne : UserControl
    {
        private Dictionary<int, Panel> _lesChamps = new Dictionary<int, Panel>();
        public cmpPokemonLigne()
        {
            InitializeComponent();
            this.Cliquable = true;

            this._lesChamps.Add(Pokemon.Champ.IdNational, pnlNumero);
            this._lesChamps.Add(Pokemon.Champ.Nom, pnlNom);
            this._lesChamps.Add(Pokemon.Champ.Types, pnlTypes);
            this._lesChamps.Add(Pokemon.Champ.Poids, pnlPoids);
            this._lesChamps.Add(Pokemon.Champ.BSPV, pnlBSPV);
            this._lesChamps.Add(Pokemon.Champ.BSAttaque, pnlBSAttaque);
            this._lesChamps.Add(Pokemon.Champ.BSDefense, pnlBSDefense);
            this._lesChamps.Add(Pokemon.Champ.BSAttSpe, pnlBSAttSpe);
            this._lesChamps.Add(Pokemon.Champ.BSDefSpe, pnlBSDefSpe);
            this._lesChamps.Add(Pokemon.Champ.BSVitesse, pnlBSVitesse);
            this._lesChamps.Add(Pokemon.Champ.Couleur, pnlCouleur);
        }

        private List<int> _listeIdSource = null;
        public List<int> ListeIdSource { set { this._listeIdSource = value; } }

        private Pokemon _pokemon = null;
        public Pokemon Pokemon
        {   get { return this._pokemon; }
            set
            {
                this._pokemon = value;

                this.lblNomForme.Text = value.NomForme;

                this.lblNum.Text = Outils.intToStr(value.IdNational, 3, "0");

                this.imgType1.Image = Outils.getBitmapFromString(BDPkmn.getStringFromIdType(value.Type1), ImagesMeta.ResourceManager);
                this.imgType2.Image = Outils.getBitmapFromString(BDPkmn.getStringFromIdType(value.Type2), ImagesMeta.ResourceManager);

                this.imgForme.Image = value.ImageMiniBmp;

                this.lblPoids.Text = value.Poids + " kg";

                this.lblBSAttaque.Text = Outils.intToStr(value.BsAttaque, 3, " ");
                this.lblTraitBSAttaque.Width = this.bsToTaille(value.BsAttaque);
                this.lblTraitBSAttaque.BackColor = this.bsToCouleur(value.BsAttaque);

                this.lblBSPV.Text = Outils.intToStr(value.BsPV, 3, " ");
                this.lblTraitBSPV.Width = this.bsToTaille(value.BsPV);
                this.lblTraitBSPV.BackColor = this.bsToCouleur(value.BsPV);

                this.lblBSDefense.Text = Outils.intToStr(value.BsDefense, 3, " ");
                this.lblTraitBSDefense.Width = this.bsToTaille(value.BsDefense);
                this.lblTraitBSDefense.BackColor = this.bsToCouleur(value.BsDefense);

                this.lblBSAttSpe.Text = Outils.intToStr(value.BsAttSpe, 3, " ");
                this.lblTraitBSAttSpe.Width = this.bsToTaille(value.BsAttSpe);
                this.lblTraitBSAttSpe.BackColor = this.bsToCouleur(value.BsAttSpe);
                this.lblNomBSAttSpe.Text = (XarypApp.getApp().SelectedGeneration < 3 ? "Spécial" : "Att. Spé.");

                this.lblBSDefSpe.Text = Outils.intToStr(value.BsDefSpe, 3, " ");
                this.lblTraitBSDefSpe.Width = this.bsToTaille(value.BsDefSpe);
                this.lblTraitBSDefSpe.BackColor = this.bsToCouleur(value.BsDefSpe);
                this.lblNomBSDefSpe.Text = (XarypApp.getApp().SelectedGeneration < 3 ? "Spécial" : "Déf. Spé.");

                this.lblBSVitesse.Text = Outils.intToStr(value.BsVitesse, 3, " ");
                this.lblTraitBSVitesse.Width = this.bsToTaille(value.BsVitesse);
                this.lblTraitBSVitesse.BackColor = this.bsToCouleur(value.BsVitesse);

                this.lblCouleur.Text = value.Couleur;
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
                positionX += Pokemon.Champ.getTaille(it);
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

        private void cmpPokemonAff_MouseEnter(object sender, EventArgs e)
        {
            if (this._canBeClick)
            {
                this.BackColor = XarypApp.getApp().couleurHover;
                this.imgForme.Image = ImagesMeta.piece_drag;
            }
        }

        private void cmpPokemonAff_Click(object sender, EventArgs e)
        {
            if (this._canBeClick)
            {
                //Lancer la fenetre frmPokemon
                frmPokemon tmpFrm = new frmPokemon();
                tmpFrm.ListeIdSource = this._listeIdSource;
                tmpFrm.Pokemon = this.Pokemon;
                XarypApp.getApp().fenetre.ajouterFenetre(tmpFrm,false);
            }
        }

        private void cmpPokemonAff_MouseLeave(object sender, EventArgs e)
        {
            if (this._canBeClick)
            {
                this.BackColor = SystemColors.Control;
                this.imgForme.Image = this.Pokemon.ImageMiniBmp;
            }
        }

        private int bsToTaille(int bs)
        {
            if (bs < 60) return 10;
            if (bs > 150) return 100;
            return bs - 50;
        }

        private Color bsToCouleur(int bs)
        {
            if (bs > 110) return Color.Green;
            if (bs < 60) return Color.Red;
            return Color.Orange;
        }

        private void imgForme_MouseDown(object sender, MouseEventArgs e)
        {
            imgForme.DoDragDrop(this.Pokemon, DragDropEffects.Copy);
        }
    }

}
