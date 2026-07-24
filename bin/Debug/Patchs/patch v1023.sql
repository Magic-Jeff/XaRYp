//Changer version
UPDATE Version SET version=1023;
//Ajout des sigles pour les séries
UPDATE Serie SET sigle='BRV' WHERE id=1;
UPDATE Serie SET sigle='Jaune' WHERE id=2;
UPDATE Serie SET sigle='OA' WHERE id=3;
UPDATE Serie SET sigle='Crystal' WHERE id=4;
UPDATE Serie SET sigle='RS' WHERE id=5;
UPDATE Serie SET sigle='RFVF' WHERE id=6;
UPDATE Serie SET sigle='Emeraude' WHERE id=7;
UPDATE Serie SET sigle='DP' WHERE id=8;
UPDATE Serie SET sigle='HGSS' WHERE id=9;
UPDATE Serie SET sigle='Platine' WHERE id=10;
UPDATE Serie SET sigle='NB' WHERE id=11;
UPDATE Serie SET sigle='N2B2' WHERE id=12;
UPDATE Serie SET sigle='XY' WHERE id=13;
UPDATE Serie SET sigle='RoSa' WHERE id=14;
UPDATE Serie SET sigle='SL' WHERE id=15;
//Correction hautes herbes en marche dans grotte
UPDATE Forme_Localisation SET idMethode=19 WHERE idLocalisation IN (105,107,113,114,115,119,120,147,150,205,207,213,214,215,219,220,247,250,1306,1307,1309,1310,1312,1403,1404,1424,1425,1426,1431,1433,1452,1453,1454,1461) AND idMethode=4;
UPDATE Forme_Localisation SET idMethode=19 WHERE idLocalisation = 1428 AND idMethode=4 AND idForme IN (353,355) AND commentaire LIKE '%Intérieur%';
//Correction hautes herbes en grandes herbes
UPDATE Forme_Localisation SET idMethode=3 WHERE idLocalisation = 1207 AND idMethode=4;
UPDATE Forme_Localisation SET idMethode=15 WHERE idLocalisation = 1207 AND idMethode=14;
//Suppression des descriptions attaques en trop
DELETE FROM Attaque_Serie WHERE idAttaque IN (78,102,125,131,151,155,194,226,227,448) AND idSerie=12;
//Ajout capacité Mains jointes
DELETE FROM Attaque WHERE id=616;
INSERT INTO Attaque VALUES (616,'Hold Hands');
DELETE FROM Attaque_Serie WHERE idAttaque=616;
INSERT INTO Attaque_Serie VALUES (616,13,'Mains jointes',0,0,10,3,'Le lanceur et un allié se tiennent la main, cela les rend plus heureux.','Hold Hands');
DELETE FROM Forme_Attaque WHERE idAttaque=616;
INSERT INTO Forme_Attaque VALUES (6,13,616,7,'Event');
INSERT INTO Forme_Attaque VALUES (6,14,616,7,'Event');
INSERT INTO Forme_Attaque VALUES (25,13,616,7,'Event');
INSERT INTO Forme_Attaque VALUES (25,14,616,7,'Event');
INSERT INTO Forme_Attaque VALUES (2150,13,616,7,'Event');
INSERT INTO Forme_Attaque VALUES (2150,14,616,7,'Event');
//Ajout capacité Etrennes
DELETE FROM Attaque WHERE id=617;
INSERT INTO Attaque VALUES (617,'Happy Hour');
DELETE FROM Attaque_Serie WHERE idAttaque=617;
INSERT INTO Attaque_Serie VALUES (617,13,'Etrennes',0,0,10,3,'Double les gains à la fin du combat, ne marche qu''une fois par combat.','Happy Hour');
DELETE FROM Forme_Attaque WHERE idAttaque=617;
INSERT INTO Forme_Attaque VALUES (25,13,617,7,'Event');
INSERT INTO Forme_Attaque VALUES (25,14,617,7,'Event');
INSERT INTO Forme_Attaque VALUES (129,13,617,7,'Event');
INSERT INTO Forme_Attaque VALUES (129,14,617,7,'Event');
INSERT INTO Forme_Attaque VALUES (225,13,617,7,'Event');
INSERT INTO Forme_Attaque VALUES (225,14,617,7,'Event');
INSERT INTO Forme_Attaque VALUES (385,13,617,7,'Event');
INSERT INTO Forme_Attaque VALUES (385,14,617,7,'Event');
INSERT INTO Forme_Attaque VALUES (686,13,617,7,'Event');
INSERT INTO Forme_Attaque VALUES (686,14,617,7,'Event');
//Ajout capacité Coup victoire
DELETE FROM Attaque WHERE id=618;
INSERT INTO Attaque VALUES (618,'V-create');
DELETE FROM Attaque_Serie WHERE idAttaque=618;
INSERT INTO Attaque_Serie VALUES (618,12,'Coup Victoire',180,95,7,1,'Réduit la défense, la défense spéciale et la vitesse de l''utilisateur.','V-create');
DELETE FROM Forme_Attaque WHERE idAttaque=618;
INSERT INTO Forme_Attaque VALUES (494,11,618,7,'Event');
INSERT INTO Forme_Attaque VALUES (494,12,618,7,'Event');
INSERT INTO Forme_Attaque VALUES (494,13,618,7,'Event');
INSERT INTO Forme_Attaque VALUES (494,14,618,7,'Event');
INSERT INTO Forme_Attaque VALUES (384,11,618,7,'Event');
INSERT INTO Forme_Attaque VALUES (384,12,618,7,'Event');
//Ajout capacité Célébration
DELETE FROM Attaque WHERE id=619;
INSERT INTO Attaque VALUES (619,'Celebrate');
DELETE FROM Attaque_Serie WHERE idAttaque=619;
INSERT INTO Attaque_Serie VALUES (619,13,'Célébration',0,0,10,3,'Ne fait rien d''autre que féliciter le joueur.','Celebrate');
DELETE FROM Forme_Attaque WHERE idAttaque=619;
INSERT INTO Forme_Attaque VALUES (25,13,619,7,'Event');
INSERT INTO Forme_Attaque VALUES (25,14,619,7,'Event');
INSERT INTO Forme_Attaque VALUES (129,13,619,7,'Event');
INSERT INTO Forme_Attaque VALUES (129,14,619,7,'Event');
INSERT INTO Forme_Attaque VALUES (133,13,619,7,'Event');
INSERT INTO Forme_Attaque VALUES (133,14,619,7,'Event');
INSERT INTO Forme_Attaque VALUES (134,13,619,7,'Event');
INSERT INTO Forme_Attaque VALUES (134,14,619,7,'Event');
INSERT INTO Forme_Attaque VALUES (135,13,619,7,'Event');
INSERT INTO Forme_Attaque VALUES (135,14,619,7,'Event');
INSERT INTO Forme_Attaque VALUES (136,13,619,7,'Event');
INSERT INTO Forme_Attaque VALUES (136,14,619,7,'Event');
INSERT INTO Forme_Attaque VALUES (196,13,619,7,'Event');
INSERT INTO Forme_Attaque VALUES (196,14,619,7,'Event');
INSERT INTO Forme_Attaque VALUES (197,13,619,7,'Event');
INSERT INTO Forme_Attaque VALUES (197,14,619,7,'Event');
INSERT INTO Forme_Attaque VALUES (250,13,619,7,'Event');
INSERT INTO Forme_Attaque VALUES (250,14,619,7,'Event');
INSERT INTO Forme_Attaque VALUES (470,13,619,7,'Event');
INSERT INTO Forme_Attaque VALUES (470,14,619,7,'Event');
INSERT INTO Forme_Attaque VALUES (471,13,619,7,'Event');
INSERT INTO Forme_Attaque VALUES (471,14,619,7,'Event');
INSERT INTO Forme_Attaque VALUES (700,13,619,7,'Event');
INSERT INTO Forme_Attaque VALUES (700,14,619,7,'Event');
//Correction attaques XY
UPDATE Attaque_Serie SET idSerie=13 WHERE idAttaque IN (598,599,600);
//Correction trancherbe
DELETE FROM Attaque_Serie WHERE idAttaque=8 AND idSerie=11;
INSERT INTO Attaque_Serie VALUES (8,11,'Tranch''Herbe',55,95,11,1,'Tranche avec des feuilles. Taux de critiques élevé. (+1)','Razor Leaf');
//Correction ombre nocturne
DELETE FROM Attaque_Serie WHERE idAttaque=466 AND idSerie=13;
INSERT INTO Attaque_Serie VALUES (466,13,'Ombre noctune',0,100,16,2,'Inflige des dégâts selon le niveau du lanceur.','Night Shade');
//Edition des attaques NB
UPDATE Attaque_Serie SET idSerie=11 WHERE idSerie=12 AND idAttaque NOT IN (611,612,609);
//Edition des BS NB
UPDATE Forme_BS SET idSerie=11 WHERE idSerie=12 AND idForme NOT IN (2125,2126,2127,2128,2129,2130);
//Edition des formes NB
UPDATE Forme SET idSerie=11 WHERE idSerie=12 AND id NOT IN (2125,2126,2127,2128,2129,2130);
//Edition des évolution NB
UPDATE Evolution SET idSerie=12 WHERE idSerie=11 AND idForme IN (2125,2126,2127,2128,2129,2130) OR idEvolution IN (2125,2126,2127,2128,2129,2130);
//Edition des groupes oeuf NB
UPDATE GroupeOeuf SET idSerie=11;
//Edition des objets NB
UPDATE Objet_Serie SET idSerie=11 WHERE idSerie=12;
//Correction du talent SD défaitiste
UPDATE Talent_Serie SET nomSD = 'Defeatist' WHERE idTalent = 162;
//Insérer les sous localisations
DELETE FROM SousLocalisation;
INSERT INTO SousLocalisation VALUES ( 0,'');
INSERT INTO SousLocalisation VALUES ( 1,'Rez-de-chaussée');
INSERT INTO SousLocalisation VALUES ( 2,'1er étage');
INSERT INTO SousLocalisation VALUES ( 3,'2ème étage');
INSERT INTO SousLocalisation VALUES ( 4,'3ème étage');
INSERT INTO SousLocalisation VALUES ( 5,'4ème étage');
INSERT INTO SousLocalisation VALUES ( 6,'5ème étage');
INSERT INTO SousLocalisation VALUES ( 7,'6ème étage');
INSERT INTO SousLocalisation VALUES ( 8,'7ème étage');
INSERT INTO SousLocalisation VALUES ( 9,'1er sous-sol');
INSERT INTO SousLocalisation VALUES (10,'2ème sous-sol');
INSERT INTO SousLocalisation VALUES (11,'3ème sous-sol');
INSERT INTO SousLocalisation VALUES (12,'4ème sous-sol');
INSERT INTO SousLocalisation VALUES (13,'Zone 1');
INSERT INTO SousLocalisation VALUES (14,'Zone 2');
INSERT INTO SousLocalisation VALUES (15,'Zone 3');
INSERT INTO SousLocalisation VALUES (16,'Zone 4');
INSERT INTO SousLocalisation VALUES (17,'Zone Nord');
INSERT INTO SousLocalisation VALUES (18,'Zone Sud');
INSERT INTO SousLocalisation VALUES (19,'Zone Est');
INSERT INTO SousLocalisation VALUES (20,'Zone Ouest');
INSERT INTO SousLocalisation VALUES (21,'Zone Nord Est');
INSERT INTO SousLocalisation VALUES (22,'Zone Nord Ouest');
INSERT INTO SousLocalisation VALUES (23,'Zone Sud Est');
INSERT INTO SousLocalisation VALUES (24,'Zone Sud Ouest');
INSERT INTO SousLocalisation VALUES (25,'Entrée');
INSERT INTO SousLocalisation VALUES (26,'Extérieur');
INSERT INTO SousLocalisation VALUES (27,'Intérieur');
INSERT INTO SousLocalisation VALUES (28,'Sommet');
INSERT INTO SousLocalisation VALUES (29,'Fond');
INSERT INTO SousLocalisation VALUES (30,'Bibliothèque');
INSERT INTO SousLocalisation VALUES (31,'Forêt');
INSERT INTO SousLocalisation VALUES (32,'Forêt souterraine');
INSERT INTO SousLocalisation VALUES (33,'Partie centrale');
INSERT INTO SousLocalisation VALUES (34,'Désert');
INSERT INTO SousLocalisation VALUES (35,'Sous l''eau');
//Remise à niveau Localisation 250
DELETE FROM Forme_Localisation WHERE idLocalisation = 250;
INSERT INTO Forme_Localisation VALUES (92,250,19,18,25,0,0,0,'','95%',0,3);
INSERT INTO Forme_Localisation VALUES (92,250,19,18,25,0,0,0,'','95%',0,4);
INSERT INTO Forme_Localisation VALUES (92,250,19,21,27,0,0,0,'','90%',0,5);
INSERT INTO Forme_Localisation VALUES (92,250,19,21,27,0,0,0,'','90%',0,6);
INSERT INTO Forme_Localisation VALUES (92,250,19,23,29,0,0,0,'','90%',0,7);
INSERT INTO Forme_Localisation VALUES (104,250,19,20,20,0,0,0,'','5%',0,5);
INSERT INTO Forme_Localisation VALUES (104,250,19,20,20,0,0,0,'','5%',0,6);
INSERT INTO Forme_Localisation VALUES (104,250,19,24,24,0,0,0,'','5%',0,7);
INSERT INTO Forme_Localisation VALUES (93,250,19,20,25,0,0,0,'','5%',0,3);
INSERT INTO Forme_Localisation VALUES (93,250,19,20,25,0,0,0,'','5%',0,4);
INSERT INTO Forme_Localisation VALUES (93,250,19,22,27,0,0,0,'','5%',0,5);
INSERT INTO Forme_Localisation VALUES (93,250,19,22,27,0,0,0,'','5%',0,6);
INSERT INTO Forme_Localisation VALUES (93,250,19,24,29,0,0,0,'','5%',0,7);
//Ajout volcanion
UPDATE Forme SET Genre=9999, NomSD='Volcanion', Poids=1.7, Taille=195.0, Couleur='Rouge' WHERE id=721;
UPDATE Forme_BS SET bsPV=80, bsAttaque=110, bsDefense=120, bsAttSpe=130, bsDefSpe=90, bsVitesse=70 WHERE idForme=721;
UPDATE Forme_Talent SET idTalent1=54 WHERE idForme=721;
DELETE FROM Forme_Type WHERE idForme=721;
INSERT INTO Forme_Type VALUES (721,7,4,13);
//Ajout Steam Eruption
UPDATE Attaque_Serie SET nom='Jet de vapeur', puissance=110, précision=95, type=4, genre=2, description='Envoi un jet d''eau bouillant pouvant brûler l''adversaire' WHERE idAttaque=600;
//Attaques Communes XY RoSa Volcanion
DELETE FROM Forme_Attaque WHERE idForme=721;
INSERT INTO Forme_Attaque VALUES (721,13,600,1,'Nv  1');
INSERT INTO Forme_Attaque VALUES (721,13,89,1,'Nv  1');
INSERT INTO Forme_Attaque VALUES (721,13,7,1,'Nv  1');
INSERT INTO Forme_Attaque VALUES (721,13,134,1,'Nv  8');
INSERT INTO Forme_Attaque VALUES (721,13,133,1,'Nv 11');
INSERT INTO Forme_Attaque VALUES (721,13,105,1,'Nv 15');
INSERT INTO Forme_Attaque VALUES (721,13,127,1,'Nv 21');
INSERT INTO Forme_Attaque VALUES (721,13,435,1,'Nv 28');
INSERT INTO Forme_Attaque VALUES (721,13,153,1,'Nv 32');
INSERT INTO Forme_Attaque VALUES (721,13,418,1,'Nv 40');
INSERT INTO Forme_Attaque VALUES (721,13,293,1,'Nv 46');
INSERT INTO Forme_Attaque VALUES (721,13,131,1,'Nv 50');
INSERT INTO Forme_Attaque VALUES (721,13,89,1,'Nv 58');
INSERT INTO Forme_Attaque VALUES (721,13,106,1,'Nv 65');
INSERT INTO Forme_Attaque VALUES (721,13,430,1,'Nv 76');
INSERT INTO Forme_Attaque VALUES (721,13,600,1,'Nv 85');
INSERT INTO Forme_Attaque VALUES (721,13,65,4,'CT 05');
INSERT INTO Forme_Attaque VALUES (721,13,33,4,'CT 06');
INSERT INTO Forme_Attaque VALUES (721,13,35,4,'CT 10');
INSERT INTO Forme_Attaque VALUES (721,13,36,4,'CT 11');
INSERT INTO Forme_Attaque VALUES (721,13,66,4,'CT 15');
INSERT INTO Forme_Attaque VALUES (721,13,38,4,'CT 17');
INSERT INTO Forme_Attaque VALUES (721,13,40,4,'CT 21');
INSERT INTO Forme_Attaque VALUES (721,13,41,4,'CT 22');
INSERT INTO Forme_Attaque VALUES (721,13,160,4,'CT 23');
INSERT INTO Forme_Attaque VALUES (721,13,67,4,'CT 26');
INSERT INTO Forme_Attaque VALUES (721,13,42,4,'CT 27');
INSERT INTO Forme_Attaque VALUES (721,13,101,4,'CT 31');
INSERT INTO Forme_Attaque VALUES (721,13,43,4,'CT 32');
INSERT INTO Forme_Attaque VALUES (721,13,259,4,'CT 34');
INSERT INTO Forme_Attaque VALUES (721,13,78,4,'CT 35');
INSERT INTO Forme_Attaque VALUES (721,13,44,4,'CT 36');
INSERT INTO Forme_Attaque VALUES (721,13,279,4,'CT 37');
INSERT INTO Forme_Attaque VALUES (721,13,102,4,'CT 38');
INSERT INTO Forme_Attaque VALUES (721,13,45,4,'CT 42');
INSERT INTO Forme_Attaque VALUES (721,13,105,4,'CT 43');
INSERT INTO Forme_Attaque VALUES (721,13,46,4,'CT 44');
INSERT INTO Forme_Attaque VALUES (721,13,48,4,'CT 48');
INSERT INTO Forme_Attaque VALUES (721,13,106,4,'CT 50');
INSERT INTO Forme_Attaque VALUES (721,13,118,4,'CT 52');
INSERT INTO Forme_Attaque VALUES (721,13,153,4,'CT 55');
INSERT INTO Forme_Attaque VALUES (721,13,107,4,'CT 56');
INSERT INTO Forme_Attaque VALUES (721,13,108,4,'CT 59');
INSERT INTO Forme_Attaque VALUES (721,13,109,4,'CT 61');
INSERT INTO Forme_Attaque VALUES (721,13,430,4,'CT 64');
INSERT INTO Forme_Attaque VALUES (721,13,68,4,'CT 68');
INSERT INTO Forme_Attaque VALUES (721,13,288,4,'CT 71');
INSERT INTO Forme_Attaque VALUES (721,13,154,4,'CT 74');
INSERT INTO Forme_Attaque VALUES (721,13,69,4,'CT 78');
INSERT INTO Forme_Attaque VALUES (721,13,111,4,'CT 80');
INSERT INTO Forme_Attaque VALUES (721,13,54,4,'CT 87');
INSERT INTO Forme_Attaque VALUES (721,13,55,4,'CT 88');
INSERT INTO Forme_Attaque VALUES (721,13,56,4,'CT 90');
INSERT INTO Forme_Attaque VALUES (721,13,158,4,'CT 91');
INSERT INTO Forme_Attaque VALUES (721,13,58,4,'CT100');
INSERT INTO Forme_Attaque VALUES (721,13,59,4,'CS 01');
INSERT INTO Forme_Attaque VALUES (721,13,60,4,'CS 04');
//Copie attaques XY vers RoSa
INSERT INTO Forme_Attaque SELECT idForme,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=721;
//Attaques XY Volcanion
INSERT INTO Forme_Attaque VALUES (721,13,61,4,'CT 94');
//Attaques RoSa Volcanion
INSERT INTO Forme_Attaque VALUES (721,14,57,4,'CT 94');
INSERT INTO Forme_Attaque VALUES (721,14,61,4,'CS 06');
INSERT INTO Forme_Attaque VALUES (721,14,286,3,'MoveTutor');
INSERT INTO Forme_Attaque VALUES (721,14,97,3,'MoveTutor');
INSERT INTO Forme_Attaque VALUES (721,14,31,3,'MoveTutor');
INSERT INTO Forme_Attaque VALUES (721,14,292,3,'MoveTutor');
INSERT INTO Forme_Attaque VALUES (721,14,127,3,'MoveTutor');