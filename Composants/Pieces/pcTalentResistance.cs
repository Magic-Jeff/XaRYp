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
    public partial class pcTalentResistance : UserControl, intPiece
    {
        private bool _actif = true;
        private int _typeChoisi = 10;
        public pcTalentResistance()
        {
            InitializeComponent();

            this.cmbResist.SelectedIndex = 0;
            this.toggleBas();
        }

        public event EventHandler CrossClick;
        public event EventHandler Change;

        public List<int> applySql(List<int> laListe)
        {
            //Aller chercher les types des Pokémon de la liste
            List<Pokemon> lesPk = BDPkmn.OBTENIRINSTANCE().getFormesInfos(laListe);

            List<int> result = laListe;

            if (this.cmbResist.SelectedIndex != 1)
            {
                String modif = "";
                if (this.cmbResist.SelectedIndex == 0) modif = "0";
                String sql = "";
                sql += "t.immunite || ';' LIKE '%t:" + this._typeChoisi.ToString() + ":" + modif + ";%'";
                result = BDPkmn.OBTENIRINSTANCE().getTalentsSearch3(laListe, sql);
            }

            return result;
        }

        public intPiece duplicate()
        {
            intPiece tmpPiece = new pcTalentResistance();
            tmpPiece.gameChanged();
            return tmpPiece;
        }

        public void gameChanged()
        {
            this.imgType1.Visible = (XarypApp.getApp().SelectedSerieJeu > 2);
            this.imgType17.Visible = (XarypApp.getApp().SelectedSerieJeu > 2);
            this.imgType6.Visible = (XarypApp.getApp().SelectedSerieJeu > 12);

            if (XarypApp.getApp().SelectedSerieJeu == 1 && (this._typeChoisi == 1 || this._typeChoisi == 17)) this.imgTypes_Click(this.imgType10, null);
            if (XarypApp.getApp().SelectedSerieJeu < 13 && (this._typeChoisi == 6)) this.imgTypes_Click(this.imgType10, null);
        }

        public string getCategory()
        {
            return "Talent";
        }

        public int getId()
        {
            return 302;
        }

        public void toggleBas()
        {
            this.imgTypeChoisi.Cursor = Cursors.Default;
            this.cmbResist.Enabled = false;

            this._actif = false;
            this.imgCoin.Image = ImagesMeta.piece_drag;
        }

        public void toggleHaut()
        {
            this.imgTypeChoisi.Cursor = Cursors.Hand;
            this.cmbResist.Enabled = true;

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
            this.cmbResist.SelectedIndex = Int16.Parse(saveSplit[1]);
        }

        private void imgTypes_Click(object sender, EventArgs e)
        {
            if (this._actif)
            {
                PictureBox tmpImg = sender as PictureBox;
                int tag = Int16.Parse(tmpImg.Tag.ToString());

                if (tag != 0)
                {
                    this._typeChoisi = tag;
                    this.imgTypeChoisi.Image = Outils.getBitmapFromString(BDPkmn.getStringFromIdType(tag), ImagesMeta.ResourceManager);
                    if (this.Change != null) this.Change(this, e);
                }
                this.pnlTypes.Visible = (tag == 0);
                this.imgTypeChoisi.Visible = (tag != 0);
                this.lblEst.Visible = (tag != 0);
                this.cmbResist.Visible = (tag != 0);
            }
        }

        private void cmbResist_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.Change != null) this.Change(this, e);
        }

        private void chkTalent_CheckedChanged(object sender, EventArgs e)
        {
            if (this.Change != null) this.Change(this, e);
        }
    }
}
