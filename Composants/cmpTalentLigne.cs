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
    public partial class cmpTalentLigne : UserControl
    {
        private Dictionary<int, Panel> _lesChamps = new Dictionary<int, Panel>();
        public cmpTalentLigne()
        {
            InitializeComponent();
            this.Cliquable = true;

            this._lesChamps.Add(Talent.Champ.Nom, pnlNom);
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
                }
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
                if (this._lesChamps.ContainsKey(it))
                {
                    Panel tmpPnl = this._lesChamps[it];
                    tmpPnl.Visible = true;
                    tmpPnl.Left = positionX;
                    positionX += Talent.Champ.getTaille(it);
                }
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
            }
        }

        private void cmpObjetAff_Click(object sender, EventArgs e)
        {
            if (this._canBeClick)
            {
                //Lancer la fenetre frmTalent
                frmTalent tmpFrm = new frmTalent();
                tmpFrm.Talent = this.Talent;
                XarypApp.getApp().fenetre.ajouterFenetre(tmpFrm);
            }
        }

        private void cmpObjetAff_MouseLeave(object sender, EventArgs e)
        {
            if (this._canBeClick)
            {
                this.BackColor = SystemColors.Control;
            }
        }
    }

}
