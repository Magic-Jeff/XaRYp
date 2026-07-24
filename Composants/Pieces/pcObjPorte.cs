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
    public partial class pcObjPorte : UserControl, intPiece
    {
        private bool _actif = true;
        public pcObjPorte()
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
            List<int> result = BDPkmn.OBTENIRINSTANCE().getObjetsSearch3(laListe, "fl.idJeuExclusif = 0 OR fl.idJeuExclusif = " + XarypApp.getApp().SelectedJeu.id, XarypApp.getApp().SelectedSerieJeu,BDPkmn.tables.Localisation);
            return result;
        }

        public intPiece duplicate()
        {
            intPiece tmpPiece = new pcObjPorte();
            tmpPiece.gameChanged();
            return tmpPiece;
        }

        public void gameChanged()
        {
        }

        public string getCategory()
        {
            return "Objet";
        }

        public int getId()
        {
            return 401;
        }

        public void toggleBas()
        {

            this._actif = false;
            this.imgCoin.Image = ImagesMeta.piece_drag;
        }

        public void toggleHaut()
        {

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

        private void rdbPorte_CheckedChanged(object sender, EventArgs e)
        {
            if (this.Change != null) this.Change(this, e);
        }
    }
}
