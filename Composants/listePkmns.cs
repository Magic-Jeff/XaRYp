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

namespace Xaryp.Composants
{
    public partial class listePkmns : UserControl
    {
        private int _modePiece = XarypApp.ModePiece.Pokemon;
        public int ModePiece { set { this._modePiece = value; this.InitializeComponentBis(); } }

        private bool _pagination = true;
        [Category("Appearance")]
        [Description("Active ou non la pagination")]
        [Browsable(true), EditorBrowsable(EditorBrowsableState.Always)]
        public bool Pagination { get { return this._pagination; } set { this._pagination = value; initializeComponentTer(); } }

        private bool _separations = false;
        public bool Separations { get { return this._separations; } set { this._separations = value; } }

        private bool _champAffiches = true;
        [Category("Appearance")]
        [Description("Affiche ou non les champs en en-tête")]
        [Browsable(true), EditorBrowsable(EditorBrowsableState.Always)]
        public bool ChampsAffiches { get { return this._champAffiches; } set { this._champAffiches = value; initializeComponentTer(); } }

        private bool _champModifiables = true;
        [Category("Appearance")]
        [Description("Définit si les champs en en-tête sont modifiables ou non")]
        [Browsable(true), EditorBrowsable(EditorBrowsableState.Always)]
        public bool ChampsModifiables { get { return this._champModifiables; } set { this._champModifiables = value; } }

        public listePkmns()
        {
            InitializeComponent();
            initializeComponentTer();
        }

        public void InitializeComponentBis()
        {
            //Initialiser la liste des champs affichés et le tri
            this._lesChamps.Clear();
            switch (this._modePiece)
            {
                case XarypApp.ModePiece.Pokemon:
                {
                    //Aller chercher dans la config le mode de vue
                    String option = XarypApp.getApp().configurationGet("core.saveselectedmodeaffpk");
                    if ("oui".Equals(option))
                    {
                        option = XarypApp.getApp().configurationGet("core.selectedmodeaffpk");
                        if (option != null)
                        {
                            this._modeVue = Int16.Parse(option);
                        }
                        else
                        {
                            this._modeVue = 2;
                        }
                    }
                    else
                    {
                        this._modeVue = 2;
                    }


                    this._lesChamps.Add(Pokemon.Champ.IdNational);
                    this._lesChamps.Add(Pokemon.Champ.Nom);
                    this._lesChamps.Add(Pokemon.Champ.Types);

                    this._lesTris.Add(new KeyValuePair<int, bool>(Pokemon.Champ.IdNational, false));

                    for (int it = 0; it <= Pokemon.Champ.maxId; it++)
                    {
                        this._corresIdChamps.Add(Pokemon.Champ.getStr(it), it);
                    }

                    break;
                }
                case XarypApp.ModePiece.Capacite:
                {
                    this._modeVue = 0;
                    this.rdbMode0.Visible = false;
                    this.rdbMode1.Visible = false;
                    this.rdbMode2.Visible = false;

                    this._lesChamps.Add(Capacite.Champ.Nom);
                    this._lesChamps.Add(Capacite.Champ.Type);
                    this._lesChamps.Add(Capacite.Champ.Genre);
                    this._lesChamps.Add(Capacite.Champ.Puissance);
                    this._lesChamps.Add(Capacite.Champ.Precision);
                    this._lesChamps.Add(Capacite.Champ.Description);

                    this._lesTris.Add(new KeyValuePair<int, bool>(Capacite.Champ.Nom, false));

                    for (int it = 0; it <= Capacite.Champ.maxId; it++)
                    {
                        this._corresIdChamps.Add(Capacite.Champ.getStr(it), it);
                    }

                    break;
                }
                case XarypApp.ModePiece.Talent:
                {
                    this._modeVue = 2;
                    this.rdbMode0.Visible = false;
                    this.rdbMode1.Visible = false;
                    this.rdbMode2.Visible = false;

                    this._lesChamps.Add(Talent.Champ.Nom);
                    this._lesChamps.Add(Talent.Champ.Description);
                    this._lesChamps.Add(Talent.Champ.Terrain);

                    this._lesTris.Add(new KeyValuePair<int, bool>(Talent.Champ.Nom, false));

                    for (int it = 0; it <= Talent.Champ.maxId; it++)
                    {
                        this._corresIdChamps.Add(Talent.Champ.getStr(it), it);
                    }

                    break;
                }
                case XarypApp.ModePiece.Objet:
                {
                    this._modeVue = 0;
                    this.rdbMode0.Visible = false;
                    this.rdbMode1.Visible = false;
                    this.rdbMode2.Visible = false;

                    this._lesChamps.Add(Objet.Champ.Nom);
                    this._lesChamps.Add(Objet.Champ.Categorie);
                    this._lesChamps.Add(Objet.Champ.Description);

                    this._lesTris.Add(new KeyValuePair<int, bool>(Objet.Champ.Nom, false));

                    for (int it = 0; it <= Objet.Champ.maxId; it++)
                    {
                        this._corresIdChamps.Add(Objet.Champ.getStr(it), it);
                    }

                    break;
                }
            }

            if (this._modeVue == 0) this.rdbMode0.Checked = true;
            if (this._modeVue == 1) this.rdbMode1.Checked = true;
            if (this._modeVue == 2) this.rdbMode2.Checked = true;
            this.majChamps();
        }

