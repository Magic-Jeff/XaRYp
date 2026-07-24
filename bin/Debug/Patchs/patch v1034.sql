//Changer version
UPDATE Version SET version=1034;
//Pokédex régional de Kalos Monts
//Evolution localisées (Phyllali, Givrali, Tarinorme, Magnézone, Motisma)
//Début du chantier sur les effets des capa
DELETE FROM Attaque_Effet WHERE id>40;
INSERT INTO Attaque_Effet VALUES (41,'Infecte la cible avec des graines',41,'');
INSERT INTO Attaque_Effet VALUES (42,'Blesse le lanceur',42,'');
INSERT INTO Attaque_Effet VALUES (43,'Haut taux de coups critique',43,'');
INSERT INTO Attaque_Effet VALUES (44,'Modifie le talent de la cible',44,'');
INSERT INTO Attaque_Effet VALUES (45,'Soigne le lanceur',45,'');
INSERT INTO Attaque_Effet VALUES (46,'Attaque en deux tours',46,'');
INSERT INTO Attaque_Effet VALUES (47,'Tour de chargement',47,'46');
INSERT INTO Attaque_Effet VALUES (48,'Attaque sur plusieurs tours',48,'');
INSERT INTO Attaque_Effet VALUES (49,'Rend confus le lanceur',49,'');
INSERT INTO Attaque_Effet VALUES (50,'Baisse l''attaque du lanceur',50,'');
UPDATE Attaque_Serie SET effet=',';
UPDATE Attaque_Serie SET effet=',0,' WHERE idAttaque=1;
UPDATE Attaque_Serie SET effet=',9,' WHERE idAttaque=2;
UPDATE Attaque_Serie SET effet=',41,' WHERE idAttaque=3;
UPDATE Attaque_Serie SET effet=',0,' WHERE idAttaque=4;
UPDATE Attaque_Serie SET effet=',22,' WHERE idAttaque=5;
UPDATE Attaque_Serie SET effet=',23,' WHERE idAttaque=6;
UPDATE Attaque_Serie SET effet=',0,42,' WHERE idAttaque=7;
UPDATE Attaque_Serie SET effet=',0,43' WHERE idAttaque=8;
UPDATE Attaque_Serie SET effet=',14,' WHERE idAttaque=9;
UPDATE Attaque_Serie SET effet=',1,3,' WHERE idAttaque=10;
UPDATE Attaque_Serie SET effet=',0,42,' WHERE idAttaque=11;
UPDATE Attaque_Serie SET effet=',44,' WHERE idAttaque=12;
UPDATE Attaque_Serie SET effet=',45,' WHERE idAttaque=13;
UPDATE Attaque_Serie SET effet=',0,' WHERE idAttaque=14;
UPDATE Attaque_Serie SET effet=',11,0,47,' WHERE idAttaque=15;
UPDATE Attaque_Serie SET effet=',9,' WHERE idAttaque=16;
UPDATE Attaque_Serie SET effet=',48,0,49,' WHERE idAttaque=17;
UPDATE Attaque_Serie SET effet=',0,' WHERE idAttaque=18;
UPDATE Attaque_Serie SET effet=',23,' WHERE idAttaque=19;
UPDATE Attaque_Serie SET effet=',1,2,50,' WHERE idAttaque=20;
//Traduction du talent de Magearna
//Ajout des jeux Ultra Soleil et Ultra lune
DELETE FROM Jeu WHERE id>27;
INSERT INTO Jeu VALUES ('Pokémon Ultra Soleil',16,28,'non','jeu_usun');
INSERT INTO Jeu VALUES ('Pokémon Ultra Lune',16,29,'non','jeu_umoon');
DELETE FROM Serie WHERE id>15;
INSERT INTO Serie VALUES (16,'Ultra Soleil et Ultra Lune',7,'maps_alola2','Alola','USUL');
DELETE FROM Generation WHERE id>6;
INSERT INTO Generation VALUES (7,'7ème Génération');
//Temporalités
DELETE FROM Temporalite;
INSERT INTO Temporalite VALUES (0,'Tout le temps','temps_tous');
INSERT INTO Temporalite VALUES (1,'Matin','temps_matin');
INSERT INTO Temporalite VALUES (2,'Jour','temps_jour');
INSERT INTO Temporalite VALUES (3,'Soir','temps_soir');
INSERT INTO Temporalite VALUES (4,'Nuit','temps_nuit');
INSERT INTO Temporalite VALUES (5,'Printemps','temps_printemps');
INSERT INTO Temporalite VALUES (6,'Ete','temps_ete');
INSERT INTO Temporalite VALUES (7,'Automne','temps_automne');
INSERT INTO Temporalite VALUES (8,'Hiver','temps_hiver');