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
    public partial class pcPkTalent : UserControl, intPiece
    {
        private bool _actif = true;
        public pcPkTalent()
        {
            InitializeComponent();

            this.affTalent.setChamps(new List<int>());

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
            if (cmbTalent.SelectedIndex > -1)
            {
                Talent leTalent = cmbTalent.SelectedItem as Talent;
                String sql = "(";
                sql += "idTalent1 = " + leTalent.Id;
                sql += " OR ";
                sql += "idTalent2 = " + leTalent.Id;
                sql += " OR ";
                sql += "idTalentS = " + leTalent.Id;
                sql += " OR ";
                sql += "idTalentI = " + leTalent.Id;
                sql += ")";
                List<int> result = BDPkmn.OBTENIRINSTANCE().getPokemonsSearch3(laListe, sql, BDPkmn.tables.Talent);
                return result;
            }
            else
            {
                return laListe;
            }
        }

        public intPiece duplicate()
        {
            intPiece tmpPiece = new pcPkTalent();
            tmpPiece.gameChanged();
            return tmpPiece;
        }

        public void gameChanged()
        {
            this.cmbTalent.Items.Clear();
            this.cmbTalent.Items.AddRange(BDPkmn.OBTENIRINSTANCE().getTalentsInfos(BDPkmn.OBTENIRINSTANCE().getAllTalentIds()).ToArray());
            this.cmbTalent.Text = "";
            this.cmbCapacite_SelectedIndexChanged(cmbTalent, null);
        }

        public string getCategory()
        {
            return "Pokémon";
        }

        public int getId()
        {
            return 107;
        }

        public void toggleBas()
        {
            this.cmbTalent.Enabled = false;

            this._actif = false;
            this.imgCoin.Image = ImagesMeta.piece_drag;
        }

        public void toggleHaut()
        {
            this.cmbTalent.Enabled = true;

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

        private void cmbCapacite_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTalent.SelectedIndex > -1)
            {
                Talent leTalent = cmbTalent.SelectedItem as Talent;
                List<int> lesChamps = new List<int>();
                lesChamps.Add(Talent.Champ.Nom);
                this.affTalent.setChamps(lesChamps);
                this.affTalent.Talent = leTalent;
            }
            else
            {
                this.affTalent.setChamps(new List<int>());
            }
            if (this.Change != null) this.Change(this, e);
        }
    }
}
