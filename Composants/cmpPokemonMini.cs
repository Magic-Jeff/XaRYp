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
    public partial class cmpPokemonMini : UserControl
    {
        public cmpPokemonMini()
        {
            InitializeComponent();
            this.Cliquable = true;
        }

        private List<int> _listeIdSource = null;
        public List<int> ListeIdSource { set { this._listeIdSource = value; } }

        private Pokemon _pokemon = null;
        public Pokemon Pokemon
        {   get { return this._pokemon; }
            set
            {
                if (value != null)
                {
                    this._pokemon = value;
                    this.lblNomForme.Text = value.NomForme;
                    this.lblNum.Text = Outils.intToStr(value.IdNational, 3, "0");
                    this.imgType1.Image = Outils.getBitmapFromString(BDPkmn.getStringFromIdType(value.Type1), ImagesMeta.ResourceManager);
                    this.imgType2.Image = Outils.getBitmapFromString(BDPkmn.getStringFromIdType(value.Type2), ImagesMeta.ResourceManager);
                    this.imgForme.Image = value.ImageMiniBmp;
                    if (value.ImageMiniBmp != null && value.ImageMiniBmp.Size.Width==32)
                    {
                        this.imgForme.SizeMode = PictureBoxSizeMode.CenterImage;
                    }
                    else
                    {
                        this.imgForme.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                }
                else
                {
                    //this.Cliquable = false;
                }
                this.lblNomForme.Visible = (value != null);
                this.lblNum.Visible = (value != null);
                this.imgType1.Visible = (value != null);
                this.imgType2.Visible = (value != null);
                this.imgForme.Visible = (value != null);
            }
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
                this.imgDrag.Image = ImagesMeta.piece_drag;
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
                this.BackColor = this.Parent.BackColor;
                this.imgDrag.Image = null;
            }
        }

        private void imgDrag_MouseDown(object sender, MouseEventArgs e)
        {
            this.imgDrag.DoDragDrop(this.Pokemon, DragDropEffects.Copy);
        }
    }

}
