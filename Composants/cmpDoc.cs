using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Xaryp.Classes;

namespace Xaryp.Composants
{
    public partial class cmpDoc : UserControl
    {
        public cmpDoc()
        {
            InitializeComponent();
        }

        private Panel _sonPanel = null;
        public void setPanel(Panel unPanel)
        {
            unPanel.AutoScroll = true;
            unPanel.Scroll += sonPanel_scroll;
            this._sonPanel = unPanel;
        }

        private Dictionary<Label, Label> _sesTitres = new Dictionary<Label, Label>();
        private Dictionary<Label, Point> _titresDistance = new Dictionary<Label, Point>();
        private Label _dernierLabelInsere = null;
        public void addTitre(Label leLabelTitre)
        {
            if (leLabelTitre.Parent == this._sonPanel)
            {
                //Créer le label correspondant dans la navigation
                Label tmpLbl = new Label();
                tmpLbl.Text = leLabelTitre.Text;
                tmpLbl.Left = 8;
                tmpLbl.Top = 15 + 35 * (_sesTitres.Count);
                tmpLbl.Cursor = Cursors.Hand;
                tmpLbl.AutoSize = false;
                tmpLbl.Width = 180;
                tmpLbl.Height = 30;
                tmpLbl.TextAlign = ContentAlignment.MiddleLeft;
                tmpLbl.Click += lblNavigation_Click;
                tmpLbl.MouseEnter += lblNavigation_MouseEnter;
                tmpLbl.MouseLeave += lblNavigation_MouseLeave;
                tmpLbl.Parent = pnlNavigation;

                if (this._dernierLabelInsere != null) this._titresDistance[this._dernierLabelInsere] = new Point(this._titresDistance[this._dernierLabelInsere].X, leLabelTitre.Top);

                this._sesTitres.Add(tmpLbl, leLabelTitre);
                this._dernierLabelInsere = leLabelTitre;
                this._titresDistance.Add(leLabelTitre, new Point(leLabelTitre.Top, 99999));

                this.sonPanel_scroll(null, null);
            }
        }

        public void delTitres()
        {
            this._dernierLabelInsere = null;
            foreach (Label itLbl in this._sesTitres.Keys) itLbl.Dispose();
            this._sesTitres.Clear();
            this._titresDistance.Clear();
        }

        private void lblNavigation_MouseLeave(object sender, EventArgs e)
        {
            Label tmpLbl = sender as Label;
            this.sonPanel_scroll(null, null);
        }

        private void lblNavigation_MouseEnter(object sender, EventArgs e)
        {
            Label tmpLbl = sender as Label;
            tmpLbl.BackColor = XarypApp.getApp().couleurHover;
        }

        private Control _sonBasPage = null;
        public void setBasPage(Control leBasPage)
        {
            this._sonBasPage = leBasPage;
            leBasPage.ForeColor = leBasPage.BackColor;
        }

        private void lblNavigation_Click(object sender, EventArgs e)
        {
            Label lblNavigation = sender as Label;
            Label lblTitre = this._sesTitres[lblNavigation];
            if (this._sonBasPage != null) this._sonPanel.ScrollControlIntoView(this._sonBasPage);
            this._sonPanel.ScrollControlIntoView(lblTitre);
            this.sonPanel_scroll(null, null);
            this._sonPanel.Focus();
        }

        private void sonPanel_scroll(object sender, ScrollEventArgs e)
        {
            int enHaut = this._sonPanel.VerticalScroll.Value + 5;
            int enBas = enHaut + this._sonPanel.Height - 5;

            //Déterminer ce qui est visible
            foreach(Label lblNavigation in this._sesTitres.Keys)
            {
                Label lblTitre = this._sesTitres[lblNavigation];
                lblNavigation.BackColor = XarypApp.getApp().couleurSel;
                if (this._titresDistance[lblTitre].X > enBas) lblNavigation.BackColor = SystemColors.Control;
                if (this._titresDistance[lblTitre].Y < enHaut) lblNavigation.BackColor = SystemColors.Control;
            }
        }

    }
}
