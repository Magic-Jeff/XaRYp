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
using Xaryp.Interfaces;

namespace Xaryp.Composants
{
    public partial class cmpIVEV : UserControl
    {
        public cmpIVEV()
        {
            InitializeComponent();
            actualiseEV();
            actualiseIV();
            gameChanged();
        }

        private PkmEquipe _sonPkmEquipe = null;
        public PkmEquipe PkmEquipe { get { return this._sonPkmEquipe; } set { this._sonPkmEquipe = value; this.actualisePkmEquipe(this._sonPkmEquipe); this._sonPokemon = null; } }

        private Pokemon _sonPokemon = null;
        public Pokemon Pokemon {  get { return this._sonPokemon; } set { this._sonPkmEquipe = null; this._sonPokemon = value; } }

        private void actualisePkmEquipe(PkmEquipe lePk)
        {
            if (this.PkmEquipe != null)
            {
                this._sonPkmEquipe = null;
                this.updIVpv.Value = lePk.IV[PkmEquipe.Statistiques.PointsDeVie];
                this.updIVatt.Value = lePk.IV[PkmEquipe.Statistiques.Attaque];
                this.updIVdef.Value = lePk.IV[PkmEquipe.Statistiques.Defense];
                this.updIVats.Value = lePk.IV[PkmEquipe.Statistiques.AttaqueSpeciale];
                this.updIVdfs.Value = lePk.IV[PkmEquipe.Statistiques.DefenseSpeciale];
                this.updIVvit.Value = lePk.IV[PkmEquipe.Statistiques.Vitesse];
                this.updEVpv.Value = 0;
                this.updEVatt.Value = 0;
                this.updEVdef.Value = 0;
                this.updEVats.Value = 0;
                this.updEVdfs.Value = 0;
                this.updEVvit.Value = 0;
                this.updEVpv.Value = (lePk.EV[PkmEquipe.Statistiques.PointsDeVie] > this.updEVpv.Maximum ? this.updEVpv.Maximum : lePk.EV[PkmEquipe.Statistiques.PointsDeVie]);
                this.updEVatt.Value = (lePk.EV[PkmEquipe.Statistiques.Attaque] > this.updEVatt.Maximum ? this.updEVatt.Maximum : lePk.EV[PkmEquipe.Statistiques.Attaque]);
                this.updEVdef.Value = (lePk.EV[PkmEquipe.Statistiques.Defense] > this.updEVdef.Maximum ? this.updEVdef.Maximum : lePk.EV[PkmEquipe.Statistiques.Defense]);
                this.updEVats.Value = (lePk.EV[PkmEquipe.Statistiques.AttaqueSpeciale] > this.updEVats.Maximum ? this.updEVats.Maximum : lePk.EV[PkmEquipe.Statistiques.AttaqueSpeciale]);
                this.updEVdfs.Value = (lePk.EV[PkmEquipe.Statistiques.DefenseSpeciale] > this.updEVdfs.Maximum ? this.updEVdfs.Maximum : lePk.EV[PkmEquipe.Statistiques.DefenseSpeciale]);
                this.updEVvit.Value = (lePk.EV[PkmEquipe.Statistiques.Vitesse] > this.updEVvit.Maximum ? this.updEVvit.Maximum : lePk.EV[PkmEquipe.Statistiques.Vitesse]);
                this._sonPkmEquipe = lePk;
            }
        }

        #region IV

        public Dictionary<int,int> lesIV
        {
            get
            {
                Dictionary<int, int> result = new Dictionary<int, int>();

                result.Add(PkmEquipe.Statistiques.PointsDeVie, Convert.ToInt16(this.updIVpv.Value));
                result.Add(PkmEquipe.Statistiques.Attaque, Convert.ToInt16(this.updIVatt.Value));
                result.Add(PkmEquipe.Statistiques.Defense, Convert.ToInt16(this.updIVdef.Value));
                result.Add(PkmEquipe.Statistiques.AttaqueSpeciale, Convert.ToInt16(this.updIVats.Value));
                result.Add(PkmEquipe.Statistiques.DefenseSpeciale, Convert.ToInt16(this.updIVdfs.Value));
                result.Add(PkmEquipe.Statistiques.Vitesse, Convert.ToInt16(this.updIVvit.Value));

                return result;
            }
        }