        private void initializeComponentTer()
        {
            this.pnlChamps.Visible = this._champAffiches;
            this.pnlPagination.Visible = this._pagination;
        }

        #region champs
        private List<int> _lesChamps = new List<int>();
        public List<int> Champs { set { this._lesChamps = value; this.majChamps(); } }
        private List<KeyValuePair<int, bool>> _lesTris = new List<KeyValuePair<int, bool>>();
        public List<KeyValuePair<int, bool>> Tris { set { this._lesTris = value; this.majChamps(); } }

        private List<Control> _lesControlesChamps = new List<Control>();

        private Dictionary<String, int> _corresIdChamps = new Dictionary<String, int>();

        private void majChamps()
        {
            Outils.SuspendDrawing(this.pnlChamps);

            foreach(Control it in this._lesControlesChamps)
            {
                it.Dispose();
            }
            this._lesControlesChamps.Clear();

            this.cmbChamps.Items.Clear();
            foreach(String it in this._corresIdChamps.Keys)
            {
                this.cmbChamps.Items.Add(it);
            }

            int currentX = 0;
            foreach (int itId in this._lesChamps)
            {
                int tailleChamp = 0;
                String texteChamp = "";

                switch (this._modePiece)
                {
                    case XarypApp.ModePiece.Pokemon:
                        {
                            tailleChamp = Pokemon.Champ.getTaille(itId);
                            texteChamp = Pokemon.Champ.getStr(itId);
                            break;
                        }
                    case XarypApp.ModePiece.Capacite:
                        {
                            tailleChamp = Capacite.Champ.getTaille(itId);
                            texteChamp = Capacite.Champ.getStr(itId);
                            break;
                        }
                    case XarypApp.ModePiece.Talent:
                        {
                            tailleChamp = Talent.Champ.getTaille(itId);
                            texteChamp = Talent.Champ.getStr(itId);
                            break;
                        }
                    case XarypApp.ModePiece.Objet:
                        {
                            tailleChamp = Objet.Champ.getTaille(itId);
                            texteChamp = Objet.Champ.getStr(itId);
                            break;
                        }
                }

                Label tmpLbl = new Label();
                tmpLbl.Text = texteChamp;
                tmpLbl.Left = currentX;
                tmpLbl.Top = 0;
                tmpLbl.AutoSize = false;
                tmpLbl.Height = 16;
                tmpLbl.Width = tailleChamp;
                tmpLbl.TextAlign = ContentAlignment.MiddleCenter;
                tmpLbl.Parent = this.pnlChamps;
                this._lesControlesChamps.Add(tmpLbl);

                PictureBox tmpImg;

                if (this._champModifiables)
                {
                    tmpImg = new PictureBox();
                    tmpImg.Top = 17;
                    tmpImg.Left = currentX + (tailleChamp / 2) + 4;
                    tmpImg.Image = ImagesMeta.piece_suppr;
                    tmpImg.SizeMode = PictureBoxSizeMode.StretchImage;
                    tmpImg.Height = 12;
                    tmpImg.Width = 12;
                    tmpImg.Parent = this.pnlChamps;
                    tmpImg.Cursor = Cursors.Hand;
                    tmpImg.Tag = itId;
                    tmpImg.Click += imgChampSuppr_click;
                    this._lesControlesChamps.Add(tmpImg);
                }

                tmpLbl = new Label();
                tmpLbl.Text = "";
                tmpLbl.Left = currentX + (tailleChamp / 2) - 4;
                tmpLbl.Top = 17;
                tmpLbl.AutoSize = false;
                tmpLbl.Height = 12;
                tmpLbl.Width = 8;
                tmpLbl.TextAlign = ContentAlignment.MiddleCenter;
                tmpLbl.Parent = this.pnlChamps;
                this._lesControlesChamps.Add(tmpLbl);

                tmpImg = new PictureBox();
                tmpImg.Top = 17;
                tmpImg.Left = currentX + (tailleChamp / 2) - 16;
                Bitmap tmpTri = ImagesMeta.tri_updown;
                for (int it = 0; it < this._lesTris.Count; it++)
                {
                    if (this._lesTris[it].Key == itId)
                    {
                        tmpTri = (this._lesTris[it].Value ? ImagesMeta.tri_down : ImagesMeta.tri_up);
                        tmpLbl.Text = (it + 1).ToString();
                    }
                }
                tmpImg.Image = tmpTri;
                tmpImg.SizeMode = PictureBoxSizeMode.StretchImage;
                tmpImg.Height = 12;
                tmpImg.Width = 12;
                tmpImg.Parent = this.pnlChamps;
                tmpImg.Cursor = Cursors.Hand;
                tmpImg.Tag = itId;
                tmpImg.Click += imgTri_click;
                this._lesControlesChamps.Add(tmpImg);

                currentX += tailleChamp;
                if (this.cmbChamps.Items.Contains(texteChamp))
                {
                    this.cmbChamps.Items.Remove(texteChamp);
                }
            }
            this.cmbChamps.Left = currentX;
            this.cmbChamps.Enabled = (this.cmbChamps.Items.Count != 0);
            this.cmbChamps.Visible = this._champModifiables;

            Outils.ResumeDrawing(this.pnlChamps);
        }

