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
    public partial class pcPkGroupeOeuf : UserControl, intPiece
    {
        private bool _actif = true;
        public pcPkGroupeOeuf()
        {
            InitializeComponent();

            this.toggleBas();

            
        }

        public event EventHandler CrossClick;
        public event EventHandler Change;

        public String saveToString()
        {
            return (this.lstGroupesOeufs.SelectedItem as GroupeOeuf).Id.ToString();
        }

        public void loadFromString(String save, int version)
        {
            int tmpId = Int16.Parse(save);
            int tmpId2 = 0;
            for(int it = 0; it < this.lstGroupesOeufs.Items.Count; it++)
            {
                GroupeOeuf tmpGO = this.lstGroupesOeufs.Items[it] as GroupeOeuf;
                if (tmpId == tmpGO.Id) tmpId2 = it;
            }
            this.lstGroupesOeufs.SelectedIndex = tmpId2;
        }

        public List<int> applySql(List<int> laListe)
        {
            if (this.lstGroupesOeufs.Items.Count == 0) return laListe;
            GroupeOeuf tmpGO = this.lstGroupesOeufs.SelectedItem as GroupeOeuf;
            String condition = "(t.idGroupe1 = " + tmpGO.Id + " OR t.idGroupe2 = " +  tmpGO.Id + ")";

            List<int> result = BDPkmn.OBTENIRINSTANCE().getPokemonsSearch3(laListe, condition, BDPkmn.tables.GroupeOeuf);

            return result;
        }

        public intPiece duplicate()
        {
            intPiece tmpPiece = new pcPkGroupeOeuf();
            tmpPiece.gameChanged();
            return tmpPiece;
        }

        public void gameChanged()
        {
            //Remettre à jour la liste des groupes d'oeuf
            List<GroupeOeuf> tmpLst = BDPkmn.OBTENIRINSTANCE().getAllGroupesOeuf();
            this.lstGroupesOeufs.Items.Clear();
            this.lstGroupesOeufs.Items.AddRange(tmpLst.ToArray());
            if (tmpLst.Count > 0) this.lstGroupesOeufs.SelectedIndex = 0;
            this.lstGroupesOeufs.Visible = (tmpLst.Count > 0);
        }

        public string getCategory()
        {
            return "Pokémon";
        }

        public int getId()
        {
            return 103;
        }

        public void toggleBas()
        {
            this.lstGroupesOeufs.Enabled = false;

            this._actif = false;
            this.imgCoin.Image = ImagesMeta.piece_drag;
        }

        public void toggleHaut()
        {
            this.lstGroupesOeufs.Enabled = true;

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

        private void lstGroupeOeuf_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.Change != null) this.Change(this, e);
        }
    }
}