        private Color convertIV(int iv)
        {
            Color laCouleur = Color.Black;

            if (iv == 31) laCouleur = XarypApp.getApp().couleurSel;
            if (iv == 30) laCouleur = XarypApp.getApp().couleurHover;
            if (iv <= 1) laCouleur = Color.Red;

            return laCouleur;
        }

        private void actualiseIV()
        {
            this.updIVpv_ValueChanged(this, null);
            this.updIVatt_ValueChanged(this, null);
            this.updIVdef_ValueChanged(this, null);
            this.updIVats_ValueChanged(this, null);
            this.updIVdfs_ValueChanged(this, null);
            this.updIVvit_ValueChanged(this, null);
        }

        private void updIVpv_ValueChanged(object sender, EventArgs e)
        {
            Color laCouleur = this.convertIV(Convert.ToInt16(this.updIVpv.Value));
            
            this.updIVpv.ForeColor = laCouleur;
            this.lblBarreIVpv.BackColor = laCouleur;
            this.lblBarreIVpv.Width = 1 + Convert.ToInt16(this.updIVpv.Value);

            this.majPC();

            if (this.PkmEquipe != null) this.PkmEquipe.setIV(Convert.ToInt16(this.updIVpv.Value), PkmEquipe.Statistiques.PointsDeVie);
        }

        private void updIVatt_ValueChanged(object sender, EventArgs e)
        {
            Color laCouleur = this.convertIV(Convert.ToInt16(this.updIVatt.Value));

            this.updIVatt.ForeColor = laCouleur;
            this.lblBarreIVatt.BackColor = laCouleur;
            this.lblBarreIVatt.Width = 1 + Convert.ToInt16(this.updIVatt.Value);

            this.majPC();

            if (this.PkmEquipe != null) this.PkmEquipe.setIV(Convert.ToInt16(this.updIVatt.Value), PkmEquipe.Statistiques.Attaque);
        }

        private void updIVdef_ValueChanged(object sender, EventArgs e)
        {
            Color laCouleur = this.convertIV(Convert.ToInt16(this.updIVdef.Value));

            this.updIVdef.ForeColor = laCouleur;
            this.lblBarreIVdef.BackColor = laCouleur;
            this.lblBarreIVdef.Width = 1 + Convert.ToInt16(this.updIVdef.Value);

            this.majPC();

            if (this.PkmEquipe != null) this.PkmEquipe.setIV(Convert.ToInt16(this.updIVdef.Value), PkmEquipe.Statistiques.Defense);
        }

        private void updIVats_ValueChanged(object sender, EventArgs e)
        {
            Color laCouleur = this.convertIV(Convert.ToInt16(this.updIVats.Value));

            this.updIVats.ForeColor = laCouleur;
            this.lblBarreIVats.BackColor = laCouleur;
            this.lblBarreIVats.Width = 1 + Convert.ToInt16(this.updIVats.Value);

            this.majPC();

            if (this.PkmEquipe != null) this.PkmEquipe.setIV(Convert.ToInt16(this.updIVats.Value), PkmEquipe.Statistiques.AttaqueSpeciale);
        }

        private void updIVdfs_ValueChanged(object sender, EventArgs e)
        {
            Color laCouleur = this.convertIV(Convert.ToInt16(this.updIVdfs.Value));

            this.updIVdfs.ForeColor = laCouleur;
            this.lblBarreIVdfs.BackColor = laCouleur;
            this.lblBarreIVdfs.Width = 1 + Convert.ToInt16(this.updIVdfs.Value);

            this.majPC();

            if (this.PkmEquipe != null) this.PkmEquipe.setIV(Convert.ToInt16(this.updIVdfs.Value), PkmEquipe.Statistiques.DefenseSpeciale);
        }

        private void updIVvit_ValueChanged(object sender, EventArgs e)
        {
            Color laCouleur = this.convertIV(Convert.ToInt16(this.updIVvit.Value));

            this.updIVvit.ForeColor = laCouleur;
            this.lblBarreIVvit.BackColor = laCouleur;
            this.lblBarreIVvit.Width = 1 + Convert.ToInt16(this.updIVvit.Value);

            this.majPC();

            if (this.PkmEquipe != null) this.PkmEquipe.setIV(Convert.ToInt16(this.updIVvit.Value), PkmEquipe.Statistiques.Vitesse);
        }

        private int _pcEnCours = 0;

