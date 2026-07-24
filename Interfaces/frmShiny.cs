using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Xaryp.Classes;
using Xaryp.Composants;
using Xaryp.Composants.Pieces;

namespace Xaryp.Interfaces
{
    public partial class frmShiny : Form, intFrmXaryp
    {
        public frmShiny()
        {
            InitializeComponent();

            #if DEBUG
            #endif

            this.rdoShiny.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoShiny.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoRepro2G.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoRepro2G.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoRadar4G.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoRadar4G.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoMasuda.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoMasuda.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoSafari.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoSafari.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoRadar6G.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoRadar6G.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoPeche.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoPeche.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoHordes.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoHordes.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoNavi.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoNavi.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;
            this.rdoIntrusions.FlatAppearance.CheckedBackColor = XarypApp.getApp().couleurSel;
            this.rdoIntrusions.FlatAppearance.MouseOverBackColor = XarypApp.getApp().couleurHover;

            this.actualiserOnglets(true);

            this.tbcPrincipal.ItemSize = new Size(0, 1);
            this.tbcPrincipal.SizeMode = TabSizeMode.Fixed;

        }

        private void actualiserOnglets(bool selectFirst)
        {
            //Ordre des boutons
            List<RadioButton> lesBoutonsAAfficher = new List<RadioButton>();
            lesBoutonsAAfficher.Add(this.rdoShiny);
            if (XarypApp.getApp().SelectedGeneration == 2) lesBoutonsAAfficher.Add(this.rdoRepro2G); else this.rdoRepro2G.Visible = false;
            if (XarypApp.getApp().SelectedSerieJeu == 8 || XarypApp.getApp().SelectedSerieJeu == 9) lesBoutonsAAfficher.Add(this.rdoRadar4G); else this.rdoRadar4G.Visible = false;
            if (XarypApp.getApp().SelectedGeneration > 3) lesBoutonsAAfficher.Add(this.rdoMasuda); else this.rdoMasuda.Visible = false;
            if (XarypApp.getApp().SelectedSerieJeu == 13) lesBoutonsAAfficher.Add(this.rdoSafari); else this.rdoSafari.Visible = false;
            if (XarypApp.getApp().SelectedSerieJeu == 13) lesBoutonsAAfficher.Add(this.rdoRadar6G); else this.rdoRadar6G.Visible = false;
            if (XarypApp.getApp().SelectedGeneration == 6) lesBoutonsAAfficher.Add(this.rdoPeche); else this.rdoPeche.Visible = false;
            if (XarypApp.getApp().SelectedGeneration == 6) lesBoutonsAAfficher.Add(this.rdoHordes); else this.rdoHordes.Visible = false;
            if (XarypApp.getApp().SelectedSerieJeu == 14) lesBoutonsAAfficher.Add(this.rdoNavi); else this.rdoNavi.Visible = false;
            if (XarypApp.getApp().SelectedSerieJeu == 15) lesBoutonsAAfficher.Add(this.rdoIntrusions); else this.rdoIntrusions.Visible = false;

            int left = 0;
            foreach (RadioButton itRdo in lesBoutonsAAfficher)
            {
                itRdo.Visible = true;
                itRdo.Left = left;
                if (left == 0 && selectFirst)
                {
                    itRdo.Checked = true;
                    this._currentOnglet = Int16.Parse(itRdo.Tag.ToString());
                }
                left += 100;
            }

            if (this._currentOnglet == 2 && XarypApp.getApp().SelectedGeneration != 2) this._currentOnglet = 1;
            if (this._currentOnglet == 3 && XarypApp.getApp().SelectedSerieJeu != 8 && XarypApp.getApp().SelectedSerieJeu != 9) this._currentOnglet = 1;
            if (this._currentOnglet == 4 && XarypApp.getApp().SelectedGeneration < 4) this._currentOnglet = 1;
            if (this._currentOnglet == 5 && XarypApp.getApp().SelectedSerieJeu != 13) this._currentOnglet = 1;
            if (this._currentOnglet == 6 && XarypApp.getApp().SelectedSerieJeu != 13) this._currentOnglet = 1;
            if (this._currentOnglet == 7 && XarypApp.getApp().SelectedGeneration != 6) this._currentOnglet = 1;
            if (this._currentOnglet == 8 && XarypApp.getApp().SelectedGeneration != 6) this._currentOnglet = 1;
            if (this._currentOnglet == 9 && XarypApp.getApp().SelectedSerieJeu != 14) this._currentOnglet = 1;
            if (this._currentOnglet == 10 && XarypApp.getApp().SelectedSerieJeu != 15) this._currentOnglet = 1;
        }

        public void gameChanged()
        {
            this.actualiserOnglets(false);
            this.afficherEnTete();
        }

        public Panel getMiniature()
        {
            this.pnlMiniature.Tag = this;
            return this.pnlMiniature;
        }

        public bool isUnique()
        {
            return true;
        }

        public override bool Equals(object obj)
        {
            return base.Equals(obj);
        }

