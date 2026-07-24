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

namespace Xaryp.Composants.Pieces
{
    public partial class pcAllType : UserControl, intPiece
    {
        private int _modePiece = XarypApp.ModePiece.Pokemon;
        private bool _actif = true;
        private int _typeChoisi = 10;
        private bool _non = false;
        public pcAllType(int unModePiece)
        {
            InitializeComponent();

            this._modePiece = unModePiece;

            this.toggleBas();
        }

        public event EventHandler CrossClick;
        public event EventHandler Change;

        public String saveToString()
        {
            return "";
        }

        public void loadFromString(String save, int version)
        {

        }
        public List<int> applySql(List<int> laListe)
        {
            List<int> result = laListe;

            switch (this._modePiece)
            {
                case XarypApp.ModePiece.Pokemon:
                {
                    String sql = "(t.idType1=" + this._typeChoisi + " OR t.idType2=" + this._typeChoisi + ")";
                    result = BDPkmn.OBTENIRINSTANCE().getPokemonsSearch3(laListe, sql, BDPkmn.tables.Type);
                    break;
                }
                case XarypApp.ModePiece.Capacite:
                {
                    String sql = "t.type=" + this._typeChoisi;
                    result = BDPkmn.OBTENIRINSTANCE().getCapacitesSearch3(laListe, sql);
                    break;
                }
            }

            if (this._non)
            {
                result = laListe.Except(result).ToList();
            }

            return result;
        }

        public intPiece duplicate()
        {
            intPiece tmpPiece = new pcAllType(this._modePiece);
            tmpPiece.gameChanged();
            return tmpPiece;
        }

        public void gameChanged()
        {
            this.imgType1.Visible = (XarypApp.getApp().SelectedSerieJeu > 2);
            this.imgType17.Visible = (XarypApp.getApp().SelectedSerieJeu > 2);
            this.imgType6.Visible = (XarypApp.getApp().SelectedSerieJeu > 12);

            if (XarypApp.getApp().SelectedSerieJeu == 1 && (this._typeChoisi == 1 || this._typeChoisi == 17)) this.imgTypes_Click(this.imgType10, null);
            if (XarypApp.getApp().SelectedSerieJeu < 13 && (this._typeChoisi == 6)) this.imgTypes_Click(this.imgType10, null);
        }

        public string getCategory()
        {
            return "Pokémon";
        }

        public int getId()
        {
            return 2;
        }

        public void toggleBas()
        {
            this.imgTypeChoisi.Cursor = Cursors.Default;
            this.imgNon.Cursor = Cursors.Default;

            this._actif = false;
            this.imgCoin.Image = ImagesMeta.piece_drag;
        }

        public void toggleHaut()
        {
            this.imgTypeChoisi.Cursor = Cursors.Hand;
            this.imgNon.Cursor = Cursors.Hand;

            this._actif = true;
            this.imgCoin.Image = ImagesMeta.piece_suppr;
        }

        private void imgCoin_MouseDown(object sender, MouseEventArgs e)
        {
            if (!this._actif) imgCoin.DoDragDrop(this, DragDropEffects.Copy);
        }

        private void imgCoin_Click(object sender, EventArgs e)
        {
            if (this._actif && this.CrossClick != null) this.CrossClick(this, e); 
        }

        private void imgTypes_Click(object sender, EventArgs e)
        {
            if (this._actif)
            {
                PictureBox tmpImg = sender as PictureBox;
                int tag = Int16.Parse(tmpImg.Tag.ToString());

                if (tag != 0)
                {
                    this._typeChoisi = tag;
                    this.imgTypeChoisi.Image = Outils.getBitmapFromString(BDPkmn.getStringFromIdType(tag), ImagesMeta.ResourceManager);
                    if (this.Change != null) this.Change(this, e);
                }
                this.pnlTypes.Visible = (tag == 0);
                this.imgTypeChoisi.Visible = (tag != 0);
            }
        }

        private void imgNon_Click(object sender, EventArgs e)
        {
            if (this._actif)
            {
                this._non = !this._non;
                if (this._non)
                {
                    this.BackColor = Color.LightSalmon;
                    this.imgNon.Image = ImagesMeta.piece_oui;
                    this.lblTitre.Text = "Dont le type n'est pas :";
                }
                else
                {
                    this.BackColor = SystemColors.Control;
                    this.imgNon.Image = ImagesMeta.piece_non;
                    this.lblTitre.Text = "Dont le type est :";
                }
                if (this.Change != null) this.Change(this, e);
            }
        }
    }
}
