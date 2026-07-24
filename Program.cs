using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Xaryp.Classes;
using Xaryp.Interfaces;

namespace Xaryp
{
    static class Program
    {
        /// <summary>
        /// Point d'entrée principal de l'application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            //On met à jour si xaryp.new existe
            if (File.Exists(Outils.getExecutablePath() + "\\Xaryp.new"))
            {
                ProcessStartInfo processInfo = new ProcessStartInfo();
                processInfo.WindowStyle = ProcessWindowStyle.Hidden;
                processInfo.FileName = "cmd";
                processInfo.Arguments = "/C timeout 3 & del Xaryp.exe & Rename Xaryp.new Xaryp.exe & Xaryp.exe";
                processInfo.WorkingDirectory = Outils.getExecutablePath();
                Process.Start(processInfo);
                return;
            }

            //On initialise l'application
            //try
            {
                XarypApp.getApp().initialiser();
            }
            /*catch (Exception ex)
            {
                MessageBox.Show(ex.StackTrace);
                MessageBox.Show(ex.Message);
                MessageBox.Show(ex.Source);
            }*/

            //On crée la fenêtre principale
            frmPrincipale tmpFrm = new frmPrincipale();
            XarypApp.getApp().fenetre = tmpFrm;

            //On vérifie s'il faut charger une équipe
            if (args.Length > 0)
            {
                XarypApp.getApp().loadTeamFromFile(args[args.Length - 1]);
            }

            //On affiche la fenêtre principale
            Application.Run(tmpFrm);

            //On quitte l'application
            XarypApp.getApp().fermeture();
        }
    }
}