        public void optimalSize()
        {
            int optimalHeight = this.ParentForm.Height - 43;
            if (optimalHeight < 580) optimalHeight = 580;
            this.Height = optimalHeight;

            //int optimalWidth = this.ParentForm.Width - 111;
            //if (optimalWidth < 300) optimalWidth = 300;
            //this.Width = optimalWidth;
            this.Width = 1029;

            int optimalLeft = this.ParentForm.Width - this.Width - 111;
            if (optimalLeft < 0) optimalLeft = 0;
            this.Left = optimalLeft;

            Application.DoEvents();
        }

        private void frmShiny_FormClosed(object sender, FormClosedEventArgs e)
        {
            XarypApp.getApp().fenetre.retirerFenetre(this);
        }

        private int _currentOnglet = -1;
        private Dictionary<int, bool> _ongletCharges = new Dictionary<int, bool>();
        private void afficherEnTete()
        {
            this._ongletCharges.Clear();
            this._ongletCharges.Add(0, false);
            this._ongletCharges.Add(1, false);
            this._ongletCharges.Add(2, false);
            this._ongletCharges.Add(3, false);
            this._ongletCharges.Add(4, false);
            this._ongletCharges.Add(5, false);
            this._ongletCharges.Add(6, false);
            this._ongletCharges.Add(7, false);
            this._ongletCharges.Add(8, false);
            this._ongletCharges.Add(9, false);
            this._ongletCharges.Add(10, false);

            //Actualiser le cmpMini

            //Modifier le titre de la fenêtre
            this.Text = "Chasse aux chromatiques";

            this.afficherOnglet(this._currentOnglet);
        }

        public void selectionOnglet(int numOnglet)
        {
            switch(numOnglet)
            {
                case 1: { this.rdoShiny.Checked = true; break; }
                case 2: { this.rdoRepro2G.Checked = true; break; }
                case 3: { this.rdoRadar4G.Checked = true; break; }
                case 4: { this.rdoMasuda.Checked = true; break; }
                case 5: { this.rdoSafari.Checked = true; break; }
                case 6: { this.rdoRadar6G.Checked = true; break; }
                case 7: { this.rdoPeche.Checked = true; break; }
                case 8: { this.rdoHordes.Checked = true; break; }
                case 9: { this.rdoNavi.Checked = true; break; }
                case 10: { this.rdoIntrusions.Checked = true; break; }
            }
        }

        private void afficherOnglet(int numOnglet)
        {
            if (this._ongletCharges[numOnglet])
            {
                tbcPrincipal.SelectedIndex = numOnglet;
            }
            else
            {
                if (numOnglet == 1) this.chargetOngletShiny();
                if (numOnglet == 2) this.chargerOngletRepro2G();
                if (numOnglet == 3) this.chargerOngletRadar4G();
                if (numOnglet == 4) this.chargerOngletMasuda();
                if (numOnglet == 5) this.chargerOngletSafari();
                if (numOnglet == 6) this.chargerOngletRadar6G();
                if (numOnglet == 7) this.chargerOngletPeche();
                if (numOnglet == 8) this.chargerOngletHordes();
                if (numOnglet == 9) this.chargerOngletNavi();
                if (numOnglet == 10) this.chargerOngletIntrusions();
                if (numOnglet > 10) { /* modules */ }
            }
            this._currentOnglet = numOnglet;
            this.selectionOnglet(numOnglet);
        }

        private void rdos_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton tmpRdb = (RadioButton)sender;
            if (tmpRdb.Checked && this._currentOnglet != -1)
            {
                Object tmpObj = tmpRdb.Tag;
                int tmpId = Int16.Parse(tmpObj.ToString());
                this.afficherOnglet(tmpId);
            }
        }

        private List<Control> _ongletCapaControles = new List<Control>();
        private void chargetOngletShiny()
        {

            this._ongletCharges[1] = true;
            this.tbcPrincipal.SelectedIndex = 1;
        }

        private void chargerOngletRepro2G()
        {

            this._ongletCharges[2] = true;
            this.tbcPrincipal.SelectedIndex = 2;
        }

        private void chargerOngletRadar4G()
        {

            this._ongletCharges[3] = true;
            this.tbcPrincipal.SelectedIndex = 3;
        }

        private void chargerOngletMasuda()
        {

            this._ongletCharges[4] = true;
            this.tbcPrincipal.SelectedIndex = 4;
        }

        private void chargerOngletSafari()
        {

            this._ongletCharges[5] = true;
            this.tbcPrincipal.SelectedIndex = 5;
        }

        private void chargerOngletRadar6G()
        {

            this._ongletCharges[6] = true;
            this.tbcPrincipal.SelectedIndex = 6;
        }

        private void chargerOngletPeche()
        {

            this._ongletCharges[7] = true;
            this.tbcPrincipal.SelectedIndex = 7;
        }

        private void chargerOngletHordes()
        {

            this._ongletCharges[8] = true;
            this.tbcPrincipal.SelectedIndex = 8;
        }

        private void chargerOngletNavi()
        {

            this._ongletCharges[9] = true;
            this.tbcPrincipal.SelectedIndex = 9;
        }

        private void chargerOngletIntrusions()
        {

            this._ongletCharges[10] = true;
            this.tbcPrincipal.SelectedIndex = 10;
        }

        #region méthodes sup

        #endregion

        #region réactions

        #endregion

    }
}
