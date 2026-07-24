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
    public partial class pcPkPorteObjet : UserControl, intPiece
    {
        private bool _actif = true;
        public pcPkPorteObjet()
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
            String sql = "t.idObjet > 0 AND (" + "t.idJeuExclusif = 0 OR t.idJeuExclusif = " + XarypApp.getApp().SelectedJeu.id + ")";
            List<int> result = BDPkmn.OBTENIRINSTANCE().getPokemonsSearch3(laListe, sql, BDPkmn.tables.Localisation);
            if (this.rdbPorteNon.Checked)
            {
                result = laListe.Except(result).ToList();
            }
            return result;
        }

        public intPiece duplicate()
        {
            intPiece tmpPiece = new pcPkPorteObjet();
            tmpPiece.gameChanged();
            return tmpPiece;
        }

        public void gameChanged()
        {
        }

        public string getCategory()
        {
            return "Pokémon";
        }

        public int getId()
        {
            return 115;
        }

        public void toggleBas()
        {
            this.rdbPorteOui.Enabled = false;
            this.rdbPorteNon.Enabled = false;

            this._actif = false;
            this.imgCoin.Image = ImagesMeta.piece_drag;
        }

        public void toggleHaut()
        {
            this.rdbPorteOui.Enabled = true;
            this.rdbPorteNon.Enabled = true;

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
