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
    public partial class cmpObjetLigne : UserControl
    {
        private Dictionary<int, Panel> _lesChamps = new Dictionary<int, Panel>();
        public cmpObjetLigne()
        {
            InitializeComponent();
            this.Cliquable = true;

            this._lesChamps.Add(Objet.Champ.Nom, pnlNom);
            this._lesChamps.Add(Objet.Champ.Categorie, pnlCategories);
            this._lesChamps.Add(Objet.Champ.Description, pnlDescription);
        }

        private Objet _objet = null;
        public Objet Objet
        {   get { return this._objet; }
            set
            {
                if (value != null)
                {
                    this._objet = value;
                    this.lblNom.Text = value.Nom;
                    this.imgObjet.Image = value.ImageBmp;
                    this.lblCategories.Text = value.Categories.Replace(" - ", Environment.NewLine);
                    this.lblDescription.Text = value.Description;
                    this.leToolTip.SetToolTip(this.lblNom, value.Description);
                    this.leToolTip.SetToolTip(this.imgObjet, value.Description);
                    this.leToolTip.SetToolTip(this.lblCategories, value.Description);
                    this.leToolTip.SetToolTip(this.lblDescription, value.Description);
                }
                this.pnlNom.Visible = (value != null);
                this.pnlCategories.Visible = (value != null);
                this.pnlDescription.Visible = (value != null);
            }
        }

        public void setChamps(List<int> lesChamps)
        {
            foreach(Panel it in this._lesChamps.Values)
            {
                it.Visible = false;
            }
            int positionX = 0;
            foreach(int it in lesChamps)
            {
                Panel tmpPnl = this._lesChamps[it];
                tmpPnl.Visible = true;
                tmpPnl.Left = positionX;
                positionX += Objet.Champ.getTaille(it);
            }
            this.Width = positionX;
        }

        private bool _canBeClick = false;
        public bool Cliquable
        {
            set
            {
                if (value != this._canBeClick)
                {
                    this._canBeClick = value;
                    if (value)
                    {
                        this.Cursor = Cursors.Hand;
                    }
                    else
                    {
                        this.Cursor = Cursors.Default;
                    }
                }
            }
        }

        private void cmpObjetAff_MouseEnter(object sender, EventArgs e)
        {
            if (this._canBeClick)
            {
                this.BackColor = XarypApp.getApp().couleurHover;
                this.imgObjet.Image = ImagesMeta.piece_drag;
            }
        }

        private void cmpObjetAff_Click(object sender, EventArgs e)
        {
            if (this._canBeClick)
            {
                //Lancer la fenetre frmObjet
                frmObjet tmpFrm = new frmObjet();
                tmpFrm.Objet = this.Objet;
                XarypApp.getApp().fenetre.ajouterFenetre(tmpFrm);
            }
        }

        private void cmpObjetAff_MouseLeave(object sender, EventArgs e)
        {
            if (this._canBeClick)
            {
                this.BackColor = this.Parent.BackColor;
                this.imgObjet.Image = this.Objet.ImageBmp;
            }
        }

        private void imgObjet_MouseDown(object sender, MouseEventArgs e)
        {
            lblNom.DoDragDrop(this.Objet, DragDropEffects.Copy);
        }
    }

}
