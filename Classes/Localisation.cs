using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Xaryp.Classes
{
    public class Localisation
    {
        private int _idForme;
        public int IdForme { get { return this._idForme; } set { this._idForme = value; } }

        private int _idObjet;
        public int IdObjet { get { return this._idObjet; } set { this._idObjet = value; } }

        private int _prcObjet;
        public int PrcObjet { get { return this._prcObjet; } set { this._prcObjet = value; } }

        private int _idLieu;
        public int IdLieu { get { return this._idLieu; } set { this._idLieu = value; } }

        private String _idsTemporalites;
        public String IdsTemporalites { get { return this._idsTemporalites; } set { this._idsTemporalites = value; } }

        private String _nomLieu;
        public String NomLieu { get { return this._nomLieu; } set { this._nomLieu = value; } }

        private String _nomMethode;
        public String NomMethode { get { return this._nomMethode; } set { this._nomMethode = value; } }

        private String _imageMethode;
        public String ImageMethode { get { return this._imageMethode; } set { this._imageMethode = value; } }

        private String _imageTemporalite;
        public String ImageTemporalite { get { return this._imageTemporalite; } set { this._imageTemporalite = value; } }

        private int _idJeuExclusif;
        public int IdJeuExclusif { get { return this._idJeuExclusif; } set { this._idJeuExclusif = value; } }

        private int _idMethodeApparition;
        public int IdMethodeApparition { get { return this._idMethodeApparition; } set { this._idMethodeApparition = value; } }

        private String _nomJeuExclusif;
        public String NomJeuExclusif { get { return this._nomJeuExclusif; } set { this._nomJeuExclusif = value; } }

        private String _commentaire;
        public String Commentaire { get { return this._commentaire; } set { this._commentaire = value; } }

        private String _frequence;
        public String Frequence { get { return this._frequence; } set { this._frequence = value; } }

        private int _nvMin;
        public int NvMin { get { return this._nvMin; } set { this._nvMin = value; } }

        private int _nvMax;
        public int NvMax { get { return this._nvMax; } set { this._nvMax = value; } }

        private bool _talentCache;
        public bool TalentCache { get { return this._talentCache; } set { this._talentCache = value; } }

        private int _idSousLieu;
        public int IdSousLieu { get { return this._idSousLieu; } set { this._idSousLieu = value; } }

    }
}
