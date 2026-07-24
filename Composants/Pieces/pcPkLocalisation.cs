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
    public partial class pcPkLocalisation : UserControl, intPiece
    {
        private bool _actif = true;
        public pcPkLocalisation()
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
            if (this.lstLocLieux.CheckedItems.Count > 0)
            {
                List<String> tmpLst = new List<String>();
                foreach (Lieu itLieu in this.lstLocLieux.CheckedItems)
                {
                    tmpLst.Add(itLieu.IdLieu.ToString());
                }
                String sql = "t.idLocalisation IN (" + String.Join(",", tmpLst.ToArray()) + ")";
                List<int> result = BDPkmn.OBTENIRINSTANCE().getPokemonsSearch3(laListe, sql, BDPkmn.tables.Localisation);
                return result;
            }
            else
            {
                return laListe;
            }
        }

        public intPiece duplicate()
        {
            intPiece tmpPiece = new pcPkLocalisation();
            tmpPiece.gameChanged();
            return tmpPiece;
        }

        public void gameChanged()
        {
            this.lstLocLieux.Items.Clear();
            List<Lieu> lesLocs = BDPkmn.OBTENIRINSTANCE().getLieux();

            lesLocs.Sort(new Lieu.tri());
            lstLocLieux.Items.AddRange(lesLocs.ToArray());
        }

        public string getCategory()
        {
            return "Pokémon";
        }

        public int getId()
        {
            return 113;
        }

        public void toggleBas()
        {
            this.lstLocLieux.Enabled = false;

            this._actif = false;
            this.imgCoin.Image = ImagesMeta.piece_drag;
        }

        public void toggleHaut()
        {
            this.lstLocLieux.Enabled = true;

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

        private void lstLocLieux_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.Change != null) this.Change(this, e);
        }
    }
}
