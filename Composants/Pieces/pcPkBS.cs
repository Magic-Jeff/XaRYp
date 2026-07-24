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
    public partial class pcPkBS : UserControl, intPiece
    {
        private bool _actif = true;
        public pcPkBS()
        {
            InitializeComponent();

            this.toggleBas();

            this.cmbOperateur.SelectedIndex = 2;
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
            String stat = "PV";
            String operateur = "=";

            if (this.cmbBS.SelectedItem.ToString().Equals("Points de vie")) stat = "PV";
            if (this.cmbBS.SelectedItem.ToString().Equals("Attaque")) stat = "Attaque";
            if (this.cmbBS.SelectedItem.ToString().Equals("Défense")) stat = "Defense";
            if (this.cmbBS.SelectedItem.ToString().Equals("Spécial")) stat = "AttSpe";
            if (this.cmbBS.SelectedItem.ToString().Equals("Attaque spéciale")) stat = "AttSpe";
            if (this.cmbBS.SelectedItem.ToString().Equals("Défense spéciale")) stat = "DefSpe";
            if (this.cmbBS.SelectedItem.ToString().Equals("Vitesse")) stat = "Vitesse";

            if (this.cmbOperateur.SelectedIndex == 0) operateur = "<";
            if (this.cmbOperateur.SelectedIndex == 1) operateur = "<=";
            if (this.cmbOperateur.SelectedIndex == 2) operateur = "=";
            if (this.cmbOperateur.SelectedIndex == 3) operateur = ">=";
            if (this.cmbOperateur.SelectedIndex == 4) operateur = ">";

            List<int> result = BDPkmn.OBTENIRINSTANCE().getPokemonsSearch3(laListe, "t.bs" + stat + " " + operateur + " " + updBS.Value.ToString(), BDPkmn.tables.BS);

            return result;
        }

        public intPiece duplicate()
        {
            intPiece tmpPiece = new pcPkBS();
            tmpPiece.gameChanged();
            return tmpPiece;
        }

        public void gameChanged()
        {
            int selectedGen = XarypApp.getApp().SelectedGeneration;
            int oldIndex = this.cmbBS.SelectedIndex;
            //cas 1 : rien dans cmbBS
            if (this.cmbBS.Items.Count == 0)
            {
                this.cmbBS.Items.Add("Points de vie");
                this.cmbBS.Items.Add("Attaque");
                this.cmbBS.Items.Add("Défense");
                if (selectedGen < 3)
                {
                    this.cmbBS.Items.Add("Spécial");
                }
                else
                {
                    this.cmbBS.Items.Add("Attaque spéciale");
                    this.cmbBS.Items.Add("Défense spéciale");
                }
                this.cmbBS.Items.Add("Vitesse");
                oldIndex = 0;
            }

            //cas 2 : 6 items dans cmbBS
            if (this.cmbBS.Items.Count == 6 && selectedGen < 3)
            {
                if (oldIndex > 3) oldIndex--;
                this.cmbBS.Items.RemoveAt(3);
                this.cmbBS.Items.Insert(3, "Spécial");
                this.cmbBS.Items.RemoveAt(4);
            }

            //cas 3 : 5 items dans cmbBS
            if (this.cmbBS.Items.Count == 5 && selectedGen > 2)
            {
                this.cmbBS.Items.RemoveAt(3);
                this.cmbBS.Items.Insert(3, "Attaque spéciale");
                this.cmbBS.Items.Insert(4, "Défense spéciale");
                if (oldIndex == 4) oldIndex++;
            }
            this.cmbBS.SelectedIndex = oldIndex;
        }

        public string getCategory()
        {
            return "Pokémon";
        }

        public int getId()
        {
            return 110;
        }

        public void toggleBas()
        {
            this.cmbBS.Enabled = false;
            this.cmbOperateur.Enabled = false;
            this.updBS.Enabled = false;

            this._actif = false;
            this.imgCoin.Image = ImagesMeta.piece_drag;
        }

        public void toggleHaut()
        {
            this.cmbBS.Enabled = true;
            this.cmbOperateur.Enabled = true;
            this.updBS.Enabled = true;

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

        private void cmbBS_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.Change != null) this.Change(this, e);
        }

        private void cmbOperateur_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.Change != null) this.Change(this, e);
        }

        private void updBS_ValueChanged(object sender, EventArgs e)
        {
            if (this.Change != null) this.Change(this, e);
        }
    }
}
