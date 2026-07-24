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
    public partial class pcPkNumero : UserControl, intPiece
    {
        private bool _actif = true;
        public pcPkNumero()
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

            Pokedex dexChoisi = this.cmbDex.SelectedItem as Pokedex;

            if (dexChoisi.Id == 0)
            {
                if (this.rdbPresent.Checked) return result;
                result = BDPkmn.OBTENIRINSTANCE().getPokemonsSearch3(laListe, "t.idPokemon = " + this.updNumero.Value.ToString(), BDPkmn.tables.Forme);
            }
            else
            {
                String condition = "t.idPokedex = " + dexChoisi.Id.ToString();
                if (this.rdbNum.Checked) condition += " AND t.Numero = " + this.updNumero.Value.ToString();
                result = BDPkmn.OBTENIRINSTANCE().getPokemonsSearch3(laListe, condition, BDPkmn.tables.Pokedex);
            }

            return result;
        }

        public intPiece duplicate()
        {
            intPiece tmpPiece = new pcPkNumero();
            tmpPiece.gameChanged();
            return tmpPiece;
        }

        public void gameChanged()
        {
            //Réinitialiser la liste des dex
            this.cmbDex.Items.Clear();
            this.cmbDex.Items.AddRange(BDPkmn.OBTENIRINSTANCE().getPokedexRegionaux().ToArray());

            this.cmbDex.SelectedIndex = 0;
        }

        public string getCategory()
        {
            return "Pokémon";
        }

        public int getId()
        {
            return 101;
        }

        public void toggleBas()
        {
            this.cmbDex.Enabled = false;
            this.updNumero.Enabled = false;
            this.rdbNum.Enabled = false;
            this.rdbPresent.Enabled = false;

            this._actif = false;
            this.imgCoin.Image = ImagesMeta.piece_drag;
        }

        public void toggleHaut()
        {
            this.cmbDex.Enabled = true;
            this.updNumero.Enabled = true;
            this.rdbNum.Enabled = true;
            this.rdbPresent.Enabled = true;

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

        private void cmbDex_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.Change != null) this.Change(this, e);
        }

        private void updNumero_ValueChanged(object sender, EventArgs e)
        {
            if (this.Change != null) this.Change(this, e);
        }

        private void rdbs_CheckedChanged(object sender, EventArgs e)
        {
            this.updNumero.Enabled = (this.rdbNum.Checked);
            if (this.Change != null) this.Change(this, e);
        }
    }
}
