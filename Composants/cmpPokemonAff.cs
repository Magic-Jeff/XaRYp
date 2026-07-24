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
    public partial class cmpPokemonAff : UserControl
    {
        public cmpPokemonAff()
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
                this._pokemon = value;
                this.lblNomForme.Text = value.NomForme;
                this.lblNum.Text = Outils.intToStr(value.IdNational, 3, "0");
                this.imgType1.Image = Outils.getBitmapFromString(BDPkmn.getStringFromIdType(value.Type1), ImagesMeta.ResourceManager);
                this.imgType2.Image = Outils.getBitmapFromString(BDPkmn.getStringFromIdType(value.Type2), ImagesMeta.ResourceManager);
                this.imgForme.Image = value.ImageBmp;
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
                //this.BackColor = SystemColors.Control;
                this.BackColor = Color.Transparent;
                this.imgDrag.Image = null;
            }
        }

        private void imgDrag_MouseDown(object sender, MouseEventArgs e)
        {
            this.imgDrag.DoDragDrop(this.Pokemon, DragDropEffects.Copy);
        }
    }

}
