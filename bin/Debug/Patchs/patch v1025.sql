//Changer version
UPDATE Version SET version=1025;
//Descriptions longues des talents
UPDATE Talent_Serie SET astuce = description WHERE astuce = '';
//Immunités et résistances des talents
UPDATE Talent_Serie SET immunite='t:5:0' WHERE idTalent=22;
UPDATE Talent_Serie SET immunite='t:7:0' WHERE idTalent=32;
UPDATE Talent_Serie SET immunite='t:4:0' WHERE idTalent=54;
UPDATE Talent_Serie SET immunite='t:7:0,5;t:8:0,5' WHERE idTalent=70;
UPDATE Talent_Serie SET immunite='t:15:0' WHERE idTalent=78;
UPDATE Talent_Serie SET immunite='t:5:0' WHERE idTalent=104;
UPDATE Talent_Serie SET immunite='t:7:0,5' WHERE idTalent=153;
UPDATE Talent_Serie SET immunite='t:5:0' WHERE idTalent=155;
UPDATE Talent_Serie SET immunite='t:4:0;t:7:1,25' WHERE idTalent=40;
//Correction images défectueuses
UPDATE Forme SET Image='__2123_viskuse_male', ImageMini='__2123_viskuse_male_small' WHERE id=2123;
UPDATE Forme SET Image='_650_marisson' WHERE id=650;
UPDATE Forme SET Image='__2146_prismillon_soleil_levant', ImageMini='__2146_prismillon_soleil_levant_small' WHERE id=2146;
//Correction évolution Apitrini
UPDATE Evolution SET conditions='1:21;10:0' WHERE idForme=415 AND idEvolution=416;
//Ajouter les jeux Blanc et Noir
UPDATE Jeu SET affichage='oui', image='jeu_blanc' WHERE id=18;
UPDATE Jeu SET affichage='oui', image='jeu_noir' WHERE id=19;
UPDATE Forme_Type SET idSerie=11 WHERE idSerie=12 AND idForme NOT IN (2125,2126,2127,2128,2129,2130);
UPDATE Forme_GroupeOeuf SET idSerie=11 WHERE idSerie=12 AND idForme NOT IN (2125,2126,2127,2128,2129,2130);
//Nettoyer base pour ajout 7G
DELETE FROM Pokemon WHERE PokedexNational > 721;
DELETE FROM Forme WHERE id > 2180 OR (id > 721 AND id < 2000);
DELETE FROM Forme_BS WHERE idSerie=15;
DELETE FROM Forme_GroupeOeuf WHERE idForme > 2180 OR (idForme > 721 AND idForme < 2000);
DELETE FROM Forme_Localisation WHERE idForme > 2180 OR (idForme > 721 AND idForme < 2000);
DELETE FROM Forme_Talent WHERE idSerie=15;
DELETE FROM Forme_Type WHERE idForme > 2180 OR (idForme > 721 AND idForme < 2000);
DELETE FROM Talent WHERE id>191;
DELETE FROM Talent_Serie WHERE idTalent>191;
DELETE FROM Evolution WHERE idSerie=15;
UPDATE Forme_Talent SET idTalentI = 0;
//https://paste.ee/r/8LT3s
//Talent rassemblement
INSERT INTO Talent VALUES (192,'Rassemblement');
INSERT INTO Talent_Serie VALUES (192,15,'Rassemblement','Devient un Zygarde Parfait quand les PV sont < 50%','','Aucun effet hors combat','','Power Construct');
//Talent surf caudal
INSERT INTO Talent VALUES (193,'Surf caudal');
INSERT INTO Talent_Serie VALUES (193,15,'Surf caudal','Double la vitesse si le terrain est electrifié','','Aucun effet hors combat','','Surge Surfer');
//Talent synergie
INSERT INTO Talent VALUES (194,'Synergie');
INSERT INTO Talent_Serie VALUES (194,15,'Synergie','Change de forme quand un Pokémon ennemi est mis KO','','Aucun effet hors combat','','Battle Bond');
//Talent long reach
INSERT INTO Talent values (195,'Long Reach');
INSERT INTO Talent_Serie VALUES (195,15,'Long Reach','Les attaques de ce Pokémon ne provoquent pas de contact avec l''adversaire','','','','Long Reach');
//Talent Spectro-bouclier
INSERT INTO Talent values (196,'Spectro-bouclier');
INSERT INTO Talent_Serie VALUES (196,15,'Spectro-bouclier','Réduit les dégats de 50% si le Pokémon a tous ses PV','','','','Shadow Shield');
//Talent liquid voice
INSERT INTO Talent values (197,'Liquid Voice');
INSERT INTO Talent_Serie VALUES (197,15,'Liquid Voice','Les attaques sonores deviennent de type Eau','','','','Liquid Voice');
//Talent Métallo-guard
INSERT INTO Talent values (198,'Métallo-guard');
INSERT INTO Talent_Serie VALUES (198,15,'Métallo-guard','Empêche les réductions de statistiques','','','','Full Metal Body');
//Talent Filature
INSERT INTO Talent values (199,'Stakeout');
INSERT INTO Talent_Serie VALUES (199,15,'Filature','Double les dégats infligés si la cible tente de fuir','','','','Stakeout');
//Talent Créa-brume
INSERT INTO Talent values (200,'Créa-brume');
INSERT INTO Talent_Serie VALUES (200,15,'Créa-brume','Invoque un terrain brumeux quand le Pokémon arrive sur le terrain','','','','Misty Surge');
//Talent Battery
INSERT INTO Talent values (201,'Battery');
INSERT INTO Talent_Serie VALUES (201,15,'Battery','Augmente la puissance des attaques spéciales des alliés','','','','Battery');
//Talent Créa-psy
INSERT INTO Talent values (202,'Créa-psy');
INSERT INTO Talent_Serie VALUES (202,15,'Créa-psy','Invoque un terrain psychique quand le Pokémon arrive sur le terrain','','','','Psychic Surge');
//Talent Créa-herbe
INSERT INTO Talent values (203,'Créa-herbe');
INSERT INTO Talent_Serie VALUES (203,15,'Créa-herbe','Invoque un champ herbeux quand le Pokémon arrive sur le terrain','','','','Grassy Surge');
//Talent Dancer
INSERT INTO Talent values (204,'Dancer');
INSERT INTO Talent_Serie VALUES (204,15,'Dancer','Copie la dernière danse effectuée par les adversaires','','','','Dancer');
//Talent Créa-elec
INSERT INTO Talent values (205,'Créa-elec');
INSERT INTO Talent_Serie VALUES (205,15,'Créa-elec','Invoque un champ électrifié quand le Pokémon arrive sur le terrain','','','','Electric Surge');
//Talent Système Alpha
INSERT INTO Talent values (206,'Système Alpha');
INSERT INTO Talent_Serie VALUES (206,15,'Système Alpha','Change le type du Pokémon selon l''objet porté','','','','RKS System');
//Talent Schooling
INSERT INTO Talent values (207,'Schooling');
INSERT INTO Talent_Serie VALUES (207,15,'Schooling','Les Pokémon se désolidarisent quand les PV baissent trop','','','','Schooling');
//Talent Merciless
INSERT INTO Talent values (208,'Merciless');
INSERT INTO Talent_Serie VALUES (208,15,'Merciless','Le Pokémon ne fait que des coups critiques si la cible est empoisonnée','','','','Merciless');
//Talent Stamina
INSERT INTO Talent values (209,'Stamina');
INSERT INTO Talent_Serie VALUES (209,15,'Stamina','La défense du Pokémon augmente quand il se fait toucher','','','','Stamina');
//Talent Water Bubble
INSERT INTO Talent values (210,'Water Bubble');
INSERT INTO Talent_Serie VALUES (210,15,'Water Bubble','Réduit les dégats Feu subit et empêche la brulûre','','','','Water Bubble');
//Talent Receveur
INSERT INTO Talent values (211,'Receveur');
INSERT INTO Talent_Serie VALUES (211,15,'Receveur','Le talent du Pokémon devient celui du dernier Pokémon mis KO','','','','Receiver');
//Talent Corrosion
INSERT INTO Talent values (212,'Corrosion');
INSERT INTO Talent_Serie VALUES (212,15,'Corrosion','Le Pokémon peut empoisonner la cible, même si elle est Acier ou Poison','','','','Corrosion');
//Talent Hypersommeil
INSERT INTO Talent values (213,'Hypersommeil');
INSERT INTO Talent_Serie VALUES (213,15,'Hypersommeil','Le Pokémon dort en permanence mais peut attaquer quand même','','','','Comatose');
//Talent Fluffy
INSERT INTO Talent values (214,'Fluffy');
INSERT INTO Talent_Serie VALUES (214,15,'Fluffy','Réduit de moitié les dégats reçus par contact, mais double les dégats Feu','','','','Fluffy');
//Talent Sable humide
INSERT INTO Talent values (215,'Sable humide');
INSERT INTO Talent_Serie VALUES (215,15,'Sable humide','Augmente beaucoup la défense en subissant une attaque Eau','','','','Water Compaction');
//Talent Queenly Majesty
INSERT INTO Talent values (216,'Queenly Majesty');
INSERT INTO Talent_Serie VALUES (216,15,'Queenly Majesty','Empêche les attaques de priorité','','','','Queenly Majesty');
//Talent Triage
INSERT INTO Talent values (217,'Triage');
INSERT INTO Talent_Serie VALUES (217,15,'Triage','Effectue les attaques de soin en priorité','','','','Triage');
//Talent Wimp Out
INSERT INTO Talent values (218,'Wimp Out');
INSERT INTO Talent_Serie VALUES (218,15,'Wimp Out','le Pokémon s''enfuit quand les PV descendent en dessous de la moitié','','','','Wimp Out');
//Talent Emergency Exit
INSERT INTO Talent values (219,'Emergency Exit');
INSERT INTO Talent_Serie VALUES (219,15,'Emergency Exit','le Pokémon s''enfuit quand les PV descendent en dessous de la moitié','','','','Emergency Exit');
//Talent Dracolère
INSERT INTO Talent values (220,'Dracolère');
INSERT INTO Talent_Serie VALUES (220,15,'Dracolère','Augmente l''attaque spéciale quand les PV descendent en dessous de la moitié','','','','Berserk');
//Talent Innards Out
INSERT INTO Talent values (221,'Innards Out');
INSERT INTO Talent_Serie VALUES (221,15,'Innards Out','Quand le Pokémon est mis KO, son attaquant perd autant de PV que le Pokémon en a perdu','','','','Innards Out');
//Talent Shield Down
INSERT INTO Talent values (222,'Shield Down');
INSERT INTO Talent_Serie VALUES (222,15,'Shield Down','Change de forme quand les PV descendent en dessous de la moitié','','','','Shield Down');
//Talent Disguise
INSERT INTO Talent values (223,'Disguise');
INSERT INTO Talent_Serie VALUES (223,15,'Disguise','Une fois par combat, le costume des Pokémon l''empêche de subir des dégats','','','','Disguise');
//Talent Dazzling
INSERT INTO Talent values (224,'Dazzling');
INSERT INTO Talent_Serie VALUES (224,15,'Dazzling','Empêche les attaques de priorité','','','','Dazzling');
//Talent Steelworker
INSERT INTO Talent values (225,'Steelworker');
INSERT INTO Talent_Serie VALUES (225,15,'Steelworker','Augmente la puissance des attaques Acier','','','','Steelworker');
//Talent Slush Rush
INSERT INTO Talent values (226,'Slush Rush');
INSERT INTO Talent_Serie VALUES (226,15,'Slush Rush','Augmente la vitesse du Pokémon en cas de tempête de neige','','','','Slush Rush');
//Talent Power of Alchemy
INSERT INTO Talent values (227,'Power of Alchemy');
INSERT INTO Talent_Serie VALUES (227,15,'Power of Alchemy','Le talent du Pokémon devient celui du dernier Pokémon mis KO','','','','Power of Alchemy');
//Talent Galvanize
INSERT INTO Talent values (228,'Galvanize');
INSERT INTO Talent_Serie VALUES (228,15,'Galvanize','Les attaques de type Normal deviennent Electrik et gagnent en puissance','','','','Galvanize');
//Talent Tangling Hair
INSERT INTO Talent values (229,'Tangling Hair');
INSERT INTO Talent_Serie VALUES (229,15,'Tangling Hair','Tout Pokémon faisant un contact perd en vitesse','','','','Tangling Hair');
//Changements de talents de la 7G
INSERT INTO Forme_Talent VALUES (94, 148, 0, 0, 0, 15);
INSERT INTO Forme_Talent VALUES (278, 14, 71, 6, 0, 15);
INSERT INTO Forme_Talent VALUES (279, 14, 118, 6, 0, 15);
INSERT INTO Forme_Talent VALUES (324, 142, 33, 75, 0, 15);
INSERT INTO Forme_Talent VALUES (524, 62, 79, 44, 0, 15);
INSERT INTO Forme_Talent VALUES (525, 62, 79, 44, 0, 15);
INSERT INTO Forme_Talent VALUES (526, 62, 130, 44, 0, 15);
INSERT INTO Forme_Talent VALUES (582, 72, 110, 79, 0, 15);
INSERT INTO Forme_Talent VALUES (583, 72, 110, 79, 0, 15);
INSERT INTO Forme_Talent VALUES (584, 72, 154, 79, 0, 15);
INSERT INTO Forme_Talent VALUES (613, 110, 226, 100, 0, 15);
INSERT INTO Forme_Talent VALUES (614, 110, 226, 49, 0, 15);
//Changements de BS de la 7G
INSERT INTO Forme_BS VALUES (24, 15, 60, 95, 69, 65, 79, 80, 0, 2, 0, 0, 0, 0);
INSERT INTO Forme_BS VALUES (51, 15, 35, 100, 50, 50, 70, 120, 0, 0, 0, 0, 0, 2);
INSERT INTO Forme_BS VALUES (83, 15, 52, 90, 55, 58, 62, 60, 0, 1, 0, 0, 0, 0);
INSERT INTO Forme_BS VALUES (85, 15, 60, 110, 70, 60, 60, 110, 0, 2, 0, 0, 0, 0);
INSERT INTO Forme_BS VALUES (101, 15, 60, 50, 70, 80, 80, 150, 0, 0, 0, 0, 0, 2);
INSERT INTO Forme_BS VALUES (103, 15, 95, 95, 85, 125, 75, 55, 0, 0, 0, 2, 0, 0);
INSERT INTO Forme_BS VALUES (164, 15, 100, 50, 50, 86, 96, 70, 2, 0, 0, 0, 0, 0);
INSERT INTO Forme_BS VALUES (168, 15, 70, 90, 70, 60, 70, 40, 0, 2, 0, 0, 0, 0);
INSERT INTO Forme_BS VALUES (211, 15, 65, 95, 85, 55, 55, 85, 0, 1, 0, 0, 0, 0);
INSERT INTO Forme_BS VALUES (219, 15, 60, 50, 120, 90, 80, 30, 0, 0, 2, 0, 0, 0);
INSERT INTO Forme_BS VALUES (222, 15, 65, 55, 95, 65, 95, 35, 0, 0, 1, 0, 1, 0);
INSERT INTO Forme_BS VALUES (226, 15, 85, 40, 70, 80, 140, 70, 0, 0, 0, 0, 2, 0);
INSERT INTO Forme_BS VALUES (277, 15, 60, 85, 60, 75, 50, 125, 0, 0, 0, 0, 0, 2);
INSERT INTO Forme_BS VALUES (279, 15, 60, 50, 100, 95, 70, 65, 0, 0, 2, 0, 0, 0);
INSERT INTO Forme_BS VALUES (284, 15, 70, 60, 62, 100, 82, 80, 0, 0, 0, 1, 1, 0);
INSERT INTO Forme_BS VALUES (301, 15, 70, 65, 65, 55, 55, 90, 1, 0, 0, 0, 0, 1);
INSERT INTO Forme_BS VALUES (313, 15, 65, 73, 75, 47, 85, 85, 0, 0, 0, 0, 0, 1);
INSERT INTO Forme_BS VALUES (314, 15, 65, 47, 75, 73, 85, 85, 0, 0, 0, 0, 0, 1);
INSERT INTO Forme_BS VALUES (337, 15, 90, 55, 65, 95, 85, 70, 0, 0, 0, 2, 0, 0);
INSERT INTO Forme_BS VALUES (338, 15, 90, 95, 85, 55, 65, 70, 0, 2, 0, 0, 0, 0);
INSERT INTO Forme_BS VALUES (358, 15, 75, 50, 80, 95, 90, 65, 0, 0, 0, 1, 1, 0);
INSERT INTO Forme_BS VALUES (527, 15, 65, 45, 43, 55, 43, 72, 0, 0, 0, 0, 0, 1);
INSERT INTO Forme_BS VALUES (558, 15, 70, 105, 125, 65, 75, 45, 0, 0, 2, 0, 0, 0);
INSERT INTO Forme_BS VALUES (614, 15, 95, 130, 80, 70, 80, 50, 0, 2, 0, 0, 0, 0);
INSERT INTO Forme_BS VALUES (615, 15, 80, 50, 50, 95, 135, 105, 0, 0, 0, 0, 2, 0);
//Zygarde 10%
INSERT INTO Forme VALUES (2181, 718, 'Zygarde 10%', '__2181_zygarde_10_small','__2181_zygarde_10', 15, 0, 9999, 'Zygarde 10% Forme', 1.2, 33.5, 'Inconnu');
INSERT INTO Forme_BS VALUES (2181, 15, 54, 100, 71, 61, 85, 115, 3, 0, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (2181, 192, 0, 0, 0, 15);
INSERT INTO Forme_Type VALUES (2181, 3, 15, 15);
//Zygarde parfait
INSERT INTO Forme VALUES (2182, 718, 'Zygarde parfait', '__2182_zygarde_parfait_small','__2182_zygarde_parfait', 15, 0, 9999, 'Zygarde Complete Forme', 1.2, 33.5, 'Inconnu');
INSERT INTO Forme_BS VALUES (2182, 15, 216, 100, 121, 91, 95, 85, 3, 0, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (2182, 192, 0, 0, 0, 15);
INSERT INTO Forme_Type VALUES (2182, 3, 15, 15);
//Goupix Alola
INSERT INTO Forme VALUES (2183, 37, 'Goupix d''Alola', '__2183_goupix_alola_small','__2183_goupix_alola', 15, 5120, 750, 'Alolan Vulpix', 0.6, 9.9, 'Inconnu');
INSERT INTO Forme_BS VALUES (2183, 15, 38, 41, 40, 50, 65, 65, 0, 0, 0, 0, 0, 1);
INSERT INTO Forme_Talent VALUES (2183, 110, 0, 154, 0, 15);
INSERT INTO Forme_Type VALUES (2183, 8, 0, 15);
//Feunard Alola
INSERT INTO Forme VALUES (2184, 38, 'Feunard d''Alola', '__2184_feunard_alola_small','__2184_feunard_alola', 15, 5120, 750, 'Alolan Ninetails', 1.1, 19.9, 'Inconnu');
INSERT INTO Forme_BS VALUES (2184, 15, 73, 67, 75, 81, 100, 109, 0, 0, 0, 0, 0, 2);
INSERT INTO Forme_Talent VALUES (2184, 110, 0, 154, 0, 15);
INSERT INTO Forme_Type VALUES (2184, 8, 6, 15);
//Rattata Alola
INSERT INTO Forme VALUES (2185,19, 'Rattata d''Alola', '__2185_rattata_alola_small','__2185_rattata_alola', 15, 3840, 500, 'Alolan Rattata', 0.3, 3.8, 'Inconnu');
INSERT INTO Forme_BS VALUES (2185, 15, 30, 56, 35, 25, 35, 72, 0, 0, 0, 0, 0, 1);
INSERT INTO Forme_Talent VALUES (2185, 58, 18, 70, 0, 15);
INSERT INTO Forme_Type VALUES (2185, 17, 10, 15);
//Rattatac Alola
INSERT INTO Forme VALUES (2186,20, 'Rattatac d''Alola', '__2186_rattatac_alola_small','__2186_rattatac_alola', 15, 3840, 500, 'Alolan Raticate', 0.7, 25.5, 'Inconnu');
INSERT INTO Forme_BS VALUES (2186, 15, 75, 71, 70, 40, 80, 77, 0, 0, 0, 0, 0, 2);
INSERT INTO Forme_Talent VALUES (2186, 58, 18, 70, 0, 15);
INSERT INTO Forme_Type VALUES (2186, 17, 10, 15);
//Sabelette Alola
INSERT INTO Forme VALUES (2187,27, 'Sabelette d''Alola', '__2187_sabelette_alola_small','__2187_sabelette_alola', 15, 5120, 500, 'Alolan Sandshrew', 0.7, 40.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (2187, 15, 50, 75, 90, 10, 35, 40, 0, 0, 1, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (2187, 110, 0, 226, 0, 15);
INSERT INTO Forme_Type VALUES (2187, 8, 1, 15);
//Sablaireau Alola
INSERT INTO Forme VALUES (2188,28, 'Sablaireau d''Alola', '__2188_sablaireau_alola_small','__2188_sablaireau_alola', 15, 5120, 500, 'Alolan Sandslash', 1.2, 55.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (2188, 15, 75, 100, 120, 25, 65, 65, 0, 0, 2, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (2188, 110, 0, 226, 0, 15);
INSERT INTO Forme_Type VALUES (2188, 8, 1, 15);
//Noadkoko Alola
INSERT INTO Forme VALUES (2189,103, 'Noadkoko d''Alola', '__2189_noadkoko_alola_small','__2189_noadkoko_alola', 15, 5120, 500, 'Alolan Exeggutor', 10.9, 415.6, 'Inconnu');
INSERT INTO Forme_BS VALUES (2189, 15, 95, 105, 85, 125, 75, 45, 0, 0, 0, 2, 0, 0);
INSERT INTO Forme_Talent VALUES (2189, 35, 0, 85, 0, 15);
INSERT INTO Forme_Type VALUES (2189, 11, 3, 15);
//Ossatueur Alola
INSERT INTO Forme VALUES (2190,105, 'Ossatueur d''Alola', '__2190_ossatueur_alola_small','__2190_ossatueur_alola', 15, 5120, 500, 'Alolan Marowak', 1.0, 34.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (2190, 15, 60, 80, 110, 50, 80, 45, 0, 0, 2, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (2190, 148, 22, 61, 0, 15);
INSERT INTO Forme_Type VALUES (2190, 7, 16, 15);
//Raichu Alola
INSERT INTO Forme VALUES (2191,26, 'Raichu d''Alola', '__2191_raichu_alola_small','__2191_raichu_alola', 15, 2560, 500, 'Alolan Raichu', 0.7, 21.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (2191, 15, 60, 85, 50, 95, 85, 110, 0, 0, 0, 0, 0, 3);
INSERT INTO Forme_Talent VALUES (2191, 193, 0, 0, 0, 15);
INSERT INTO Forme_Type VALUES (2191, 5, 13, 15);
//Miaouss Alola
INSERT INTO Forme VALUES (2192,52, 'Miaouss d''Alola', '__2192_miaouss_alola_small','__2192_miaouss_alola', 15, 5120, 500, 'Alolan Meowth', 0.4, 4.2, 'Inconnu');
INSERT INTO Forme_BS VALUES (2192, 15, 40, 35, 35, 50, 40, 90, 0, 0, 0, 0, 0, 1);
INSERT INTO Forme_Talent VALUES (2192, 45, 46, 100, 0, 15);
INSERT INTO Forme_Type VALUES (2192, 17, 0, 15);
//Persian Alola
INSERT INTO Forme VALUES (2202,53, 'Persian d''Alola', '__2202_persian_alola_small','__2202_persian_alola', 15, 5120, 500, 'Alolan Persian', 0.0, 33.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (2202, 15, 65, 60, 60, 75, 65, 115, 0, 0, 0, 0, 0, 2);
INSERT INTO Forme_Talent VALUES (2202, 174, 46, 100, 0, 15);
INSERT INTO Forme_Type VALUES (2202, 17, 0, 15);
//Amphinobi forme Sacha
INSERT INTO Forme_Talent VALUES (658, 5, 0, 147, 194, 15);
INSERT INTO Forme VALUES (2193,658, 'Amphinobi forme Sacha', '__2193_amphinobi_sacha_small','__2193_amphinobi_sacha', 15, 5120, 0, 'Ash-Greninja', 1.5, 40.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (2193, 15, 72, 145, 67, 153, 71, 132, 0, 0, 0, 0, 0, 3);
INSERT INTO Forme_Talent VALUES (2193, 194, 0, 0, 0, 15);
INSERT INTO Forme_Type VALUES (2193, 4, 17, 15);
INSERT INTO Evolution VALUES (658, 2193, 'Synergie, en mettant un ennemi KO','12:0',2,15);
INSERT INTO Evolution VALUES (2193, 658, 'A la fin du combat','12:0',2,15);
//Tadmorv Alola
INSERT INTO Forme VALUES (2194,88, 'Tadmorv d''Alola', '__2194_tadmorv_alola_small','__2194_tadmorv_alola', 15, 5120, 500, 'Alolan Grimer', 0.7, 42.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (2194, 15, 80, 80, 50, 40, 50, 25, 1, 0, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (2194, 74, 58, 227, 0, 15);
INSERT INTO Forme_Type VALUES (2194, 12, 17, 15);
//Grotadmorv Alola
INSERT INTO Forme VALUES (2195,89, 'Grotadmorv d''Alola', '__2195_grotadmorv_alola_small','__2195_grotadmorv_alola', 15, 5120, 500, 'Alolan Muk', 1.0, 52.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (2195, 15, 105, 105, 75, 65, 100, 50, 1, 1, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (2195, 74, 58, 227, 0 , 15);
INSERT INTO Forme_Type VALUES (2195, 12, 17, 15);
//Racaillou Alola
INSERT INTO Forme VALUES (2203,74, 'Racaillou d''Alola', '__2203_racaillou_alola_small','__2203_racaillou_alola', 15, 3840, 500, 'Alolan Geodude', 0.0, 20.3, 'Inconnu');
INSERT INTO Forme_BS VALUES (2203, 15, 40, 80, 100, 30, 30, 20, 0, 0, 1, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (2203, 67, 62, 228, 0 , 15);
INSERT INTO Forme_Type VALUES (2203, 14, 5, 15);
//Gravalanch Alola
INSERT INTO Forme VALUES (2204,75, 'Gravalanch d''Alola', '__2204_gravalanch_alola_small','__2204_gravalanch_alola', 15, 3840, 500, 'Alolan Graveler', 0.0, 110.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (2204, 15, 55, 95, 115, 45, 45, 35, 0, 0, 2, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (2204, 67, 62, 228, 0 , 15);
INSERT INTO Forme_Type VALUES (2204, 14, 5, 15);
//Grolem Alola
INSERT INTO Forme VALUES (2205,76, 'Grolem d''Alola', '__2205_grolem_alola_small','__2205_grolem_alola', 15, 3840, 500, 'Alolan Golem', 0.0, 316.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (2205, 15, 80, 120, 130, 55, 65, 45, 0, 0, 3, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (2205, 67, 62, 228, 0 , 15);
INSERT INTO Forme_Type VALUES (2205, 14, 5, 15);
//Taupiqueur Alola
INSERT INTO Forme VALUES (2206,50, 'Taupiqueur d''Alola', '__2206_taupiqueur_alola_small','__2206_taupiqueur_alola', 15, 5120, 500, 'Alolan Diglett', 0.0, 1.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (2206, 15, 10, 55, 30, 35, 45, 90, 0, 0, 0, 0, 0, 1);
INSERT INTO Forme_Talent VALUES (2206, 23, 229, 44, 0 , 15);
INSERT INTO Forme_Type VALUES (2206, 15, 1, 15);
//Triopikeur Alola
INSERT INTO Forme VALUES (2207,51, 'Triopikeur d''Alola', '__2207_triopikeur_alola_small','__2207_triopikeur_alola', 15, 5120, 500, 'Alolan Dugtrio', 0.0, 66.6, 'Inconnu');
INSERT INTO Forme_BS VALUES (2207, 15, 35, 100, 60, 50, 70, 110, 0, 2, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (2207, 23, 229, 44, 0 , 15);
INSERT INTO Forme_Type VALUES (2207, 15, 1, 15);
//https://paste.ee/r/zYMUr
//Brindibou
INSERT INTO Pokemon VALUES ('Brindibou',722);
INSERT INTO Forme VALUES (722, 722, 'Brindibou', '_722_brindibou_small','_722_brindibou', 15, 3840, 125, 'Rowlet', 0.3, 1.5, 'Inconnu');
INSERT INTO Forme_BS VALUES (722, 15, 68, 55, 55, 50, 50, 42, 1, 0, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (722, 1, 0, 195, 0, 15);
INSERT INTO Forme_Type VALUES (722, 11, 18, 15);
INSERT INTO Forme_GroupeOeuf VALUES (722, 15, 3, 0);
INSERT INTO Evolution VALUES (722,722,'Reproduction','',3,15);
INSERT INTO Evolution VALUES (722,723,'Par niveau','1:17',1,15);
//Efflèche
INSERT INTO Pokemon VALUES ('Efflèche',723);
INSERT INTO Forme VALUES (723, 723, 'Efflèche', '_723_effleche_small','_723_effleche', 15, 3840, 125, 'Dartrix', 0.7, 16.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (723, 15, 78, 75, 75, 70, 70, 52, 2, 0, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (723, 1, 0, 195, 0, 15);
INSERT INTO Forme_Type VALUES (723, 11, 18, 15);
INSERT INTO Forme_GroupeOeuf VALUES (723, 15, 3, 0);
INSERT INTO Evolution VALUES (723,722,'Reproduction','',3,15);
INSERT INTO Evolution VALUES (723,724,'Par niveau','1:34',1,15);
//Archéduc
INSERT INTO Pokemon VALUES ('Archéduc',724);
INSERT INTO Forme VALUES (724, 724, 'Archéduc', '_724_archeduc_small','_724_archeduc', 15, 3840, 125, 'Decidueye', 1.6, 36.6, 'Inconnu');
INSERT INTO Forme_BS VALUES (724, 15, 78, 107, 75, 100, 100, 70, 0, 3, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (724, 1, 0, 195, 0, 15);
INSERT INTO Forme_Type VALUES (724, 11, 16, 15);
INSERT INTO Forme_GroupeOeuf VALUES (724, 15, 3, 0);
INSERT INTO Evolution VALUES (724,722,'Reproduction','',3,15);
//Flamiaou
INSERT INTO Pokemon VALUES ('Flamiaou',725);
INSERT INTO Forme VALUES (725, 725, 'Flamiaou', '_725_flamiaou_small','_725_flamiaou', 15, 3840, 125, 'Litten', 0.4, 4.3, 'Inconnu');
INSERT INTO Forme_BS VALUES (725, 15, 45, 65, 40, 60, 40, 70, 0, 0, 0, 0, 0, 1);
INSERT INTO Forme_Talent VALUES (725, 3, 0, 19, 0, 15);
INSERT INTO Forme_Type VALUES (725, 7, 0, 15);
INSERT INTO Forme_GroupeOeuf VALUES (725, 15, 4, 0);
INSERT INTO Evolution VALUES (725,725,'Reproduction','',3,15);
INSERT INTO Evolution VALUES (725,726,'Par niveau','1:17',1,15);
//Matoufeu
INSERT INTO Pokemon VALUES ('Matoufeu',726);
INSERT INTO Forme VALUES (726, 726, 'Matoufeu', '_726_matoufeu_small','_726_matoufeu', 15, 3840, 125, 'Torracat', 0.7, 25.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (726, 15, 65, 85, 50, 80, 50, 90, 0, 0, 0, 0, 0, 2);
INSERT INTO Forme_Talent VALUES (726, 3, 0, 19, 0, 15);
INSERT INTO Forme_Type VALUES (726, 7, 0, 15);
INSERT INTO Forme_GroupeOeuf VALUES (726, 15, 4, 0);
INSERT INTO Evolution VALUES (726,725,'Reproduction','',3,15);
INSERT INTO Evolution VALUES (726,727,'Par niveau','1:34',1,15);
//Félinferno
INSERT INTO Pokemon VALUES ('Félinferno',727);
INSERT INTO Forme VALUES (727, 727, 'Félinferno', '_727_felinferno_small','_727_felinferno', 15, 3840, 125, 'Incineroar', 1.8, 83.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (727, 15, 95, 115, 90, 80, 90, 60, 0, 3, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (727, 3, 0, 19, 0, 15);
INSERT INTO Forme_Type VALUES (727, 7, 17, 15);
INSERT INTO Forme_GroupeOeuf VALUES (727, 15, 4, 0);
INSERT INTO Evolution VALUES (727,725,'Reproduction','',3,15);
//Otaquin
INSERT INTO Pokemon VALUES ('Otaquin',728);
INSERT INTO Forme VALUES (728, 728, 'Otaquin', '_728_otaquin_small','_728_otaquin', 15, 3840, 125, 'Popplio', 0.4, 7.5, 'Inconnu');
INSERT INTO Forme_BS VALUES (728, 15, 50, 54, 54, 66, 56, 40, 0, 0, 0, 1, 0, 0);
INSERT INTO Forme_Talent VALUES (728, 5, 0, 197, 0, 15);
INSERT INTO Forme_Type VALUES (728, 4, 0, 15);
INSERT INTO Forme_GroupeOeuf VALUES (728, 15, 7, 4);
INSERT INTO Evolution VALUES (728,728,'Reproduction','',3,15);
INSERT INTO Evolution VALUES (728,729,'Par niveau','1:17',1,15);
//Otarlette
INSERT INTO Pokemon VALUES ('Otarlette',729);
INSERT INTO Forme VALUES (729, 729, 'Otarlette', '_729_otarlette_small','_729_otarlette', 15, 3840, 125, 'Brionne', 0.6, 17.5, 'Inconnu');
INSERT INTO Forme_BS VALUES (729, 15, 60, 69, 69, 91, 81, 50, 0, 0, 0, 2, 0, 0);
INSERT INTO Forme_Talent VALUES (729, 5, 0, 197, 0, 15);
INSERT INTO Forme_Type VALUES (729, 4, 0, 15);
INSERT INTO Forme_GroupeOeuf VALUES (729, 15, 7, 4);
INSERT INTO Evolution VALUES (729,728,'Reproduction','',3,15);
INSERT INTO Evolution VALUES (729,730,'Par niveau','1:34',1,15);
//Oratoria
INSERT INTO Pokemon VALUES ('Oratoria',730);
INSERT INTO Forme VALUES (730, 730, 'Oratoria', '_730_oratoria_small','_730_oratoria', 15, 3840, 125, 'Primarina', 1.8, 44.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (730, 15, 80, 74, 74, 126, 116, 60, 0, 0, 0, 3, 0, 0);
INSERT INTO Forme_Talent VALUES (730, 5, 0, 197, 0, 15);
INSERT INTO Forme_Type VALUES (730, 4, 6, 15);
INSERT INTO Forme_GroupeOeuf VALUES (730, 15, 7, 4);
INSERT INTO Evolution VALUES (730,728,'Reproduction','',3,15);
//Picassaut
INSERT INTO Pokemon VALUES ('Picassaut',731);
INSERT INTO Forme VALUES (731, 731, 'Picassaut', '_731_picassaut_small','_731_picassaut', 15, 3840, 500, 'Pikipek', 0.3, 1.2, 'Inconnu');
INSERT INTO Forme_BS VALUES (731, 15, 35, 75, 30, 30, 30, 65, 0, 1, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (731, 14, 76, 45, 0, 15);
INSERT INTO Forme_Type VALUES (731, 10, 18, 15);
INSERT INTO Forme_GroupeOeuf VALUES (731, 15, 3, 0);
INSERT INTO Evolution VALUES (731,731,'Reproduction','',3,15);
INSERT INTO Evolution VALUES (731,732,'Par niveau','1:14',1,15);
//Picassaut 2
INSERT INTO Pokemon VALUES ('Picassaut2',732);
INSERT INTO Forme VALUES (732, 732, 'Picassaut2', '_732_picassaut2_small','_732_picassaut2', 15, 3840, 500, 'Trumbeak', 0.0, 14.8, 'Inconnu');
INSERT INTO Forme_BS VALUES (732, 15, 55, 85, 50, 40, 50, 75, 0, 2, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (732, 14, 76, 45, 0, 15);
INSERT INTO Forme_Type VALUES (732, 10, 18, 15);
INSERT INTO Forme_GroupeOeuf VALUES (732, 15, 3, 0);
INSERT INTO Evolution VALUES (732,731,'Reproduction','',3,15);
INSERT INTO Evolution VALUES (732,733,'Par niveau','1:28',1,15);
//Picassaut 3
INSERT INTO Pokemon VALUES ('Picassaut3',733);
INSERT INTO Forme VALUES (733, 733, 'Picassaut3', '_733_picassaut3_small','_733_picassaut3', 15, 3840, 500, 'Toucannon', 0.0, 26.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (733, 15, 80, 120, 75, 75, 75, 60, 0, 3, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (733, 14, 76, 27, 0, 15);
INSERT INTO Forme_Type VALUES (733, 10, 18, 15);
INSERT INTO Forme_GroupeOeuf VALUES (733, 15, 3, 0);
INSERT INTO Evolution VALUES (733,731,'Reproduction','',3,15);
//Manglouton
INSERT INTO Pokemon VALUES ('Manglouton',734);
INSERT INTO Forme VALUES (734, 734, 'Manglouton', '_734_manglouton_small','_734_manglouton', 15, 3840, 500, 'Yungoos', 0.0, 6.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (734, 15, 48, 70, 30, 30, 30, 45, 0, 1, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (734, 199, 180, 102, 0, 15);
INSERT INTO Forme_Type VALUES (734, 10, 0, 15);
INSERT INTO Forme_GroupeOeuf VALUES (734, 15, 4, 0);
INSERT INTO Evolution VALUES (734,734,'Reproduction','',3,15);
INSERT INTO Evolution VALUES (734,735,'Par niveau','1:20;7:0',1,15);
//Argouste
INSERT INTO Pokemon VALUES ('Argouste',735);
INSERT INTO Forme VALUES (735, 735, 'Argouste', '_735_argouste_small','_735_argouste', 15, 3840, 500, 'Gumshoos', 0.0, 14.2, 'Inconnu');
INSERT INTO Forme_BS VALUES (735, 15, 88, 110, 60, 55, 60, 45, 0, 2, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (735, 199, 180, 102, 0, 15);
INSERT INTO Forme_Type VALUES (735, 10, 0, 15);
INSERT INTO Forme_GroupeOeuf VALUES (735, 15, 4, 0);
INSERT INTO Evolution VALUES (735,734,'Reproduction','',3,15);
//Larvibule
INSERT INTO Pokemon VALUES ('Larvibule',736);
INSERT INTO Forme VALUES (736, 736, 'Larvibule', '_736_larvibule_small','_736_larvibule', 15, 3840, 500, 'Grubbin', 0.0, 14.2, 'Inconnu');
INSERT INTO Forme_BS VALUES (736, 15, 47, 62, 45, 55, 45, 46, 0, 1, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (736, 12, 0, 0, 0, 15);
INSERT INTO Forme_Type VALUES (736, 9, 0, 15);
INSERT INTO Forme_GroupeOeuf VALUES (736, 15, 2, 0);
INSERT INTO Evolution VALUES (736,736,'Reproduction','',3,15);
INSERT INTO Evolution VALUES (736,737,'Par niveau','1:20',1,15);
//Chrysapile
INSERT INTO Pokemon VALUES ('Chrysapile',737);
INSERT INTO Forme VALUES (737, 737, 'Chrysapile', '_737_chrysapile_small','_737_chrysapile', 15, 3840, 500, 'Charjabug', 0.0, 10.5, 'Inconnu');
INSERT INTO Forme_BS VALUES (737, 15, 57, 82, 95, 55, 75, 36, 0, 0, 2, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (737, 201, 0, 0, 0, 15);
INSERT INTO Forme_Type VALUES (737, 9, 5, 15);
INSERT INTO Forme_GroupeOeuf VALUES (737, 15, 2, 0);
INSERT INTO Evolution VALUES (737,736,'Reproduction','',3,15);
INSERT INTO Evolution VALUES (737,738,'Inconnu','12:0',1,15);
//Lucanon
INSERT INTO Pokemon VALUES ('Lucanon',738);
INSERT INTO Forme VALUES (738, 738, 'Lucanon', '_738_lucanon_small','_738_lucanon', 15, 3840, 500, 'Vikavolt', 0.0, 45.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (738, 15, 77, 70, 90, 145, 75, 43, 0, 0, 0, 3, 0, 0);
INSERT INTO Forme_Talent VALUES (738, 78, 0, 0, 0, 15);
INSERT INTO Forme_Type VALUES (738, 9, 5, 15);
INSERT INTO Forme_GroupeOeuf VALUES (738, 15, 2, 0);
INSERT INTO Evolution VALUES (738,736,'Reproduction','',3,15);
//Crabagarre
INSERT INTO Pokemon VALUES ('Crabagarre',739);
INSERT INTO Forme VALUES (739, 739, 'Crabagarre', '_739_crabagarre_small','_739_crabagarre', 15, 5120, 500, 'Crabrawler', 0.0, 7.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (739, 15, 47, 82, 57, 42, 47, 63, 0, 1, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (739, 82, 89, 51, 0, 15);
INSERT INTO Forme_Type VALUES (739, 2, 0, 15);
INSERT INTO Forme_GroupeOeuf VALUES (739, 15, 9, 0);
INSERT INTO Evolution VALUES (739,739,'Reproduction','',3,15);
INSERT INTO Evolution VALUES (739,740,'Inconnu','12:0',1,15);
//Crabagarre 2
INSERT INTO Pokemon VALUES ('Crabagarre2',740);
INSERT INTO Forme VALUES (740, 740, 'Crabagarre2', '_740_crabagarre2_small','_740_crabagarre2', 15, 5120, 500, 'Crabominable', 0.0, 180.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (740, 15, 97, 132, 77, 62, 67, 43, 0, 2, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (740, 82, 89, 51, 0, 15);
INSERT INTO Forme_Type VALUES (740, 2, 8, 15);
INSERT INTO Forme_GroupeOeuf VALUES (740, 15, 9, 0);
INSERT INTO Evolution VALUES (740,739,'Reproduction','',3,15);
//Plumeline Buyo
INSERT INTO Pokemon VALUES ('Plumeline',741);
INSERT INTO Forme VALUES (741, 741, 'Plumeline Buyo', '_741_plumeline_buyo_small','_741_plumeline_buyo', 15, 5120, 750, 'Oricorio Buyo', 0.0, 3.4, 'Inconnu');
INSERT INTO Forme_BS VALUES (741, 15, 75, 70, 70, 98, 70, 93, 0, 0, 0, 2, 0, 0);
INSERT INTO Forme_Talent VALUES (741, 204, 0, 0, 0, 15);
INSERT INTO Forme_Type VALUES (741, 16, 18, 15);
INSERT INTO Forme_GroupeOeuf VALUES (741, 15, 3, 0);
INSERT INTO Evolution VALUES (741,741,'Reproduction','',3,15);
//Plumeline Flamenco
INSERT INTO Forme VALUES (2196, 741, 'Plumeline Flamenco', '__2196_plumeline_flamenco_small','__2196_plumeline_flamenco', 15, 5120, 750, 'Oricorio Flamenco', 0.0, 3.4, 'Inconnu');
INSERT INTO Forme_BS VALUES (2196, 15, 75, 70, 70, 98, 70, 93, 0, 0, 0, 2, 0, 0);
INSERT INTO Forme_Talent VALUES (2196, 204, 0, 0, 0, 15);
INSERT INTO Forme_Type VALUES (2196, 7, 18, 15);
INSERT INTO Forme_GroupeOeuf VALUES (2196, 15, 3, 0);
INSERT INTO Evolution VALUES (2196,2196,'Reproduction','',3,15);
//Plumeline Hula
INSERT INTO Forme VALUES (2197, 741, 'Plumeline Hula', '__2197_plumeline_hula_small','__2197_plumeline_hula', 15, 5120, 750, 'Oricorio Hula', 0.0, 3.4, 'Inconnu');
INSERT INTO Forme_BS VALUES (2197, 15, 75, 70, 70, 98, 70, 93, 0, 0, 0, 2, 0, 0);
INSERT INTO Forme_Talent VALUES (2197, 204, 0, 0, 0, 15);
INSERT INTO Forme_Type VALUES (2197, 13, 18, 15);
INSERT INTO Forme_GroupeOeuf VALUES (2197, 15, 3, 0);
INSERT INTO Evolution VALUES (2197,2197,'Reproduction','',3,15);
//Plumeline Pom-Pom
INSERT INTO Forme VALUES (2198, 741, 'Plumeline Pom-Pom', '__2198_plumeline_pompom_small','__2198_plumeline_pompom', 15, 5120, 750, 'Oricorio PomPom', 0.0, 3.4, 'Inconnu');
INSERT INTO Forme_BS VALUES (2198, 15, 75, 70, 70, 98, 70, 93, 0, 0, 0, 2, 0, 0);
INSERT INTO Forme_Talent VALUES (2198, 204, 0, 0, 0, 15);
INSERT INTO Forme_Type VALUES (2198, 5, 18, 15);
INSERT INTO Forme_GroupeOeuf VALUES (2198, 15, 3, 0);
INSERT INTO Evolution VALUES (2198,2198,'Reproduction','',3,15);
//Bombydou
INSERT INTO Pokemon VALUES ('Bombydou',742);
INSERT INTO Forme VALUES (742, 742, 'Bombydou', '_742_bombydou_small','_742_bombydou', 15, 5120, 500, 'Cutiefly', 0.0, 0.2, 'Inconnu');
INSERT INTO Forme_BS VALUES (742, 15, 40, 45, 40, 55, 40, 84, 0, 0, 0, 0, 0, 1);
INSERT INTO Forme_Talent VALUES (742, 126, 7, 177, 0, 15);
INSERT INTO Forme_Type VALUES (742, 9, 6, 15);
INSERT INTO Forme_GroupeOeuf VALUES (742, 15, 2, 5);
INSERT INTO Evolution VALUES (742,742,'Reproduction','',3,15);
INSERT INTO Evolution VALUES (742,743,'Par niveau','1:25',1,15);
//Rubombelle
INSERT INTO Pokemon VALUES ('Rubombelle',743);
INSERT INTO Forme VALUES (743, 743, 'Rubombelle', '_743_rubombelle_small','_743_rubombelle', 15, 5120, 500, 'Ribombee', 0.0, 0.5, 'Inconnu');
INSERT INTO Forme_BS VALUES (743, 15, 60, 55, 60, 95, 70, 124, 0, 0, 0, 0, 0, 2);
INSERT INTO Forme_Talent VALUES (743, 126, 7, 177, 0, 15);
INSERT INTO Forme_Type VALUES (743, 9, 6, 15);
INSERT INTO Forme_GroupeOeuf VALUES (743, 15, 2, 5);
INSERT INTO Evolution VALUES (743,742,'Reproduction','',3,15);
//Rocabot
INSERT INTO Pokemon VALUES ('Rocabot',744);
INSERT INTO Forme VALUES (744, 744, 'Rocabot', '_744_rocabot_small','_744_rocabot', 15, 3840, 500, 'Rockruff', 0.0, 9.2, 'Inconnu');
INSERT INTO Forme_BS VALUES (744, 15, 45, 65, 40, 30, 40, 60, 0, 1, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (744, 14, 50, 57, 0, 15);
INSERT INTO Forme_Type VALUES (744, 14, 0, 15);
INSERT INTO Forme_GroupeOeuf VALUES (744, 15, 4, 0);
INSERT INTO Evolution VALUES (744,744,'Reproduction','',3,15);
INSERT INTO Evolution VALUES (744,745,'Dans Pokémon Soleil','1:25;12:0',1,15);
INSERT INTO Evolution VALUES (744,2199,'Dans Pokémon Lune','1:25;12:0',1,15);
//Lougaroc diurne
INSERT INTO Pokemon VALUES ('Lougaroc',745);
INSERT INTO Forme VALUES (745, 745, 'Lougaroc Diurne', '_745_lougaroc_diurne_small','_745_lougaroc_diurne', 15, 3840, 500, 'Lycanroc Diurne', 0.0, 25.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (745, 15, 75, 115, 65, 55, 65, 112, 0, 2, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (745, 14, 24, 57, 0, 15);
INSERT INTO Forme_Type VALUES (745, 14, 0, 15);
INSERT INTO Forme_GroupeOeuf VALUES (745, 15, 4, 0);
INSERT INTO Evolution VALUES (745,744,'Reproduction','',3,15);
//Lougaroc nocturne
INSERT INTO Forme VALUES (2199, 745, 'Lougaroc Nocturne', '__2199_lougaroc_nocturne_small','__2199_lougaroc_nocturne', 15, 3840, 500, 'Lycanroc Nocturne', 0.0, 25.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (2199, 15, 85, 115, 75, 55, 75, 82, 0, 2, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (2199, 14, 50, 56, 0, 15);
INSERT INTO Forme_Type VALUES (2199, 14, 0, 15);
INSERT INTO Forme_GroupeOeuf VALUES (2199, 15, 4, 0);
INSERT INTO Evolution VALUES (2199,744,'Reproduction','',3,15);
//Froussardine solitaire
INSERT INTO Pokemon VALUES ('Froussardine',746);
INSERT INTO Forme VALUES (746, 746, 'Froussardine solitaire', '_746_froussardine_solitaire_small','_746_froussardine_solitaire', 15, 3840, 500, 'Wishiwashi Solitaire', 0.0, 0.3, 'Inconnu');
INSERT INTO Forme_BS VALUES (746, 15, 45, 20, 20, 25, 25, 40, 1, 0, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (746, 207, 0, 0, 0, 15);
INSERT INTO Forme_Type VALUES (746, 4, 0, 15);
INSERT INTO Forme_GroupeOeuf VALUES (746, 15, 12, 0);
INSERT INTO Evolution VALUES (746,2200,'Reproduction','',3,15);
//Froussardine banc
INSERT INTO Forme VALUES (2200, 746, 'Froussardine banc', '__2200_froussardine_banc_small','__2200_froussardine_banc', 15, 3840, 500, 'Wishiwashi Banc', 0.0, 78.6, 'Inconnu');
INSERT INTO Forme_BS VALUES (2200, 15, 45, 140, 130, 140, 135, 30, 1, 0, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (2200, 207, 0, 0, 0, 15);
INSERT INTO Forme_Type VALUES (2200, 4, 0, 15);
INSERT INTO Forme_GroupeOeuf VALUES (2200, 15, 12, 0);
INSERT INTO Evolution VALUES (2200,2200,'Reproduction','',3,15);
//Mareanie ?
INSERT INTO Pokemon VALUES ('Mareanie',747);
INSERT INTO Forme VALUES (747, 747, 'Mareanie', '_747_mareanie_small','_747_mareanie', 15, 5120, 500, 'Mareanie', 0.0, 8.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (747, 15, 50, 53, 62, 43, 52, 45, 0, 0, 1, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (747, 208, 47, 66, 0, 15);
INSERT INTO Forme_Type VALUES (747, 12, 4, 15);
INSERT INTO Forme_GroupeOeuf VALUES (747, 15, 7, 0);
INSERT INTO Evolution VALUES (747,747,'Reproduction','',3,15);
INSERT INTO Evolution VALUES (747,748,'Par niveau','1:38',1,15);
//Toxapex ?
INSERT INTO Pokemon VALUES ('Toxapex',748);
INSERT INTO Forme VALUES (748, 748, 'Toxapex', '_748_toxapex_small','_748_toxapex', 15, 5120, 500, 'Toxapex', 0.0, 14.5, 'Inconnu');
INSERT INTO Forme_BS VALUES (748, 15, 50, 63, 152, 53, 142, 35, 0, 0, 2, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (748, 208, 47, 66, 0, 15);
INSERT INTO Forme_Type VALUES (748, 12, 4, 15);
INSERT INTO Forme_GroupeOeuf VALUES (748, 15, 7, 0);
INSERT INTO Evolution VALUES (748,747,'Reproduction','',3,15);
//Tiboudet
INSERT INTO Pokemon VALUES ('Tiboudet',749);
INSERT INTO Forme VALUES (749, 749, 'Tiboudet', '_749_tiboudet_small','_749_tiboudet', 15, 5120, 500, 'Mudbray', 0.0, 110.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (749, 15, 70, 100, 70, 45, 55, 45, 0, 1, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (749, 65, 209, 36, 0, 15);
INSERT INTO Forme_Type VALUES (749, 15, 0, 15);
INSERT INTO Forme_GroupeOeuf VALUES (749, 15, 4, 0);
INSERT INTO Evolution VALUES (749,749,'Reproduction','',3,15);
INSERT INTO Evolution VALUES (749,750,'Par niveau','1:30',1,15);
//Bourrinos
INSERT INTO Pokemon VALUES ('Bourrinos',750);
INSERT INTO Forme VALUES (750, 750, 'Bourrinos', '_750_bourrinos_small','_750_bourrinos', 15, 5120, 500, 'Mudsdale', 0.0, 920.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (750, 15, 100, 125, 100, 55, 85, 35, 0, 2, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (750, 65, 209, 36, 0, 15);
INSERT INTO Forme_Type VALUES (750, 15, 0, 15);
INSERT INTO Forme_GroupeOeuf VALUES (750, 15, 4, 0);
INSERT INTO Evolution VALUES (750,749,'Reproduction','',3,15);
//Dewpider ?
INSERT INTO Pokemon VALUES ('Dewpider',751);
INSERT INTO Forme VALUES (751, 751, 'Dewpider', '_751_dewpider_small','_751_dewpider', 15, 3840, 500, 'Dewpider', 0.0, 4.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (751, 15, 38, 40, 52, 40, 72, 27, 0, 0, 0, 0, 1, 0);
INSERT INTO Forme_Talent VALUES (751, 210, 0, 54, 0, 15);
INSERT INTO Forme_Type VALUES (751, 4, 9, 15);
INSERT INTO Forme_GroupeOeuf VALUES (751, 15, 7, 2);
INSERT INTO Evolution VALUES (751,751,'Reproduction','',3,15);
INSERT INTO Evolution VALUES (751,752,'Par niveau','1:22',1,15);
//Araquanid ?
INSERT INTO Pokemon VALUES ('Araquanid',752);
INSERT INTO Forme VALUES (752, 752, 'Araquanid', '_752_araquanid_small','_752_araquanid', 15, 3840, 500, 'Araquanid', 0.0, 82.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (752, 15, 38, 40, 52, 40, 72, 27, 0, 0, 0, 0, 1, 0);
INSERT INTO Forme_Talent VALUES (752, 210, 0, 54, 0, 15);
INSERT INTO Forme_Type VALUES (752, 4, 9, 15);
INSERT INTO Forme_GroupeOeuf VALUES (752, 15, 7, 2);
INSERT INTO Evolution VALUES (752,751,'Reproduction','',3,15);
//Mimantis
INSERT INTO Pokemon VALUES ('Mimantis',753);
INSERT INTO Forme VALUES (753, 753, 'Mimantis', '_753_mimantis_small','_753_mimantis', 15, 5120, 500, 'Fomantis', 0.0, 1.5, 'Inconnu');
INSERT INTO Forme_BS VALUES (753, 15, 40, 55, 35, 50, 35, 35, 0, 1, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (753, 93, 0, 124, 0, 15);
INSERT INTO Forme_Type VALUES (753, 11, 0, 15);
INSERT INTO Forme_GroupeOeuf VALUES (753, 15, 6, 0);
INSERT INTO Evolution VALUES (753,753,'Reproduction','',3,15);
INSERT INTO Evolution VALUES (753,754,'Par niveau','1:34;7:0',1,15);
//Floramantis
INSERT INTO Pokemon VALUES ('Floramantis',754);
INSERT INTO Forme VALUES (754, 754, 'Floramantis', '_754_floramantis_small','_754_floramantis', 15, 5120, 500, 'Lurantis', 0.0, 18.5, 'Inconnu');
INSERT INTO Forme_BS VALUES (754, 15, 70, 105, 90, 80, 90, 45, 0, 2, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (754, 93, 0, 124, 0, 15);
INSERT INTO Forme_Type VALUES (754, 11, 0, 15);
INSERT INTO Forme_GroupeOeuf VALUES (754, 15, 6, 0);
INSERT INTO Evolution VALUES (754,753,'Reproduction','',3,15);
//Spododo
INSERT INTO Pokemon VALUES ('Spododo',755);
INSERT INTO Forme VALUES (755, 755, 'Spododo', '_755_spododo_small','_755_spododo', 15, 5120, 500, 'Morelull', 0.0, 1.5, 'Inconnu');
INSERT INTO Forme_BS VALUES (755, 15, 40, 35, 55, 65, 75, 15, 0, 0, 0, 0, 1, 0);
INSERT INTO Forme_Talent VALUES (755, 96, 39, 6, 0, 15);
INSERT INTO Forme_Type VALUES (755, 11, 6, 15);
INSERT INTO Forme_GroupeOeuf VALUES (755, 15, 6, 0);
INSERT INTO Evolution VALUES (755,755,'Reproduction','',3,15);
INSERT INTO Evolution VALUES (755,756,'Par niveau','1:24',1,15);
//Spododo 2
INSERT INTO Pokemon VALUES ('Spododo2',756);
INSERT INTO Forme VALUES (756, 756, 'Spododo2', '_756_spododo2_small','_756_spododo2', 15, 5120, 500, 'Shiinotic', 0.0, 11.5, 'Inconnu');
INSERT INTO Forme_BS VALUES (756, 15, 60, 45, 80, 90, 100, 30, 0, 0, 0, 0, 2, 0);
INSERT INTO Forme_Talent VALUES (756, 96, 39, 6, 0, 15);
INSERT INTO Forme_Type VALUES (756, 11, 6, 15);
INSERT INTO Forme_GroupeOeuf VALUES (756, 15, 6, 0);
INSERT INTO Evolution VALUES (756,755,'Reproduction','',3,15);
//Tritox
INSERT INTO Pokemon VALUES ('Tritox',757);
INSERT INTO Forme VALUES (757, 757, 'Tritox', '_757_tritox_small','_757_tritox', 15, 5120, 125, 'Salandit', 0.0, 4.8, 'Inconnu');
INSERT INTO Forme_BS VALUES (757, 15, 48, 44, 40, 71, 40, 77, 0, 0, 0, 0, 0, 1);
INSERT INTO Forme_Talent VALUES (757, 212, 0, 64, 0, 15);
INSERT INTO Forme_Type VALUES (757, 12, 7, 15);
INSERT INTO Forme_GroupeOeuf VALUES (757, 15, 1, 13);
INSERT INTO Evolution VALUES (757,757,'Reproduction','',3,15);
INSERT INTO Evolution VALUES (757,758,'Par niveau','1:33;10:0',1,15);
//Tritox 2
INSERT INTO Pokemon VALUES ('Tritox2',758);
INSERT INTO Forme VALUES (758, 758, 'Tritox2', '_758_tritox2_small','_758_tritox2', 15, 5120, 1000, 'Salazzle', 0.0, 22.2, 'Inconnu');
INSERT INTO Forme_BS VALUES (758, 15, 68, 64, 60, 111, 60, 117, 0, 0, 0, 0, 0, 2);
INSERT INTO Forme_Talent VALUES (758, 212, 0, 64, 0, 15);
INSERT INTO Forme_Type VALUES (758, 12, 7, 15);
INSERT INTO Forme_GroupeOeuf VALUES (758, 15, 1, 13);
INSERT INTO Evolution VALUES (758,757,'Reproduction','',3,15);
//Nounourson
INSERT INTO Pokemon VALUES ('Nounourson',759);
INSERT INTO Forme VALUES (759, 759, 'Nounourson', '_759_nounourson_small','_759_nounourson', 15, 3840, 500, 'Stufful', 0.0, 6.8, 'Inconnu');
INSERT INTO Forme_BS VALUES (759, 15, 70, 75, 50, 45, 50, 50, 0, 1, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (759, 214, 152, 28, 0, 15);
INSERT INTO Forme_Type VALUES (759, 10, 2, 15);
INSERT INTO Forme_GroupeOeuf VALUES (759, 15, 4, 0);
INSERT INTO Evolution VALUES (759,759,'Reproduction','',3,15);
INSERT INTO Evolution VALUES (759,760,'Par niveau','1:27',1,15);
//Chelours
INSERT INTO Pokemon VALUES ('Chelours',760);
INSERT INTO Forme VALUES (760, 760, 'Chelours', '_760_chelours_small','_760_chelours', 15, 3840, 500, 'Bewear', 0.0, 135.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (760, 15, 120, 125, 80, 55, 60, 60, 0, 2, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (760, 214, 152, 20, 0, 15);
INSERT INTO Forme_Type VALUES (760, 10, 2, 15);
INSERT INTO Forme_GroupeOeuf VALUES (760, 15, 4, 0);
INSERT INTO Evolution VALUES (760,759,'Reproduction','',3,15);
//Croquine
INSERT INTO Pokemon VALUES ('Croquine',761);
INSERT INTO Forme VALUES (761, 761, 'Croquine', '_761_croquine_small','_761_croquine', 15, 5120, 1000, 'Bounsweet', 0.0, 3.2, 'Inconnu');
INSERT INTO Forme_BS VALUES (761, 15, 42, 30, 38, 30, 38, 32, 1, 0, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (761, 93, 64, 177, 0, 15);
INSERT INTO Forme_Type VALUES (761, 11, 0, 15);
INSERT INTO Forme_GroupeOeuf VALUES (761, 15, 6, 0);
INSERT INTO Evolution VALUES (761,761,'Reproduction','',3,15);
INSERT INTO Evolution VALUES (761,762,'Par niveau','1:18',1,15);
//Candine
INSERT INTO Pokemon VALUES ('Candine',762);
INSERT INTO Forme VALUES (762, 762, 'Candine', '_762_candine_small','_762_candine', 15, 5120, 1000, 'Steenee', 0.0, 8.2, 'Inconnu');
INSERT INTO Forme_BS VALUES (762, 15, 52, 40, 48, 40, 48, 62, 0, 0, 0, 0, 0, 2);
INSERT INTO Forme_Talent VALUES (762, 93, 64, 177, 0, 15);
INSERT INTO Forme_Type VALUES (762, 11, 0, 15);
INSERT INTO Forme_GroupeOeuf VALUES (762, 15, 6, 0);
INSERT INTO Evolution VALUES (762,761,'Reproduction','',3,15);
INSERT INTO Evolution VALUES (762,763,'Inconnu','12:0',1,15);
//Sucreine
INSERT INTO Pokemon VALUES ('Sucreine',763);
INSERT INTO Forme VALUES (763, 763, 'Sucreine', '_763_sucreine_small','_763_sucreine', 15, 5120, 1000, 'Tsareena', 0.0, 3.2, 'Inconnu');
INSERT INTO Forme_BS VALUES (763, 15, 72, 120, 98, 50, 98, 72, 0, 3, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (763, 93, 216, 177, 0, 15);
INSERT INTO Forme_Type VALUES (763, 11, 0, 15);
INSERT INTO Forme_GroupeOeuf VALUES (763, 15, 6, 0);
INSERT INTO Evolution VALUES (763,761,'Reproduction','',3,15);
//Guérilande
INSERT INTO Pokemon VALUES ('Guérilande',764);
INSERT INTO Forme VALUES (764, 764, 'Guérilande', '_764_guerilande_small','_764_guerilande', 15, 5120, 750, 'Comfey', 0.0, 0.3, 'Inconnu');
INSERT INTO Forme_BS VALUES (764, 15, 51, 52, 90, 82, 110, 100, 0, 0, 0, 0, 2, 0);
INSERT INTO Forme_Talent VALUES (764, 171, 217, 90, 0, 15);
INSERT INTO Forme_Type VALUES (764, 6, 0, 15);
INSERT INTO Forme_GroupeOeuf VALUES (764, 15, 6, 0);
INSERT INTO Evolution VALUES (764,764,'Reproduction','',3,15);
//Gouroutan
INSERT INTO Pokemon VALUES ('Gouroutan',765);
INSERT INTO Forme VALUES (765, 765, 'Gouroutan', '_765_gouroutan_small','_765_gouroutan', 15,5120,500, 'Oranguru', 76.0, 1.5, 'Inconnu');
INSERT INTO Forme_BS VALUES (765, 15, 90, 60, 90, 90, 110, 60, 0, 0, 0, 0, 2, 0);
INSERT INTO Forme_Talent VALUES (765, 36, 122, 172, 0, 15);
INSERT INTO Forme_Type VALUES (765, 10, 13, 15);
INSERT INTO Forme_GroupeOeuf VALUES (765, 15, 4, 0);
INSERT INTO Evolution VALUES (765,765,'Reproduction','',3,15);
//Quartermac
INSERT INTO Pokemon VALUES ('Quartermac',766);
INSERT INTO Forme VALUES (766, 766, 'Quartermac', '_766_quartermac_small','_766_quartermac', 15,5120,500, 'Passimian', 82.8, 2.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (766, 15, 100, 120, 90, 40, 60, 80, 0, 2, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (766, 211, 0, 52, 0, 15);
INSERT INTO Forme_Type VALUES (766, 2, 0, 15);
INSERT INTO Forme_GroupeOeuf VALUES (766, 15, 4, 0);
INSERT INTO Evolution VALUES (766,766,'Reproduction','',3,15);
//Sovkipou
INSERT INTO Pokemon VALUES ('Sovkipou',767);
INSERT INTO Forme VALUES (767, 767, 'Sovkipou', '_767_sovkipou_small','_767_sovkipou', 15, 5120, 500, 'Wimpod', 0.0, 12.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (767, 15, 25, 35, 40, 20, 30, 80, 0, 0, 0, 0, 0, 1);
INSERT INTO Forme_Talent VALUES (767, 218, 0, 0, 0, 15);
INSERT INTO Forme_Type VALUES (767, 9, 4, 15);
INSERT INTO Forme_GroupeOeuf VALUES (767, 15, 2, 9);
INSERT INTO Evolution VALUES (767,767,'Reproduction','',3,15);
INSERT INTO Evolution VALUES (767,768,'Par niveau','1:30',1,15);
//Sovkipou 2
INSERT INTO Pokemon VALUES ('Sovkipou2',768);
INSERT INTO Forme VALUES (768, 768, 'Sovkipou2', '_767_sovkipou2_small','_767_sovkipou2', 15, 5120, 500, 'Golisopod', 0.0, 108.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (768, 15, 75, 125, 140, 60, 90, 40, 0, 0, 2, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (768, 219, 0, 0, 0, 15);
INSERT INTO Forme_Type VALUES (768, 9, 4, 15);
INSERT INTO Forme_GroupeOeuf VALUES (768, 15, 2, 9);
INSERT INTO Evolution VALUES (768,767,'Reproduction','',3,15);
//Bacabouh
INSERT INTO Pokemon VALUES ('Bacabouh',769);
INSERT INTO Forme VALUES (769, 769, 'Bacabouh', '_769_bacabouh_small','_769_bacabouh', 15,3840,500, 'Sandygast', 70.0, 0.5, 'Inconnu');
INSERT INTO Forme_BS VALUES (769, 15, 55, 55, 80, 70, 45, 15, 0, 0, 1, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (769, 215, 0, 23, 0, 15);
INSERT INTO Forme_Type VALUES (769, 16, 15, 15);
INSERT INTO Forme_GroupeOeuf VALUES (769, 15, 11, 0);
INSERT INTO Evolution VALUES (769,769,'Reproduction','',3,15);
INSERT INTO Evolution VALUES (769,770,'Par niveau','1:42',1,15);
//Trépassable
INSERT INTO Pokemon VALUES ('Trépassable',770);
INSERT INTO Forme VALUES (770, 770, 'Trépassable', '_770_trepassable_small','_770_trepassable', 15,3840,500, 'Palossand', 250.0, 1.3, 'Inconnu');
INSERT INTO Forme_BS VALUES (770, 15, 85, 75, 110, 100, 75, 35, 0, 0, 2, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (770, 215, 0, 23, 0, 15);
INSERT INTO Forme_Type VALUES (770, 16, 15, 15);
INSERT INTO Forme_GroupeOeuf VALUES (770, 15, 11, 0);
INSERT INTO Evolution VALUES (770,769,'Reproduction','',3,15);
//Concombaffe
INSERT INTO Pokemon VALUES ('Concombaffe',771);
INSERT INTO Forme VALUES (771, 771, 'Concombaffe', '_771_concombaffe_small','_771_concombaffe', 15, 3840, 500, 'Pyukumuku', 0.0, 1.2, 'Inconnu');
INSERT INTO Forme_BS VALUES (771, 15, 55, 60, 130, 30, 130, 5, 0, 0, 0, 0, 2, 0);
INSERT INTO Forme_Talent VALUES (771, 221, 0, 0, 0, 15);
INSERT INTO Forme_Type VALUES (771, 4, 0, 15);
INSERT INTO Forme_GroupeOeuf VALUES (771, 15, 7, 0);
INSERT INTO Evolution VALUES (771,771,'Reproduction','',3,15);
//Type:0
INSERT INTO Pokemon VALUES ('Type:0',772);
INSERT INTO Forme VALUES (772, 772, 'Type:0', '_772_type0_small','_772_type0', 15,9999,9999, 'Type: Null', 120.5, 1.9, 'Inconnu');
INSERT INTO Forme_BS VALUES (772, 15, 95, 95, 95, 95, 95, 95, 2, 0, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (772, 86, 0, 0, 0, 15);
INSERT INTO Forme_Type VALUES (772, 10, 0, 15);
INSERT INTO Evolution VALUES (772,773,'Par bonheur','13:0;6:0',1,15);
//Silvallié
INSERT INTO Pokemon VALUES ('Silvallié',773);
INSERT INTO Forme VALUES (773, 773, 'Silvallié', '_773_silvallie_small','_773_silvallie', 15,9999,9999, 'Silvally', 100.5, 2.3, 'Inconnu');
INSERT INTO Forme_BS VALUES (773, 15, 95, 95, 95, 95, 95, 95, 3, 0, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (773, 206, 0, 0, 0, 15);
INSERT INTO Forme_Type VALUES (773, 10, 0, 15);
//Météno
INSERT INTO Pokemon VALUES ('Météno',774);
INSERT INTO Forme VALUES (774, 774, 'Météno', '_774_meteno_small','_774_meteno', 15, 6400, 9999, 'Minior', 0.0, 40.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (774, 15, 60, 60, 100, 60, 100, 60, 0, 0, 1, 0, 1, 0);
INSERT INTO Forme_Talent VALUES (774, 222, 0, 0, 0, 15);
INSERT INTO Forme_Type VALUES (774, 14, 18, 15);
INSERT INTO Forme_GroupeOeuf VALUES (774, 15, 10, 0);
INSERT INTO Evolution VALUES (774,774,'Reproduction','',3,15);
//Météno découvert
INSERT INTO Forme VALUES (2201, 774, 'Météno découvert', '__2201_meteno_decouvert_small','__2201_meteno_decouvert', 15, 6400, 9999, 'Minior Decouvert', 0.0, 0.3, 'Inconnu');
INSERT INTO Forme_BS VALUES (2201, 15, 60, 100, 60, 100, 60, 120, 0, 1, 0, 1, 0, 0);
INSERT INTO Forme_Talent VALUES (2201, 222, 0, 0, 0, 15);
INSERT INTO Forme_Type VALUES (2201, 14, 18, 15);
INSERT INTO Forme_GroupeOeuf VALUES (2201, 15, 10, 0);
INSERT INTO Evolution VALUES (2201,774,'Reproduction','',3,15);
//Dodoala
INSERT INTO Pokemon VALUES ('Dodoala',775);
INSERT INTO Forme VALUES (775, 775, 'Dodoala', '_775_dodoala_small','_775_dodoala', 15,5120,500, 'Komala', 19.9, 0.4, 'Inconnu');
INSERT INTO Forme_BS VALUES (775, 15, 65, 115, 65, 75, 95, 65, 0, 2, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (775, 213, 0, 0, 0, 15);
INSERT INTO Forme_Type VALUES (775, 10, 0, 15);
INSERT INTO Forme_GroupeOeuf VALUES (775, 15, 4, 0);
INSERT INTO Evolution VALUES (775,775,'Reproduction','',3,15);
//Boumata
INSERT INTO Pokemon VALUES ('Boumata',776);
INSERT INTO Forme VALUES (776, 776, 'Boumata', '_776_boumata_small','_776_boumata', 15,5120,500, 'Turtonator', 212.0, 2.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (776, 15, 60, 78, 135, 91, 85, 36, 0, 0, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (776, 75, 0, 23, 0, 15);
INSERT INTO Forme_Type VALUES (776, 7, 3, 15);
INSERT INTO Forme_GroupeOeuf VALUES (776, 15, 1, 13);
INSERT INTO Evolution VALUES (776,776,'Reproduction','',3,15);
//Togedemaru
INSERT INTO Pokemon VALUES ('Togedemaru',777);
INSERT INTO Forme VALUES (777, 777, 'Togedemaru', '_777_togedemaru_small','_777_togedemaru', 15, 2560, 500, 'Togedemaru', 0.0, 3.3, 'Inconnu');
INSERT INTO Forme_BS VALUES (777, 15, 65, 98, 63, 40, 73, 96, 0, 2, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (777, 164, 22, 62, 0, 15);
INSERT INTO Forme_Type VALUES (777, 5, 1, 15);
INSERT INTO Forme_GroupeOeuf VALUES (777, 15, 4, 5);
INSERT INTO Evolution VALUES (777,777,'Reproduction','',3,15);
//Mimiqui
INSERT INTO Pokemon VALUES ('Mimiqui',778);
INSERT INTO Forme VALUES (778, 778, 'Mimiqui', '_778_mimiqui_small','_778_mimiqui', 15, 5120, 500, 'Mimikyu', 0.0, 0.7, 'Inconnu');
INSERT INTO Forme_BS VALUES (778, 15, 55, 90, 80, 50, 105, 96, 0, 0, 0, 0, 2, 0);
INSERT INTO Forme_Talent VALUES (778, 223, 0, 0, 0, 15);
INSERT INTO Forme_Type VALUES (778, 16, 6, 15);
INSERT INTO Forme_GroupeOeuf VALUES (778, 15, 11, 0);
INSERT INTO Evolution VALUES (778,778,'Reproduction','',3,15);
//Denticrisse
INSERT INTO Pokemon VALUES ('Denticrisse',779);
INSERT INTO Forme VALUES (779, 779, 'Denticrisse', '_779_denticrisse_small','_779_denticrisse', 15, 3840, 500, 'Bruxish', 0.0, 19.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (779, 15, 65, 105, 70, 70, 70, 92, 0, 2, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (779, 224, 180, 42, 0, 15);
INSERT INTO Forme_Type VALUES (779, 4, 13, 15);
INSERT INTO Forme_GroupeOeuf VALUES (779, 15, 12, 0);
INSERT INTO Evolution VALUES (779,779,'Reproduction','',3,15);
//Draïeul
INSERT INTO Pokemon VALUES ('Braïeul',780);
INSERT INTO Forme VALUES (780, 780, 'Draïeul', '_780_draieul_small','_780_draieul', 15,5120, 500, 'Drampa', 185.0, 3.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (780, 15, 78, 60, 85, 135, 91, 36, 0, 0, 0, 2, 0, 0);
INSERT INTO Forme_Talent VALUES (780, 220, 117, 48, 0, 15);
INSERT INTO Forme_Type VALUES (780, 10, 13, 15);
INSERT INTO Forme_GroupeOeuf VALUES (780, 15, 1, 13);
INSERT INTO Evolution VALUES (780,780,'Reproduction','',3,15);
//Dhelmise?
INSERT INTO Pokemon VALUES ('Dhelmise',781);
INSERT INTO Forme VALUES (781, 781, 'Dhelmise', '_781_dhelmise_small','_781_dhelmise', 15, 6400, 9999, 'Dhelmise', 0.0, 210.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (781, 15, 70, 131, 100, 86, 90, 40, 0, 2, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (781, 225, 0, 0, 0, 15);
INSERT INTO Forme_Type VALUES (781, 16, 11, 15);
INSERT INTO Forme_GroupeOeuf VALUES (781, 15, 10, 0);
INSERT INTO Evolution VALUES (781,781,'Reproduction','',3,15);
//Bébécaille
INSERT INTO Pokemon VALUES ('Bébécaille',782);
INSERT INTO Forme VALUES (782, 782, 'Bébécaille', '_782_bebecaille_small','_782_bebecaille', 15,10240,500, 'Jangmo-o', 29.7, 0.6, 'Inconnu');
INSERT INTO Forme_BS VALUES (782, 15, 45, 55, 65, 45, 45, 45, 0, 0, 1, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (782, 167, 83, 77, 0, 15);
INSERT INTO Forme_Type VALUES (782, 3, 0, 15);
INSERT INTO Forme_GroupeOeuf VALUES (782, 15, 13, 0);
INSERT INTO Evolution VALUES (782,782,'Reproduction','',3,15);
INSERT INTO Evolution VALUES (782,783,'Par niveau','1:35',1,15);
//Ecaïd
INSERT INTO Pokemon VALUES ('Ecaïd',783);
INSERT INTO Forme VALUES (783, 783, 'Ecaïd', '_783_ecaid_small','_783_ecaid', 15,10240,500, 'Hakamo-o', 47.0, 1.2, 'Inconnu');
INSERT INTO Forme_BS VALUES (783, 15, 55, 75, 95, 65, 70, 65, 0, 0, 2, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (783, 167, 83, 77, 0, 15);
INSERT INTO Forme_Type VALUES (783, 3, 2, 15);
INSERT INTO Forme_GroupeOeuf VALUES (783, 15, 13, 0);
INSERT INTO Evolution VALUES (783,782,'Reproduction','',3,15);
INSERT INTO Evolution VALUES (783,784,'Par niveau','1:45',1,15);
//Ekaïser
INSERT INTO Pokemon VALUES ('Ekaïser',784);
INSERT INTO Forme VALUES (784, 784, 'Ekaïser', '_784_ekaiser_small','_784_ekaiser', 15,10240,500, 'Kommo-o', 78.2, 1.6, 'Inconnu');
INSERT INTO Forme_BS VALUES (784, 15, 75, 110, 125, 100, 105, 85, 0, 0, 3, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (784, 167, 83, 77, 0, 15);
INSERT INTO Forme_Type VALUES (784, 3, 2, 15);
INSERT INTO Forme_GroupeOeuf VALUES (784, 15, 13, 0);
INSERT INTO Evolution VALUES (784,782,'Reproduction','',3,15);
//Tokorico
INSERT INTO Pokemon VALUES ('Tokorico',785);
INSERT INTO Forme VALUES (785, 785, 'Tokorico', '_785_tokorico_small','_785_tokorico', 15,9999,9999, 'Tapu Koko', 20.5, 3.4, 'Inconnu');
INSERT INTO Forme_BS VALUES (785, 15, 70, 115, 85, 95, 75, 130, 0, 0, 0, 0, 0, 3);
INSERT INTO Forme_Talent VALUES (785, 205, 0, 122, 0, 15);
INSERT INTO Forme_Type VALUES (785, 5, 6, 15);
//Tokopiyon
INSERT INTO Pokemon VALUES ('Tokopiyon',786);
INSERT INTO Forme VALUES (786, 786, 'Tokopiyon', '_786_tokopiyon_small','_786_tokopiyon', 15,9999,9999, 'Tapu Lele', 18.6, 1.2, 'Inconnu');
INSERT INTO Forme_BS VALUES (786, 15, 70, 85, 75, 130, 115, 95, 0, 0, 0, 3, 0, 0);
INSERT INTO Forme_Talent VALUES (786, 202, 0, 122, 0, 15);
INSERT INTO Forme_Type VALUES (786, 13, 6, 15);
//Tokotoro
INSERT INTO Pokemon VALUES ('Tokotoro',787);
INSERT INTO Forme VALUES (787, 787, 'Tokotoro', '_787_tokotoro_small','_787_tokotoro', 15,9999,9999, 'Tapu Bulu', 45.5, 1.8, 'Inconnu');
INSERT INTO Forme_BS VALUES (787, 15, 70, 130, 115, 85, 95, 75, 0, 3, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (787, 203, 0, 122, 0, 15);
INSERT INTO Forme_Type VALUES (787, 11, 6, 15);
//Tokopisco
INSERT INTO Pokemon VALUES ('Tokopisco',788);
INSERT INTO Forme VALUES (788, 788, 'Tokopisco', '_788_tokopisco_small','_788_tokopisco', 15,9999,9999, 'Tapu Fini', 21.2, 1.3, 'Inconnu');
INSERT INTO Forme_BS VALUES (788, 15, 70, 75, 115, 95, 130, 85, 0, 0, 0, 0, 3, 0);
INSERT INTO Forme_Talent VALUES (788, 200, 0, 122, 0, 15);
INSERT INTO Forme_Type VALUES (788, 4, 6, 15);
//Cosmog
INSERT INTO Pokemon VALUES ('Cosmog',789);
INSERT INTO Forme VALUES (789, 789, 'Cosmog', '_789_cosmog_small','_789_cosmog', 15,9999,9999, 'Cosmog', 0.1, 0.2, 'Inconnu');
INSERT INTO Forme_BS VALUES (789, 15, 43, 29, 31, 29, 31, 37, 1, 0, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (789, 31, 0, 0, 0, 15);
INSERT INTO Forme_Type VALUES (789, 13, 0, 15);
INSERT INTO Evolution VALUES (789,790,'Par niveau','1:43',1,15);
//Cosmog 2
INSERT INTO Pokemon VALUES ('Cosmog2',790);
INSERT INTO Forme VALUES (790, 790, 'Cosmog2', '_790_cosmog2_small','_790_cosmog2', 15,9999,9999, 'Cosmoem', 0.0, 999.9, 'Inconnu');
INSERT INTO Forme_BS VALUES (790, 15, 43, 29, 131, 29, 131, 37, 0, 0, 1, 0, 1, 0);
INSERT INTO Forme_Talent VALUES (790, 62, 0, 0, 0, 15);
INSERT INTO Forme_Type VALUES (790, 13, 0, 15);
INSERT INTO Evolution VALUES (790,791,'Dans Pokémon Soleil','1:53;12:0',1,15);
INSERT INTO Evolution VALUES (790,792,'Dans Pokémon Lune','1:53;12:0',1,15);
//Solgaleo
INSERT INTO Pokemon VALUES ('Solgaleo',791);
INSERT INTO Forme VALUES (791, 791, 'Solgaleo', '_791_solgaleo_small','_791_solgaleo', 15,9999,9999, 'Solgaleo', 230.0, 3.4, 'Inconnu');
INSERT INTO Forme_BS VALUES (791, 15, 137, 137, 107, 113, 89, 97, 0, 3, 0, 0, 0, 0);
INSERT INTO Forme_Talent VALUES (791, 198, 0, 0, 0, 15);
INSERT INTO Forme_Type VALUES (791, 13, 1, 15);
//Lunala
INSERT INTO Pokemon VALUES ('Lunala',792);
INSERT INTO Forme VALUES (792, 792, 'Lunala', '_792_lunala_small','_792_lunala', 15,9999,9999, 'Lunala', 120.0, 4.0, 'Inconnu');
INSERT INTO Forme_BS VALUES (792, 15, 137, 113, 89, 137, 107, 97, 0, 0, 0, 3, 0, 0);
INSERT INTO Forme_Talent VALUES (792, 196, 0, 0, 0, 15);
INSERT INTO Forme_Type VALUES (792, 13, 16, 15);
//UC
//Magearna
//Marshadow
//https://paste.ee/r/zFXRA
//Pilule talent
DELETE FROM Objet WHERE id = 1705;
INSERT INTO Objet VALUES (1705,'Pilule talent');
DELETE FROM Objet_Serie WHERE idObjet = 1705;
INSERT INTO Objet_Serie VALUES (1705,13,'_17_05_pilule_talent','Pilule talent','Objet utilisable sur le terrain', 'Change le talent d''un Pokémon pour son deuxième talent, ne fonctionne pas sur les talents cachés','Ability Capsule');