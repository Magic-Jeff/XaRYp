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
    public partial class pcAllCategorie : UserControl, intPiece
    {
        private int _modePiece = XarypApp.ModePiece.Objet;
        private bool _actif = true;

        public pcAllCategorie(int unModePiece)
        {
            InitializeComponent();

            this._modePiece = unModePiece;

            this.lstCategories.Items.Clear();
            if (this._modePiece == XarypApp.ModePiece.Objet)
            {
                this.lstCategories.Items.Add("Pierre évolution");
                this.lstCategories.Items.Add("Cristal Z");
                this.lstCategories.Items.Add("Mega-gemme");
                this.lstCategories.Items.Add("Primo-gemme");
                this.lstCategories.Items.Add("Objet d'évolution");
                this.lstCategories.Items.Add("Encens");
                this.lstCategories.Items.Add("Plaque");
                this.lstCategories.Items.Add("Module");
                this.lstCategories.Items.Add("Objet de combat permanent");
                this.lstCategories.Items.Add("Objet de combat à usage unique");
                this.lstCategories.Items.Add("Objet de terrain");
                this.lstCategories.Items.Add("Objet utilisable sur le terrain");
                this.lstCategories.Items.Add("Objet utilisable en combat");
                this.lstCategories.Items.Add("Ingrédients pokeblocs");
                this.lstCategories.Items.Add("Baie bleue");
                this.lstCategories.Items.Add("Baie verte");
                this.lstCategories.Items.Add("Baie rouge");
                this.lstCategories.Items.Add("Baie jaune");
                this.lstCategories.Items.Add("Baie rose");
                this.lstCategories.Items.Add("PokéBall");
                this.lstCategories.Items.Add("Elevage");
                this.lstCategories.Items.Add("Objet à revendre");
            }
            if (this._modePiece == XarypApp.ModePiece.Capacite)
            {
                this.lstCategories.Items.Add("Aura");
                this.lstCategories.Items.Add("Balle");
                this.lstCategories.Items.Add("Champ");
                this.lstCategories.Items.Add("Climat");
                this.lstCategories.Items.Add("Crocs");
                this.lstCategories.Items.Add("Danse");
                this.lstCategories.Items.Add("Mur");
                this.lstCategories.Items.Add("Piège");
                this.lstCategories.Items.Add("Poing");
                this.lstCategories.Items.Add("Poudre");
                this.lstCategories.Items.Add("Soin");
                this.lstCategories.Items.Add("Sonore");
                this.lstCategories.Items.Add("Vol-Vie");
            }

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
            if (this.lstCategories.SelectedIndex > -1)
            {
                if (this._modePiece == XarypApp.ModePiece.Objet)
                {
                    String selCat = this.lstCategories.SelectedItem.ToString();
                    String sql = "type LIKE '%" + selCat.Replace("'", "''") + "%'";
                    List<int> result = BDPkmn.OBTENIRINSTANCE().getObjetsSearch3(laListe, sql);
                    return result;
                }
                if (this._modePiece == XarypApp.ModePiece.Capacite)
                {
                    String selCat = this.lstCategories.SelectedItem.ToString();
                    String sql = "categorie LIKE '%" + selCat.Replace("'", "''") + "%'";
                    List<int> result = BDPkmn.OBTENIRINSTANCE().getCapacitesSearch3(laListe, sql);
                    return result;
                }
            }
            return laListe;
        }

        public intPiece duplicate()
        {
            intPiece tmpPiece = new pcAllCategorie(this._modePiece);
            tmpPiece.gameChanged();
            return tmpPiece;
        }

        public void gameChanged()
        {
            
        }

        public string getCategory()
        {
            return "Objet";
        }

        public int getId()
        {
            return 3;
        }

        public void toggleBas()
        {
            this.lstCategories.Enabled = false;

            this._actif = false;
            this.imgCoin.Image = ImagesMeta.piece_drag;
        }

        public void toggleHaut()
        {
            this.lstCategories.Enabled = true;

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

        private void lstCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.Change != null) this.Change(this, e);
        }
    }
}
