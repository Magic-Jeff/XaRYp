using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Xaryp.Interfaces;

namespace Xaryp.Classes
{
    public class XarypApp
    {
        public int version = 2130;
        public String nomVersion = "Team Search";
        public bool canReadConf = false;
        public bool canWriteConf = false;
        public bool canConnectBdd = false;
        public bool canConnectTiers = false;
        public bool canGoWww = false;
        public bool canListenHttp = false;
        //private ThreadHttp _threadHttp = null;
        private ThreadMAJ _threadMAJ = null;
        public frmPrincipale fenetre = null;
        public Color couleurHover = SystemColors.Highlight;
        public Color couleurSel = Color.LimeGreen;

        #region Jeu sélectionné

        private int _selectedSerieJeu = 0;
        public int SelectedSerieJeu { get { return _selectedSerieJeu; } }

        private int _selectedGeneration = 0;
        public int SelectedGeneration { get { return _selectedGeneration; } }

        private Jeu _selectedJeu = null;
        public Jeu SelectedJeu
        {
            get { return _selectedJeu; }
            set
            {
                if (value != null && (this._selectedJeu == null || value != this._selectedJeu))
                {
                    if (this.validateEquipeJeu(value))
                    {
                        //Attribuer le nouveau jeu
                        this._selectedJeu = value;

                        //Attribuer la nouvelle série de jeu
                        this._selectedSerieJeu = value.idSerie;

                        //Attribuer la nouvelle génération de jeu
                        this._selectedGeneration = value.idGeneration;

                        //Informer la base du changement
                        BDPkmn.OBTENIRINSTANCE().gameChanged();

                        //Informer la fenetre du changement
                        if (this.fenetre != null) fenetre.changerJeu();

                        //Modifier dans la conf
                        if ("oui".Equals(this.configurationGet("core.saveselectedgame"))) this.configurationSet("core.selectedgame", value.id);
                    }
                }
            }
        }

        public int DefaultJeu { get { return 32; } }

        #endregion

