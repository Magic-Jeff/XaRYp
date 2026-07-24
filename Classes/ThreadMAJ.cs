using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using Xaryp.Interfaces;

namespace Xaryp.Classes
{
    class ThreadMAJ
    {
        private Thread _sonThread;
        private bool _silencieux;
        private bool _downloading;
        private String _adresseServeurMAJ;
        private String _basePath;
        public static bool enService = false;

        public ThreadMAJ()
        {
            this._sonThread = new Thread(run);
            this._sonThread.SetApartmentState(ApartmentState.STA);
            this._adresseServeurMAJ = XarypApp.getApp().configurationGet("core.urlmaj");
            if (this._adresseServeurMAJ == null) this._adresseServeurMAJ = ThreadMAJ.getURLMaj();
            if (!this._adresseServeurMAJ.EndsWith("/")) this._adresseServeurMAJ += "/";
            this._downloading = false;
            this._silencieux = false;

            String executablePath = Application.ExecutablePath.Replace('/', '\\');
            this._basePath = Outils.getExecutablePath();

            //Nettoyage des fichiers temporaires
            if (File.Exists(this._basePath + "Xaryp.tmp")) File.Delete(this._basePath + "Xaryp.tmp");
            if (File.Exists(this._basePath + "Xaryp.new")) File.Delete(this._basePath + "Xaryp.new");
            if (File.Exists(this._basePath + "Xaryp.tmp2")) File.Delete(this._basePath + "Xaryp.tmp2");
            if (File.Exists(this._basePath + "Tiers.tmp")) File.Delete(this._basePath + "Tiers.tmp");

        }

        public static String getURLMaj()
        {
            return "http://res.xn--pokdex-dva.fr/majs/";
        }

