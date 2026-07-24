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
    public partial class pcPkEV : UserControl, intPiece
    {
        private bool _actif = true;
        public pcPkEV()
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
            List<String> stats = new List<String>();
            if (this.chkAutre.Checked)
            {
                stats.Add("evPV = 0");
                stats.Add("evAttaque = 0");
                stats.Add("evDefense = 0");
                stats.Add("evAttSpe = 0");
                stats.Add("evDefSpe = 0");
                stats.Add("evVitesse = 0");
            }

            if (this.cmbEV.SelectedItem.ToString().Equals("Points de vie"))
            {
                if (stats.Count > 0) stats.RemoveAt(0);
                stats.Add("evPV > 0");
            }
            if (this.cmbEV.SelectedItem.ToString().Equals("Attaque"))
            {
                if (stats.Count > 0) stats.RemoveAt(1);
                stats.Add("evAttaque > 0");
            }
            if (this.cmbEV.SelectedItem.ToString().Equals("Défense"))
            {
                if (stats.Count > 0) stats.RemoveAt(2);
                stats.Add("evDefense > 0");
            }
            if (this.cmbEV.SelectedItem.ToString().Equals("Spécial"))
            {
                if (stats.Count > 0) stats.RemoveAt(3);
                stats.Add("evAttSpe > 0");
            }
            if (this.cmbEV.SelectedItem.ToString().Equals("Attaque spéciale"))
            {
                if (stats.Count > 0) stats.RemoveAt(3);
                stats.Add("evAttSpe > 0");
            }
            if (this.cmbEV.SelectedItem.ToString().Equals("Défense spéciale"))
            {
                if (stats.Count > 0) stats.RemoveAt(4);
                stats.Add("evDefSpe > 0");
            }
            if (this.cmbEV.SelectedItem.ToString().Equals("Vitesse"))
            {
                if (stats.Count > 0) stats.RemoveAt(5);
                stats.Add("evVitesse > 0");
            }

            String condition = "(" + String.Join(" AND ", stats.ToArray()) + ")";

            List<int> result = BDPkmn.OBTENIRINSTANCE().getPokemonsSearch3(laListe, condition, BDPkmn.tables.BS);

            return result;
        }

        public intPiece duplicate()
        {
            intPiece tmpPiece = new pcPkEV();
            tmpPiece.gameChanged();
            return tmpPiece;
        }

        public void gameChanged()
        {
            int selectedGen = XarypApp.getApp().SelectedGeneration;
            int oldIndex = this.cmbEV.SelectedIndex;
            //cas 1 : rien dans cmbEV
            if (this.cmbEV.Items.Count == 0)
            {
                this.cmbEV.Items.Add("Points de vie");
                this.cmbEV.Items.Add("Attaque");
                this.cmbEV.Items.Add("Défense");
                if (selectedGen < 3)
                {
                    this.cmbEV.Items.Add("Spécial");
                }
                else
                {
                    this.cmbEV.Items.Add("Attaque spéciale");
                    this.cmbEV.Items.Add("Défense spéciale");
                }
                this.cmbEV.Items.Add("Vitesse");
                oldIndex = 0;
            }

            //cas 2 : 6 items dans cmbBS
            if (this.cmbEV.Items.Count == 6 && selectedGen < 3)
            {
                if (oldIndex > 3) oldIndex--;
                this.cmbEV.Items.RemoveAt(3);
                this.cmbEV.Items.Insert(3, "Spécial");
                this.cmbEV.Items.RemoveAt(4);
            }

            //cas 3 : 5 items dans cmbBS
            if (this.cmbEV.Items.Count == 5 && selectedGen > 2)
            {
                this.cmbEV.Items.RemoveAt(3);
                this.cmbEV.Items.Insert(3, "Attaque spéciale");
                this.cmbEV.Items.Insert(4, "Défense spéciale");
                if (oldIndex == 4) oldIndex++;
            }
            this.cmbEV.SelectedIndex = oldIndex;
        }

        public string getCategory()
        {
            return "Pokémon";
        }

        public int getId()
        {
            return 111;
        }

        public void toggleBas()
        {
            this.cmbEV.Enabled = false;
            this.chkAutre.Enabled = false;

            this._actif = false;
            this.imgCoin.Image = ImagesMeta.piece_drag;
        }

        public void toggleHaut()
        {
            this.cmbEV.Enabled = true;
            this.chkAutre.Enabled = this.cmbEV.SelectedIndex > -1;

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

        private void cmbEV_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.Change != null) this.Change(this, e);
            this.chkAutre.Enabled = (this.cmbEV.Enabled ? this.cmbEV.SelectedIndex > -1 : false);
            this.chkAutre.Checked = (this.chkAutre.Enabled ? this.chkAutre.Checked : false);
        }

        private void chkAutre_CheckedChanged(object sender, EventArgs e)
        {
            if (this.Change != null) this.Change(this, e);
        }
    }
}
