//Changer version
UPDATE Version SET version=1021;
//Rendre visible N2B2
UPDATE Jeu SET affichage='oui' WHERE idSerie=12;
//Carte pour N2B2
UPDATE Serie SET carte='maps_unys2', nomRegion='Unys' WHERE id=12;
//Agrégation des formes alternatives dans N2B2
UPDATE Forme SET idSerie=12 WHERE id IN (2017,2018,2019,2020,2021,2022,2023,2024,2025,2026,2027,2028,2029,2030,2031,2032,2033,2034,2035,2036,2037,2038,2039,2040,2041,2042,2043,2061,2062,2063,2074,2075,2076,2077,2078,2079,2080,2081,2082,2083,2089,2090,2091,2092,2093,2094,2095,2096,2097,2098,2099,2100,2102,2103,2104,2105,2106,2107,2108,2109,2110,2111,2112,2113,2115,2116,2117,2118,2119,2120,2121,2122,2123,2124,2125,2126,2127,2128,2129,2130,2131);
//Vérifier que les évolutions sont correctes
UPDATE Evolution SET idSerie=11 WHERE idForme IN (SELECT id FROM Forme WHERE idSerie<=12) AND idSerie>=11 AND type=3;
UPDATE Evolution SET idSerie=13 WHERE idEvolution=2101;
//Talents modifiées en G6
DELETE FROM Talent_Serie WHERE idTalent IN (14,33,37,64,77,118,130,154);
INSERT INTO Talent_Serie VALUES (14,5,'Regard vif','Le Pokémon muni de Regard vif ne pourra pas perdre de précision','','Placé en tête d''équipe, vous aurez 50% en moins de chance de rencontrer des Pokémon sauvages de faible niveau','','Keen Eye');
INSERT INTO Talent_Serie VALUES (14,13,'Regard vif','Le Pokémon muni de Regard vif ne pourra pas perdre de précision','Le Pokémon ignorera aussi les augmentations d''esquive des adversaires','Placé en tête d''équipe, vous aurez 50% en moins de chance de rencontrer des Pokémon sauvages de faible niveau','','Keen Eye');
INSERT INTO Talent_Serie VALUES (33,5,'Sécheresse','Le Pokémon invoque le soleil lorsqu''il arrive en combat','Le soleil restera à moins qu''un autre climat ne le chasse','Aucun effet hors combat','','Drought');
INSERT INTO Talent_Serie VALUES (33,13,'Sécheresse','Le Pokémon invoque le soleil lorsqu''il arrive en combat','Le soleil dure 5 tours, ou 8 si le Pokémon tiens une Roche chaude','Aucun effet hors combat','','Drought');
INSERT INTO Talent_Serie VALUES (37,11,'Infiltration','Un Pokémon doté d''Inflitration ignorera les effets de Protection, Mur Lumière, Brume et Rune Protect','','Aucun effet hors combat','','Infiltrator');
INSERT INTO Talent_Serie VALUES (37,13,'Infiltration','Un Pokémon doté d''Inflitration ignorera les effets de Protection, Mur Lumière, Brume, Rune Protect et attaquera directement le Pokémon adverse même si celui-ci est derrière un clone','','Aucun effet hors combat','','Infiltrator');
INSERT INTO Talent_Serie VALUES (64,5,'Benêt','Les capacités et Talents telles que Joli Sourire, Seduction ou Attraction échoueront si votre Pokémon possède Benêt','','Aucun effet hors combat','','Oblivious');
INSERT INTO Talent_Serie VALUES (64,13,'Benêt','Les capacités et Talents telles que Joli Sourire, Seduction, Attraction ou Provoc échoueront si votre Pokémon possède Benêt','','Aucun effet hors combat','','Oblivious');
INSERT INTO Talent_Serie VALUES (77,11,'Envelocape','Immunise votre Pokémon contre les dégâts des différents climats','','Aucun effet hors combat','','Overcoat');
INSERT INTO Talent_Serie VALUES (77,13,'Envelocape','Immunise votre Pokémon contre les dégâts des différents climats mais également contre les capacités dites "Poudreuses" comme Poudre Dodo ou Spore. Il protège également contre le Talent Pose Spore','','Aucun effet hors combat','','Overcoat');
INSERT INTO Talent_Serie VALUES (118,5,'Crachin','Le Pokémon invoque la pluie lorsqu''il arrive en combat','La pluie restera à moins qu''un autre climat ne le chasse','Aucun effet hors combat','','Drizzle');
INSERT INTO Talent_Serie VALUES (118,13,'Crachin','Le Pokémon invoque la pluie lorsqu''il arrive en combat','La pluie dure 5 tours, ou 8 si le Pokémon tiens une Roche humide','Aucun effet hors combat','','Drizzle');
INSERT INTO Talent_Serie VALUES (130,5,'Sable volant','Le Pokémon invoque la tempête de sable lorsqu''il arrive en combat','La tempête de sable restera à moins qu''un autre climat ne le chasse','Aucun effet hors combat','','Sand Stream');
INSERT INTO Talent_Serie VALUES (130,13,'Sable volant','Le Pokémon invoque la tempête de sable lorsqu''il arrive en combat','La tempête de sable dure 5 tours, ou 8 si le Pokémon tiens une Roche lisse','Aucun effet hors combat','','Sand Stream');
INSERT INTO Talent_Serie VALUES (154,8,'Alerte neige','Le Pokémon invoque la tempête de grêle lorsqu''il arrive en combat','La tempête de grêle restera à moins qu''un autre climat ne le chasse','Aucun effet hors combat','','Snow Warning');
INSERT INTO Talent_Serie VALUES (154,13,'Alerte neige','Le Pokémon invoque la tempête de grêle lorsqu''il arrive en combat','La tempête de grêle dure 5 tours, ou 8 si le Pokémon tiens une Roche glace','Aucun effet hors combat','','Snow Warning');
//BS de N2B2
UPDATE Forme_BS SET idSerie=12 WHERE idForme IN (SELECT id FROM Forme WHERE idSerie<=12) AND idForme NOT IN (12,15,18,25,26,31,34,36,40,45,62,65,71,76,181,182,184,189,267,295,398,407,508,521,526,537,542,545,553,2113) AND idSerie>=12;
DELETE FROM Forme_BS WHERE idForme IN (12,15,18,25,26,31,34,36,40,45,62,65,71,76,181,182,184,189,267,295,398,407,508,521,526,537,542,545,553,2113) AND idSerie=12;
INSERT INTO Forme_BS SELECT idForme,12,bsPV,bsAttaque,bsDefense,bsAttSpe, bsDefSpe, bsVitesse, evPV, evAttaque, evDefense, evAttSpe, evDefSpe,evVitesse FROM Forme_BS WHERE idSerie = 13 AND idForme IN (12,15,18,25,26,31,34,36,40,45,62,65,71,76,181,182,184,189,267,295,398,407,508,521,526,537,542,545,553,2113);
UPDATE Forme_BS set bsAttSpe = 80 WHERE idSerie=12 AND idForme=12;
UPDATE Forme_BS set bsAttaque = 80 WHERE idSerie=12 AND idForme=15;
UPDATE Forme_BS set bsVitesse = 91 WHERE idSerie=12 AND idForme=18;
UPDATE Forme_BS set bsDefense = 30 WHERE idSerie=12 AND idForme=25;
UPDATE Forme_BS set bsDefSpe = 40 WHERE idSerie=12 AND idForme=25;
UPDATE Forme_BS set bsVitesse = 100 WHERE idSerie=12 AND idForme=26;
UPDATE Forme_BS set bsAttaque = 82 WHERE idSerie=12 AND idForme=31;
UPDATE Forme_BS set bsAttaque = 92 WHERE idSerie=12 AND idForme=34;
UPDATE Forme_BS set bsAttSpe = 85 WHERE idSerie=12 AND idForme=36;
UPDATE Forme_BS set bsAttSpe = 75 WHERE idSerie=12 AND idForme=40;
UPDATE Forme_BS set bsAttSpe = 100 WHERE idSerie=12 AND idForme=45;
UPDATE Forme_BS set bsAttaque = 85 WHERE idSerie=12 AND idForme=62;
UPDATE Forme_BS set bsDefSpe = 85 WHERE idSerie=12 AND idForme=65;
UPDATE Forme_BS set bsDefSpe = 60 WHERE idSerie=12 AND idForme=71;
UPDATE Forme_BS set bsAttaque = 110 WHERE idSerie=12 AND idForme=76;
UPDATE Forme_BS set bsDefense = 75 WHERE idSerie=12 AND idForme=181;
UPDATE Forme_BS set bsDefense = 85 WHERE idSerie=12 AND idForme=182;
UPDATE Forme_BS set bsAttSpe = 50 WHERE idSerie=12 AND idForme=184;
UPDATE Forme_BS set bsDefSpe = 85 WHERE idSerie=12 AND idForme=189;
UPDATE Forme_BS set bsAttSpe = 90 WHERE idSerie=12 AND idForme=267;
UPDATE Forme_BS set bsDefSpe = 63 WHERE idSerie=12 AND idForme=295;
UPDATE Forme_BS set bsDefSpe = 50 WHERE idSerie=12 AND idForme=398;
UPDATE Forme_BS set bsDefense = 55 WHERE idSerie=12 AND idForme=407;
UPDATE Forme_BS set bsAttaque = 100 WHERE idSerie=12 AND idForme=508;
UPDATE Forme_BS set bsAttaque = 105 WHERE idSerie=12 AND idForme=521;
UPDATE Forme_BS set bsDefSpe = 70 WHERE idSerie=12 AND idForme=526;
UPDATE Forme_BS set bsAttaque = 85 WHERE idSerie=12 AND idForme=537;
UPDATE Forme_BS set bsDefSpe = 70 WHERE idSerie=12 AND idForme=542;
UPDATE Forme_BS set bsAttaque = 90 WHERE idSerie=12 AND idForme=545;
UPDATE Forme_BS set bsDefense = 70 WHERE idSerie=12 AND idForme=553;
UPDATE Forme_BS set bsAttaque = 105 WHERE idSerie=12 AND idForme=2113;
//Groupes oeuf des Pokémon G5
UPDATE Forme_GroupeOeuf SET idSerie=12 WHERE idForme IN (SELECT id FROM Forme WHERE idSerie<=12) AND idSerie>=12;
//Types des Pokémon N2B2
UPDATE Forme_Type SET idSerie=12 WHERE idForme IN (SELECT id FROM Forme WHERE idSerie<=12) AND idForme NOT IN (35,36,39,40,122,173,174,175,176,183,184,209,210,280,281,282,298,303,439,468,546,547) AND idSerie>=12;
DELETE FROM Forme_Type WHERE idForme IN (35,36,39,40,122,173,174,175,176,183,184,209,210,280,281,282,298,303,439,468,546,547) AND idSerie=12;
INSERT INTO Forme_Type VALUES (173,10,0,12);
INSERT INTO Forme_Type VALUES (174,10,0,12);
INSERT INTO Forme_Type VALUES (175,10,0,12);
INSERT INTO Forme_Type VALUES (176,10,18,12);
INSERT INTO Forme_Type VALUES (183,4,0,12);
INSERT INTO Forme_Type VALUES (184,4,0,12);
INSERT INTO Forme_Type VALUES (209,10,0,12);
INSERT INTO Forme_Type VALUES (210,10,0,12);
INSERT INTO Forme_Type VALUES (280,13,0,12);
INSERT INTO Forme_Type VALUES (281,13,0,12);
INSERT INTO Forme_Type VALUES (282,13,0,12);
INSERT INTO Forme_Type VALUES (298,10,0,12);
INSERT INTO Forme_Type VALUES (303,1,0,12);
INSERT INTO Forme_Type VALUES (439,13,0,12);
INSERT INTO Forme_Type VALUES (468,10,18,12);
INSERT INTO Forme_Type VALUES (546,11,0,12);
INSERT INTO Forme_Type VALUES (547,11,0,12);
//Groupes Oeuf
UPDATE GroupeOeuf SET idSerie=12;
//Ajustement des objets N2B2
UPDATE Objet_Serie SET idSerie=12 WHERE idObjet IN (101,103,107,109,301,302,304,305,306,307,309,310,311,401,402,403,404,405,406,601,602,603,604,605,606,607,608,609,701,702,703,704,705,706,707,708,709,710,711,713,714,715,716,717,801,802,803,804,805,806,807,808,809,810,811,812,813,814,901,902,903,904,905,906,907,908,909,910,911,912,913,914,915,1001,1002,1003,1004,1005,1006,1007,1008,1009,1011,1012,1101,1102,1103,1104,1105,1106,1107,1108,1110,1111,1112,1113,1114,1202,1203,1204,1205,1206,1207,1208,1209,1210,1211,1212,1305,1306,1307,1308,1309,1310,1311,1312,1313,1314,1315,1316) AND idSerie>=12;
DELETE FROM Objet_Serie WHERE idObjet IN (462,463,464,465);
INSERT INTO Objet_Serie VALUES (462,8,'_04_62_roche_chaude','Roche chaude','Objet de combat permanent','Augmente à 8 tours au lieu de 5 la durée de la pluie invoquée par Zénith','Heat Rock');
INSERT INTO Objet_Serie VALUES (462,13,'_04_62_roche_chaude','Roche chaude','Objet de combat permanent','Augmente à 8 tours au lieu de 5 la durée de la pluie invoquée par Sécheresse ou Zénith','Heat Rock');
INSERT INTO Objet_Serie VALUES (463,8,'_04_63_roche_glace','Roche glace','Objet de combat permanent','Augmente à 8 tours au lieu de 5 la durée de la grêle invoquée par Grêle','Icy Rock');
INSERT INTO Objet_Serie VALUES (463,13,'_04_63_roche_glace','Roche glace','Objet de combat permanent','Augmente à 8 tours au lieu de 5 la durée de la grêle invoquée par Alerte neige ou Grêle','Icy Rock');
INSERT INTO Objet_Serie VALUES (464,8,'_04_64_roche_humide','Roche humide','Objet de combat permanent','Augmente à 8 tours au lieu de 5 la durée de la pluie invoquée par Danse pluie','Damp Rock');
INSERT INTO Objet_Serie VALUES (464,13,'_04_64_roche_humide','Roche humide','Objet de combat permanent','Augmente à 8 tours au lieu de 5 la durée de la pluie invoquée par Crachin ou Danse pluie','Damp Rock');
INSERT INTO Objet_Serie VALUES (465,8,'_04_65_roche_lisse','Roche lisse','Objet de combat permanent','Augmente à 8 tours au lieu de 5 la durée de la tempête de sable invoquée par Tempête de sable','Smooth Rock');
INSERT INTO Objet_Serie VALUES (465,13,'_04_65_roche_lisse','Roche lisse','Objet de combat permanent','Augmente à 8 tours au lieu de 5 la durée de la tempête de sable invoquée par Sable volant ou Tempête de sable','Smooth Rock');
//Aggrégation des capacités de N2B2
UPDATE Attaque_Serie SET idSerie=12 WHERE idSerie=13 AND idAttaque NOT IN (586,332,249,536,58,592,331,302,504,477,444,589,591,524,199,528,590,593,512,595,29,184,522,585,597,478,581,500,316,552,583,268,596,588,584,62,538,264,346,582,112,285,541,521,587,594,291,571) AND idAttaque NOT IN (93,196,146,152,125,16,553,474,607,91,50,102,602,78,453,275,376,241,601,251,97,334,209,131,151,108,32,24,448,382,557,318,140,106,194,454,372,405,103,470,31,510,182,155,378,580,180,227,226,4,309,603,109);
//Capacités qui étaient dans la G5 qui ont changé dans la G6
DELETE FROM Attaque_Serie WHERE idAttaque IN (93,196,146,152,125,16,553,474,607,91,50,102,602,78,453,275,376,241,601,251,97,334,209,131,151,108,32,24,448,382,557,318,140,106,194,454,372,405,103,470,31,510,182,155,378,580,180,227,226,4,309,603,109) AND idSerie=12;
INSERT INTO Attaque_Serie VALUES (93,12,'Tranch''Air',55,95,18,2,'Haut taux de Coup Critique (+ 1)','Sang-froid',4,0,'Une démonstration qui plaît énormément','Air Cutter');
INSERT INTO Attaque_Serie VALUES (196,12,'Assurance',50,100,17,1,'La puissance double si l''adversaire a déjà reçu des dégâts pendant le tour','Intelligence',1,0,'Une démonstration d''autant plus réussie qu''elle est lancée tard','Assurance');
INSERT INTO Attaque_Serie VALUES (146,12,'Aurasphere',90,0,2,2,'Ne peut pas échouer','Beauté',2,0,'Une démonstration qui plaît beaucoup si on l''execute en premier','Aura Sphere');
INSERT INTO Attaque_Serie VALUES (152,12,'Blizzard',120,70,8,2,'Déclenche une tempête pouvant geler l''ennemi.','Beauté',1,3,'Effraie beaucoup le Pokémon qui vient de faire sa démonstration','Blizzard');
INSERT INTO Attaque_Serie VALUES (125,12,'Ecume',20,100,4,2,'Une attaque de bulles pouvant baisser la Vitesse de l''adversaire d''un niveau.','Grâce',4,0,'Une démonstration qui plaît énormément','Bubble');
INSERT INTO Attaque_Serie VALUES (16,12,'Charme',0,100,10,3,'Charme l''ennemi et baisse brusquement son ATTAQUE.','Grâce',2,1,'Effraie énormément le Pokémon qui a l''attention du public','Charm');
INSERT INTO Attaque_Serie VALUES (553,12,'Babil',60,100,18,2,'Rend confus l''adversaire','Grâce',3,0,'Interrompt tous les combos entamés pendant ce tour et les empêche d''être achevés le tour suivant.','Chatter');
INSERT INTO Attaque_Serie VALUES (474,12,'Pince-Masse',90,90,4,1,'Cogne avec une pince. Haut taux de Coup Critique (+1).','Robustesse',3,0,'Une démonstration qui enthousiasme le public de tous les concours','Crabhammer');
INSERT INTO Attaque_Serie VALUES (607,12,'Draco météor',140,90,3,2,'Attaque avec un énorme météore, l''attaque spéciale du Pokémon baisse de deux niveaux','Beauté',6,0,'Une démonstration très plaisante mais le Pokémon sera aisément effrayé par la suite','Draco Meteor');
INSERT INTO Attaque_Serie VALUES (91,12,'Dracochoc',90,100,3,2,'Attaque normale','Beauté',4,0,'Une démonstration qui plaît énormément','Dragon Pulse');
INSERT INTO Attaque_Serie VALUES (50,12,'Eco-Sphere',80,100,11,2,'Peut diminuer la défense spéciale de l''adversaire','Beauté',4,0,'Une démonstration qui plaît énormément','Energy Ball');
INSERT INTO Attaque_Serie VALUES (102,12,'Deflagration',120,85,7,2,'Une explosion qui carbonise tout. Peut brûler l''ennemi.','Beauté',1,0,'Une démonstration qui plaît plus si le public est enthousiaste','Fire Blast');
INSERT INTO Attaque_Serie VALUES (602,12,'Aire de feu',50,100,7,2,'Entoure l''ennemi d''une aire de feu, fonctionne encore mieux avec les autres capacités "aires"','Beauté',2,0,'Une démonstration qui enthousiasme le public de tous les concours','Fire Pledge');
INSERT INTO Attaque_Serie VALUES (78,12,'Lance-Flamme',95,100,7,2,'10 % de chance de brûler le Pokémon défenseur.','Beauté',4,0,'Une démonstration qui plaît énormément','Flamethrower');
INSERT INTO Attaque_Serie VALUES (453,12,'Souffle glacé',40,90,8,2,'Un souflle froid blesse l''ennemi. L''effet est toujours critique.','Beauté',4,0,'Si la démonstration ne correspond pas au concours, le public perd tout enthousiasme','Frost Breath');
INSERT INTO Attaque_Serie VALUES (275,12,'Taillade',20,95,9,1,'Une attaque qui s''intensifie après chaque coup.','Sang-froid',3,0,'Une démonstration qui enthousiasme le public de tous les concours','Fury Cutter');
INSERT INTO Attaque_Serie VALUES (376,12,'Prescience',100,100,13,2,'Accumule de l''énergie pour frapper 2 tours plus tard.','Intelligence',2,0,'Une démonstration qui plaît si elle est du même type que celle du Pokémon précédent','Future Sight');
INSERT INTO Attaque_Serie VALUES (241,12,'Regard médusant',0,90,10,3,'Intimide l''ennemi et le paralyse de terreur.','Robustesse',1,3,'Effraie beaucoup le Pokémon qui vient de faire sa démonstration','Glare');
INSERT INTO Attaque_Serie VALUES (601,12,'Aire d''herbe',50,100,11,2,'Entoure l''ennemi d''une aire d''herbe, fonctionne encore mieux avec les autres capacités "aires"','Beauté',2,0,'Une démonstration qui enthousiasme le public de tous les concours','Grass Pledge');
INSERT INTO Attaque_Serie VALUES (251,12,'Detricanon',120,70,12,1,'Possède 30% de chance d''empoisonner l''adversaire.','Robustesse',2,1,'Effraie beaucoup tous les Pokémon qui ont eu du succès','Gunk Shot');
INSERT INTO Attaque_Serie VALUES (97,12,'Canicule',100,90,7,2,'Un souffle ardent ayant 10 % de chance de brûler l''ennemi.','Beauté',2,2,'Effraie tous les Pokémon qui ont fait leur démonstration','Heat Wave');
INSERT INTO Attaque_Serie VALUES (334,12,'Chatiment',50,100,16,2,'Attaque acharnée qui cause davantage de dégâts à l''ennemi s''il a un problème de statut.','Intelligence',2,1,'Effraie énormément les Pokémon qui ont fait une démonstration du même type','Hex');
INSERT INTO Attaque_Serie VALUES (209,12,'Vent Violent',120,70,18,2,'Le lanceur déclenche une tempête de vents violents qui s''abat sur l''ennemi. Peut aussi le rendre confus.','Robustesse',2,1,'Effraie beaucoup tous les Pokémon qui ont eu du succès','Hurricane');
INSERT INTO Attaque_Serie VALUES (131,12,'Hydrocanon',120,80,4,2,'Envoie un puissant jet d''eau pour frapper l''ennemi.','Beauté',1,0,'Une démonstration qui plaît plus si le public est enthousiaste','Hydro Pump');
INSERT INTO Attaque_Serie VALUES (151,12,'Laser Glace',95,100,8,2,'Envoie un rayon de glace pouvant geler l''ennemi.','Beauté',1,4,'Effraie beaucoup le Pokémon qui vient de faire sa démonstration','Ice Beam');
INSERT INTO Attaque_Serie VALUES (108,12,'Calcination',30,100,7,2,'Des flammes calcinent l''ennemi. S''il tient une baie, elle est brûlée et devient inutilisable.','Robustesse',3,0,'Interrompt tous les combos entamés pendant ce tour et les empêche d''être achevés le tour suivant.','Incinerate');
INSERT INTO Attaque_Serie VALUES (32,12,'Sabotage',20,100,17,1,'Frappe l''objet tenu pour le rendre inutilisable.','Intelligence',2,3,'Effraie le Pokémon qui vient de faire sa démonstration','Knock Off');
INSERT INTO Attaque_Serie VALUES (24,12,'Tempeteverte',140,90,11,2,'Diminue l''Attaque Spéciale du lanceur de deux niveaux.','Beauté',6,0,'Une démonstration très plaisante mais le Pokémon sera aisément effrayé par la suite','Leaf Storm');
INSERT INTO Attaque_Serie VALUES (448,12,'Lechouille',20,100,16,1,'Blesse avec un long coup de langue. Peut paralyser.','Grâce',2,3,'Effraie le Pokémon qui vient de faire sa démonstration','Lick');
INSERT INTO Attaque_Serie VALUES (382,12,'Balayette',60,100,2,1,'Un coup rapide qui vise les pieds de l''ennemi et diminue sa Vitesse.','Intelligence',2,3,'Evite d''être effrayé par les autres Pokémon','Low Sweep');
INSERT INTO Attaque_Serie VALUES (557,12,'Vortex Magma',120,75,7,2,'Piège l''adversaire','Robustesse',3,0,'Rend le public moins enthousiaste pendant un certain temps après cette démonstration','Magma Storm');
INSERT INTO Attaque_Serie VALUES (318,12,'Poing Meteor',100,85,1,1,'Coup de poing météore. Peut augmenter l''ATTAQUE.','Sang-froid',3,0,'Une démonstration qui plaît énormément','Meteor Mash');
INSERT INTO Attaque_Serie VALUES (140,12,'Ocroupi',95,85,4,2,'Attaque d''eau croupie. Peut baisser la précision.','Robustesse',2,2,'Effraie tous les Pokémon qui ont fait leur démonstration','Muddy Water');
INSERT INTO Attaque_Serie VALUES (106,12,'Surchauffe',140,90,7,2,'Attaque à pleine puissance, mais baisse fortement ATQ. SPE.','Beauté',6,0,'Une démonstration très plaisante mais le Pokémon sera aisément effrayé par la suite','Overheat');
INSERT INTO Attaque_Serie VALUES (194,12,'Dard-Nuee',14,85,9,1,'Envoie des dards qui frappent 2 à 5 fois.','Sang-froid',1,0,'Le lanceur reçoit aléatoirement entre 1 et 8 coeurs supplémentaires.','Pin Missile');
INSERT INTO Attaque_Serie VALUES (454,12,'Gaz Toxik',0,80,12,3,'Enveloppe l''ennemi d''un gaz toxique. Empoisonne l''adversaire.','Intelligence',3,0,'Interrompt tous les combos entamés pendant ce tour et les empêche d''être achevés le tour suivant.','Poison Gas');
INSERT INTO Attaque_Serie VALUES (372,12,'Rayon Gemme',70,100,14,2,'Attaque normale','Beauté',4,0,'Une démonstration qui plaît énormément','Power Gem');
INSERT INTO Attaque_Serie VALUES (405,12,'Echange Psy',0,90,13,3,'Donne le statut du lanceur à l''adversaire','Intelligence',2,0,'Une démonstration qui plaît beaucoup si on l''execute en dernier','Psycho Shift');
INSERT INTO Attaque_Serie VALUES (103,12,'Tomberoche',50,80,14,1,'Immobilise l''ennemi ave des rochers. Baisse la VITESSE.','Intelligence',3,0,'Interrompt tous les combos entamés pendant ce tour et les empêche d''être achevés le tour suivant.','Rock Tomb');
INSERT INTO Attaque_Serie VALUES (470,12,'Puredpois',20,70,12,2,'Un gaz nocif pouvant empoisonner l''ennemi.','Robustesse',4,0,'Une démonstration qui plaît énormément','Smog');
INSERT INTO Attaque_Serie VALUES (31,12,'Ronflement',40,100,10,2,'Attaque sonore qui ne peut être lancée qu''endormi.','Grâce',4,0,'Si la démonstration ne correspond pas au concours, le public perd tout enthousiasme','Snore');
INSERT INTO Attaque_Serie VALUES (510,12,'Yama Arashi',40,100,2,1,'Un coup très puissant dont l''effet est toujours critique.','Sang-froid',2,0,'Une démonstration qui enthousiasme le public de tous les concours','Storm Throw');
INSERT INTO Attaque_Serie VALUES (182,12,'Survinsecte',30,100,9,2,'Le lanceur résiste et attaque. Baisse l''Attaque Spéciale de l''ennemi.','Grâce',2,0,'Une démonstration qui plaît beaucoup si on l''execute en dernier','Struggle Bug');
INSERT INTO Attaque_Serie VALUES (155,12,'Surf',95,100,4,2,'Crée une énorme vague qui s''écrase sur l''ennemi.','Beauté',2,2,'Effraie tous les Pokémon qui ont fait leur démonstration','Surf');
INSERT INTO Attaque_Serie VALUES (378,12,'Synchropeine',70,100,13,2,'Des ondes mystérieuses blessent tous les Pokémon alentour qui sont du même type que le lanceur.','Intelligence',2,0,'Une démonstration qui plaît si elle est du même type que celle du Pokémon précédent','Synchronoise');
INSERT INTO Attaque_Serie VALUES (580,12,'TechnoBuster',85,100,10,2,'Le lanceur projette un rayon lumineux sur l''ennemi. Le type varie selon le Module que tient le lanceur.','Sang-froid',1,0,'Une démonstration qui plaît énormément si le Pokémon est confiant','Techno Blast');
INSERT INTO Attaque_Serie VALUES (180,12,'Larcin',40,100,17,1,'Peut voler l''objet tenu par l''ennemi pendant l''attaque.','Robustesse',1,0,'Dépent de la façon dont la démonstration du Pokémon précédent se passe','Thief');
INSERT INTO Attaque_Serie VALUES (227,12,'Fatal-Foudre',120,70,5,2,'Une attaque foudroyante pouvant paralyser l''ennemi.','Sang-froid',1,0,'Une démonstration qui plaît plus si le public est enthousiaste','Thunder');
INSERT INTO Attaque_Serie VALUES (226,12,'Tonnerre',95,100,5,2,'Forte attaque électrique pouvant paralyser l''ennemi.','Sang-froid',4,0,'Une démonstration qui plaît énormément','Thunderbolt');
INSERT INTO Attaque_Serie VALUES (4,12,'Fouet Lianes',35,100,11,1,'Fouette l''ennemi avec de fines lianes.','Sang-froid',4,0,'Une démonstration qui plaît énormément','Vine Whip');
INSERT INTO Attaque_Serie VALUES (309,12,'Reveil Force',60,100,2,1,'La puissance est doublée si l''adversaire est endormi, soigne le sommeil','Robustesse',3,0,'Dépent de la façon dont la démonstration du Pokémon précédent se passe','Wake-Up Slap');
INSERT INTO Attaque_Serie VALUES (603,12,'Aire d''eau',50,100,4,2,'Entoure l''ennemi d''une aire d''eau, fonctionne encore mieux avec les autres capacités "aires"','Beauté',2,0,'Une démonstration qui enthousiasme le public de tous les concours','Water Pledge');
INSERT INTO Attaque_Serie VALUES (109,12,'Feu Follet',0,75,7,3,'Inflige une douloureuse brûlure à l''ennemi.','Beauté',3,0,'Interrompt tous les combos entamés pendant ce tour et les empêche d''être achevés le tour suivant.','Will-O-Wisp');
//Capacités qui étaient dans la G1 qui ont changé dans la G6
DELETE FROM Attaque_Serie WHERE idAttaque IN (15,65,170,469);
INSERT INTO Attaque_Serie VALUES (15,1,'Coud''Krane',100,100,10,1,'Rentre la tête et attaque au tour suivant.','Robustesse',3,0,'Dépent de la façon dont la démonstration du Pokémon précédent se passe','Skull Bash');
INSERT INTO Attaque_Serie VALUES (15,13,'Coud''Krane',130,100,10,1,'Rentre la tête et attaque au tour suivant.','Robustesse',3,0,'Dépent de la façon dont la démonstration du Pokémon précédent se passe','Skull Bash');
INSERT INTO Attaque_Serie VALUES (65,1,'Hurlement',0,100,10,3,'Fait fuir l''ennemi pour mettre fin au combat. Contre un dresseur, fait venir un autre Pokémon de l''équipe adverse.','Sang-froid',3,0,'Permet de faire la prochaine démonstration plus tard au tour suivant','Roar');
INSERT INTO Attaque_Serie VALUES (65,13,'Hurlement',0,0,10,3,'Fait fuir l''ennemi pour mettre fin au combat. Contre un dresseur, fait venir un autre Pokémon de l''équipe adverse.','Sang-froid',3,0,'Permet de faire la prochaine démonstration plus tard au tour suivant','Roar');
INSERT INTO Attaque_Serie VALUES (170,1,'Cyclone',0,100,10,3,'Envoie une rafale de vent et met fin au combat. Contre un dresseur, fait venir un autre Pokémon de l''équipe adverse.','Intelligence',3,0,'Permet de faire la prochaine démonstration plus tard au tour suivant','Whirlwind');
INSERT INTO Attaque_Serie VALUES (170,13,'Cyclone',0,0,10,3,'Envoie une rafale de vent et met fin au combat. Contre un dresseur, fait venir un autre Pokémon de l''équipe adverse.','Intelligence',3,0,'Permet de faire la prochaine démonstration plus tard au tour suivant','Whirlwind');
INSERT INTO Attaque_Serie VALUES (469,1,'Vague Psy',0,80,13,2,'Envoie une onde psychique d''intensité variable.','Intelligence',1,0,'Le lanceur reçoit aléatoirement entre 1 et 8 coeurs supplémentaires.','Psywave');
INSERT INTO Attaque_Serie VALUES (469,13,'Vague Psy',0,100,13,2,'Envoie une onde psychique d''intensité variable.','Intelligence',1,0,'Le lanceur reçoit aléatoirement entre 1 et 8 coeurs supplémentaires.','Psywave');
//Correction nomSD de capas
UPDATE Attaque_Serie SET nomSD='Frost Breath' WHERE idAttaque=453;
UPDATE Attaque_Serie SET nomSD='Hydro Cannon' WHERE idAttaque=606;
//Correction Puissance cachée
DELETE FROM Attaque_Serie WHERE idAttaque=35;
INSERT INTO Attaque_Serie VALUES (35,12,'Puissance Cachée',0,100,10,2,'Le type et la puissance de l''attaque dépendent des IV du lanceur.','Intelligence',3,0,'Une démonstration qui enthousiasme le public de tous les concours','Hidden Power');
INSERT INTO Attaque_Serie VALUES (35,13,'Puissance Cachée',60,100,10,2,'Le type de l''attaque dépend des IV du lanceur.','Intelligence',3,0,'Une démonstration qui enthousiasme le public de tous les concours','Hidden Power');
//Correction Rayon lune
DELETE FROM Attaque_Serie WHERE idAttaque=315;
INSERT INTO Attaque_Serie VALUES (315,12,'Rayon Lune',0,0,10,3,'Restaure les PV. Varie suivant le temps.','Beauté',1,0,'Le lanceur reçoit aléatoirement entre 1 et 8 coeurs supplémentaires.','Moonlight');
INSERT INTO Attaque_Serie VALUES (315,13,'Rayon Lune',0,0,6,3,'Restaure les PV. Varie suivant le temps.','Beauté',1,0,'Le lanceur reçoit aléatoirement entre 1 et 8 coeurs supplémentaires.','Moonlight');
//Correction Stimulant
DELETE FROM Attaque_Serie WHERE idAttaque=387;
INSERT INTO Attaque_Serie VALUES (387,12,'Stimulant',60,100,10,1,'Double de puissance si la cible est paralysée qui sera guérie','Robustesse',3,0,'Dépent de la façon dont la démonstration du Pokémon précédent se passe','Smelling Salts');
INSERT INTO Attaque_Serie VALUES (387,13,'Stimulant',70,100,10,1,'Double de puissance si la cible est paralysée qui sera guérie','Robustesse',3,0,'Dépent de la façon dont la démonstration du Pokémon précédent se passe','Smelling Salts');
//Correction Doux baiser
DELETE FROM Attaque_Serie WHERE idAttaque=523;
INSERT INTO Attaque_Serie VALUES (523,12,'Doux Baiser',0,75,10,3,'Demande un bisou grimaçant. Rend l''adversaire confus.','Grâce',2,0,'Peut rendre les Pokémon suivants nerveux et les empêcher d''utiliser leurs capacités.','Sweet Kiss');
INSERT INTO Attaque_Serie VALUES (523,13,'Doux Baiser',0,75,6,3,'Demande un bisou grimaçant. Rend l''adversaire confus.','Grâce',2,0,'Peut rendre les Pokémon suivants nerveux et les empêcher d''utiliser leurs capacités.','Sweet Kiss');
//Correction Detritus
DELETE FROM Attaque_Serie WHERE idAttaque=26;
INSERT INTO Attaque_Serie VALUES (26,1,'Detritus',65,100,12,1,'Blesse en envoyant des détritus. Peut empoisonner.','Robustesse',2,3,'Effraie le Pokémon qui vient de faire sa démonstration','Sludge');
INSERT INTO Attaque_Serie VALUES (26,12,'Detritus',65,100,12,2,'Blesse en envoyant des détritus. Peut empoisonner.','Robustesse',2,3,'Effraie le Pokémon qui vient de faire sa démonstration','Sludge');