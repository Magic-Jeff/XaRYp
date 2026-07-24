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

namespace Xaryp.Composants.Pieces
{
    public partial class pcPkMethodeApparition : UserControl, intPiece
    {
        private bool _actif = true;
        private List<String> _rechercheMethode = new List<String>();
        private List<PictureBox> _controlesMethodes = new List<PictureBox>();

        public pcPkMethodeApparition()
        {
            InitializeComponent();

            this.toggleBas();
        }

        public event EventHandler CrossClick;
        public event EventHandler Change;

        public String saveToString()
        {
            return "";
        }

        public void loadFromString(String save, int version)
        {

        }
        public List<int> applySql(List<int> laListe)
        {
            if (this._rechercheMethode.Count > 0)
            {
                String conditionLoc = "t.idMethode IN (" + String.Join(",", this._rechercheMethode.ToArray()) + ")";
                return BDPkmn.OBTENIRINSTANCE().getPokemonsSearch3(laListe, conditionLoc, BDPkmn.tables.Localisation);
            }
            return laListe;
        }

        public intPiece duplicate()
        {
            intPiece tmpPiece = new pcPkMethodeApparition();
            tmpPiece.gameChanged();
            return tmpPiece;
        }

        public void gameChanged()
        {
            List<MethodeApparition> lesMethodes = BDPkmn.OBTENIRINSTANCE().getMethodesApparitions();
            foreach (Control it in this._controlesMethodes)
            {
                it.Dispose();
            }
            this._controlesMethodes.Clear();
            this._rechercheMethode.Clear();

            int colonne = 0;
            int ligne = 0;
            foreach (MethodeApparition itMethode in lesMethodes)
            {
                List<String> tmpLst = new List<String>(); tmpLst.Add(itMethode.Id.ToString()); tmpLst.Add(itMethode.Image);
                PictureBox tmpImg = new PictureBox();
                tmpImg.Width = 30;
                tmpImg.Height = 30;
                tmpImg.Left = colonne * 32 + 5;
                tmpImg.Top = ligne * 32 + 34;
                tmpImg.Parent = this;
                tmpImg.Tag = tmpLst;
                toolTip.SetToolTip(tmpImg, itMethode.Nom);
                tmpImg.Image = Outils.getBitmapFromString(itMethode.Image,ImagesMeta.ResourceManager);
                tmpImg.Image = Outils.ChangeOpacity(tmpImg.Image, 0.2f);
                tmpImg.Click += new EventHandler(this.imgMethode_Click);
                this._controlesMethodes.Add(tmpImg);

                colonne++;
                if (colonne > 5)
                {
                    colonne = 0;
                    ligne++;
                }
            }

        }

        public string getCategory()
        {
            return "Pokémon";
        }

        public int getId()
        {
            return 114;
        }

        public void toggleBas()
        {
            this._actif = false;
            this.imgCoin.Image = ImagesMeta.piece_drag;
        }

        public void toggleHaut()
        {
            this._actif = true;
            this.imgCoin.Image = ImagesMeta.piece_suppr;
        }

        private void imgCoin_MouseDown(object sender, MouseEventArgs e)
        {
            if (!this._actif) imgCoin.DoDragDrop(this, DragDropEffects.Copy);
        }

        private void imgCoin_Click(object sender, EventArgs e)
        {
            if (this._actif && this.CrossClick != null) this.CrossClick(this, e); 
        }

        private void imgMethode_Click(object sender, EventArgs e)
        {
            if (this._actif)
            {
                PictureBox tmpImg = sender as PictureBox;
                List<String> args = tmpImg.Tag as List<String>;

                if (!this._rechercheMethode.Contains(args[0]))
                {
                    tmpImg.Image = Outils.getBitmapFromString(args[1], ImagesMeta.ResourceManager);
                    this._rechercheMethode.Add(args[0]);
                }
                else
                {
                    tmpImg.Image = Outils.ChangeOpacity(tmpImg.Image, 0.2f);
                    this._rechercheMethode.Remove(args[0]);
                }
                if (this.Change != null) this.Change(this, e);
            }
        }
    }
}
