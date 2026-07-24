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
    public partial class pcCapaGenre : UserControl, intPiece
    {
        private bool _actif = true;
        private int _genreChoisi = 1;
        public pcCapaGenre()
        {
            InitializeComponent();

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
            String sql = "t.genre=" + this._genreChoisi;
            List<int> result = BDPkmn.OBTENIRINSTANCE().getCapacitesSearch3(laListe, sql);
            return result;
        }

        public intPiece duplicate()
        {
            intPiece tmpPiece = new pcCapaGenre();
            tmpPiece.gameChanged();
            return tmpPiece;
        }

        public void gameChanged()
        {
        }

        public string getCategory()
        {
            return "Capacité";
        }

        public int getId()
        {
            return 201;
        }

        public void toggleBas()
        {
            this.imgGenreChoisi.Cursor = Cursors.Default;

            this._actif = false;
            this.imgCoin.Image = ImagesMeta.piece_drag;
        }

        public void toggleHaut()
        {
            this.imgGenreChoisi.Cursor = Cursors.Hand;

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

        private void imgGenres_Click(object sender, EventArgs e)
        {
            if (this._actif)
            {
                PictureBox tmpImg = sender as PictureBox;
                int tag = Int16.Parse(tmpImg.Tag.ToString());

                if (tag != 0)
                {
                    this._genreChoisi = tag;
                    this.imgGenreChoisi.Image = Outils.getBitmapFromString(BDPkmn.getStringFromIdGenre(tag), ImagesMeta.ResourceManager);
                    if (this.Change != null) this.Change(this, e);
                }
                this.pnlGenres.Visible = (tag == 0);
                this.imgGenreChoisi.Visible = (tag != 0);
            }
        }
    }
}
