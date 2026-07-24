using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Xaryp.Classes
{
    public class PkmEquipe
    {
        private Pokemon _sonPkm;
        public Pokemon Pokemon { set { this.setPokemon(value); } get { return this._sonPkm; } }

        private List<Capacite> _sesCapas;
        public List<Capacite> Capacites { get { return this._sesCapas; } }

        private Talent _sonTalent;
        public Talent Talent { set { this.setTalent(value); } get { return this._sonTalent; } }

        private Objet _sonObjet;
        public Objet Objet { set { this._sonObjet = value; this.launchChange(true); } get { return this._sonObjet; } }

        private Nature _saNature;
        public Nature Nature { set { this._saNature = value; this.launchChange(); } get { return this._saNature; } }

        private int _sonNiveau;
        public int Niveau { set { if (value > 0 && value < 100) { this._sonNiveau = value; this.launchChange(); } } get { return this._sonNiveau; } }

        private String _sonSurnom;
        public String Surnom { set { this._sonSurnom = value; this.launchChange(); } get { return (this._sonSurnom.Equals("") ? this.Pokemon.NomForme : this._sonSurnom); } }

        private List<int> _sesIV;
        public List<int> IV { get { return this._sesIV; } }

        private List<int> _sesEV;
        public List<int> EV { get { return this._sesEV; } }

        public PkmEquipe(Pokemon lePoke)
        {
            this.Pokemon = lePoke;
        }

        private void setPokemon(Pokemon unPoke)
        {
            this._sonPkm = unPoke;
            this._sesCapas = new List<Capacite>();
            this._sonTalent = unPoke.Talent1;
            this._sonObjet = null;
            this._saNature = Nature.getNatureDefaut();
            this._sonNiveau = 100;
            this._sonSurnom = "";
            this._sesIV = new List<int>();
            for (int it = 0; it < 6; it++) this._sesIV.Add(31);
            this._sesEV = new List<int>();
            for (int it = 0; it < 6; it++) this._sesEV.Add(0);
            this.launchChange(true);
        }

        public void setIV(int iv, int typeStat)
        {
            if (iv > -1 && iv < 32)
            {
                this._sesIV[typeStat] = iv;
                this.launchChange();
            }
        }

        public void setEV(int ev, int typeStat)
        {
            if (ev > -1 && ev < 253)
            {
                this._sesEV[typeStat] = ev;
                this.launchChange();
            }
        }

        public bool ajouterCapacite(Capacite laCapaAAjouter)
        {
            return this.remplacerCapacite(laCapaAAjouter, null);
        }

        public bool remplacerCapacite(Capacite laCapaAAjouter, Capacite laCapaARemplacer)
        {
            bool result = false;

            //Chercher si le pokémon peut apprendre la capa
            List<Capacite> sesCapas = BDPkmn.OBTENIRINSTANCE().getCapacitesForForme(this._sonPkm);
            foreach(Capacite itCapa in sesCapas)
            {
                if (laCapaAAjouter.Id == itCapa.Id) result = true;
            }
            //Déterminer si le pokémon l'a déjà
            foreach(Capacite itCapa in this._sesCapas)
            {
                if (laCapaAAjouter.Id == itCapa.Id) result = false;
            }
            if (laCapaARemplacer == null && this._sesCapas.Count > 3) result = false;

            //S'il peut l'apprendre
            if (result)
            {
                //Initialiser sa position
                int position = this._sesCapas.Count;

                //S'il faut remplacer
                if (laCapaARemplacer != null)
                {
                    //déterminer la position de l'ancienne capa
                    int anciennePos = 0;
                    for (anciennePos = 0; anciennePos < this._sesCapas.Count; anciennePos++)
                    {
                        if (this._sesCapas[anciennePos].Id == laCapaARemplacer.Id) break;
                    }

                    if (anciennePos == this._sesCapas.Count) result = false;
                    position = anciennePos;
                }

                //ajouter la capa à la position
                if (result)
                {
                    if (position == this._sesCapas.Count)
                    {
                        this._sesCapas.Add(laCapaAAjouter);
                    }
                    else
                    {
                        this._sesCapas[position] = laCapaAAjouter;
                    }
                    this.launchChange(true);
                }
            }

            return result;
        }

        private void setTalent(Talent unTalent)
        {
            //Vérifier que le pokémon peut apprendre ce talent
            bool trouve = false;
            if (this.Pokemon.Talent1 != null && this.Pokemon.Talent1.Id == unTalent.Id) trouve = true;
            if (this.Pokemon.Talent2 != null && this.Pokemon.Talent2.Id == unTalent.Id) trouve = true;
            if (this.Pokemon.TalentC != null && this.Pokemon.TalentC.Id == unTalent.Id) trouve = true;
            if (trouve)
            {
                this._sonTalent = unTalent;
                this.launchChange();
            }
        }

        private void launchChange()
        {
            this.launchChange(false);
        }
        private void launchChange(bool hard)
        {
            if (this.SoftChange != null) this.SoftChange(this, null);
            if (hard && this.HardChange != null) this.HardChange(this, null);
        }

        public event EventHandler SoftChange;
        public event EventHandler HardChange;

        public static class Statistiques
        {
            public static int PointsDeVie = 0;
            public static int Attaque = 1;
            public static int Defense = 2;
            public static int AttaqueSpeciale = 3;
            public static int DefenseSpeciale = 4;
            public static int Vitesse = 5;
            public static int Dynamax = 6;
        }

        public String toERY2()
        {
            String result = "<p i='" + this.Pokemon.IdForme + "'>";

            //Les capacites
            foreach(Capacite itCapa in this.Capacites)
            {
                result += "<c i='" + itCapa.Id + "'/>";
            }

            //Le talent
            if (this.Talent != null) result += "<t i='" + this.Talent.Id + "'/>";

            //L'objet
            if (this.Objet != null) result += "<o i='" + this.Objet.Id + "'/>";

            //La nature
            if (this.Nature != null) result += "<n i='" + this.Nature.Id + "'/>";

            //Le niveau
            result += "<l>" + this.Niveau + "</l>";

            //Le surnom
            result += "<s>" + this._sonSurnom + "</s>";

            //Les IV
            result += "<iv>" + String.Join(",", this.IV) + "</iv>";

            //Les EV
            result += "<ev>" + String.Join(",", this.EV) + "</ev>";

            result += "</p>";

            return result;
        }
    }
}