        public static String getURLMajFile()
        {
            return "VersionsLite.xml";
        }
        private void run()
        {
            ThreadMAJ.enService = true;
            Boolean itsOk = false;
            int letsVerif = 20;
            while (!itsOk)
            {
                try
                {
                    if (letsVerif == 0)
                    {
                        letsVerif = 3600;
                        int versionBDD = BDPkmn.OBTENIRINSTANCE().getBDDVersion();
                        int versionTiers = BDTiers.OBTENIRINSTANCE().getBDDVersion();
                        //On va chercher le xml de versions sur le serveur
                        #if DEBUG
                            String html = Outils.obtenirDocUrl(this._adresseServeurMAJ + ThreadMAJ.getURLMajFile());
                        #else
                            String html = Outils.obtenirDocUrl(this._adresseServeurMAJ + ThreadMAJ.getURLMajFile());
                            //String html = Outils.obtenirDocUrl(this._adresseServeurMAJ + "VersionsLite.php");
                        #endif
                        //Si le fichier ressemble au format attendu
                        if (html.Contains("<XaRYp>"))
                        {
                            //On extrait la version de l'appli
                            html = html.Substring(html.IndexOf("<Appli>") + 7);
                            int versionCore = int.Parse(html.Substring(0, html.IndexOf("</Appli>")));
                            //On extrait la version de la base totale
                            html = html.Substring(html.IndexOf("<XBDD>") + 6);
                            int versionXBDD = int.Parse(html.Substring(0, html.IndexOf("</XBDD>")));
                            //On extrait la version de la base partielle
                            html = html.Substring(html.IndexOf("<TBDD>") + 6);
                            int versionTBDD = int.Parse(html.Substring(0, html.IndexOf("</TBDD>")));

                            if (versionTBDD > versionTiers)
                            {
                                //On copie le fichier
                                this._downloading = true;
                                if (!this._silencieux)
                                {
                                }
                                Outils.obtenirFichierUrl(this._adresseServeurMAJ + "Tiers.sqlite", this._basePath + "\\Tiers.tmp");
                                this._downloading = false;
                                BDTiers.SETUTILISABLE(false);
                                if (File.Exists(this._basePath + "\\Tiers.sqlite")) File.Delete(this._basePath + "\\Tiers.sqlite");
                                File.Move(this._basePath + "\\Tiers.tmp", this._basePath + "\\Tiers.sqlite");
                                BDTiers.SETUTILISABLE(true);
                                //On notifie que la mise à jour est prête
                                if (!this._silencieux)
                                {
                                    XarypApp.getApp().fenetre.Invoke(new frmPrincipale.threadAddChangelogForm(XarypApp.getApp().fenetre.addChangelogForm), new Object[] { "La base de données des Tiers vient d'être mise à jour", this._adresseServeurMAJ + "Changelog.php#TBDD" });
                                }
                                itsOk = false;
                            }
                            if (versionXBDD > versionBDD)
                            {
                                //On copie le fichier
                                this._downloading = true;
                                if (!this._silencieux)
                                {
                                }
                                Outils.obtenirFichierUrl(this._adresseServeurMAJ + "XaRYp.sqlite", this._basePath + "\\XaRYp.tmp2");
                                this._downloading = false;
                                BDPkmn.SETUTILISABLE(false);
                                File.Delete(this._basePath + "\\XaRYp.sqlite");
                                File.Move(this._basePath + "\\XaRYp.tmp2", this._basePath + "\\XaRYp.sqlite");
                                BDPkmn.SETUTILISABLE(true);
                                //On notifie que la mise à jour est prête
                                if (!this._silencieux)
                                {
                                    XarypApp.getApp().fenetre.Invoke(new frmPrincipale.threadAddChangelogForm(XarypApp.getApp().fenetre.addChangelogForm), new Object[] { "La base de données vient d'être mise à jour", this._adresseServeurMAJ + "Changelog.php#XBDD" });
                                }
                                itsOk = false;
                            }
                            if (versionCore > XarypApp.getApp().version)
                            {
                                //On copie le fichier
                                this._downloading = true;
                                if (!this._silencieux)
                                {
                                }
                                Outils.obtenirFichierUrl(this._adresseServeurMAJ + "Xaryp.exe", this._basePath + "\\Xaryp.tmp");
                                this._downloading = false;
                                if (File.Exists(this._basePath + "\\Xaryp.new"))
                                {
                                    File.Delete(this._basePath + "\\Xaryp.new");
                                }
                                File.Move(this._basePath + "\\Xaryp.tmp", this._basePath + "\\Xaryp.new");
                                //On notifie que la mise à jour est prête
                                if (!this._silencieux)
                                {
                                    XarypApp.getApp().fenetre.Invoke(new frmPrincipale.threadAddChangelogForm(XarypApp.getApp().fenetre.addChangelogForm), new Object[] { "L'application sera mise à jour au prochain démarrage de XaRYp", this._adresseServeurMAJ + "Changelog.php#Appli" });
                                }
                                itsOk = false;
                            }
                        }
                        else
                        {
                            //Signaler l'erreur
                        }


                        //Tenter de mettre à jour les modules
                        foreach (intModule itModule in XarypApp.getApp().getModules())
                        {
                            //Extraire du module le xml de version
                            String urlXml = itModule.getMAJXml();
                            if (!urlXml.Equals(""))
                            {
                                //Vérifier qu'il n'y a pas déjà un *.new
                                String pathNewDLL = XarypApp.getApp().getPathModule(itModule.getNom()) + ".new";
                                if (!File.Exists(pathNewDLL))
                                {
                                    //On va chercher le xml de versions sur le serveur
                                    html = Outils.obtenirDocUrl(urlXml);

                                    //Si le fichier ressemble au format attendu
                                    if (html.Contains("<XaRYp>"))
                                    {
                                        //On extrait la version du module
                                        html = html.Substring(html.IndexOf("<Module>") + 8);
                                        int versionModule = int.Parse(html.Substring(0, html.IndexOf("</Module>")));

                                        if (versionModule > itModule.getVersion())
                                        {
                                            //On copie le fichier
                                            this._downloading = true;
                                            if (!this._silencieux)
                                            {
                                            }
                                            Outils.obtenirFichierUrl(itModule.getMAJDll(), pathNewDLL + ".tmp");
                                            this._downloading = false;
                                            if (File.Exists(pathNewDLL))
                                            {
                                                File.Delete(pathNewDLL);
                                            }
                                            File.Move(pathNewDLL + ".tmp", pathNewDLL);
                                            //On notifie que la mise à jour est prête
                                            if (!this._silencieux)
                                            {
                                                XarypApp.getApp().fenetre.Invoke(new frmPrincipale.threadAddChangelogForm(XarypApp.getApp().fenetre.addChangelogForm), new Object[] { "Le module " + itModule.getNom() + " sera mis à jour au prochain démarrage de XaRYp", itModule.getMAJChangelog() });
                                            }
                                            itsOk = false;
                                        }
                                    }
                                }
                            }
                        }

                    }
                    if (!this._silencieux)
                    {
                        Thread.Sleep(1000);
                        letsVerif--;
                    }
                    else
                    {
                        itsOk = true;
                    }
                }
                catch (Exception ex)
                {
                    this._downloading = false;
                    if (!this._silencieux && ex != null)
                    {
                        //Signaler l'erreur
                    }
                    BDTiers.SETUTILISABLE(true);
                    BDPkmn.SETUTILISABLE(true);
                    itsOk = true;
                }
            }
            ThreadMAJ.enService = false;
        }

        public void start()
        {
            this._sonThread.Start();
        }

        public void stop()
        {
            if (this._downloading)
            {
                this._silencieux = true;
            }
            else
            {
                this._sonThread.Interrupt();
                this._sonThread.Abort();
            }
        }

    }
}
