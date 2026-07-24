using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Resources;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Xaryp.Classes
{
    public class Outils
    {
        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, Int32 wMsg, bool wParam, Int32 lParam);

        public static String intToStr(int leInt, int taille, String chara)
        {
            String result = leInt.ToString();
            while (result.Length < taille) result = chara + result;
            return result;
        }

        public static String intVersionToStr(int version)
        {
            String versionStr = version.ToString();
            int taille = versionStr.Length;
            String decimales = versionStr.Substring(taille - 3, 3);
            String entiers = versionStr.Substring(0, taille - 3);
            return entiers + "." + decimales;
        }

        public static String getExecutablePath()
        {
            String executablePath = Application.ExecutablePath.Replace('/', '\\');
            String path = executablePath.Substring(0, executablePath.LastIndexOf('\\'));

            return path;
        }

        public static String obtenirDocUrl(String url)
        {
            String retour = "";

            try
            {
                Uri infosUri = new Uri(url);
                WebRequest infosRequest = WebRequest.Create(infosUri);
                WebResponse infosResponse = infosRequest.GetResponse();
                StreamReader sr = new StreamReader(infosResponse.GetResponseStream(), Encoding.GetEncoding("ISO-8859-1"));
                retour = sr.ReadToEnd();
                retour = retour.Replace("&#039;", "'");
                infosResponse.Close();
            }
            catch(Exception ex)
            {

            }
            finally { }

            return retour;
        }

        public static void obtenirFichierUrl(String url, String path)
        {
            WebClient leClient = new WebClient();
            leClient.DownloadFile(url, path);
            leClient.Dispose();
        }

        public static Bitmap getBitmapFromString(String nomImage, ResourceManager manager)
        {
            Bitmap result = null;

            result = manager.GetObject(nomImage) as Bitmap;

            return result;
        }

        private const int WM_SETREDRAW = 11;

        public static void SuspendDrawing(Control parent)
        {
            SendMessage(parent.Handle, WM_SETREDRAW, false, 0);
        }

        public static void ResumeDrawing(Control parent)
        {
            SendMessage(parent.Handle, WM_SETREDRAW, true, 0);
            parent.Refresh();
        }

        public static Bitmap ChangeOpacity(Image img, float opacityvalue)
        {
            Bitmap bmp = new Bitmap(img.Width, img.Height); // Determining Width and Height of Source Image
            Graphics graphics = Graphics.FromImage(bmp);
            ColorMatrix colormatrix = new ColorMatrix();
            colormatrix.Matrix33 = opacityvalue;
            ImageAttributes imgAttribute = new ImageAttributes();
            imgAttribute.SetColorMatrix(colormatrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
            graphics.DrawImage(img, new Rectangle(0, 0, bmp.Width, bmp.Height), 0, 0, img.Width, img.Height, GraphicsUnit.Pixel, imgAttribute);
            graphics.Dispose();   // Releasing all resource used by graphics 
            return bmp;
        }

        public static String obtenirEnteteWeb()
        {
            String result = "";

            return result;
        }

        public static String obtenirPiedPageWeb()
        {
            String result = "";

            return result;
        }

        public static String encodeForServerRY(String str)
        {
            String result = str;

            result = result.Replace("%", "%00");
            result = result.Replace("<", "%01");
            result = result.Replace(">", "%02");
            result = result.Replace("\"", "%03");

            return result;
        }

        private static Dictionary<String, String> _LESTEMS;
        public static Dictionary<String, String> LESSTEMS { get { return Outils._LESTEMS; } }
        public static void initialiseStem()
        {
            Outils._LESTEMS = new Dictionary<String, String>();
            Outils._LESTEMS.Add("é", "e");
            Outils._LESTEMS.Add("è", "e");
            Outils._LESTEMS.Add("ê", "e");
            Outils._LESTEMS.Add("ë", "e");
            Outils._LESTEMS.Add("à", "a");
            Outils._LESTEMS.Add("â", "a");
            Outils._LESTEMS.Add("ç", "c");
            Outils._LESTEMS.Add("ô", "o");
            Outils._LESTEMS.Add("ï", "i");
            Outils._LESTEMS.Add("'", "");
        }

        public static String stemString(String texte)
        {
            String result = texte.ToLower();

            foreach(String itKey in Outils._LESTEMS.Keys)
            {
                result = result.Replace(itKey, Outils._LESTEMS[itKey]);
            }

            return result;
        }
    }
}