        private void majPC()
        {
            //Changer le type de PC
            int typePC = BDPkmn.calculTypePC(Decimal.ToInt16(updIVpv.Value), Decimal.ToInt16(updIVatt.Value), Decimal.ToInt16(updIVdef.Value), Decimal.ToInt16(updIVats.Value), Decimal.ToInt16(updIVdfs.Value), Decimal.ToInt16(updIVvit.Value));
            imgPCType.Image = Outils.getBitmapFromString(BDPkmn.getStringFromIdType(typePC),ImagesMeta.ResourceManager);
            this._pcEnCours = typePC;
        }

        private void imgPCType_Click(object sender, EventArgs e)
        {
            if (this._pcEnCours == 1) { this.updIVpv.Value = 31; this.updIVatt.Value = 31; this.updIVdef.Value = 30; this.updIVats.Value = 30; this.updIVdfs.Value = 30; this.updIVvit.Value = 30; } //Combat
            else if (this._pcEnCours == 2) { this.updIVpv.Value = 31; this.updIVatt.Value = 30; this.updIVdef.Value = 31; this.updIVats.Value = 31; this.updIVdfs.Value = 31; this.updIVvit.Value = 31; } //Dragon
            else if (this._pcEnCours == 3) { this.updIVpv.Value = 31; this.updIVatt.Value = 31; this.updIVdef.Value = 31; this.updIVats.Value = 30; this.updIVdfs.Value = 31; this.updIVvit.Value = 30; } //Eau
            else if (this._pcEnCours == 4) { this.updIVpv.Value = 31; this.updIVatt.Value = 31; this.updIVdef.Value = 31; this.updIVats.Value = 30; this.updIVdfs.Value = 31; this.updIVvit.Value = 31; } //Electrik
            else if (this._pcEnCours == 5) { this.updIVpv.Value = 31; this.updIVatt.Value = 30; this.updIVdef.Value = 31; this.updIVats.Value = 30; this.updIVdfs.Value = 31; this.updIVvit.Value = 30; } //Feu
            else if (this._pcEnCours == 7) { this.updIVpv.Value = 31; this.updIVatt.Value = 30; this.updIVdef.Value = 30; this.updIVats.Value = 31; this.updIVdfs.Value = 31; this.updIVvit.Value = 31; } //Glace
            else if (this._pcEnCours == 8) { this.updIVpv.Value = 31; this.updIVatt.Value = 30; this.updIVdef.Value = 30; this.updIVats.Value = 31; this.updIVdfs.Value = 30; this.updIVvit.Value = 31; } //Insecte
            else if (this._pcEnCours == 9) { this.updIVpv.Value = 31; this.updIVatt.Value = 30; this.updIVdef.Value = 31; this.updIVats.Value = 30; this.updIVdfs.Value = 31; this.updIVvit.Value = 31; } //Plante
            else if (this._pcEnCours == 11) { this.updIVpv.Value = 31; this.updIVatt.Value = 31; this.updIVdef.Value = 30; this.updIVats.Value = 30; this.updIVdfs.Value = 30; this.updIVvit.Value = 31; } //Poison
            else if (this._pcEnCours == 12) { this.updIVpv.Value = 30; this.updIVatt.Value = 31; this.updIVdef.Value = 31; this.updIVats.Value = 31; this.updIVdfs.Value = 31; this.updIVvit.Value = 30; } //Psy
            else if (this._pcEnCours == 13) { this.updIVpv.Value = 31; this.updIVatt.Value = 31; this.updIVdef.Value = 30; this.updIVats.Value = 31; this.updIVdfs.Value = 30; this.updIVvit.Value = 30; } //Roche
            else if (this._pcEnCours == 14) { this.updIVpv.Value = 31; this.updIVatt.Value = 31; this.updIVdef.Value = 31; this.updIVats.Value = 30; this.updIVdfs.Value = 30; this.updIVvit.Value = 31; } //Sol
            else if (this._pcEnCours == 15) { this.updIVpv.Value = 31; this.updIVatt.Value = 30; this.updIVdef.Value = 31; this.updIVats.Value = 31; this.updIVdfs.Value = 30; this.updIVvit.Value = 31; } //Spectre
            else if (this._pcEnCours == 16) { this.updIVpv.Value = 31; this.updIVatt.Value = 31; this.updIVdef.Value = 31; this.updIVats.Value = 31; this.updIVdfs.Value = 31; this.updIVvit.Value = 31; } //Tenebres
            else if (this._pcEnCours == 17) { this.updIVpv.Value = 31; this.updIVatt.Value = 31; this.updIVdef.Value = 31; this.updIVats.Value = 30; this.updIVdfs.Value = 30; this.updIVvit.Value = 30; } //Vol
            else if (this._pcEnCours == 18) { this.updIVpv.Value = 31; this.updIVatt.Value = 31; this.updIVdef.Value = 31; this.updIVats.Value = 31; this.updIVdfs.Value = 30; this.updIVvit.Value = 31; } //Acier

            this.majPC();

        }

