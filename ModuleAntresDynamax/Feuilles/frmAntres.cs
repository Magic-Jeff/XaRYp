using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Xaryp.Classes;
using Xaryp.Composants;
using Xaryp;

namespace ModuleAntresDynamax
{
    public partial class frmAntres : Form, intFrmXaryp
    {
        static private SolidBrush _SELECTION = new SolidBrush(Color.FromArgb(180, 220, 115, 18));

        public frmAntres()
        {
            InitializeComponent();

            #if DEBUG
                this.updX.Visible = true;
                this.updY.Visible = true;
                this.updAntre.Visible = true;
                this.btnModifierAntre.Visible = true;
                this.btnAntre.Visible = true;
            #endif

            this.lstCouleurRayon.SelectedIndex = 0;
        }

        private int _selectedAntre = 0;
        private int _nbBadges = 9;

        private List<Label> _sesLabelsAntres = new List<Label>();
        public void gameChanged()
        {
            //Récupérer les infos sur la série de jeu sélectionnée
            SerieJeu infosSerie = BDPkmn.OBTENIRINSTANCE().getSerieJeu();

            if (infosSerie.Id == 18)
            {
                this.pnlAll.Visible = true;
                this.lblPaslebonjeu.Visible = false;

                //Afficher les labels
                foreach(Control itLbl in this._sesControles)
                {
                    itLbl.Dispose();
                }
                this._sesControles.Clear();

                List<Antre> lesAntres = BDAntres.OBTENIRINSTANCE().getAntres();
                foreach(Antre itAntre in lesAntres)
                {
                    Label tmpLabel = new Label();
                    tmpLabel.Tag = itAntre;
                    tmpLabel.AutoSize = false;
                    tmpLabel.Left = itAntre.getX();
                    tmpLabel.Top = itAntre.getY();
                    tmpLabel.Width = 15;
                    tmpLabel.Height = 15;
                    tmpLabel.Parent = imgCarte;
                    tmpLabel.BringToFront();
                    tmpLabel.BackColor = Color.Transparent;
                    tmpLabel.Cursor = Cursors.Hand;
                    tmpLabel.Click += new EventHandler(btnAntres_Click);
                    this._sesLabelsAntres.Add(tmpLabel);
                }

                this.afficherAntre();
            }
            else
            {
                this.pnlAll.Visible = false;
                this.lblPaslebonjeu.Visible = true;
            }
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
            int optimalHeight = this.ParentForm.Height - 43;
            if (optimalHeight < 580) optimalHeight = 580;
            this.Height = optimalHeight;

            //int optimalWidth = this.ParentForm.Width - 111;
            //if (optimalWidth < 300) optimalWidth = 300;
            //this.Width = optimalWidth;
            this.Width = 1250;

            this.Left = 0;

            Application.DoEvents();
        }

        private void frmCartographie_FormClosed(object sender, FormClosedEventArgs e)
        {
            XarypApp.getApp().fenetre.retirerFenetre(this);
        }

        public override bool Equals(object obj)
        {
            if (obj.GetType().Equals(this.GetType())) return true;
            return base.Equals(obj);
        }

        private void btnAntres_Click(object sender, EventArgs e)
        {
            Label tmpLabel = (sender as Label);
            Antre tmpAntre = tmpLabel.Tag as Antre;

            this.updX.Value = tmpLabel.Left;
            this.updY.Value = tmpLabel.Top;

            this.afficherAntre(tmpAntre.id);
        }

        private void afficherAntre()
        {
            this.afficherAntre(this._selectedAntre);
        }

