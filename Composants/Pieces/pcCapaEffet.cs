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
    public partial class pcCapaEffet : UserControl, intPiece
    {
        private bool _actif = true;
        public pcCapaEffet()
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
            if (this.lstEffets.SelectedIndex > -1)
            {
                List<String> listeEffets = new List<string>();

                CapaciteEffet effetSelectionne = this.lstEffets.SelectedItem as CapaciteEffet;
                listeEffets.Add(effetSelectionne.Id.ToString());

                foreach(CapaciteEffet itEffet in this.lstEffets.Items)
                {
                    if (itEffet.APourSousEffet(effetSelectionne)) listeEffets.Add(itEffet.Id.ToString());
                }

                String sql = "t.effet" + " LIKE '%,";
                Boolean first = true;
                foreach(String itStr in listeEffets)
                {
                    if (!first) sql += ",%' OR t.effet" + " LIKE '%,";
                    sql += itStr;
                    first = false;
                }
                sql += ",%'";

                sql += " OR t.effet2" + " LIKE '%,";
                first = true;
                foreach (String itStr in listeEffets)
                {
                    if (!first) sql += ",%' OR t.effet2" + " LIKE '%,";
                    sql += itStr;
                    first = false;
                }
                sql += ",%'";

                List<int> result = BDPkmn.OBTENIRINSTANCE().getCapacitesSearch3(laListe, sql);

                return result;
            }
            return laListe;
        }

        public intPiece duplicate()
        {
            intPiece tmpPiece = new pcCapaEffet();
            tmpPiece.gameChanged();
            return tmpPiece;
        }

        public void gameChanged()
        {
            this.lstEffets.Items.Clear();
            this.lstEffets.Items.AddRange(BDPkmn.OBTENIRINSTANCE().getCapaciteEffets().ToArray());
        }

        public string getCategory()
        {
            return "Capacité";
        }

        public int getId()
        {
            return 202;
        }

        public void toggleBas()
        {
            this.lstEffets.Enabled = false;
            this.chkSup.Enabled = false;

            this._actif = false;
            this.imgCoin.Image = ImagesMeta.piece_drag;
        }

        public void toggleHaut()
        {
            this.lstEffets.Enabled = true;
            this.chkSup.Enabled = true;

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

        private void lstEffets_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.Change != null) this.Change(this, e);
        }

        private void chkSup_CheckedChanged(object sender, EventArgs e)
        {
            if (this.Change != null) this.Change(this, e);
        }
    }
}
