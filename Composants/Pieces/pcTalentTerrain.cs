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
    public partial class pcTalentTerrain : UserControl, intPiece
    {
        private bool _actif = true;
        private int _typeChoisi = 10;
        public pcTalentTerrain()
        {
            InitializeComponent();

            this.chkTerrain.Checked = true;
            this.toggleBas();
        }

        public event EventHandler CrossClick;
        public event EventHandler Change;

        public List<int> applySql(List<int> laListe)
        {
            //Aller chercher les types des Pokémon de la liste
            List<Pokemon> lesPk = BDPkmn.OBTENIRINSTANCE().getFormesInfos(laListe);

            List<int> result = laListe;

            String sql = "t.terrain = 'Aucun effet hors combat'";
            if (this.chkTerrain.Checked)
            {
                sql = "t.terrain <> 'Aucun effet hors combat'";
            }
            result = BDPkmn.OBTENIRINSTANCE().getTalentsSearch3(laListe, sql);

            return result;
        }

        public intPiece duplicate()
        {
            intPiece tmpPiece = new pcTalentTerrain();
            tmpPiece.gameChanged();
            return tmpPiece;
        }

        public void gameChanged()
        {
        }

        public string getCategory()
        {
            return "Talent";
        }

        public int getId()
        {
            return 301;
        }

        public void toggleBas()
        {
            this.chkTerrain.Enabled = false;

            this._actif = false;
            this.imgCoin.Image = ImagesMeta.piece_drag;
        }

        public void toggleHaut()
        {
            this.chkTerrain.Enabled = true;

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

        public String saveToString()
        {
            return "";
        }

        public void loadFromString(String save, int version)
        {
            String[] saveSplit = save.Split(':');
            this._typeChoisi = Int16.Parse(saveSplit[0]);
            this.chkTerrain.Checked = saveSplit[1] == "1";
        }

        private void chkTerrain_CheckedChanged(object sender, EventArgs e)
        {
            if (this.Change != null) this.Change(this, e);
        }
    }
}
