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
    public partial class pcPkAlola : UserControl, intPiece
    {
        private bool _actif = true;
        public pcPkAlola()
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
            List<int> result = laListe;

            if (chkAlola.Checked)
            {
                result = BDPkmn.OBTENIRINSTANCE().getPokemonsSearch3(result, "t.Nom LIKE '%Alola%' OR (t.idPokemon > 721 AND t.idPokemon < 808) OR t.id IN (2181,2182)", BDPkmn.tables.Forme);
            }

            return result;
        }

        public intPiece duplicate()
        {
            intPiece tmpPiece = new pcPkAlola();
            tmpPiece.gameChanged();
            return tmpPiece;
        }

        public void gameChanged()
        {
            int selectedGen = XarypApp.getApp().SelectedGeneration;
            this.chkAlola.Enabled = (selectedGen == 7);
            if (!this.chkAlola.Enabled) this.chkAlola.Checked = false;
        }

        public string getCategory()
        {
            return "Pokémon";
        }

        public int getId()
        {
            return 4;
        }

        public void toggleBas()
        {
            this.chkAlola.Enabled = false;

            this._actif = false;
            this.imgCoin.Image = ImagesMeta.piece_drag;
        }

        public void toggleHaut()
        {
            this.chkAlola.Enabled = true;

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

        private void chkAlola_checkedChanged(object sender, EventArgs e)
        {
            if (this.Change != null) this.Change(this, e);
        }
    }
}
