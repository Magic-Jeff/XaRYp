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
    public partial class cmpPkmEquipeAff : UserControl
    {
        public cmpPkmEquipeAff()
        {
            InitializeComponent();

            this.cmbNature.Items.AddRange(Nature.getAllNatures().ToArray());
        }

        private PkmEquipe _pokemon = null;
        public PkmEquipe Pokemon
        {   get { return this._pokemon; }
            set
            {
                this._loading = true;

                this._pokemon = value;
                int idGeneration = XarypApp.getApp().SelectedGeneration;

                //Nom
                this.lblNomForme.Text = value.Pokemon.NomForme;

                //Numéro
                this.lblNum.Text = Outils.intToStr(value.Pokemon.IdNational, 3, "0");

                //Types
                this.imgType1.Image = Outils.getBitmapFromString(BDPkmn.getStringFromIdType(value.Pokemon.Type1), ImagesMeta.ResourceManager);
                this.imgType2.Image = Outils.getBitmapFromString(BDPkmn.getStringFromIdType(value.Pokemon.Type2), ImagesMeta.ResourceManager);

                //Image
                this.imgForme.Image = value.Pokemon.ImageBmp;

                //Capacités
                if (value.Capacites.Count > 0) this.cmpCapaciteLigne1.Capacite = value.Capacites[0];
                if (value.Capacites.Count > 1) this.cmpCapaciteLigne2.Capacite = value.Capacites[1];
                if (value.Capacites.Count > 2) this.cmpCapaciteLigne3.Capacite = value.Capacites[2];
                if (value.Capacites.Count > 3) this.cmpCapaciteLigne4.Capacite = value.Capacites[3];
                this.cmpCapaciteLigne1.Cliquable = (value.Capacites.Count > 0);
                this.cmpCapaciteLigne2.Cliquable = (value.Capacites.Count > 1);
                this.cmpCapaciteLigne3.Cliquable = (value.Capacites.Count > 2);
                this.cmpCapaciteLigne4.Cliquable = (value.Capacites.Count > 3);

                //Tiers
                Tier leTier = value.Pokemon.getTiersByLignee(BDTiers.OBTENIRINSTANCE().getLignee("SwSh simple"));
                this.lblTierSigle.Text = leTier.Sigle;
                this.lblTierSigle.BackColor = (leTier.Jouable ? Color.Green : Color.Red);
                this.lblTierNom.Text = leTier.Nom;

                //Objet
                if (idGeneration > 1)
                {
                    this.cmpObjetLigne1.Objet = value.Objet;
                    this.cmpObjetLigne1.Cliquable = (value.Objet != null);
                }
                this.cmpObjetLigne1.Visible = (idGeneration > 1);

                //Talents
                this.cmbTalents.Visible = (idGeneration > 2);
                this.lblTalent.Visible = (idGeneration > 2);
                this.lblTC.Visible = (idGeneration > 2);
                if (idGeneration > 2)
                {
                    this.cmbTalents.Items.Clear();
                    this.cmbTalents.Items.Add(this.Pokemon.Pokemon.Talent1);
                    if (this.Pokemon.Pokemon.Talent2 != null) this.cmbTalents.Items.Add(this.Pokemon.Pokemon.Talent2);
                    if (this.Pokemon.Pokemon.TalentC != null) this.cmbTalents.Items.Add(this.Pokemon.Pokemon.TalentC);
                    if (this.Pokemon.Pokemon.TalentI != null) this.cmbTalents.Items.Add(this.Pokemon.Pokemon.TalentI);

                    foreach (Talent itTalent in this.cmbTalents.Items)
                    {
                        if (itTalent.Id == this.Pokemon.Talent.Id) this.cmbTalents.SelectedItem = itTalent;
                    }
                }

                //Nature
                if (idGeneration > 1)
                {
                    foreach (Nature itNature in this.cmbNature.Items)
                    {
                        if (itNature.Id == this.Pokemon.Nature.Id) this.cmbNature.SelectedItem = itNature;
                    }
                }
                this.lblNature.Visible = (idGeneration > 1);
                this.cmbNature.Visible = (idGeneration > 1);

                //Niveau
                this.updNiveau.Value = this.Pokemon.Niveau;

                //Surnom
                this.txtSurnom.Text = this.Pokemon.Surnom;

                //IV EV
                this.cmpIVEV1.PkmEquipe = this.Pokemon;

                this._loading = false;
            }
        }

        private bool _loading = false;
        private void cmbTalents_SelectedValueChanged(object sender, EventArgs e)
        {
            if (this.cmbTalents.SelectedItem != null)
            {
                Talent tmpTalent = this.cmbTalents.SelectedItem as Talent;
                this.lblTalent.Text = tmpTalent.Description;
                this.lblTC.Visible = false;
                if (this.Pokemon.Pokemon.TalentC != null) this.lblTC.Visible = (this.Pokemon.Pokemon.TalentC.Id == tmpTalent.Id);
                if (!this._loading) this.Pokemon.Talent = tmpTalent;
            }
        }

        private void cmbNature_SelectedValueChanged(object sender, EventArgs e)
        {
            if (this.cmbNature.SelectedItem != null)
            {
                Nature tmpNature = this.cmbNature.SelectedItem as Nature;
                this.cmpIVEV1.Nature = tmpNature;
                if (!this._loading) this.Pokemon.Nature = tmpNature;
            }
        }

        private void updNiveau_ValueChanged(object sender, EventArgs e)
        {
            this.updNiveau.ForeColor = Color.Black;
            if (this.updNiveau.Value == 100) this.updNiveau.ForeColor = XarypApp.getApp().couleurSel;
            if (this.updNiveau.Value == 50) this.updNiveau.ForeColor = XarypApp.getApp().couleurHover;
            if (this.updNiveau.Value == 5) this.updNiveau.ForeColor = Color.Red;
            if (!this._loading) this.Pokemon.Niveau = Convert.ToInt16(this.updNiveau.Value);
        }

        private void txtSurnom_TextChanged(object sender, EventArgs e)
        {
            this.txtSurnom.ForeColor = Color.Black;
            if (this.Pokemon.Pokemon.NomForme.Equals(this.txtSurnom.Text)) this.txtSurnom.ForeColor = Color.Gray;
            if (!this._loading) this.Pokemon.Surnom = this.txtSurnom.Text;
        }

        private void btnElevage_Click(object sender, EventArgs e)
        {
            XarypApp.getApp().fenetre.ajouterFenetre(new frmElevage(this.Pokemon));
        }
    }

}