        private void imgTri_click(object sender, EventArgs e)
        {
            int idChamp = Int16.Parse((sender as Control).Tag.ToString());
            int idDansTris = -1;
            bool direction = false;
            for (int it = 0; it < this._lesTris.Count; it++)
            {
                if (this._lesTris[it].Key == idChamp)
                {
                    idDansTris = it;
                    direction = this._lesTris[it].Value;
                }
            }

            if (idDansTris == -1)
            {
                this._lesTris.Add(new KeyValuePair<int, bool>(idChamp, false));
            }
            else
            {
                this._lesTris.RemoveAt(idDansTris);
                if (!direction)
                {
                    this._lesTris.Insert(idDansTris, new KeyValuePair<int, bool>(idChamp, true));
                }
            }

            this.majChamps();
            this.applyTris();
            this.afficherPage(this._currentPage);
        }

        private void imgChampSuppr_click(object sender, EventArgs e)
        {
            int idChamp = Int16.Parse((sender as Control).Tag.ToString());
            this._lesChamps.Remove(idChamp);

            int idDansTris = -1;
            for (int it = 0; it < this._lesTris.Count; it++)
            {
                if (this._lesTris[it].Key == idChamp)
                {
                    idDansTris = it;
                }
            }
            if (idDansTris != -1)
            {
                this._lesTris.RemoveAt(idDansTris);
                this.applyTris();
            }

            this.majChamps();
            this.afficherPage(this._currentPage);
        }

