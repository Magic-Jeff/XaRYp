using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Xaryp.Classes
{
    class ThreadHttp
    {
        private Thread _sonThread;
        private HttpListener _sonListener;
        public static bool enService = false;

        public ThreadHttp()
        {
            this._sonThread = new Thread(run);
        }

        private void run()
        {
            try
            {
                while (true)
                {
                    if (!HttpListener.IsSupported)
                    {
                        Console.WriteLine("Windows XP SP2 or Server 2003 is required to use the HttpListener class.");
                        return;
                    }

                    // Create a listener.
                    this._sonListener = new HttpListener();
                    // Add the prefixes. 
                    this._sonListener.Prefixes.Add("http://localhost:810/");
                    this._sonListener.Start();
                    Console.WriteLine("Listening...");
                    ThreadHttp.enService = true;
                    // Note: The GetContext method blocks while waiting for a request. 
                    HttpListenerContext context = this._sonListener.GetContext();
                    HttpListenerRequest request = context.Request;
                    // Obtain a response object.
                    HttpListenerResponse response = context.Response;
                    // Construct a response. 
                    response.AddHeader("Access-Control-Allow-Origin", "*");

                    //Séparation des mots
                    string question = request.QueryString.Get("message");
                    question = question.Replace("°", "° ");
                    question = question.Replace("  ", " ");
                    string[] motsTmp = question.Split(' ');
                    List<String> mots = new List<String>();
                    string tmpMot = "";
                    foreach (string itMot in motsTmp)
                    {
                        string itMotTraite = itMot.ToLower();

                        if (tmpMot.Equals(""))
                        {
                            if (itMotTraite.StartsWith("\"") && !itMotTraite.EndsWith("\""))
                            {
                                tmpMot = itMotTraite.Replace("\"", "");
                            }
                            else
                            {
                                mots.Add(itMotTraite);
                            }
                        }
                        else
                        {
                            if (itMotTraite.EndsWith("\""))
                            {
                                tmpMot = tmpMot + " " + itMotTraite.Replace("\"", "");
                                mots.Add(tmpMot);
                            }
                            else
                            {
                                tmpMot = tmpMot + " " + itMotTraite;
                            }
                        }
                    }

                    //Set des temoins
                    List<String> listeMotsPokemon = new List<String>(new string[] { "pokémon", "pokemon", "pkmn", "pkm", "pk" });
                    List<String> listeMotsNumero = new List<String>(new string[] { "numéro", "numero", "num", "n°" });
                    List<String> listeMotsCapacite = new List<String>(new string[] { "capacité", "capacite", "capa", "attaque" });
                    List<String> listeMotsTalent = new List<String>(new string[] { "talent", "tlt" });
                    List<String> listeMotsApprend = new List<String>(new string[] { "apprend", "app", "apprends", "apprendre" });
                    List<String> listeMotsObjet = new List<String>(new string[] { "objet", "item", "obj" });
                    List<String> listeMotsTous = new List<String>(new string[] { "tous", "ts" });
                    List<String> listeMotsEquipe = new List<String>(new string[] { "équipe", "equipe", "team" });
                    List<String> listeMotsLoca = new List<String>(new string[] { "où", "localisation", "localisations", "localisé" });
                    bool motPokemon = false;
                    bool motApprend = false;
                    bool motTous = false;
                    bool motEquipe = false;
                    bool motLocalisation = false;
                    int numero = 0;
                    string nomPokemon = "";
                    string nomCapacite = "";
                    string nomTalent = "";
                    string nomObjet = "";

                    for (int itMot = 0; itMot < mots.Count; itMot++)
                    {
                        string mot = mots[itMot];
                        if (listeMotsPokemon.Contains(mot))
                        {
                            motPokemon = true;
                            try
                            {
                                nomPokemon = mots[itMot + 1];
                            }
                            catch (Exception ex) { if (ex == null) continue; };
                        }
                        if (listeMotsTous.Contains(mot)) motTous = true;
                        if (listeMotsApprend.Contains(mot)) motApprend = true;
                        if (listeMotsEquipe.Contains(mot)) motEquipe = true;
                        if (listeMotsLoca.Contains(mot)) motLocalisation = true;
                        if (listeMotsNumero.Contains(mot) && motPokemon)
                        {
                            try
                            {
                                string numeroPkStr = mots[itMot + 1];
                                numero = Int16.Parse(numeroPkStr);
                            }
                            catch (Exception ex) { if (ex == null) continue; };
                        }
                        if (listeMotsCapacite.Contains(mot) && (!motPokemon || motApprend))
                        {
                            try
                            {
                                nomCapacite = mots[itMot + 1];

                            }
                            catch (Exception ex) { if (ex == null) continue; };
                        }
                        if (listeMotsTalent.Contains(mot) && !motPokemon)
                        {
                            try
                            {
                                nomTalent = mots[itMot + 1];

                            }
                            catch (Exception ex) { if (ex == null) continue; };
                        }
                        if (listeMotsObjet.Contains(mot))
                        {
                            try
                            {
                                nomObjet = mots[itMot + 1];

                            }
                            catch (Exception ex) { if (ex == null) continue; };
                        }
                    }



                    int selectedSerieJeu = XarypApp.getApp().SelectedSerieJeu;
                    string responseString = "<div class=\"XaRYp_message\">";
                    if (motEquipe)
                    {
                        if (!XarypApp.getApp().EquipeVierge)
                        {
                            Equipe equipeEnCours = XarypApp.getApp().equipeOuverte;
                            responseString += XarypApp.getApp().EquipeNom + "<br/>";
                            foreach(PkmEquipe itPk in equipeEnCours.Pokemons)
                            {
                                responseString += "<img src =\"http://xaryp.rescyou.fr/Imgs/" + itPk.Pokemon.ImageMini + ".png\"/>&nbsp;";
                            }
                            responseString += "<form method=\"POST\" action=\"./XaRYp/CreateERY.php\">";
                            responseString += "<input type=\"hidden\" name=\"datas\" value=\"";
                            responseString += Outils.encodeForServerRY(String.Join("",equipeEnCours.toStringsRY2().ToArray()));
                            responseString += "\">";
                            responseString += "<input type=\"submit\" value=\"Télécharger l'équipe\">";
                            responseString += "</form>";
                        }
                        else
                        {
                            responseString += "Aucune équipe définie dans Xaryp";
                        }

                    }
                    else if (numero != 0 || !nomPokemon.Equals(""))
                    {
                        //List<Dictionary<String, String>> BDresponse = BDPkmn.OBTENIRINSTANCE().getPokemonsSearch2(selectedSerieJeu, " AND (f.Nom LIKE '%" + nomPokemon + "%' OR pkm.Nom LIKE '%" + nomPokemon + "%')", "", "", new List<string>(), "", new Dictionary<int, string>(), "", "");
                        String sql = "(";
                        if (numero != 0)
                        {
                            sql += "t.idPokemon = " + numero.ToString();
                        }
                        else if (!nomPokemon.Equals(""))
                        {
                            sql += "t.Nom LIKE '%" + nomPokemon + "%'";
                            sql += " OR t.NomSD LIKE '%" + nomPokemon + "%'";
                        }
                        sql += ")";
                        List<int> tmpIdsPkResult = BDPkmn.OBTENIRINSTANCE().getPokemonsSearch3(BDPkmn.OBTENIRINSTANCE().getAllFormeIds(), sql, BDPkmn.tables.Forme);
                        if (tmpIdsPkResult.Count == 0)
                        {
                            responseString += "Aucun Pokémon n'a été trouvé avec le nom \"" + nomPokemon + "\"";
                        }
                        else
                        {
                            List<Pokemon> BDresponse = BDPkmn.OBTENIRINSTANCE().getFormesInfos(tmpIdsPkResult);
                            if (!nomCapacite.Equals("") && motApprend)
                            {
                                List<int> tmpIdsCapaResult = BDPkmn.OBTENIRINSTANCE().getCapacitesSearch3(BDPkmn.OBTENIRINSTANCE().getAllCapaciteIds(), "t.nom LIKE '%" + nomCapacite + "%'", selectedSerieJeu);
                                if (tmpIdsCapaResult.Count == 0)
                                {
                                    responseString += "Aucune capacité n'a été trouvée avec le nom \"" + nomCapacite + "\"";
                                }
                                else
                                {
                                    List<Capacite> BDresponse2 = BDPkmn.OBTENIRINSTANCE().getCapacitesInfos(tmpIdsCapaResult, selectedSerieJeu);
                                    responseString += this.afficherPokemonsApprendCapacites(BDresponse, BDresponse2, motTous);
                                }
                            }
                            else
                            {
                                if (motLocalisation)
                                {
                                    responseString += this.afficherPokemonsLocalisation(BDresponse, motTous);
                                }
                                else
                                {
                                    responseString += this.afficherPokemons(BDresponse, motTous);
                                }
                            }

                        }
                    }
                    else if (!nomCapacite.Equals(""))
                    {
                        List<int> tmpIdsCapaResult = BDPkmn.OBTENIRINSTANCE().getCapacitesSearch3(BDPkmn.OBTENIRINSTANCE().getAllCapaciteIds(), "t.nom LIKE '%" + nomCapacite + "%'", selectedSerieJeu);
                        if (tmpIdsCapaResult.Count == 0)
                        {
                            responseString += "Aucune capacité n'a été trouvée avec le nom \"" + nomCapacite + "\"";
                        }
                        else
                        {
                            List<Capacite> BDresponse = BDPkmn.OBTENIRINSTANCE().getCapacitesInfos(tmpIdsCapaResult, selectedSerieJeu);
                            responseString += this.afficherCapacites(BDresponse, motTous);
                        }
                    }
                    else if (!nomTalent.Equals(""))
                    {
                        List<int> BDresponse = BDPkmn.OBTENIRINSTANCE().getTalentsSearch3(BDPkmn.OBTENIRINSTANCE().getAllTalentIds(selectedSerieJeu),"t.nom LIKE '%" + nomTalent + "%'",selectedSerieJeu);
                        if (BDresponse.Count == 0)
                        {
                            responseString += "Aucun talent n'a été trouvé avec le nom \"" + nomTalent + "\"";
                        }
                        else
                        {
                            responseString += this.afficherTalents(BDPkmn.OBTENIRINSTANCE().getTalentsInfos(BDresponse,selectedSerieJeu), motTous);
                        }
                    }
                    else if (!nomObjet.Equals(""))
                    {
                        List<int> BDresponse = BDPkmn.OBTENIRINSTANCE().getObjetsSearch3(BDPkmn.OBTENIRINSTANCE().getAllObjetIds(selectedSerieJeu), "t.nom LIKE '%" + nomObjet + "%'", selectedSerieJeu);
                        if (BDresponse.Count == 0)
                        {
                            responseString += "Aucun objet n'a été trouvé avec le nom \"" + nomObjet + "\"";
                        }
                        else
                        {
                            responseString += this.afficherObjets(BDPkmn.OBTENIRINSTANCE().getObjetsInfos(BDresponse,selectedSerieJeu), motTous);
                        }
                    }
                    else
                    {
                        responseString += "Impossible de traiter la question : \"" + question.Replace("/xaryp ", "") + "\"";
                    }

                    responseString += "</div>";
                    string serieJeuStr = BDPkmn.OBTENIRINSTANCE().getSerieJeu(selectedSerieJeu).Nom;
                    int versionBDD = BDPkmn.OBTENIRINSTANCE().getBDDVersion();

                    responseString += "<div class=\"XaRYp_version\">XaRYp v" + Outils.intVersionToStr(XarypApp.getApp().version) + " - BDD v" + Outils.intVersionToStr(versionBDD) + " - " + serieJeuStr + "</div>";

                    byte[] buffer = System.Text.Encoding.UTF8.GetBytes(responseString);
                    // Get a response stream and write the response to it.
                    response.ContentLength64 = buffer.Length;
                    System.IO.Stream output = response.OutputStream;
                    output.Write(buffer, 0, buffer.Length);
                    // You must close the output stream.
                    output.Close();
                    this._sonListener.Stop();
                }
            }
            catch (Exception ex)
            {
                ThreadHttp.enService = false;
                if (ex == null) ThreadHttp.enService = false;
            }
        }

        public void start()
        {
            this._sonThread.Start();
        }

        public void stop()
        {
            try
            {
                this._sonListener.Stop();
            }
            catch (Exception ex)
            {
                if (ex == null) ex = null;
            }
            this._sonThread.Abort();
        }

        private String afficherTalents(List<Talent> BDresponse, bool afficherTous)
        {
            String result = "";

            bool first = true;
            int nbrAff = 0;
            foreach (Talent itTalent in BDresponse)
            {
                if (!first) result += "<br/>";
                result += "<u><b>" + itTalent.Nom + "</b></u><br/>";
                result += itTalent.Description + "<br/>";
                result += "<i>" + itTalent.Terrain + "</i>";
                first = false;
                nbrAff++;
                if (nbrAff > 2 && !afficherTous) break;
            }
            if (BDresponse.Count > 3 && !afficherTous)
            {
                nbrAff = BDresponse.Count - 3;
                result += "<br/> ... et " + nbrAff.ToString() + " autres résultats";
            }
            return result;
        }
        private String afficherObjets(List<Objet> BDresponse, bool afficherTous)
        {
            String result = "";

            bool first = true;
            int nbrAff = 0;
            foreach (Objet itObjet in BDresponse)
            {
                if (!first) result += "<br/>";
                result += "<img src=\"http://www.rescyou.fr/XaRYp/imgs/objs/" + itObjet.Image + ".png\"/> <u><b>" + itObjet.Nom + "</b></u> (<i>" + itObjet.Categories + "</i>) <br/>";
                result += itObjet.Description;
                first = false;
                nbrAff++;
                if (nbrAff > 3 && !afficherTous) break;
            }
            if (BDresponse.Count > 4 && !afficherTous)
            {
                nbrAff = BDresponse.Count - 4;
                result += "<br/> ... et " + nbrAff.ToString() + " autres résultats";
            }
            return result;
        }
        private String afficherCapacites(List<Capacite> BDresponse, bool afficherTous)
        {
            String result = "";

            bool first = true;
            int nbrAff = 0;
            foreach (Capacite itCapacite in BDresponse)
            {
                if (!first) result += "<br/>";
                result += "<u><b>" + itCapacite.Nom + "</b></u>";
                result += " <img src=\"http://xaryp.rescyou.fr/Imgs/" + BDPkmn.getStringFromIdType(itCapacite.Type) + ".png\"/> <img src=\"http://www.rescyou.fr/XaRYp/imgs/" + BDPkmn.getStringFromIdGenre(itCapacite.Genre) + ".png\"/>";
                result += "<br/>Puissance : " + itCapacite.Puissance.ToString() + " ; Précision: " + (itCapacite.Precision==0?"---":itCapacite.Precision.ToString() + "%");
                result += "<br/><i>" + itCapacite.Description + "</i>";
                result += "<hr/>";
                result += "<a href='https://www.pokédex.fr/capacite/fiche/" + itCapacite.Id + "-" + itCapacite.Nom + "' target='_blank'><font color='grey'>Voir sur <img src='http://www.rescyou.fr/Chat/imgsCommand/Xaryp.png' width='13px'/>Pokédex.fr</font></a>";
                first = false;
                nbrAff++;
                if (nbrAff > 2 && !afficherTous) break;
            }
            if (BDresponse.Count > 3 && !afficherTous)
            {
                nbrAff = BDresponse.Count - 3;
                result += "<br/> ... et " + nbrAff.ToString() + " autres résultats";
            }

            return result;
        }

        private String afficherPokemonsLocalisation(List<Pokemon> BDresponsePkm, bool afficherTous)
        {
            String result = "";

            int nbrAffPk = 0;
            bool firstPk = true;
            foreach (Pokemon itPokemon in BDresponsePkm)
            {
                if (!firstPk) result += "<br/>";

                List<Localisation> resultLoc = BDPkmn.OBTENIRINSTANCE().getLocalisationsPokemon(itPokemon.IdForme);
                String strPk = "<img src=\"http://xaryp.rescyou.fr/Imgs/" + itPokemon.ImageMini + ".png\"/> <b><u>" + itPokemon.NomForme + "</u></b>";

                if (resultLoc.Count > 0)
                {
                    List<String> lesLieux = new List<string>();
                    foreach (Localisation itLoc in resultLoc)
                    {
                        if (!lesLieux.Contains(itLoc.NomLieu)) lesLieux.Add(itLoc.NomLieu);
                    }
                    result += strPk + " se trouve à " + String.Join(", ", lesLieux.ToArray());
                }
                else
                {
                    result += "Localisation introuvable pour " + strPk;
                }

                firstPk = false;
                nbrAffPk++;
                if (nbrAffPk > 2 && !afficherTous) break;
            }
            if (BDresponsePkm.Count > 3 && !afficherTous)
            {
                nbrAffPk = BDresponsePkm.Count - 3;
                result += "<br/> ... et " + nbrAffPk.ToString() + " autres résultats";
            }

            return result;
        }

        private String afficherPokemonsApprendCapacites(List<Pokemon> BDresponsePkm, List<Capacite> BDresponseCapa, bool afficherTous)
        {
            String result = "";

            int nbrAffPk = 0;
            bool firstPk = true;
            foreach (Pokemon itPokemon in BDresponsePkm)
            {
                if (!firstPk) result += "<br/>";
                string strNumero = itPokemon.IdNational.ToString();
                if (strNumero.Length < 3) strNumero = "0" + strNumero;
                if (strNumero.Length < 3) strNumero = "0" + strNumero;
                result += "<img src=\"http://xaryp.rescyou.fr/Imgs/" + itPokemon.ImageMini + ".png\"/> <b><u>" + itPokemon.NomForme + "</u></b>";
                Dictionary<String, String> capaOk = new Dictionary<String, String>();
                List<String> capaPasOk = new List<string>();
                foreach (Capacite itCapacite in BDresponseCapa)
                {
                    List<Capacite> infoAttaque = BDPkmn.OBTENIRINSTANCE().getCapacitesForForme(itPokemon, itCapacite.Nom);
                    if (infoAttaque.Count == 0)
                    {
                        capaPasOk.Add(itCapacite.Nom);
                    }
                    else
                    {
                        bool firstInfoAttaque = true;
                        String resultInfoAttaque = "";
                        foreach (Capacite itInfoAttaque in infoAttaque)
                        {
                            if (itInfoAttaque.Id != itCapacite.Id) continue;
                            if (!firstInfoAttaque) resultInfoAttaque += ", ";
                            String tmpInfoAttaqueData = itInfoAttaque.DataApprentissage;
                            if (itInfoAttaque.DataApprentissageSSEvo > 0)
                            {
                                tmpInfoAttaqueData = tmpInfoAttaqueData + " <i>par sous évolution</i>";
                            }
                            if (itInfoAttaque.DataApprentissageSSerie > 0)
                            {
                                tmpInfoAttaqueData = tmpInfoAttaqueData + " <i>par un jeu plus ancien</i>";
                            }
                            resultInfoAttaque += tmpInfoAttaqueData;
                            firstInfoAttaque = false;
                        }
                        capaOk.Add(itCapacite.Nom, resultInfoAttaque);
                    }
                }
                if (capaOk.Count != 0)
                {
                    result += " apprend ";
                    bool firstCapa = true;
                    foreach (String itKey in capaOk.Keys)
                    {
                        if (!firstCapa) result += ", ";
                        result += itKey + " (" + capaOk[itKey] + ")";
                        firstCapa = false;
                    }
                }
                if (capaOk.Count != 0 && capaPasOk.Count != 0)
                {
                    result += " mais";
                }
                if (capaPasOk.Count != 0)
                {
                    result += " n'apprend pas ";
                    bool firstCapa = true;
                    foreach (String itNom in capaPasOk)
                    {
                        if (!firstCapa) result += ", ";
                        result += itNom;
                        firstCapa = false;
                    }
                }

                firstPk = false;
                nbrAffPk++;
                if (nbrAffPk > 2 && !afficherTous) break;
            }
            if (BDresponsePkm.Count > 3 && !afficherTous)
            {
                nbrAffPk = BDresponsePkm.Count - 3;
                result += "<br/> ... et " + nbrAffPk.ToString() + " autres résultats";
            }

            return result;
        }
        private String afficherPokemons(List<Pokemon> BDresponse, bool afficherTous)
        {
            String result = "";
            int selectedSerieJeu = XarypApp.getApp().SelectedSerieJeu;

            int nbrAff = 0;
            bool first = true;
            foreach(Pokemon itPokemon in BDresponse)
            {
                if (!first) result += "<br/>";
                string strNumero = itPokemon.IdNational.ToString();
                if (strNumero.Length < 3) strNumero = "0" + strNumero;
                if (strNumero.Length < 3) strNumero = "0" + strNumero;
                
 
                //Conteneur
                result += "<table style='font-size:14px'><tr>";

                //Première div : image
                result += "<td width='80px' rowspan='2' align='center'>";
                result += "<img height='80px' src=\"http://xaryp.rescyou.fr/Imgs/" + itPokemon.Image + ".png\"/>";
                result += "</td>";

                //Deuxième div : Nom
                result += "<td colspan='2' height='19px'>[" + strNumero + "] <b><u> " + itPokemon.NomForme + "</u></b> ";
                //Troisième div : infos
                result += " <img src=\"http://xaryp.rescyou.fr/Imgs/" + BDPkmn.getStringFromIdType(itPokemon.Type1) + ".png\"/>";
                if (itPokemon.Type2 != 0)
                {
                    result += " <img src=\"http://xaryp.rescyou.fr/Imgs/" + BDPkmn.getStringFromIdType(itPokemon.Type2) + ".png\"/>";
                }
                result += "</td></tr>";

                result += "<tr><td width='240px' valign='top'>";
                result += "<hr/>";

                if (itPokemon.Talent1 != null) result += itPokemon.Talent1.Nom;
                if (itPokemon.Talent2 != null) result += " - " + itPokemon.Talent2.Nom;
                if (itPokemon.TalentC != null) result += "<br/><i>Caché : </i>" + itPokemon.TalentC.Nom;
                if (itPokemon.TalentI != null) result += "<br/><b>Inhabituel : </b>" + itPokemon.TalentI.Nom;

                result += "<hr/>";
                List<GroupeOeuf> groupesOeufForme = itPokemon.GroupesOeuf;
                if (groupesOeufForme.Count != 0)
                {
                    result += String.Join(" et ", groupesOeufForme);
                }
                else
                {
                    result += "(<i>Ne peut pas se reproduire</i>)";
                }
                result += "<hr/>";
                result += "<a href='https://www.pokédex.fr/pokemon/fiche/" + itPokemon.IdForme + "-" + itPokemon.NomForme + "' target='_blank'><font color='grey'>Voir sur <img src='http://www.rescyou.fr/Chat/imgsCommand/Xaryp.png' width='13px'/>Pokédex.fr</font></a>";
                result += "</td>";

                //Quatrième div : stats
                result += "<td valign='top'>";
                result += "<div style='margin-left:10px;font-size:11px;'>";
                result += "<i>pdv</i> <font color='" + (itPokemon.BsPV > 99?"green":(itPokemon.BsPV < 50?"red":"black")) + "'>" + itPokemon.BsPV + "</font><br/>";
                result += "<i>att</i> <font color='" + (itPokemon.BsAttaque > 99 ? "green" : (itPokemon.BsAttaque < 50 ? "red" : "black")) + "'>" + itPokemon.BsAttaque + "</font><br/>";
                result += "<i>def</i> <font color='" + (itPokemon.BsDefense > 99 ? "green" : (itPokemon.BsDefense < 50 ? "red" : "black")) + "'>" + itPokemon.BsDefense + "</font><br/>";
                result += "<i>asp</i> <font color='" + (itPokemon.BsAttSpe > 99 ? "green" : (itPokemon.BsAttSpe < 50 ? "red" : "black")) + "'>" + itPokemon.BsAttSpe + "</font><br/>";
                result += "<i>dsp</i> <font color='" + (itPokemon.BsDefSpe > 99 ? "green" : (itPokemon.BsDefSpe < 50 ? "red" : "black")) + "'>" + itPokemon.BsDefSpe + "</font><br/>";
                result += "<i>vit</i> <font color='" + (itPokemon.BsVitesse > 99 ? "green" : (itPokemon.BsVitesse < 50 ? "red" : "black")) + "'>" + itPokemon.BsVitesse + "</font>";
                result += "</div>";
                result += "</td>";

                result += "</tr>";
                
                //Fin conteneur
                result += "</tr></table>";

                //Fin de boucle
                first = false;
                nbrAff++;
                if (nbrAff > 2 && !afficherTous) break;
            }
            /*foreach (Dictionary<String, String> itPokemon in BDresponse)
            {
                if (!first) result += "<br/>";
                string strNumero = itPokemon["numero"].ToString();
                if (strNumero.Length < 3) strNumero = "0" + strNumero;
                if (strNumero.Length < 3) strNumero = "0" + strNumero;
                result += "<img src=\"http://xaryp.rescyou.fr/Imgs/" + itPokemon["imgForme"] + ".png\"/>[" + strNumero + "] <b><u>" + itPokemon["nomForme"] + "</u></b>";
                Pokemon infosForme = BDPkmn.OBTENIRINSTANCE().getFormeInfos(Int16.Parse(itPokemon["idForme"]), selectedSerieJeu);
                result += " <img src=\"http://xaryp.rescyou.fr/Imgs/" + BDPkmn.getStringFromIdType(infosForme.Type1) + ".png\"/>";
                if (infosForme.Type2 != 0)
                {
                    result += " <img src=\"http://xaryp.rescyou.fr/Imgs/" + BDPkmn.getStringFromIdType(infosForme.Type2) + ".png\"/>";
                }
                result += "<br/>";
                List<int> talentsForme = BDPkmn.OBTENIRINSTANCE().getFormeTalents(selectedSerieJeu, Int16.Parse(itPokemon["idForme"]));
                for (int itIdTalent = 0; itIdTalent < 3; itIdTalent++)
                {
                    if (talentsForme[itIdTalent] != 0)
                    {
                        if (itIdTalent == 1) result += " - ";
                        if (itIdTalent == 2) result += " - <i>";
                        Talent infoTalent = BDPkmn.OBTENIRINSTANCE().getTalent(talentsForme[itIdTalent]);
                        result += infoTalent.Nom;
                        if (itIdTalent == 2) result += "</i>";
                    }
                }
                result += "<br/>";
                List<int> bsForme = BDPkmn.OBTENIRINSTANCE().getFormeBS(Int16.Parse(itPokemon["idForme"]));
                result += "<i>pv</i> " + bsForme[0] + " / ";
                result += "<i>att</i> " + bsForme[1] + " / ";
                result += "<i>def</i> " + bsForme[2] + " / ";
                result += "<i>asp</i> " + bsForme[3] + " / ";
                result += "<i>dsp</i> " + bsForme[4] + " / ";
                result += "<i>vit</i> " + bsForme[5];
                List<GroupeOeuf> groupesOeufForme = BDPkmn.OBTENIRINSTANCE().getGroupesOeufByIdForme(Int16.Parse(itPokemon["idForme"]));
                if (groupesOeufForme.Count != 0)
                {
                    result += "<br/>";
                    result += String.Join(" et ", groupesOeufForme);
                }
                else
                {
                    result += "<br/>(<i>Ne peut pas se reproduire</i>)";
                }


                first = false;
                nbrAff++;
                if (nbrAff > 2 && !afficherTous) break;
            }*/
            if (BDresponse.Count > 3 && !afficherTous)
            {
                nbrAff = BDresponse.Count - 3;
                result += "<br/> ... et " + nbrAff.ToString() + " autres résultats";
            }

            return result;
        }
    }
}
