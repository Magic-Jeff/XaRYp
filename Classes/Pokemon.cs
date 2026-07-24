using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Xaryp.Classes
{
    public class Pokemon
    {
        public class Champ
        {
            public static String getStr(int id)
            {
                switch(id)
                {
                    case IdNational: return "Num dex";
                    case Nom: return "Nom";
                    case Types: return "Types";
                    case Poids: return "Poids";
                    case BSPV: return "BS PV";
                    case BSAttaque: return "BS Attaque";
                    case BSDefense: return "BS Défense";
                    case BSAttSpe:
                        {
                            if (XarypApp.getApp().SelectedGeneration < 3) return "BS Spécial";
                            return "BS Att Spe";
                        }
                    case BSDefSpe: return "BS Def Spe";
                    case BSVitesse: return "BS Vitesse";
                    case Couleur: return "Couleur";
                }
                return "";
            }
            public static int getTaille(int id)
            {
                switch (id)
                {
                    case IdNational: return 50;
                    case Nom: return 200;
                    case Types: return 80;
                    case Poids: return 70;
                    case BSPV: return 110;
                    case BSAttaque: return 110;
                    case BSDefense: return 110;
                    case BSAttSpe: return 110;
                    case BSDefSpe: return 110;
                    case BSVitesse: return 110;
                    case Couleur: return 60;
                }
                return 0;
            }

            public const int IdNational = 0;
            public const int Nom = 1;
            public const int Types = 2;
            public const int Poids = 3;
            public const int BSPV = 4;
            public const int BSAttaque = 5;
            public const int BSDefense = 6;
            public const int BSAttSpe = 7;
            public const int BSDefSpe = 8;
            public const int BSVitesse = 9;
            public const int Couleur = 10;

            public const int maxId = 10;
        }

        private int _id;
        public int IdForme { get { return this._id; } set { this._id = value; } }

        private int _idNational;
        public int IdNational { get { return this._idNational; } set { this._idNational = value; } }

        private string _nomForme;
        public string NomForme { get { return this._nomForme; } set { this._nomForme = value; } }

        private string _nom;
        public string Nom { get { return this._nom; } set { this._nom = value; } }

        private String _nomSD;
        public String NomSD { get { return this._nomSD; } set { this._nomSD = value; } }

        private string _image;
        public Bitmap ImageBmp { get { return Outils.getBitmapFromString(this._image, ImagesFormes.ResourceManager); } }
        public string Image { get { return this._image; } set { this._image = value; } }

        private string _imageMini;
        public Bitmap ImageMiniBmp { get { return Outils.getBitmapFromString(this._imageMini, ImagesFormes.ResourceManager); } }
        public string ImageMini { get { return this._imageMini; } set { this._imageMini = value; } }

        private double _poids;
        public double Poids { get { return this._poids; } set { this._poids = value; } }

        private double _taille;
        public double Taille { get { return this._taille; } set { this._taille = value; } }

        private int _type1;
        public int Type1 { get { return this._type1; } set { this._type1 = value; } }

        private int _type2;
        public int Type2 { get { return this._type2; } set { this._type2 = value; } }

        private int _bsPV;
        public int BsPV { get { return this._bsPV; } set { this._bsPV = value; } }

        private int _bsAttaque;
        public int BsAttaque { get { return this._bsAttaque; } set { this._bsAttaque = value; } }

        private int _bsDefense;
        public int BsDefense { get { return this._bsDefense; } set { this._bsDefense = value; } }

        private int _bsAttSpe;
        public int BsAttSpe { get { return this._bsAttSpe; } set { this._bsAttSpe = value; } }

        private int _bsDefSpe;
        public int BsDefSpe { get { return this._bsDefSpe; } set { this._bsDefSpe = value; } }

        private int _bsVitesse;
        public int BsVitesse { get { return this._bsVitesse; } set { this._bsVitesse = value; } }

        private int _evPV;
        public int EvPV { get { return this._evPV; } set { this._evPV = value; } }

        private int _evAttaque;
        public int EvAttaque { get { return this._evAttaque; } set { this._evAttaque = value; } }

        private int _evDefense;
        public int EvDefense { get { return this._evDefense; } set { this._evDefense = value; } }

        private int _evAttSpe;
        public int EvAttSpe { get { return this._evAttSpe; } set { this._evAttSpe = value; } }

        private int _evDefSpe;
        public int EvDefSpe { get { return this._evDefSpe; } set { this._evDefSpe = value; } }

        private int _evVitesse;
        public int EvVitesse { get { return this._evVitesse; } set { this._evVitesse = value; } }

        private String _couleur;
        public String Couleur { get { return this._couleur; } set { this._couleur = value; } }

        private String _denomination;
        public String Denomination { get { return this._denomination; } set { this._denomination = value; } }

        private int _genre;
        public int Genre { get { return this._genre; } set { this._genre = value; } }

        private int _pasAvantEclosion;
        public int PasAvantEclosion { get { return this._pasAvantEclosion; } set { this._pasAvantEclosion = value; } }

        private bool _talentsok = false;
        private Talent _talent1 = null;
        public Talent Talent1 { get { if (this._talent1 == null && !this._talentsok) this.fillTalents(); return this._talent1; } }

        private Talent _talent2 = null;
        public Talent Talent2 { get { if (this._talent2 == null && !this._talentsok) this.fillTalents(); return this._talent2; } }

        private Talent _talentC = null;
        public Talent TalentC { get { if (this._talentC == null && !this._talentsok) this.fillTalents(); return this._talentC; } }

        private Talent _talentI = null;
        public Talent TalentI { get { if (this._talentI == null && !this._talentsok) this.fillTalents(); return this._talentI; } }

        private List<GroupeOeuf> _groupesOeuf = null;
        public List<GroupeOeuf> GroupesOeuf { get { if (this._groupesOeuf == null) this._groupesOeuf = BDPkmn.OBTENIRINSTANCE().getGroupesOeufByIdForme(this.IdForme); return this._groupesOeuf; } }

        private void fillTalents()
        {
            List<int> idTalents = BDPkmn.OBTENIRINSTANCE().getFormeTalents(this.IdForme);
            this._talent1 = BDPkmn.OBTENIRINSTANCE().getTalentInfos(idTalents[0]);
            this._talent2 = BDPkmn.OBTENIRINSTANCE().getTalentInfos(idTalents[1]);
            this._talentC = BDPkmn.OBTENIRINSTANCE().getTalentInfos(idTalents[2]);
            this._talentI = BDPkmn.OBTENIRINSTANCE().getTalentInfos(idTalents[3]);
            this._talentsok = true;
        }

        public List<String> getResistancesTalents()
        {
            List<String> result = new List<string>();
            if (this._talentsok)
            {
                if (this._talent1 != null) result.Add(this._talent1.Immunite);
                if (this._talent2 != null) result.Add(this._talent2.Immunite);
                if (this._talentC != null) result.Add(this._talentC.Immunite);
                if (this._talentI != null) result.Add(this._talentI.Immunite);
            }
            else
            {
                List<int> idTalents = BDPkmn.OBTENIRINSTANCE().getFormeTalents(this.IdForme);
                result = BDPkmn.OBTENIRINSTANCE().getTalentResistances(idTalents);
            }
            return result;
        }

        private Dictionary<int, Tier> _tiers = new Dictionary<int, Tier>();
        public Tier getTiersByLignee(Lignee laLignee)
        {
            Tier result = null;
            if (!this._tiers.Keys.Contains(laLignee.Id))
            {
                List<Pokemon> tmpList = new List<Pokemon>();
                tmpList.Add(this);
                BDTiers.OBTENIRINSTANCE().getTiersForFormesByLignee(tmpList, laLignee.Id);
            }
            if (this._tiers.Keys.Contains(laLignee.Id))
            {
                if (this._tiers[laLignee.Id].Lignee == null) this._tiers[laLignee.Id].Lignee = laLignee;
                result = this._tiers[laLignee.Id];
            }
            return result;
        }

        public void setTiersForLignee(Tier leTier, int idLignee)
        {
            if (!this._tiers.Keys.Contains(idLignee)) this._tiers.Add(idLignee, null);
            this._tiers[idLignee] = leTier;
        }

        public class Tri : Comparer<Pokemon>
        {
            List<KeyValuePair<int, bool>> _sesTris = new List<KeyValuePair<int, bool>>();
            public void setTris(List<KeyValuePair<int,bool>> lesTris)
            {
                this._sesTris = lesTris;
            }
            public override int Compare(Pokemon x, Pokemon y)
            {
                int retour = 0;

                foreach(KeyValuePair<int, bool> itTri in this._sesTris)
                {
                    switch(itTri.Key)
                    {
                        case Pokemon.Champ.IdNational:
                        {
                            retour = x.IdNational - y.IdNational;
                            if (retour == 0) retour = x.IdForme - y.IdForme;
                            break;
                        }
                        case Pokemon.Champ.Nom:
                        {
                            retour = x.NomForme.CompareTo(y.NomForme);
                            break;
                        }
                        case Pokemon.Champ.Types:
                        {
                            retour = x.Type1 - y.Type1;
                            if (retour == 0) retour = x.Type2 - y.Type2;
                            break;
                        }
                        case Pokemon.Champ.Poids:
                        {
                            retour = Int32.Parse((x.Poids * 10).ToString()) - Int32.Parse((y.Poids * 10).ToString());
                            break;
                        }
                        case Pokemon.Champ.BSAttaque:
                        {
                            retour = x.BsAttaque - y.BsAttaque;
                            break;
                        }
                        case Pokemon.Champ.BSPV:
                        {
                            retour = x.BsPV - y.BsPV;
                            break;
                        }
                        case Pokemon.Champ.BSDefense:
                        {
                            retour = x.BsDefense - y.BsDefense;
                            break;
                        }
                        case Pokemon.Champ.BSAttSpe:
                        {
                            retour = x.BsAttSpe - y.BsAttSpe;
                            break;
                        }
                        case Pokemon.Champ.BSDefSpe:
                        {
                            retour = x.BsDefSpe - y.BsDefSpe;
                            break;
                        }
                        case Pokemon.Champ.BSVitesse:
                        {
                            retour = x.BsVitesse - y.BsVitesse;
                            break;
                        }
                        case Pokemon.Champ.Couleur:
                        {
                            retour = x.Couleur.CompareTo(y.Couleur);
                            break;
                        }
                    }

                    if (itTri.Value) retour = -retour;
                    if (retour != 0) break;
                }

                return retour;
            }
        }
    }

    public class Evolution
    {
        private int _idBase;
        public int IdBase { get { return this._idBase; } set { this._idBase = value; } }

        private Pokemon _pkBase = null;
        public Pokemon PkBase { get { if (this._pkBase == null) this._pkBase = BDPkmn.OBTENIRINSTANCE().getFormeInfos(this._idBase); return this._pkBase; } }

        private int _idCible;
        public int IdCible { get { return this._idCible; } set { this._idCible = value; } }

        private Pokemon _pkCible = null;
        public Pokemon PkCible { get { if (this._pkCible == null) this._pkCible = BDPkmn.OBTENIRINSTANCE().getFormeInfos(this._idCible); return this._pkCible; } }

        private String _commentaire;
        public String Commentaire { get { return this._commentaire; } set { this._commentaire = value; } }

        private String _conditions;
        public String Conditions { set { this._conditions = value; } }

        public List<KeyValuePair<int, int>> getConditions()
        {
            List<KeyValuePair<int, int>> result = new List<KeyValuePair<int, int>>();

            if (this._conditions.Length > 0)
            {
                foreach (String itCondition in this._conditions.Split(';'))
                {
                    String[] fraction = itCondition.Split(':');
                    int type = Int32.Parse(fraction[0]);
                    int param = Int32.Parse(fraction[1]);
                    result.Add(new KeyValuePair<int, int>(type, param));
                }
            }

            return result;
        }

        public String idModeToStr(int idMode)
        {
            if (idMode == 1) return "Par niveau";
            if (idMode == 2) return "Méga évolution";
            if (idMode == 3) return "En tenant un objet";
            if (idMode == 4) return "Pendant un échange";
            if (idMode == 5) return "Par pierre";
            if (idMode == 6) return "Bonheur";
            if (idMode == 7) return "Le jour";
            if (idMode == 8) return "La nuit";
            if (idMode == 9) return "Si mâle";
            if (idMode == 10) return "Si femelle";
            if (idMode == 11) return "Beauté";
            if (idMode == 12) return "Spécial";
            if (idMode == 13) return "En gagnant un niveau";
            return "";
        }

        public class TypeEvolution
        {
            public const int Evolution = 1;
            public const int ChangementForme = 2;
            public const int Reproduction = 3;
        }
    }
}