        private void cmbChamps_SelectedIndexChanged(object sender, EventArgs e)
        {
            String nomChamp = cmbChamps.SelectedItem.ToString();
            int idChamp = -1;
            foreach (String itStr in this._corresIdChamps.Keys)
            {
                if (itStr.Equals(nomChamp))
                {
                    idChamp = this._corresIdChamps[itStr];
                    break;
                }
            }

            if (idChamp != -1)
            {
                this._lesChamps.Add(idChamp);
                this.majChamps();
                this.afficherPage(this._currentPage);
            }
        }

        private void applyTris()
        {
            switch(this._modePiece)
            {
                case XarypApp.ModePiece.Pokemon:
                {
                    Pokemon.Tri tmpTri = new Pokemon.Tri();
                    tmpTri.setTris(this._lesTris);
                    this._lesPk.Sort(tmpTri);
                    //Mettre à jour la liste d'Ids
                    this._lesIds.Clear();
                    foreach(Pokemon tmpPk in this._lesPk)
                    {
                        this._lesIds.Add(tmpPk.IdForme);
                    }
                    break;
                }
                case XarypApp.ModePiece.Capacite:
                {
                    Capacite.Tri tmpTri = new Capacite.Tri();
                    tmpTri.setTris(this._lesTris);
                    this._lesCapa.Sort(tmpTri);
                    break;
                }
                case XarypApp.ModePiece.Talent:
                {
                    Talent.Tri tmpTri = new Talent.Tri();
                    tmpTri.setTris(this._lesTris);
                    this._lesTalents.Sort(tmpTri);
                    break;
                }
                case XarypApp.ModePiece.Objet:
                {
                    Objet.Tri tmpTri = new Objet.Tri();
                    tmpTri.setTris(this._lesTris);
                    this._lesObjets.Sort(tmpTri);
                    break;
                }
            }
        }
        #endregion


        private List<Pokemon> _lesPk = new List<Pokemon>();
        private List<Capacite> _lesCapa = new List<Capacite>();
        private List<Talent> _lesTalents = new List<Talent>();
        private List<Objet> _lesObjets = new List<Objet>();
        private List<int> _lesIds;
        public void setListe(List<int> lesIds)
        {
            switch(this._modePiece)
            {
                case XarypApp.ModePiece.Pokemon: { this._lesPk = BDPkmn.OBTENIRINSTANCE().getFormesInfos(lesIds); break; }
                case XarypApp.ModePiece.Capacite: { this._lesCapa = BDPkmn.OBTENIRINSTANCE().getCapacitesInfos(lesIds); break; }
                case XarypApp.ModePiece.Talent: { this._lesTalents = BDPkmn.OBTENIRINSTANCE().getTalentsInfos(lesIds); break; }
                case XarypApp.ModePiece.Objet: { this._lesObjets = BDPkmn.OBTENIRINSTANCE().getObjetsInfos(lesIds); break; }
            }
            this._lesIds = lesIds;
            this.applyTris();
            this.afficherPage(0);
        }

        public void setDirectlyCapas(List<Capacite> lesCapas)
        {
            this._lesCapa = lesCapas;
            this.applyTris();
            this.afficherPage(0);
        }

