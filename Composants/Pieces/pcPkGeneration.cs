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
    public partial class pcPkGeneration : UserControl, intPiece
    {
        private bool _actif = true;
        public pcPkGeneration()
        {
            InitializeComponent();

            this.toggleBas();

            this.chkGen1.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.chkGen1.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.chkGen2.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.chkGen2.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.chkGen3.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.chkGen3.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.chkGen4.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.chkGen4.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.chkGen5.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.chkGen5.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.chkGen6.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.chkGen6.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.chkGen7.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.chkGen7.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.chkGen8.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.chkGen8.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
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
            List<String> conditions = new List<String>();
            if (this.chkGen1.Checked) conditions.Add("t.idPokemon < 152");
            if (this.chkGen2.Checked) conditions.Add("(t.idPokemon > 151 AND t.idPokemon < 252)");
            if (this.chkGen3.Checked) conditions.Add("(t.idPokemon > 251 AND t.idPokemon < 387)");
            if (this.chkGen4.Checked) conditions.Add("(t.idPokemon > 386 AND t.idPokemon < 494)");
            if (this.chkGen5.Checked) conditions.Add("(t.idPokemon > 493 AND t.idPokemon < 650)");
            if (this.chkGen6.Checked) conditions.Add("(t.idPokemon > 649 AND t.idPokemon < 722)");
            if (this.chkGen7.Checked) conditions.Add("(t.idPokemon > 721 AND t.idPokemon < 808)");
            if (this.chkGen8.Checked) conditions.Add("t.idPokemon > 807");

            String condition = "";
            if (conditions.Count > 0) condition = "(" + String.Join(" OR ",conditions.ToArray()) + ")";

            List<int> result = BDPkmn.OBTENIRINSTANCE().getPokemonsSearch3(laListe, condition, BDPkmn.tables.Forme);

            return result;
        }

        public intPiece duplicate()
        {
            intPiece tmpPiece = new pcPkGeneration();
            tmpPiece.gameChanged();
            return tmpPiece;
        }

        public void gameChanged()
        {
            int selectedGen = XarypApp.getApp().SelectedGeneration;

            this.chkGen2.Visible = (selectedGen > 1);
            this.chkGen3.Visible = (selectedGen > 2);
            this.chkGen4.Visible = (selectedGen > 3);
            this.chkGen5.Visible = (selectedGen > 4);
            this.chkGen6.Visible = (selectedGen > 5);
            this.chkGen7.Visible = (selectedGen > 6);
            this.chkGen8.Visible = (selectedGen > 7);

            this.chkGen1.Checked = (this.chkGen1.Visible ? this.chkGen1.Checked : false);
            this.chkGen2.Checked = (this.chkGen2.Visible ? this.chkGen2.Checked : false);
            this.chkGen3.Checked = (this.chkGen3.Visible ? this.chkGen3.Checked : false);
            this.chkGen4.Checked = (this.chkGen4.Visible ? this.chkGen4.Checked : false);
            this.chkGen5.Checked = (this.chkGen5.Visible ? this.chkGen5.Checked : false);
            this.chkGen6.Checked = (this.chkGen6.Visible ? this.chkGen6.Checked : false);
            this.chkGen7.Checked = (this.chkGen7.Visible ? this.chkGen7.Checked : false);
            this.chkGen8.Checked = (this.chkGen8.Visible ? this.chkGen8.Checked : false);
        }

        public string getCategory()
        {
            return "Pokémon";
        }

        public int getId()
        {
            return 102;
        }

        public void toggleBas()
        {
            this.chkGen1.Enabled = false;
            this.chkGen2.Enabled = false;
            this.chkGen3.Enabled = false;
            this.chkGen4.Enabled = false;
            this.chkGen5.Enabled = false;
            this.chkGen6.Enabled = false;
            this.chkGen7.Enabled = false;
            this.chkGen8.Enabled = false;

            this._actif = false;
            this.imgCoin.Image = ImagesMeta.piece_drag;
        }

        public void toggleHaut()
        {
            this.chkGen1.Enabled = true;
            this.chkGen2.Enabled = true;
            this.chkGen3.Enabled = true;
            this.chkGen4.Enabled = true;
            this.chkGen5.Enabled = true;
            this.chkGen6.Enabled = true;
            this.chkGen7.Enabled = true;
            this.chkGen8.Enabled = true;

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

        private void chkGenerations_CheckedChanged(object sender, EventArgs e)
        {
            if (this.Change != null) this.Change(this, e);
        }
    }
}
