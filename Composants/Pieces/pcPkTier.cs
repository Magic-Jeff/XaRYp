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
    public partial class pcPkTier : UserControl, intPiece
    {
        private bool _actif = true;
        public pcPkTier()
        {
            InitializeComponent();

            //Aller chercher les lignées pour initialisation
            List<Lignee> tmpLst = BDTiers.OBTENIRINSTANCE().getLignees();
            this.cmbLignee.Items.Clear();
            this.cmbLignee.Items.AddRange(tmpLst.ToArray());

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
            if (this.cmbTiers.SelectedItem != null || (this.chkInferieur.Checked && this.chkSuperieur.Checked))
            {
                List<int> resultBD = BDTiers.OBTENIRINSTANCE().getFormesByTier(this.cmbTiers.SelectedItem as Tier, this.chkInferieur.Checked, this.chkSuperieur.Checked);
                List<int> result = new List<int>();
                foreach(int it in resultBD)
                {
                    if (laListe.Contains(it)) result.Add(it);
                }
                return result;
            }
            else
            {

                return laListe;
            }

        }

        public intPiece duplicate()
        {
            intPiece tmpPiece = new pcPkTier();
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
            return 116;
        }

        public void toggleBas()
        {
            this.chkInferieur.Enabled = false;
            this.chkSuperieur.Enabled = false;
            this.cmbLignee.Enabled = false;
            this.cmbTiers.Enabled = false;

            this._actif = false;
            this.imgCoin.Image = ImagesMeta.piece_drag;
        }

        public void toggleHaut()
        {
            this.chkInferieur.Enabled = true;
            this.chkSuperieur.Enabled = true;
            this.cmbLignee.Enabled = true;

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

        private void cmbLignee_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.cmbTiers.Items.Clear();
            this.cmbTiers.Enabled = false;
            if (this.cmbLignee.SelectedItem != null)
            {
                Lignee tmpLignee = this.cmbLignee.SelectedItem as Lignee;
                this.cmbTiers.Items.AddRange(tmpLignee.Tiers.ToArray());
                if (this.cmbTiers.Items.Count > 0) this.cmbTiers.Enabled = true;
            }
            if (this.Change != null) this.Change(this, e);
        }

        private void cmbTiers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.Change != null) this.Change(this, e);
        }

        private void chkInferieur_CheckedChanged(object sender, EventArgs e)
        {
            if (this.Change != null) this.Change(this, e);
        }
    }
}
