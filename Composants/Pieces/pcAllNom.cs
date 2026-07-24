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
    public partial class pcAllNom : UserControl, intPiece
    {
        private int _modePiece = XarypApp.ModePiece.Pokemon;
        private bool _actif = true;
        public pcAllNom(int unModePiece)
        {
            InitializeComponent();

            this._modePiece = unModePiece;

            this.toggleBas();
        }

        public event EventHandler CrossClick;
        public event EventHandler Change;

        public List<int> applySql(List<int> laListe)
        {
            String prepareTxtNom = this.txtNom.Text.Replace("'", "");
            switch (this._modePiece)
            {
                case XarypApp.ModePiece.Pokemon:
                {
                    String sql = "";
                    sql += "(t.Nom LIKE '%" + prepareTxtNom + "%'";
                    sql += " OR t.NomStem LIKE '%" + Outils.stemString(prepareTxtNom) + "%'";
                    if (this.chkNomAnglais.Checked) sql += " OR t.NomSD LIKE '%" + prepareTxtNom + "%'";
                    sql += ")";
                    List<int> result = BDPkmn.OBTENIRINSTANCE().getPokemonsSearch3(laListe, sql, BDPkmn.tables.Forme);
                    return result;
                }
                case XarypApp.ModePiece.Capacite:
                {
                    String sql = "";
                    if (this.chkNomAnglais.Checked) sql += "(";
                    sql += "t.nom LIKE '%" + prepareTxtNom + "%'";
                    if (this.chkNomAnglais.Checked) sql += " OR t.nomSD LIKE '%" + prepareTxtNom + "%')";
                    List<int> result = BDPkmn.OBTENIRINSTANCE().getCapacitesSearch3(laListe, sql);
                    return result;
                }
                case XarypApp.ModePiece.Talent:
                {
                    String sql = "";
                    if (this.chkNomAnglais.Checked) sql += "(";
                    sql += "t.nom LIKE '%" + prepareTxtNom + "%'";
                    if (this.chkNomAnglais.Checked) sql += " OR t.nomSD LIKE '%" + prepareTxtNom + "%')";
                    List<int> result = BDPkmn.OBTENIRINSTANCE().getTalentsSearch3(laListe, sql);
                    return result;
                }
                case XarypApp.ModePiece.Objet:
                {
                    String sql = "";
                    if (this.chkNomAnglais.Checked) sql += "(";
                    sql += "t.nom LIKE '%" + prepareTxtNom + "%'";
                    if (this.chkNomAnglais.Checked) sql += " OR t.nomSD LIKE '%" + prepareTxtNom + "%')";
                    List<int> result = BDPkmn.OBTENIRINSTANCE().getObjetsSearch3(laListe, sql);
                    return result;
                }
            }

            return laListe;
        }

        public intPiece duplicate()
        {
            intPiece tmpPiece = new pcAllNom(this._modePiece);
            tmpPiece.gameChanged();
            return tmpPiece;
        }

        public void gameChanged()
        {
            
        }

        public string getCategory()
        {
            return "Pokémon";
        }

        public int getId()
        {
            return 1;
        }

        public void toggleBas()
        {
            this.txtNom.Enabled = false;
            this.chkNomAnglais.Enabled = false;

            this._actif = false;
            this.imgCoin.Image = ImagesMeta.piece_drag;
        }

        public void toggleHaut()
        {
            this.txtNom.Enabled = true;
            this.chkNomAnglais.Enabled = true;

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

        }
        private void txtNom_TextChanged(object sender, EventArgs e)
        {
            if (this.Change != null) this.Change(this, e);
        }

        private void chkNomAnglais_CheckedChanged(object sender, EventArgs e)
        {
            if (this.Change != null) this.Change(this, e);
        }
    }
}
