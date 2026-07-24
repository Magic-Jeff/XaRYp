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

namespace Xaryp.Composants.Pieces
{
    public partial class pcPkCapaRecherche : UserControl, intPiece
    {
        private bool _actif = true;
        public pcPkCapaRecherche()
        {
            InitializeComponent();

            this.toggleBas();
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

        private List<int> _lesIds = new List<int>();
        public List<int> applySql(List<int> laListe)
        {
            if (this._lesIds.Count> 0)
            {
                List<int> result = BDPkmn.OBTENIRINSTANCE().getPokemonsSearch3(laListe, "t.idAttaque IN (" + String.Join(",",this._lesIds.ToArray()) + ")", BDPkmn.tables.Capacite);
                return result;
            }
            else
            {
                return laListe;
            }
        }

        public intPiece duplicate()
        {
            intPiece tmpPiece = new pcPkCapaRecherche();
            tmpPiece.gameChanged();
            return tmpPiece;
        }

        public void gameChanged()
        {
            this.btnMAJ_Click(this, null);
        }

        public string getCategory()
        {
            return "Pokémon";
        }

        public int getId()
        {
            return 109;
        }

        public void toggleBas()
        {
            this.btnMAJ.Enabled = false;

            this._actif = false;
            this.imgCoin.Image = ImagesMeta.piece_drag;
        }

        public void toggleHaut()
        {
            this.btnMAJ.Enabled = true;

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

        private void btnMAJ_Click(object sender, EventArgs e)
        {
            frmRechercheAvancee laFenetre = XarypApp.getApp().fenetre.obtenirFenetreRecherche(XarypApp.ModePiece.Capacite);
            if (laFenetre != null)
            {
                this._lesIds = laFenetre.DerniereRecherche;
                List<Capacite> lesCapas = BDPkmn.OBTENIRINSTANCE().getCapacitesInfos(this._lesIds);
                this.lblCapas.Text = "";
                bool first = true;
                foreach (Capacite itCapa in lesCapas)
                {
                    if (!first) this.lblCapas.Text += " - ";
                    this.lblCapas.Text += itCapa.Nom;
                    first = false;
                }
            }
            else
            {
                this.lblCapas.Text = "Aucune fenêtre trouvée !";
            }
            if (this.Change != null) this.Change(this, e);
        }
    }
}
