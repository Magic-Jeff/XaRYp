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
    public partial class pcCapaPuissance : UserControl, intPiece
    {
        private bool _actif = true;
        public pcCapaPuissance()
        {
            InitializeComponent();

            this.toggleBas();

            this.cmbOperateur.SelectedIndex = 3;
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
            String operateur = "=";

            if (this.cmbOperateur.SelectedIndex == 0) operateur = "<";
            if (this.cmbOperateur.SelectedIndex == 1) operateur = "<=";
            if (this.cmbOperateur.SelectedIndex == 2) operateur = "=";
            if (this.cmbOperateur.SelectedIndex == 3) operateur = ">=";
            if (this.cmbOperateur.SelectedIndex == 4) operateur = ">";

            List<int> result = BDPkmn.OBTENIRINSTANCE().getCapacitesSearch3(laListe, "t.puissance " + operateur + " " + updPuissance.Value.ToString());

            return result;
        }

        public intPiece duplicate()
        {
            intPiece tmpPiece = new pcCapaPuissance();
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
            return 203;
        }

        public void toggleBas()
        {
            this.cmbOperateur.Enabled = false;
            this.updPuissance.Enabled = false;

            this._actif = false;
            this.imgCoin.Image = ImagesMeta.piece_drag;
        }

        public void toggleHaut()
        {
            this.cmbOperateur.Enabled = true;
            this.updPuissance.Enabled = true;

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

        private void cmbOperateur_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.Change != null) this.Change(this, e);
        }

        private void updPuissance_ValueChanged(object sender, EventArgs e)
        {
            if (this.Change != null) this.Change(this, e);
        }
    }
}
