using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;
using Xaryp.Classes;

namespace Xaryp.Interfaces
{
    public partial class frmChangelog : Form, intFrmXaryp
    {

        public frmChangelog()
        {
            InitializeComponent();

            
        }

        public void setInfo(String uneInfo)
        {
            this.lblInfo.Visible = true;
            this.lblInfo.Text = uneInfo;
        }

        public void setURL(String uneURL)
        {
            this.webChangelog.Navigate(uneURL);
        }

        #region intFrmXaryp Membres

        public void optimalSize()
        {
            //Hauteur
            int optimalHeight = this.ParentForm.Height - 93;
            if (optimalHeight < 580) optimalHeight = 580;

            this.Height = optimalHeight;

            //Position x
            int optimalX = 0;
            int leftMaxi = this.ParentForm.Width - 25;
            if (optimalX + this.Width > leftMaxi) optimalX = leftMaxi - this.Width;
            if (optimalX < 0) optimalX = 0;
            this.Left = optimalX;
        }

        public void gameChanged()
        {

        }

        public Panel getMiniature()
        {
            Panel result = new Panel();

            result.Tag = this;
            return result;
        }

        public bool isUnique()
        {
            return false;
        }




        #endregion

        private void frmChangelog_FormClosed(object sender, FormClosedEventArgs e)
        {
            XarypApp.getApp().fenetre.retirerFenetre(this);
        }
    }
}