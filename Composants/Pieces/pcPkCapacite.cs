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
    public partial class pcPkCapacite : UserControl, intPiece
    {
        private bool _actif = true;
        public pcPkCapacite()
        {
            InitializeComponent();

            this.affCapacite.setChamps(new List<int>());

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
            if (cmbCapacite.SelectedIndex > -1)
            {
                Capacite laCapa = cmbCapacite.SelectedItem as Capacite;
                List<int> result = BDPkmn.OBTENIRINSTANCE().getPokemonsSearch3(laListe, "t.idAttaque = " + laCapa.Id, BDPkmn.tables.Capacite);
                return result;
            }
            else
            {
                return laListe;
            }
        }

        public intPiece duplicate()
        {
            intPiece tmpPiece = new pcPkCapacite();
            tmpPiece.gameChanged();
            return tmpPiece;
        }

        public void gameChanged()
        {
            this.cmbCapacite.Items.Clear();
            this.cmbCapacite.Items.AddRange(BDPkmn.OBTENIRINSTANCE().getCapacitesInfos(BDPkmn.OBTENIRINSTANCE().getAllCapaciteIds()).ToArray());
            this.cmbCapacite.Text = "";
            this.cmbCapacite_SelectedIndexChanged(cmbCapacite, null);
        }

        public string getCategory()
        {
            return "Pokémon";
        }

        public int getId()
        {
            return 108;
        }

        public void toggleBas()
        {
            this.cmbCapacite.Enabled = false;

            this._actif = false;
            this.imgCoin.Image = ImagesMeta.piece_drag;
        }

        public void toggleHaut()
        {
            this.cmbCapacite.Enabled = true;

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
            if (cmbCapacite.SelectedIndex > -1)
            {
                Capacite laCapa = cmbCapacite.SelectedItem as Capacite;
                List<int> lesChamps = new List<int>();
                lesChamps.Add(Capacite.Champ.Type);
                lesChamps.Add(Capacite.Champ.Genre);
                lesChamps.Add(Capacite.Champ.Puissance);
                lesChamps.Add(Capacite.Champ.Precision);
                this.affCapacite.setChamps(lesChamps);
                this.affCapacite.Capacite = laCapa;
            }
            else
            {
                this.affCapacite.setChamps(new List<int>());
            }
            if (this.Change != null) this.Change(this, e);
        }
    }
}
