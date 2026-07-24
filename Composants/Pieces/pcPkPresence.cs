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
    public partial class pcPkPresence : UserControl, intPiece
    {
        private bool _actif = true;
        public pcPkPresence()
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
            if (this.chkPresent.Checked)
            {
                String sql = "(t.idJeuExclusif=0 OR t.idJeuExclusif=" + XarypApp.getApp().SelectedJeu.id.ToString() + ")";
                if (this.chkTC.Checked) sql += " AND t.talentCache = 1";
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
            intPiece tmpPiece = new pcPkPresence();
            tmpPiece.gameChanged();
            return tmpPiece;
        }

        public void gameChanged()
        {
            this.chkPresent.Text = "dans la nature dans " + XarypApp.getApp().SelectedJeu.nom;
            if (XarypApp.getApp().SelectedGeneration < 5 && this.chkTC.Visible)
            {
                this.chkTC.Visible = false;
                this.chkTC.Checked = false;
            }
            if (XarypApp.getApp().SelectedGeneration > 4 && !this.chkTC.Visible)
            {
                this.chkTC.Visible = true;
            }
        }

        public string getCategory()
        {
            return "Pokémon";
        }

        public int getId()
        {
            return 112;
        }

        public void toggleBas()
        {
            this.chkTC.Enabled = false;
            this.chkPresent.Enabled = false;

            this._actif = false;
            this.imgCoin.Image = ImagesMeta.piece_drag;
        }

        public void toggleHaut()
        {
            this.chkTC.Enabled = true;
            this.chkPresent.Enabled = true;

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

        private void chkTC_CheckedChanged(object sender, EventArgs e)
        {
            if (this.chkTC.Checked) this.chkPresent.Checked = true;
            if (this.Change != null) this.Change(this, e);
        }

        private void chkPresent_CheckedChanged(object sender, EventArgs e)
        {
            if (!this.chkPresent.Checked) this.chkTC.Checked = false;
            if (this.Change != null) this.Change(this, e);
        }
    }
}