        #endregion

        #region EV

        public Dictionary<int, int> lesEV
        {
            get
            {
                Dictionary<int, int> result = new Dictionary<int, int>();

                result.Add(PkmEquipe.Statistiques.PointsDeVie, Convert.ToInt16(this.updEVpv.Value));
                result.Add(PkmEquipe.Statistiques.Attaque, Convert.ToInt16(this.updEVatt.Value));
                result.Add(PkmEquipe.Statistiques.Defense, Convert.ToInt16(this.updEVdef.Value));
                result.Add(PkmEquipe.Statistiques.AttaqueSpeciale, Convert.ToInt16(this.updEVats.Value));
                result.Add(PkmEquipe.Statistiques.DefenseSpeciale, Convert.ToInt16(this.updEVdfs.Value));
                result.Add(PkmEquipe.Statistiques.Vitesse, Convert.ToInt16(this.updEVvit.Value));

                return result;
            }
        }

        private void actualiseEV()
        {
            int allEV = Convert.ToInt32(this.updEVpv.Value + this.updEVatt.Value + this.updEVdef.Value + this.updEVats.Value + this.updEVdfs.Value + this.updEVvit.Value);
            this.lblBarreEV.Width = 1 + allEV / 2;
            this.lblBarreEV.BackColor = (allEV == 508 ? XarypApp.getApp().couleurSel : Color.Red);
            int allMax = (allEV <= 256 ? 252 : 508 - allEV);

            this.updEVpv.Maximum = (this.updEVpv.Value + allMax < 253 ? this.updEVpv.Value + allMax : 252);
            this.updEVpv.ForeColor = (this.updEVpv.Value == this.updEVpv.Maximum ? XarypApp.getApp().couleurSel : Color.Black);

            this.updEVatt.Maximum = (this.updEVatt.Value + allMax < 253 ? this.updEVatt.Value + allMax : 252);
            this.updEVatt.ForeColor = (this.updEVatt.Value == this.updEVatt.Maximum ? XarypApp.getApp().couleurSel : Color.Black);

            this.updEVdef.Maximum = (this.updEVdef.Value + allMax < 253 ? this.updEVdef.Value + allMax : 252);
            this.updEVdef.ForeColor = (this.updEVdef.Value == this.updEVdef.Maximum ? XarypApp.getApp().couleurSel : Color.Black);

            this.updEVats.Maximum = (this.updEVats.Value + allMax < 253 ? this.updEVats.Value + allMax : 252);
            this.updEVats.ForeColor = (this.updEVats.Value == this.updEVats.Maximum ? XarypApp.getApp().couleurSel : Color.Black);

            this.updEVdfs.Maximum = (this.updEVdfs.Value + allMax < 253 ? this.updEVdfs.Value + allMax : 252);
            this.updEVdfs.ForeColor = (this.updEVdfs.Value == this.updEVdfs.Maximum ? XarypApp.getApp().couleurSel : Color.Black);

            this.updEVvit.Maximum = (this.updEVvit.Value + allMax < 253 ? this.updEVvit.Value + allMax : 252);
            this.updEVvit.ForeColor = (this.updEVvit.Value == this.updEVvit.Maximum ? XarypApp.getApp().couleurSel : Color.Black);
        }

        private void updEVpv_ValueChanged(object sender, EventArgs e)
        {
            this.actualiseEV();
            if (this.PkmEquipe != null) this.PkmEquipe.setEV(Convert.ToInt16(this.updEVpv.Value), PkmEquipe.Statistiques.PointsDeVie);
        }