        private List<Control> _sesControles = new List<Control>();
        private void afficherAntre(int idAntre)
        {
            this._selectedAntre = idAntre;

            //Mettre à jour les labels
            foreach (Label tmpLabel in this._sesLabelsAntres)
            {
                Antre itAntre = (tmpLabel.Tag as Antre);

                tmpLabel.BackColor = Color.Transparent;
                if (itAntre.id == idAntre)
                {
                    tmpLabel.BackColor = XarypApp.getApp().couleurSel;
                }
            }

            this.pnlAntre.Visible = (idAntre != 0);
            if (idAntre == 0) return;

            Outils.SuspendDrawing(pnlAntre);

            Antre tmpAntre = BDAntres.OBTENIRINSTANCE().getAntre(idAntre);
            Lieu tmpLieu = BDPkmn.OBTENIRINSTANCE().getLieu(tmpAntre.idLocalisation);

            this.lblLocalisation.Text = tmpLieu.Nom.Replace("TS - ", "");
            #if DEBUG
                this.lblLocalisation.Text += " (" + idAntre + ")";
            #endif
            this.lblPhraseLoc.Text = tmpAntre.phraseLocalisation;
            this.imgAntre.Image = tmpAntre.getImage();
            String couleur = (this.lstCouleurRayon.SelectedIndex == 0 ? "Rouge" : "Violet");
            Dictionary<int, int> lesEtoiles = BDAntres.OBTENIRINSTANCE().getEtoilesForBadge(this._nbBadges);

            //Aller chercher les Pokémon présents
            List<Localisation> lesPk = BDPkmn.OBTENIRINSTANCE().getLocalisationsLieu(tmpAntre.idLocalisation);
            Dictionary<int,List<Localisation>> lesPkfiltres = new Dictionary<int, List<Localisation>>();
            foreach (int itNbEtoiles in lesEtoiles.Keys)
            {
                List<Localisation> itLst = new List<Localisation>();
                lesPkfiltres.Add(itNbEtoiles, itLst);
            }

            foreach(Localisation itPk in lesPk)
            {
                if (itPk.IdMethodeApparition != 26) continue;
                if (!itPk.Frequence.StartsWith(couleur)) continue;
                if (!itPk.Commentaire.Equals(tmpAntre.phraseLocalisation)) continue;
                if (!(itPk.IdJeuExclusif == 0 || itPk.IdJeuExclusif == XarypApp.getApp().SelectedJeu.id)) continue;

                int nbEtoile = int.Parse(itPk.Frequence.Substring(itPk.Frequence.IndexOf("*")-1,1));

                if (lesEtoiles.Keys.Contains(nbEtoile)) lesPkfiltres[nbEtoile].Add(itPk);
            }

            //Vider les anciens contrôles
            foreach(Control it in this._sesControles)
            {
                it.Dispose();
            }
            this._sesControles.Clear();

            //Pour chaque étoile
            int top = 290;
            foreach(int itNbEtoiles in lesEtoiles.Keys)
            {
                //Afficher les étoiles et leur %
                Label tmpLabel;
                PictureBox tmpImage;

                if (lesEtoiles[itNbEtoiles] != 0 && false)
                {
                    tmpLabel = new Label();
                    tmpLabel.AutoSize = true;
                    tmpLabel.Text = lesEtoiles[itNbEtoiles] + "%";
                    tmpLabel.Left = 8;
                    tmpLabel.Top = top + 10;
                    tmpLabel.Parent = this.pnlAntre;
                    this._sesControles.Add(tmpLabel);
                }

                for(int left = 1;left <= itNbEtoiles; left++)
                {
                    tmpImage = new PictureBox();
                    tmpImage.Width = 30;
                    tmpImage.Height = 30;
                    tmpImage.SizeMode = PictureBoxSizeMode.StretchImage;
                    tmpImage.Image = ImagesAntresDynamax.Etoile;
                    tmpImage.Top = top;
                    tmpImage.Left = left * 32 + 9;
                    tmpImage.Parent = this.pnlAntre;
                    this._sesControles.Add(tmpImage);
                }

                top += 35;

                //Pour chaque poké
                foreach(Localisation itPk in lesPkfiltres[itNbEtoiles])
                {
                    //Afficher si TC
                    if (itPk.TalentCache)
                    {
                        tmpLabel = new Label();
                        tmpLabel.Left = 45;
                        tmpLabel.Top = top + 5;
                        tmpLabel.AutoSize = true;
                        tmpLabel.Text = "TC";
                        tmpLabel.ForeColor = System.Drawing.Color.Green;
                        tmpLabel.Parent = this.pnlAntre;
                        tmpLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                        this._sesControles.Add(tmpLabel);
                    }

                    //Afficher le %
                    String prc = itPk.Frequence.Substring(itPk.Frequence.IndexOf("(") + 1, itPk.Frequence.IndexOf("%") - itPk.Frequence.IndexOf("("));
                    tmpLabel = new Label();
                    tmpLabel.AutoSize = true;
                    tmpLabel.Text = prc;
                    tmpLabel.Left = 13;
                    tmpLabel.Top = top + 9;
                    tmpLabel.Parent = this.pnlAntre;
                    tmpLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    this._sesControles.Add(tmpLabel);

                    //Afficher le Poké
                    cmpPokemonLigne pkmAff = new cmpPokemonLigne();
                    List<int> lesChamps = new List<int>();
                    lesChamps.Add(Pokemon.Champ.Nom);
                    lesChamps.Add(Pokemon.Champ.Types);
                    pkmAff.setChamps(lesChamps);
                    pkmAff.Pokemon = BDPkmn.OBTENIRINSTANCE().getFormeInfos(itPk.IdForme);
                    pkmAff.Left = 85;
                    pkmAff.Top = top;
                    pkmAff.Parent = this.pnlAntre;
                    this._sesControles.Add(pkmAff);

                    top += 35;
                }

                top += 10;
            }

            Outils.ResumeDrawing(pnlAntre);
        }

        private void rdbBadges_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radio = (sender as RadioButton);
            int nbBadges = int.Parse(radio.Tag.ToString());

            if (radio.Checked)
            {
                this._nbBadges = nbBadges;
                this.afficherAntre();
            }
        }

        private void btnAntre_Click(object sender, EventArgs e)
        {
            this.afficherAntre(int.Parse(this.updAntre.Value.ToString()));
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.afficherAntre();
        }

        private void btnModifierAntre_Click(object sender, EventArgs e)
        {
            foreach (Label tmpLabel in this._sesLabelsAntres)
            {
                Antre itAntre = (tmpLabel.Tag as Antre);

                if (itAntre.id == this._selectedAntre)
                {
                    tmpLabel.Left = int.Parse(this.updX.Value.ToString());
                    tmpLabel.Top = int.Parse(this.updY.Value.ToString());
                }
            }
        }
    }
}
