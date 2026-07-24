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
    public partial class cmpTalentAff : UserControl
    {
        public cmpTalentAff()
        {
            InitializeComponent();
            this.Cliquable = true;
        }

        private Talent _talent = null;
        public Talent Talent
        {   get { return this._talent; }
            set
            {
                if (value != null)
                {
                    this._talent = value;
                    this.lblNom.Text = value.Nom;
                    this.lblDescription.Text = value.Description;
                    this.lblTerrain.Text = value.Terrain;
                }
            }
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

        private void cmpTalentAff_MouseEnter(object sender, EventArgs e)
        {
            if (this._canBeClick)
            {
                this.BackColor = XarypApp.getApp().couleurHover;
            }
        }

        private void cmpTalentAff_Click(object sender, EventArgs e)
        {
            if (this._canBeClick)
            {
                //Lancer la fenetre frmTalent
                frmTalent tmpFrm = new frmTalent();
                tmpFrm.Talent = this.Talent;
                XarypApp.getApp().fenetre.ajouterFenetre(tmpFrm);
            }
        }

        private void cmpTalentAff_MouseLeave(object sender, EventArgs e)
        {
            if (this._canBeClick)
            {
                //this.BackColor = SystemColors.Control;
                this.BackColor = Color.Transparent;
            }
        }
    }

}
