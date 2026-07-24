using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Xaryp.Classes;

namespace Xaryp.Composants
{
    public partial class cmpEvolution : UserControl
    {
        public cmpEvolution()
        {
            InitializeComponent();
        }

        public void setEvolution(Evolution sonEvolution)
        {
            this.pkmCible.Pokemon = sonEvolution.PkCible;

            int currentTop = 31;
            int decalage = 3;
            //Pour chaque condition
            foreach (KeyValuePair<int, int> itCondition in sonEvolution.getConditions())
            {
                int typeCondition = itCondition.Key;
                int paramCondition = itCondition.Value;

                switch(typeCondition)
                {
                    case 1:
                    {
                        //Par niveau
                        Label tmpLabel = new Label();
                        tmpLabel.Text = "Lors du passage au niveau " + paramCondition.ToString();
                        tmpLabel.Top = currentTop;
                        tmpLabel.AutoSize = true;
                        tmpLabel.Left = 5;
                        tmpLabel.Parent = this;
                        currentTop += tmpLabel.Height + decalage;
                        break;
                    }
                    case 2:
                    {
                        //Méga évolution
                        Label tmpLabel = new Label();
                        tmpLabel.Text = "Méga évolution";
                        tmpLabel.Top = currentTop;
                        tmpLabel.AutoSize = true;
                        tmpLabel.Left = 5;
                        tmpLabel.Parent = this;
                        currentTop += tmpLabel.Height + decalage;
                        break;
                    }
                    case 3:
                    {
                        //En tenant un objet
                        Label tmpLabel = new Label();
                        tmpLabel.Text = "En tenant l'objet";
                        tmpLabel.Top = currentTop;
                        tmpLabel.AutoSize = true;
                        tmpLabel.Left = 5;
                        tmpLabel.Parent = this;

                        cmpObjetLigne tmpCmp = new cmpObjetLigne();
                        tmpCmp.Objet = BDPkmn.OBTENIRINSTANCE().getObjetInfos(paramCondition);
                        List<int> lesChamps = new List<int>();
                        lesChamps.Add(Objet.Champ.Nom);
                        tmpCmp.setChamps(lesChamps);
                        tmpCmp.Top = currentTop + tmpLabel.Height + decalage;
                        tmpCmp.Left = 10;
                        tmpCmp.Parent = this;
                            
                        currentTop += tmpCmp.Height + tmpLabel.Height + decalage;

                        break;
                    }
                    case 4:
                    {
                        //Pendant un échange
                        Label tmpLabel = new Label();
                        tmpLabel.Text = "Pendant un échange";
                        tmpLabel.Top = currentTop;
                        tmpLabel.AutoSize = true;
                        tmpLabel.Left = 5;
                        tmpLabel.Parent = this;
                        currentTop += tmpLabel.Height + decalage;
                        break;
                    }
                    case 5:
                    {
                        //Par pierre
                        Label tmpLabel = new Label();
                        tmpLabel.Text = "En utilisant l'objet";
                        tmpLabel.Top = currentTop;
                        tmpLabel.AutoSize = true;
                        tmpLabel.Left = 5;
                        tmpLabel.Parent = this;

                        cmpObjetLigne tmpCmp = new cmpObjetLigne();
                        tmpCmp.Objet = BDPkmn.OBTENIRINSTANCE().getObjetInfos(paramCondition);
                        List<int> lesChamps = new List<int>();
                        lesChamps.Add(Objet.Champ.Nom);
                        tmpCmp.setChamps(lesChamps);
                        tmpCmp.Top = currentTop + tmpLabel.Height + decalage;
                        tmpCmp.Left = 10;
                        tmpCmp.Parent = this;

                        currentTop += tmpCmp.Height + tmpLabel.Height + decalage;

                        break;
                    }
                    case 6:
                    {
                        //Bonheur
                        Label tmpLabel = new Label();
                        tmpLabel.Text = "Si le Pokémon est heureux";
                        tmpLabel.Top = currentTop;
                        tmpLabel.AutoSize = true;
                        tmpLabel.Left = 5;
                        tmpLabel.Parent = this;
                        currentTop += tmpLabel.Height + decalage;
                        break;
                    }
                    case 7:
                    {
                        //Le jour
                        Label tmpLabel = new Label();
                        tmpLabel.Text = "S'il fait jour";
                        tmpLabel.Top = currentTop;
                        tmpLabel.AutoSize = true;
                        tmpLabel.Left = 5;
                        tmpLabel.Parent = this;
                        currentTop += tmpLabel.Height + decalage;
                        break;
                    }
                    case 8:
                    {
                        //La nuit
                        Label tmpLabel = new Label();
                        tmpLabel.Text = "S'il fait nuit";
                        tmpLabel.Top = currentTop;
                        tmpLabel.AutoSize = true;
                        tmpLabel.Left = 5;
                        tmpLabel.Parent = this;
                        currentTop += tmpLabel.Height + decalage;
                        break;
                    }
                    case 9:
                    {
                        //Si mâle
                        Label tmpLabel = new Label();
                        tmpLabel.Text = "Si le Pokémon est un mâle";
                        tmpLabel.Top = currentTop;
                        tmpLabel.AutoSize = true;
                        tmpLabel.Left = 5;
                        tmpLabel.Parent = this;
                        currentTop += tmpLabel.Height + decalage;
                        break;
                    }
                    case 10:
                    {
                        //Si femelle
                        Label tmpLabel = new Label();
                        tmpLabel.Text = "Si le Pokémon est une femelle";
                        tmpLabel.Top = currentTop;
                        tmpLabel.AutoSize = true;
                        tmpLabel.Left = 5;
                        tmpLabel.Parent = this;
                        currentTop += tmpLabel.Height + decalage;
                        break;
                    }
                    case 11:
                    {
                        //Beauté
                        Label tmpLabel = new Label();
                        tmpLabel.Text = "Si la beauté du Pokémon est au maximum";
                        tmpLabel.Top = currentTop;
                        tmpLabel.AutoSize = true;
                        tmpLabel.Left = 5;
                        tmpLabel.Parent = this;
                        currentTop += tmpLabel.Height + decalage;
                        break;
                    }
                    case 12:
                    {
                        //Spécial
                        Label tmpLabel = new Label();
                        tmpLabel.Text = sonEvolution.Commentaire;
                        tmpLabel.Top = currentTop;
                        tmpLabel.AutoSize = true;
                        tmpLabel.Left = 5;
                        tmpLabel.Parent = this;
                        currentTop += tmpLabel.Height + decalage;
                        break;
                    }
                    case 13:
                    {
                        //En gagnant un niveau
                        Label tmpLabel = new Label();
                        tmpLabel.Text = "En gagnant un niveau";
                        tmpLabel.Top = currentTop;
                        tmpLabel.AutoSize = true;
                        tmpLabel.Left = 5;
                        tmpLabel.Parent = this;
                        currentTop += tmpLabel.Height + decalage;
                        break;
                    }
                    case 14:
                    {
                        //Le crépuscule
                        Label tmpLabel = new Label();
                        tmpLabel.Text = "Lors du crépuscule";
                        tmpLabel.Top = currentTop;
                        tmpLabel.AutoSize = true;
                        tmpLabel.Left = 5;
                        tmpLabel.Parent = this;
                        currentTop += tmpLabel.Height + decalage;
                        break;
                    }
                    case 15:
                    {
                        //Dynamax
                        Label tmpLabel = new Label();
                        tmpLabel.Text = "Dynamax";
                        tmpLabel.Top = currentTop;
                        tmpLabel.AutoSize = true;
                        tmpLabel.Left = 5;
                        tmpLabel.Parent = this;
                        currentTop += tmpLabel.Height + decalage;
                        break;
                    }
                    default:
                    {
                        break;
                    }
                }
                this.Height = (currentTop <= this.Height ? this.Height : currentTop);
                this.imgTrait.SendToBack();
            }
        }
    }
}