        public void initialiser()
        {
            //Affichage du splashscreen
            frmSplashScreen tmpSplash = new frmSplashScreen();
            tmpSplash.Show();
            tmpSplash.setAvancement(0);

            //Affichage de la version
            tmpSplash.setInfo("Initialisation...");
            tmpSplash.setVersion(this.version, this.nomVersion);
            tmpSplash.setAvancement(5);

            //Vérification des droits
            tmpSplash.setInfo("Vérification des droits...");
            tmpSplash.setAvancement(10);

            //Droits d'accéder au fichier de conf
            this.canReadConf = this.configurationInitialise();
            if (this.canReadConf)
            {
                tmpSplash.setInfo("Chargement de la Configuration... ok");
            }
            else
            {
                tmpSplash.setInfo("Chargement de la Configuration... erreur");
            }
            tmpSplash.setAvancement(15);

            //Droit de modifier le fichier de conf
            this.canWriteConf = this.configurationSave();
            if (this.canWriteConf)
            {
                tmpSplash.setInfo("Modifier la Configuration... ok");
            }
            else
            {
                tmpSplash.setInfo("Modifier la Configuration... erreur");
            }
            tmpSplash.setAvancement(20);

            //Droit d'accéder aux bases
            this.canConnectBdd = (BDPkmn.OBTENIRINSTANCE()!=null);
            if (this.canConnectBdd)
            {
                tmpSplash.setInfo("Accéder à la base... v" + Outils.intVersionToStr(BDPkmn.OBTENIRINSTANCE().getBDDVersion()));
            }
            else
            {
                tmpSplash.setInfo("Accéder à la base... erreur");
            }

            this.canConnectTiers = (BDTiers.OBTENIRINSTANCE() != null);
            if (this.canConnectTiers)
            {
                tmpSplash.setInfo("Accéder aux tiers... v" + Outils.intVersionToStr(BDTiers.OBTENIRINSTANCE().getBDDVersion()));
            }
            else
            {
                tmpSplash.setInfo("Accéder aux tiers... erreur");
            }
            tmpSplash.setAvancement(25);

            //Droit d'aller sur internet
            this.canGoWww = !Outils.obtenirDocUrl(ThreadMAJ.getURLMaj() + ThreadMAJ.getURLMajFile()).Equals("");
            if (this.canGoWww)
            {
                tmpSplash.setInfo("Accéder à internet... ok");
            }
            else
            {
                tmpSplash.setInfo("Accéder à internet... erreur");
            }
            tmpSplash.setAvancement(30);

            //Sélectionner le jeu
            if ("oui".Equals(this.configurationGet("core.saveselectedgame")))
            {
                int tmpId = this.DefaultJeu;
                if ("oui".Equals(this.configurationGet("core.saveselectedgame")) && this.configurationGet("core.selectedgame") != null) tmpId = Int32.Parse(this.configurationGet("core.selectedgame"));
                Jeu tmpJeu = Jeu.getById(tmpId);
                if (tmpJeu == null) tmpJeu = Jeu.getById(this.DefaultJeu);
                this.SelectedJeu = tmpJeu;
            }
            else
            {
                this.SelectedJeu = Jeu.getById(this.DefaultJeu);
            }
            tmpSplash.setInfo("Jeu sélectionné : " + this.SelectedJeu.nom);
            tmpSplash.setAvancement(40);

            //Initialiser les STEMS
            tmpSplash.setInfo("Initialisation des stem");
            Outils.initialiseStem();
            tmpSplash.setAvancement(45);

            //Droit de lancer le module http
            //this._threadHttp = new ThreadHttp();
            //this._threadHttp.start();
            //tmpSplash.setInfo("Module Http...");
            //tmpSplash.setAvancement(40);

            //Lancer le module MAJ
            if (this.canGoWww && this.canWriteConf)
            {
                this._threadMAJ = new ThreadMAJ();
                this._threadMAJ.start();
            }

            //Charger les modules
            String basePath = Outils.getExecutablePath();
            foreach (String itDLL in Directory.GetFiles(basePath, "XaRYpModule*.dll"))
            {
                try
                {
                    if (File.Exists(itDLL + ".new.tmp"))
                    {
                        File.Delete(itDLL + ".new.tmp");
                    }
                    if (File.Exists(itDLL + ".new"))
                    {
                        File.Delete(itDLL);
                        File.Copy(itDLL + ".new", itDLL);
                        File.Delete(itDLL + ".new");
                    }
                    if (File.Exists(itDLL + ".del"))
                    {
                        File.Delete(itDLL);
                        File.Delete(itDLL + ".del");
                    }
                    else
                    {
                        Assembly tmpAssembly = Assembly.LoadFile(itDLL);
                        foreach (Type itType in tmpAssembly.GetTypes())
                        {
                            //if (itType is intModule)
                            {
                                intModule tmpModule = null;
                                try
                                {
                                    tmpModule = Activator.CreateInstance(itType) as intModule;
                                }
                                catch (Exception ex)
                                {
                                    //MessageBox.Show("try 2" + ex.Message);
                                    if (ex != null) continue;
                                }
                                if (tmpModule != null)
                                {
                                    this._sesModules.Add(tmpModule);
                                    this._pathModules.Add(tmpModule.getNom(), itDLL);
                                    tmpSplash.setInfo("Module " + tmpModule.getNom() + " chargé !");
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    //MessageBox.Show("try 1" + ex.Message);
                    if (ex != null) continue;
                }
            }
            tmpSplash.setAvancement(90);

            //Initialiser l'équipe de base
            tmpSplash.setInfo("Editeur d'équipe...");
            this._sonEquipe = new Equipe();
            this._sonEquipe.IdSerie = this.SelectedSerieJeu;
            this._sonEquipe.SoftChange += equipe_Change;
            tmpSplash.setAvancement(95);

            //Fin !
            tmpSplash.setInfo("Lancement de Xaryp !");
            tmpSplash.setAvancement(100);

            //Enlever le splashscreen
            tmpSplash.Hide();
            tmpSplash.Dispose();
        }

        public void fermeture()
        {
            //this._threadHttp.stop();
            if (this._threadMAJ != null) this._threadMAJ.stop();
            if (this.canWriteConf) this.configurationSave();
        }

        #region Singleton

            private static XarypApp currentApp = null;

            public static XarypApp getApp()
            {
                if (XarypApp.currentApp == null)
                {
                    XarypApp.currentApp = new XarypApp();
                }
                return XarypApp.currentApp;
            }

            private XarypApp() { }

        #endregion

        #region Fichier de Configuration

            private Dictionary<String, String> _sesConfigs;



        private bool configurationInitialise()
            {
                bool result = false;

                this._sesConfigs = new Dictionary<string, string>();

                if (File.Exists(Outils.getExecutablePath() + "\\Config.txt"))
                {
                    result = true;
                    foreach (String itLine in File.ReadAllLines(Outils.getExecutablePath() + "\\Config.txt"))
                    {
                        String[] morceaux = itLine.Split('=');
                        if (morceaux.Length > 1) this._sesConfigs.Add(morceaux[0], morceaux[1]);
                    }
                }

                return result;
            }

            public void configurationSet(String identifiant, Object valeur)
            {
                if (identifiant != null && valeur != null) this._sesConfigs[identifiant] = valeur.ToString();
            }

            public String configurationGet(String identifiant)
            {
                if (this._sesConfigs.ContainsKey(identifiant)) return this._sesConfigs[identifiant];
                return null;
            }

            public bool configurationSave()
            {
                bool result = false;

                try
                {
                    File.Delete(Outils.getExecutablePath() + "\\Config.txt");

                    foreach (String identifiant in this._sesConfigs.Keys)
                    {
                        File.AppendAllText(Outils.getExecutablePath() + "\\Config.txt", identifiant + "=" + this._sesConfigs[identifiant] + "\r\n");
                    }
                    result = true;
                }
                finally
                {

                }

                return result;
            }

        #endregion

        #region modules

        private List<intModule> _sesModules = new List<intModule>();
        public List<intModule> getModules() { return this._sesModules; }
        public intModule getModuleByName(String leNom)
        {
            foreach(intModule itModule in this.getModules()) { if (itModule.getNom() == leNom) return itModule; }
            return null;
        }
        private Dictionary<String, String> _pathModules = new Dictionary<string, string>();
        public String getPathModule(String unNom) { return this._pathModules[unNom]; }

        #endregion

        #region pieces

        public class ModePiece
        {
            public const int Pokemon = 1;
            public const int Capacite = 2;
            public const int Objet = 3;
            public const int Talent = 4;
        }

        public List<intPiece> getPieces(int mode)
        {
            List<intPiece> result = new List<intPiece>();

            switch (mode)
            {
                case ModePiece.Pokemon:
                {
                    result.Add(new Xaryp.Composants.Pieces.pcAllNom(ModePiece.Pokemon));//001
                    result.Add(new Xaryp.Composants.Pieces.pcPkNumero());//101
                    result.Add(new Xaryp.Composants.Pieces.pcPkGeneration());//102
                    result.Add(new Xaryp.Composants.Pieces.pcPkGroupeOeuf());//103
                    result.Add(new Xaryp.Composants.Pieces.pcPkEvolution());//104
                    result.Add(new Xaryp.Composants.Pieces.pcPkCouleur());//105
                    result.Add(new Xaryp.Composants.Pieces.pcAllType(ModePiece.Pokemon));//002
                    result.Add(new Xaryp.Composants.Pieces.pcPkResistance());//106
                    result.Add(new Xaryp.Composants.Pieces.pcPkTalent());//107
                    result.Add(new Xaryp.Composants.Pieces.pcPkCapacite());//108
                    result.Add(new Xaryp.Composants.Pieces.pcPkCapaRecherche());//109
                    result.Add(new Xaryp.Composants.Pieces.pcPkBS());//110
                    result.Add(new Xaryp.Composants.Pieces.pcPkEV());//111
                    result.Add(new Xaryp.Composants.Pieces.pcPkPresence());//112
                    result.Add(new Xaryp.Composants.Pieces.pcPkLocalisation());//113
                    result.Add(new Xaryp.Composants.Pieces.pcPkMethodeApparition());//114
                    result.Add(new Xaryp.Composants.Pieces.pcPkPorteObjet());//115
                    result.Add(new Xaryp.Composants.Pieces.pcPkTier());//116
                    break;
                }
                case ModePiece.Capacite:
                {
                    result.Add(new Xaryp.Composants.Pieces.pcAllNom(ModePiece.Capacite));//001
                    result.Add(new Xaryp.Composants.Pieces.pcAllCategorie(ModePiece.Capacite));//003
                    result.Add(new Xaryp.Composants.Pieces.pcAllType(ModePiece.Capacite));//002
                    result.Add(new Xaryp.Composants.Pieces.pcCapaGenre());//201
                    result.Add(new Xaryp.Composants.Pieces.pcCapaEffet());//202
                    result.Add(new Xaryp.Composants.Pieces.pcCapaPuissance());//203
                    result.Add(new Xaryp.Composants.Pieces.pcCapaPrecision());//204
                    result.Add(new Xaryp.Composants.Pieces.pcCapaEffetPrecision());//205
                    result.Add(new Xaryp.Composants.Pieces.pcCapaPP());//206
                    result.Add(new Xaryp.Composants.Pieces.pcCapaPriorite());//207
                    break;
                }
                case ModePiece.Talent:
                {
                    result.Add(new Xaryp.Composants.Pieces.pcAllNom(ModePiece.Talent));//001
                    result.Add(new Xaryp.Composants.Pieces.pcTalentTerrain());//301
                    result.Add(new Xaryp.Composants.Pieces.pcTalentResistance());//302
                    break;
                }
                case ModePiece.Objet:
                {
                    result.Add(new Xaryp.Composants.Pieces.pcAllNom(ModePiece.Objet));//001
                        result.Add(new Xaryp.Composants.Pieces.pcAllCategorie(ModePiece.Objet));//003
                        result.Add(new Xaryp.Composants.Pieces.pcObjPorte());//401
                        break;
                }
            }

            //Ajout des pieces venant des modules
            foreach (intModule itModule in this.getModules())
            {
                List<intPiece> lesPieces = itModule.getNewPieces(mode);
                result.AddRange(lesPieces.ToArray());
            }

            return result;
        }

        #endregion

        #region Equipe ouverte

        private Equipe _sonEquipe = null;

        private bool _equipeVierge = true;
        public bool EquipeVierge { get { return this._equipeVierge; } set { this._equipeVierge = value; } }

        private String _equipeNom = "";
        public String EquipeNom { get { return this._equipeNom; } set { this._equipeNom = value; } }
        private bool _equipeModifiee = false;

        public Equipe equipeOuverte { get { return this._sonEquipe; } }

        private void equipe_Change(object sender, EventArgs e)
        {
            this._equipeVierge = false;
            this._equipeModifiee = true;

            this.actualiserNomFenetre();
        }

        private void actualiserNomFenetre()
        {
            String nomFenetre = "Xaryp";

            if (!this._equipeVierge)
            {
                nomFenetre += " - " + this._equipeNom;
                if ("".Equals(this._equipeNom)) nomFenetre += "(Sans titre)";
                if (this._equipeModifiee) nomFenetre += "*";
            }

            this.fenetre.Text = nomFenetre;
        }

        private bool validateEquipeJeu(Jeu nouveauJeu)
        {
            bool result = false;

            if (this._equipeVierge)
            {
                if (this._sonEquipe != null) this._sonEquipe.IdSerie = nouveauJeu.idSerie;
                return true;
            }


            if (this._sonEquipe.IdSerie == nouveauJeu.idSerie) return true;

            if (this._equipeModifiee)
            {
                DialogResult resultatBox = MessageBox.Show("L'équipe actuellement en cours de création n'a pas été enregistrée, voulez-vous l'enregistrer ?", "Changement de jeu de référence", MessageBoxButtons.YesNoCancel,MessageBoxIcon.Warning);
                if (resultatBox == DialogResult.Yes) saveTeamToFile(); //lancer l'enregistrement de l'équipe
                if (resultatBox == DialogResult.Cancel) return false;
            }

            if (this._sonEquipe.IdSerie > nouveauJeu.idSerie)
            {
                DialogResult resultatBox = MessageBox.Show("L'équipe actuellement en cours de création va être réinitialisée, continuer ?", "Changement de jeu de référence", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                if (resultatBox == DialogResult.OK)
                {
                    this._sonEquipe.reinitialiser();
                    this._equipeVierge = true;
                    this._equipeNom = "";
                    this._equipeModifiee = false;
                    this._sonEquipe.IdSerie = nouveauJeu.idSerie;
                    this.actualiserNomFenetre();
                    return true;
                }
            }
            else
            {
                DialogResult resultatBox = MessageBox.Show("Voulez-vous convertir l'équipe actuellement en cours de création pour le nouveau jeu ?", "Changement de jeu de référence", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
                if (resultatBox == DialogResult.No)
                {
                    this._sonEquipe.reinitialiser();
                    this._equipeVierge = true;
                    this._equipeNom = "";
                    this._equipeModifiee = false;
                    this._sonEquipe.IdSerie = nouveauJeu.idSerie;
                    this.actualiserNomFenetre();
                    return true;
                }
                if (resultatBox == DialogResult.Yes)
                {
                    this._sonEquipe.IdSerie = nouveauJeu.idSerie;
                    return true;
                }
            }

            return result;
        }

        public void saveTeamToClipboard()
        {
            if (!this._equipeVierge)
            {
                List<String> lesDatas = this.equipeOuverte.toStringSD();
                String textePP = String.Join("\r\n",lesDatas.ToArray());
                if (textePP.Length > 0) Clipboard.SetText(textePP);
            }
        }

        public void saveTeamToFile()
        {
            if (!this._equipeVierge)
            {
                //Choisis le fichier
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                String folder = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
                if (this.configurationGet("core.savelastfolder") != null && this.configurationGet("core.savelastfolder").Equals("oui"))
                {
                    String newFolder = this.configurationGet("core.lastfolder");
                    if (Directory.Exists(newFolder)) folder = newFolder;
                }
                saveFileDialog.InitialDirectory = folder;
                saveFileDialog.Filter = "Fichier Equipe XaRYp|*.ery|Fichier texte pour Showdown|*.txt";
                if (saveFileDialog.ShowDialog(this.fenetre) == DialogResult.OK)
                {
                    bool isFormatSD = false;

                    //On sauvegarde
                    string FileName = saveFileDialog.FileName;
                    this.configurationSet("core.lastfolder", Path.GetDirectoryName(FileName));
                    String extension = System.IO.Path.GetExtension(FileName);
                    isFormatSD = (".txt".Equals(extension));

                    List<String> lesDatas = null;
                    if (isFormatSD)
                    {
                        lesDatas = this.equipeOuverte.toStringSD();
                    }
                    else
                    {
                        lesDatas = this.equipeOuverte.toStringsRY2();
                    }

                    System.IO.File.WriteAllLines(FileName, lesDatas.ToArray());

                    this._equipeModifiee = false;
                    this._equipeNom = Path.GetFileNameWithoutExtension(FileName);
                    this.actualiserNomFenetre();
                }
            }
        }

        public void loadTeamFromClipboard()
        {
            //Demande d'enregistrement de l'équipe
            if (this._equipeModifiee)
            {
                DialogResult resultatBox = MessageBox.Show("L'équipe actuellement en cours de création n'a pas été enregistrée, voulez-vous l'enregistrer ?", "Chargement d'une équipe depuis le Presse-Papier", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
                if (resultatBox == DialogResult.Yes) saveTeamToFile(); //lancer l'enregistrement de l'équipe
                if (resultatBox == DialogResult.No)
                {
                    this.equipeOuverte.reinitialiser();
                    this._equipeVierge = true;
                    this._equipeModifiee = false;
                }
                if (resultatBox == DialogResult.Cancel) return;
            }

            //Vérifier la série de jeu en cours
            if (this.SelectedSerieJeu != 18)
            {
                DialogResult resultatBox = MessageBox.Show("Le chargement d'une équipe depuis le Presse-Papier impose d'avoir Epée ou Bouclier en jeu sélectionné, continuer le chargement va changer le jeu sélectionné.", "Chargement d'une équipe depuis le Presse-Papier", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                if (resultatBox == DialogResult.Cancel) return;
                this.SelectedJeu = BDPkmn.OBTENIRINSTANCE().getJeu(32);
            }

            //Charger depuis le presse-papier
            List<String> lesDatas = new List<string>();
            if (Clipboard.ContainsText())
            {
                String dataPP = Clipboard.GetText();
                lesDatas.AddRange(dataPP.Replace("\r\n", "\n").Split('\n'));
                this.equipeOuverte.fromStringSD(lesDatas);
            }

            this._equipeModifiee = false;
            this.actualiserNomFenetre();
        }

        public void loadTeamFromFile()
        {
            this.loadTeamFromFile("");
        }
        public void loadTeamFromFile(String filePath)
        {
            //Demande d'enregistrement de l'équipe
            if (this._equipeModifiee)
            {
                DialogResult resultatBox = MessageBox.Show("L'équipe actuellement en cours de création n'a pas été enregistrée, voulez-vous l'enregistrer ?", "Chargement d'une équipe depuis un fichier", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
                if (resultatBox == DialogResult.Yes) saveTeamToFile(); //lancer l'enregistrement de l'équipe
                if (resultatBox == DialogResult.Cancel) return;
            }

            //Choisis le fichier
            String fileName = "";
            if ("".Equals(filePath))
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                String folder = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
                if (this.configurationGet("core.savelastfolder") != null && this.configurationGet("core.savelastfolder").Equals("oui"))
                {
                    String newFolder = this.configurationGet("core.lastfolder");
                    if (Directory.Exists(newFolder)) folder = newFolder;
                }
                openFileDialog.InitialDirectory = folder;
                openFileDialog.Filter = "Fichier Equipe XaRYp|*.ery|Fichier texte pour Showdown|*.txt";
                if (openFileDialog.ShowDialog(this.fenetre) == DialogResult.OK)
                {
                    fileName = openFileDialog.FileName;
                    this.configurationSet("core.lastfolder", Path.GetDirectoryName(fileName));
                }
            }
            else
            {
                fileName = filePath;
            }

            if (!"".Equals(fileName) && System.IO.File.Exists(fileName))
            {
                String extension = System.IO.Path.GetExtension(fileName);
                if (".ery".Equals(extension) || ".txt".Equals(extension))
                {
                    //Lire le fichier
                    string[] lines = System.IO.File.ReadAllLines(fileName);
                    List<String> lesDatas = new List<string>();
                    lesDatas.AddRange(lines);

                    //Déterminer s'il s'agit d'un format SD ou non
                    if (".txt".Equals(extension))
                    {
                        this.equipeOuverte.fromStringSD(lesDatas, true);
                    }
                    else
                    {
                        this.equipeOuverte.fromStringRY(lesDatas);
                    }

                    this._equipeModifiee = false;
                    this._equipeNom = Path.GetFileNameWithoutExtension(fileName);
                    this.actualiserNomFenetre();
                }
            }
        }

        #endregion
    }
}