        private int _currentPage = 0;
        private List<Control> _controlsResultats = new List<Control>();
        public void afficherPage(int numPage)
        {
            Outils.SuspendDrawing(pnlResultats);

            this._oldSeparation = "";
            this._currentPage = numPage;
            this.optimalSize();
            foreach(Control it in this._controlsResultats)
            {
                it.Dispose();
            }
            this._controlsResultats.Clear();

            int nbrDansListe = 0;
            switch (this._modePiece)
            {
                case XarypApp.ModePiece.Pokemon: { nbrDansListe = this._lesPk.Count; break; }
                case XarypApp.ModePiece.Capacite: { nbrDansListe = this._lesCapa.Count; break; }
                case XarypApp.ModePiece.Talent: { nbrDansListe = this._lesTalents.Count; break; }
                case XarypApp.ModePiece.Objet: { nbrDansListe = this._lesObjets.Count; break; }
            }

            int currentX = 0;
            int currentY = 0;

            int nbPkParPage = (this._nbLignes[this._modeVue] * this._nbParLigne[this._modeVue]);
            int pageMax = nbrDansListe / nbPkParPage + 1;
            if (nbrDansListe % nbPkParPage == 0) pageMax--;
            if (nbrDansListe == 0) pageMax = 0;

            //Gestion des boutons des pages
            int realPage = numPage + 1;
            this.btnPageA.Visible = (realPage >= 3);
            this.btnPageB.Visible = (realPage >= 2);
            this.btnPageE.Visible = (realPage <= pageMax - 2);
            this.btnPageD.Visible = (realPage <= pageMax - 1);
            this.btnPageC.Visible = (realPage != 0);

            this.btnPageA.Tag = numPage - 2;
            this.btnPageB.Tag = numPage - 1;
            this.btnPageD.Tag = numPage + 1;
            this.btnPageE.Tag = numPage + 2;
            this.btnPagePrecedente.Tag = 0;
            this.btnPageSuivante.Tag = pageMax - 1;

            this.btnPageA.Text = (realPage - 2).ToString();
            this.btnPageB.Text = (realPage - 1).ToString();
            this.btnPageC.Text = (realPage).ToString();
            this.btnPageD.Text = (realPage + 1).ToString();
            this.btnPageE.Text = (realPage + 2).ToString();

            //Afficher les détails numériques
            this.lblNbrDetails.Text = "Affichage " + (numPage * nbPkParPage + 1) + " - " + ((nbrDansListe <= (numPage + 1) * nbPkParPage) ? nbrDansListe : (numPage + 1) * nbPkParPage) + " sur " + nbrDansListe;

            for (int it = numPage * nbPkParPage; it< nbrDansListe && it< (numPage+1) * nbPkParPage; it++)
            {

                switch(this._modeVue)
                {
                    case 0:
                    {
                        switch(this._modePiece)
                        {
                            case XarypApp.ModePiece.Pokemon:
                            {
                                Pokemon itPk = this._lesPk[it];
                                cmpPokemonLigne tmpCmp = new cmpPokemonLigne();
                                tmpCmp.Pokemon = itPk;
                                tmpCmp.ListeIdSource = this._lesIds;
                                tmpCmp.setChamps(this._lesChamps);
                                tmpCmp.Left = 0;
                                tmpCmp.Top = currentY * 34;
                                tmpCmp.Parent = pnlResultats;
                                this._controlsResultats.Add(tmpCmp);
                                break;
                            }
                            case XarypApp.ModePiece.Capacite:
                            {
                                Capacite itCapa = this._lesCapa[it];
                                if (this._separations && !this._pagination)
                                {
                                    String texteSeparation = this.ajouterSeparation(itCapa);
                                    if (texteSeparation!=null && !texteSeparation.Equals(""))
                                    {
                                        Label tmpLabel = new Label();
                                        tmpLabel.Text = "";
                                        tmpLabel.Top = currentY * 26 + 20;
                                        tmpLabel.Left = 4;
                                        tmpLabel.Parent = pnlResultats;
                                        tmpLabel.AutoSize = false;
                                        tmpLabel.BackColor = Color.Black;
                                        tmpLabel.Height = 2;
                                        tmpLabel.Width = 500;
                                        this._controlsResultats.Add(tmpLabel);

                                        tmpLabel = new Label();
                                        tmpLabel.Text = texteSeparation;
                                        tmpLabel.Top = currentY * 26 + 3;
                                        tmpLabel.Left = 5;
                                        tmpLabel.Parent = pnlResultats;
                                        tmpLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                                        tmpLabel.AutoSize = true;
                                        this._controlsResultats.Add(tmpLabel);
                                        currentY++;
                                    }
                                }
                                cmpCapaciteLigne tmpCmp = new cmpCapaciteLigne();
                                tmpCmp.Capacite = itCapa;
                                tmpCmp.setChamps(this._lesChamps);
                                tmpCmp.Left = 0;
                                tmpCmp.Top = currentY * 26;
                                tmpCmp.Parent = pnlResultats;
                                this._controlsResultats.Add(tmpCmp);
                                break;
                            }
                            case XarypApp.ModePiece.Talent:
                            {
                                Talent itTalent = this._lesTalents[it];
                                cmpTalentLigne tmpCmp = new cmpTalentLigne();
                                tmpCmp.Talent = itTalent;
                                tmpCmp.setChamps(this._lesChamps);
                                tmpCmp.Left = 0;
                                tmpCmp.Top = currentY * 28;
                                tmpCmp.Parent = pnlResultats;
                                this._controlsResultats.Add(tmpCmp);
                                break;
                            }
                            case XarypApp.ModePiece.Objet:
                            {
                                Objet itObjet = this._lesObjets[it];
                                cmpObjetLigne tmpCmp = new cmpObjetLigne();
                                tmpCmp.Objet = itObjet;
                                tmpCmp.setChamps(this._lesChamps);
                                tmpCmp.Left = 0;
                                tmpCmp.Top = currentY * 30;
                                tmpCmp.Parent = pnlResultats;
                                this._controlsResultats.Add(tmpCmp);
                                break;
                            }
                        }

                        break;
                    }
                    case 1:
                    {
                        Pokemon itPk = this._lesPk[it];
                        cmpPokemonMini tmpCmp = new cmpPokemonMini();
                        tmpCmp.Pokemon = itPk;
                        tmpCmp.ListeIdSource = this._lesIds;
                        tmpCmp.Left = currentX * 222;
                        tmpCmp.Top = currentY * 47;
                        tmpCmp.Parent = pnlResultats;
                        this._controlsResultats.Add(tmpCmp);
                        break;
                    }
                    case 2:
                    {
                        switch (this._modePiece)
                        {
                            case XarypApp.ModePiece.Pokemon:
                            {
                                Pokemon itPk = this._lesPk[it];
                                cmpPokemonAff tmpCmp = new cmpPokemonAff();
                                tmpCmp.ListeIdSource = this._lesIds;
                                tmpCmp.Pokemon = itPk;
                                tmpCmp.Left = currentX * 353;
                                tmpCmp.Top = currentY * 125;
                                tmpCmp.Parent = pnlResultats;
                                this._controlsResultats.Add(tmpCmp);
                                break;
                            }
                            case XarypApp.ModePiece.Talent:
                            {
                                Talent itTalent = this._lesTalents[it];
                                cmpTalentAff tmpCmp = new cmpTalentAff();
                                tmpCmp.Talent = itTalent;
                                tmpCmp.Left = currentX * 205;
                                tmpCmp.Top = currentY * 155;
                                tmpCmp.Parent = pnlResultats;
                                this._controlsResultats.Add(tmpCmp);
                                break;
                            }
                        }
                        break;
                    }
                }

                currentX++;
                if (currentX == this._nbParLigne[this._modeVue])
                {
                    currentX = 0;
                    currentY++;
                }
            }

            Outils.ResumeDrawing(pnlResultats);
        }

