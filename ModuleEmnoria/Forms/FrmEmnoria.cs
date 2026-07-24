using System.Windows.Forms;
using System.Net.Sockets;
using Xaryp.Classes;

namespace ModuleEmnoria.Forms
{
    public partial class FrmEmnoria : Form, intFrmXaryp
    {
        public FrmEmnoria()
        {
            InitializeComponent();
        }

        public void gameChanged()
        { }

        public void optimalSize()
        { }

        public Panel getMiniature()
        {
            this.pnlMiniature.Tag = this;
            return this.pnlMiniature;
        }

        public bool isUnique()
        {
            return true;
        }

        private void FrmEmnoria_FormClosed(object sender, FormClosedEventArgs e)
        {
            XarypApp.getApp().fenetre.retirerFenetre(this);
        }

        private void button1_Click(object sender, System.EventArgs e)
        {
            
        }
    }
}
