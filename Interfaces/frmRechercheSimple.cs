using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Xaryp.Classes;
using Xaryp.Composants;

namespace Xaryp.Interfaces
{
    public partial class frmRechercheSimple : Form, intFrmXaryp
    {
        public frmRechercheSimple()
        {
            InitializeComponent();

            List<int> tmpChamps;
            List<KeyValuePair<int, bool>> tmpTris;

            this.listePkm.ModePiece = XarypApp.ModePiece.Pokemon;
            this.listePkm.ModeVue = 0;
            this.listePkm.Pagination = false;
            this.listePkm.ChampsAffiches = false;
            tmpChamps = new List<int>();
            tmpChamps.Add(Pokemon.Champ.IdNational);
            tmpChamps.Add(Pokemon.Champ.Nom);
            tmpChamps.Add(Pokemon.Champ.Types);
            tmpTris = new List<KeyValuePair<int, bool>>();
            tmpTris.Add(new KeyValuePair< int, bool> (Pokemon.Champ.Nom, false));
            this.listePkm.Champs = tmpChamps;
            this.listePkm.Tris = tmpTris;

            this.listeCapa.ModePiece = XarypApp.ModePiece.Capacite;
            this.listeCapa.ModeVue = 0;
            this.listeCapa.Pagination = false;
            this.listeCapa.ChampsAffiches = false;
            tmpChamps = new List<int>();
            tmpChamps.Add(Capacite.Champ.Nom);
            tmpChamps.Add(Capacite.Champ.Type);
            tmpChamps.Add(Capacite.Champ.Genre);
            tmpTris = new List<KeyValuePair<int, bool>>();
            tmpTris.Add(new KeyValuePair<int, bool>(Capacite.Champ.Nom, false));
            this.listeCapa.Champs = tmpChamps;
            this.listeCapa.Tris = tmpTris;

            this.listeTalent.ModePiece = XarypApp.ModePiece.Talent;
            this.listeTalent.ModeVue = 0;
            this.listeTalent.Pagination = false;
            this.listeTalent.ChampsAffiches = false;
            tmpChamps = new List<int>();
            tmpChamps.Add(Talent.Champ.Nom);
            tmpTris = new List<KeyValuePair<int, bool>>();
            tmpTris.Add(new KeyValuePair<int, bool>(Talent.Champ.Nom, false));
            this.listeTalent.Champs = tmpChamps;
            this.listeTalent.Tris = tmpTris;

            this.listeObj.ModePiece = XarypApp.ModePiece.Objet;
            this.listeObj.ModeVue = 0;
            this.listeObj.Pagination = false;
            this.listeObj.ChampsAffiches = false;
            tmpChamps = new List<int>();
            tmpChamps.Add(Objet.Champ.Nom);
            tmpChamps.Add(Objet.Champ.Categorie);
            tmpTris = new List<KeyValuePair<int, bool>>();
            tmpTris.Add(new KeyValuePair<int, bool>(Objet.Champ.Nom, false));
            this.listeObj.Champs = tmpChamps;
            this.listeObj.Tris = tmpTris;

        }

        public void gameChanged()
        {
            this.rechercher();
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

        public void optimalSize()
        {
            this.listePkm.optimalSize();
            this.listeCapa.optimalSize();
            this.listeTalent.optimalSize();
            this.listeObj.optimalSize();
        }

        private void frmRecherchePk_FormClosed(object sender, FormClosedEventArgs e)
        {
            XarypApp.getApp().fenetre.fenetreRechercheSimple = null;
            XarypApp.getApp().fenetre.retirerFenetre(this);
        }

        private String _texte = "";
        public String Texte { set { this._texte = value; this.rechercher(); } }

        private void rechercher()
        {
            //Prépare le texte de recherche
            String prepareTexte = this._texte.Replace("'", "");

            //Tenter de convertir le texte en id
            int texteInt = 0;
            int.TryParse(this._texte, out texteInt);

            if (this._texte.Length > 2 || texteInt > 0)
            {
                //Recherche de Pokémon
                List<int> allIds = BDPkmn.OBTENIRINSTANCE().getAllFormeIds();
                String sql = "t.Nom LIKE '%" + prepareTexte + "%'";
                sql += " OR t.NomSD LIKE '%" + prepareTexte + "%'";
                sql += " OR t.NomStem LIKE '%" + Outils.stemString(prepareTexte) + "%'";
                if (texteInt > 0) sql = "t.idPokemon = " + texteInt;
                allIds = BDPkmn.OBTENIRINSTANCE().getPokemonsSearch3(allIds, sql);
                this.listePkm.setListe(allIds);
                this.lblNoPkm.Visible = (allIds.Count == 0);

                //Recherche de Capacité
                allIds = BDPkmn.OBTENIRINSTANCE().getAllCapaciteIds();
                sql = "t.nom LIKE '%" + prepareTexte + "%'";
                sql += " OR t.nomSD LIKE '%" + prepareTexte + "%'";
                allIds = BDPkmn.OBTENIRINSTANCE().getCapacitesSearch3(allIds, sql);
                this.listeCapa.setListe(allIds);
                this.lblNoCapa.Visible = (allIds.Count == 0);

                //Recherche de Talent
                allIds = BDPkmn.OBTENIRINSTANCE().getAllTalentIds();
                allIds = BDPkmn.OBTENIRINSTANCE().getTalentsSearch3(allIds, sql);
                this.listeTalent.setListe(allIds);
                this.lblNoTalent.Visible = (allIds.Count == 0);

                //Recherche d'objets
                allIds = BDPkmn.OBTENIRINSTANCE().getAllObjetIds();
                allIds = BDPkmn.OBTENIRINSTANCE().getObjetsSearch3(allIds, sql);
                this.listeObj.setListe(allIds);
                this.lblNoObjet.Visible = (allIds.Count == 0);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
