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
    public partial class pcPkCouleur : UserControl, intPiece
    {
        private bool _actif = true;
        public pcPkCouleur()
        {
            InitializeComponent();

            this.toggleBas();

            this.lstCouleur.SelectedIndex = 0;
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
            String condition = "t.Couleur = '" + this.lstCouleur.SelectedItem.ToString() + "'";

            List<int> result = BDPkmn.OBTENIRINSTANCE().getPokemonsSearch3(laListe, condition, BDPkmn.tables.Forme);

            return result;
        }

        public intPiece duplicate()
        {
            intPiece tmpPiece = new pcPkCouleur();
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
            return 105;
        }

        public void toggleBas()
        {
            this.lstCouleur.Enabled = false;

            this._actif = false;
            this.imgCoin.Image = ImagesMeta.piece_drag;
        }

        public void toggleHaut()
        {
            this.lstCouleur.Enabled = true;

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

        private void lstCouleur_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.Change != null) this.Change(this, e);
        }
    }
}