        private String _oldSeparation = "";
        private String ajouterSeparation(Capacite laCapa)
        {
            String result = "";

            if (this._lesTris.Count>0)
            {
                switch(this._lesTris[0].Key)
                {
                    case Capacite.Champ.Apprentissage:
                    {
                        if (laCapa.TypeApprentissage == 1) result = "Par montée de niveau";
                        if (laCapa.TypeApprentissage == 2) result = "Par reproduction";
                        if (laCapa.TypeApprentissage == 3) result = "Par maître des capacités";
                        if (laCapa.TypeApprentissage == 4) result = "Par CS/CT";
                        if (laCapa.TypeApprentissage == 5) result = "Par une sous évolution";
                        if (laCapa.TypeApprentissage == 6) result = "Par une méthode spéciale";
                        if (laCapa.TypeApprentissage == 7) result = "Par une distribution";
                        if (laCapa.TypeApprentissage == 8) result = "Par une autre forme";
                        if (laCapa.TypeApprentissage == 9) result = "Par un jeu plus ancien";
                        if (laCapa.TypeApprentissage == 10) result = "Pendant l'évolution";
                        break;
                    }
                    case Capacite.Champ.Type:
                    {
                        result = "Type " + BDPkmn.OBTENIRINSTANCE().getNomType(laCapa.Type);
                        break;
                    }
                    case Capacite.Champ.Genre:
                    {
                        result = "Genre : " + BDPkmn.OBTENIRINSTANCE().getNomGenre(laCapa.Genre);
                        break;
                    }
                    case Capacite.Champ.Puissance:
                    {
                        result = "Puissance : " + (laCapa.Puissance > 0 ? laCapa.Puissance.ToString() : "---");
                        break;
                    }
                    case Capacite.Champ.Precision:
                    {
                        result = "Précision : " + (laCapa.Precision > 0 ? laCapa.Precision.ToString() + " %" : "---");
                        break;
                    }
                }

                if (this._oldSeparation.Equals(result)) return null;

                this._oldSeparation = result;
            }

            return result;
        }