        private void updEVatt_ValueChanged(object sender, EventArgs e)
        {
            this.actualiseEV();
            if (this.PkmEquipe != null) this.PkmEquipe.setEV(Convert.ToInt16(this.updEVatt.Value), PkmEquipe.Statistiques.Attaque);
        }

        private void updEVdef_ValueChanged(object sender, EventArgs e)
        {
            this.actualiseEV();
            if (this.PkmEquipe != null) this.PkmEquipe.setEV(Convert.ToInt16(this.updEVdef.Value), PkmEquipe.Statistiques.Defense);
        }

        private void updEVats_ValueChanged(object sender, EventArgs e)
        {
            this.actualiseEV();
            if (this.PkmEquipe != null) this.PkmEquipe.setEV(Convert.ToInt16(this.updEVats.Value), PkmEquipe.Statistiques.AttaqueSpeciale);
        }

        private void updEVdfs_ValueChanged(object sender, EventArgs e)
        {
            this.actualiseEV();
            if (this.PkmEquipe != null) this.PkmEquipe.setEV(Convert.ToInt16(this.updEVdfs.Value), PkmEquipe.Statistiques.DefenseSpeciale);
        }

        private void updEVvit_ValueChanged(object sender, EventArgs e)
        {
            this.actualiseEV();
            if (this.PkmEquipe != null) this.PkmEquipe.setEV(Convert.ToInt16(this.updEVvit.Value), PkmEquipe.Statistiques.Vitesse);
        }

        #endregion

        #region Nature

        public Nature Nature { set { this.setNature(value); } }

        private void setNature(Nature laNature)
        {
            this.pnlAttaque.BackColor = this.Parent.BackColor;
            this.pnlDefense.BackColor = this.Parent.BackColor;
            this.pnlAttaqueSpeciale.BackColor = this.Parent.BackColor;
            this.pnlDefenseSpeciale.BackColor = this.Parent.BackColor;
            this.pnlVitesse.BackColor = this.Parent.BackColor;

            if (laNature != null)
            {
                Dictionary<int, Color> tmpDico = new Dictionary<int, Color>();
                tmpDico.Add(1, Color.MistyRose);
                tmpDico.Add(0, SystemColors.Control);
                tmpDico.Add(-1, Color.PaleTurquoise);

                this.pnlAttaque.BackColor = tmpDico[laNature.ModifAtt];
                this.pnlDefense.BackColor = tmpDico[laNature.ModifDef];
                this.pnlAttaqueSpeciale.BackColor = tmpDico[laNature.ModifAtS];
                this.pnlDefenseSpeciale.BackColor = tmpDico[laNature.ModifDfS];
                this.pnlVitesse.BackColor = tmpDico[laNature.ModifVit];
            }
        }
        #endregion

        #region Stats

        public Dictionary<int, int> lesStats
        {
            get
            {
                Dictionary<int, int> result = new Dictionary<int, int>();

                result.Add(PkmEquipe.Statistiques.PointsDeVie, Convert.ToInt16(this.updStatPv.Value));
                result.Add(PkmEquipe.Statistiques.Attaque, Convert.ToInt16(this.updStatAtt.Value));
                result.Add(PkmEquipe.Statistiques.Defense, Convert.ToInt16(this.updStatDef.Value));
                result.Add(PkmEquipe.Statistiques.AttaqueSpeciale, Convert.ToInt16(this.updStatAtS.Value));
                result.Add(PkmEquipe.Statistiques.DefenseSpeciale, Convert.ToInt16(this.updStatDfS.Value));
                result.Add(PkmEquipe.Statistiques.Vitesse, Convert.ToInt16(this.updStatVit.Value));
                result.Add(PkmEquipe.Statistiques.Dynamax, Convert.ToInt16(this.updDynamax.Value));

                return result;
            }
        }

        #endregion

        private void allUpds_Enter(object sender, EventArgs e)
        {
            NumericUpDown tmpUpd = sender as NumericUpDown;
            tmpUpd.Select(0, tmpUpd.Text.Length);
        }

        public void gameChanged()
        {
            int idSerie = XarypApp.getApp().SelectedSerieJeu;
            lblPuissanceCachee.Visible = (idSerie > 1 && idSerie < 18);
            imgPCType.Visible = (idSerie > 1 && idSerie < 18);
            lblDynamax.Visible = (idSerie == 18);
            updDynamax.Visible = (idSerie == 18);
        }

    }

}