        private int _modeVue = 2;
        public int ModeVue { set { this._modeVue = value; } }

        private List<int> _nbParLigne = new List<int>();
        private List<int> _nbLignes = new List<int>();
        public void optimalSize()
        {
            this._nbLignes.Clear();
            this._nbParLigne.Clear();

            //mode 0 : 
            switch(this._modePiece)
            {
                case XarypApp.ModePiece.Pokemon: { this._nbLignes.Add(pnlResultats.Height / 34); break; }
                case XarypApp.ModePiece.Capacite: { this._nbLignes.Add(pnlResultats.Height / 26); break; }
                case XarypApp.ModePiece.Talent: { this._nbLignes.Add(pnlResultats.Height / 28); break; }
                case XarypApp.ModePiece.Objet: { this._nbLignes.Add(pnlResultats.Height / 30); break; }
            }
            this._nbParLigne.Add(1);

            //mode 1 : 
            this._nbLignes.Add(pnlResultats.Height / 47);
            this._nbParLigne.Add(pnlResultats.Width / 222);

            //mode 2 :
            switch (this._modePiece)
            {
                case XarypApp.ModePiece.Pokemon: { this._nbLignes.Add(pnlResultats.Height / 125); break; }
                case XarypApp.ModePiece.Talent: { this._nbLignes.Add(pnlResultats.Height / 155); break; }
            }
            switch (this._modePiece)
            {
                case XarypApp.ModePiece.Pokemon: { this._nbParLigne.Add(pnlResultats.Width / 353); break; }
                case XarypApp.ModePiece.Talent: { this._nbParLigne.Add(pnlResultats.Width / 205); break; }
            }

            if (!this._pagination)
            {
                this._nbLignes.Clear();
                this._nbLignes.Add(999);
                this._nbLignes.Add(999);
                this._nbLignes.Add(999);
            }
        }

        public void listePkmns_btnPagesClick(Object sender, EventArgs e)
        {
            Control tmpCtl = sender as Control;
            int numPage = Int16.Parse(tmpCtl.Tag.ToString());
            this.afficherPage(numPage);
        }

        public void listePkmns_rdbModesClick(Object sender, EventArgs e)
        {
            Control tmpCtl = sender as Control;
            int mode = Int16.Parse(tmpCtl.Tag.ToString());
            if (mode != this._modeVue)
            {
                this._modeVue = mode;
                String option = XarypApp.getApp().configurationGet("core.saveselectedmodeaffpk");
                if ("oui".Equals(option))
                {
                    XarypApp.getApp().configurationSet("core.selectedmodeaffpk", mode);
                }
            }
            this.afficherPage(0);
        }

        private void pnlResultats_MouseHover(object sender, EventArgs e)
        {
            pnlResultats.Focus();
        }
    }
}
