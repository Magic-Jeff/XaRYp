//Changer version
UPDATE Version SET version=1026;
//Correction des noms français
UPDATE Forme SET Nom='Piclairon', ImageMini="_732_piclairon_small", Image="_732_piclairon" WHERE id=732;
UPDATE Forme SET Nom='Bazoucan', ImageMini="_733_bazoucan_small", Image="_733_bazoucan" WHERE id=733;
UPDATE Forme SET Nom='Crabominable', ImageMini="_740_crabominable_small", Image="_740_crabominable" WHERE id=740;
UPDATE Forme SET Nom='Vorastérie', ImageMini="_747_vorasterie_small", Image="_747_vorasterie" WHERE id=747;
UPDATE Forme SET Nom='Prédastérie', ImageMini="_748_predasterie_small", Image="_748_predasterie" WHERE id=748;
UPDATE Forme SET Nom='Araqua', ImageMini="_751_araqua_small", Image="_751_araqua" WHERE id=751;
UPDATE Forme SET Nom='Tarenbulle', ImageMini="_752_tarenbulle_small", Image="_752_tarenbulle" WHERE id=752;
UPDATE Forme SET Nom='Lampignon', ImageMini="_756_lampignon_small", Image="_756_lampignon" WHERE id=756;
UPDATE Forme SET Nom='Malamandre', ImageMini="_758_malamandre_small", Image="_758_malamandre" WHERE id=758;
UPDATE Forme SET Nom='Sarmuraï', ImageMini="_768_sarmurai_small", Image="_768_sarmurai" WHERE id=768;
UPDATE Forme SET Nom='Sinistrail', ImageMini="_781_sinistrail_small", Image="_781_sinistrail" WHERE id=781;
UPDATE Forme SET Nom='Cosmovum', ImageMini="_790_cosmovum_small", Image="_790_cosmovum" WHERE id=790;
//Nouvelles attaques
DELETE FROM Attaque WHERE id=665;
INSERT INTO Attaque VALUES (665,'Dragon Hammer');
DELETE FROM Attaque_Serie WHERE idAttaque=665;
INSERT INTO Attaque_Serie VALUES (665, 15, '(Dragon Hammer)', 10, 100, 1, 1, '', '', 'Dragon Hammer');
DELETE FROM Attaque WHERE id=666;
INSERT INTO Attaque VALUES (666,'Shadow Bone');
DELETE FROM Attaque_Serie WHERE idAttaque=666;
INSERT INTO Attaque_Serie VALUES (666, 15, '(Shadow Bone)', 10, 100, 1, 1, '', '', 'Shadow Bone');
//Mise à jour des nouvelles attaques
UPDATE Attaque_Serie SET nom='Centrifugifle', puissance=60, précision=100, type=17, genre=1, description='' WHERE idAttaque=620 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Estocorne', puissance=70, précision=0, type=1, genre=1, description='Ne peut pas échouer' WHERE idAttaque=621 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Projecteur', puissance=0, précision=0, type=10, genre=3, description='Redirige les attaques vers la cible' WHERE idAttaque=622 AND idSerie=15;
UPDATE Attaque_Serie SET nom='(Burn Up)', puissance=130, précision=100, type=7, genre=2, description='Le lanceur perd le type feu après cette attaque' WHERE idAttaque=625 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Cavalerie lourde', puissance=95, précision=95, type=15, genre=1, description='' WHERE idAttaque=627 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Larme à l''oeil', puissance=0, précision=0, type=10, genre=3, description='Baisse l''attaque et l''attaque spéciale ennemie' WHERE idAttaque=630 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Exécu-son', puissance=80, précision=100, type=17, genre=1, description='Empêche l''ennemi d''utiliser des attaques sonores pendant deux tours' WHERE idAttaque=631 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Aqua-brèche', puissance=85, précision=100, type=4, genre=1, description='Peut baisser la défense ennemie' WHERE idAttaque=632 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Furie-bond', puissance=80, précision=100, type=9, genre=1, description='Peut baisser l''attaque ennemie' WHERE idAttaque=633 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Champ psychique', puissance=0, précision=0, type=13, genre=3, description='Installe un champ psy sur le terrain' WHERE idAttaque=635 AND idSerie=15;
UPDATE Attaque_Serie SET nom='(Speed Swap)', puissance=0, précision=0, type=13, genre=3, description='Echange sa vitesse avec celle de la cible' WHERE idAttaque=636 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Feuillage', puissance=40, précision=100, type=11, genre=1, description='' WHERE idAttaque=639 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Psycho-croc', puissance=85, précision=100, type=13, genre=1, description='Détruit Voile aurore, Mur Lumière et Protection' WHERE idAttaque=634 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Tisse ombre', puissance=80, précision=100, type=16, genre=1, description='Empêche l''ennemi de fuir' WHERE idAttaque=640 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Dark lariat', puissance=85, précision=100, type=17, genre=1, description='Ignore les changements de stats de l''adversaire' WHERE idAttaque=641 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Aria de l''écume', puissance=90, précision=100, type=4, genre=2, description='Soigne la brulure' WHERE idAttaque=642 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Bec-canon', puissance=100, précision=100, type=18, genre=1, description='Attaque à la fin du tour, si un adversaire touche le Pokémon pendant le tour, il devient brûlé' WHERE idAttaque=643 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Marteau de glace', puissance=100, précision=90, type=8, genre=1, description='Baisse la vitesse du lanceur' WHERE idAttaque=644 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Danse éveil', puissance=90, précision=100, type=10, genre=2, description='Le type de l''attaque dépent du type de l''utilisateur' WHERE idAttaque=645 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Boule pollen', puissance=90, précision=100, type=9, genre=2, description='Soigne la cible à la place si c''est un allié' WHERE idAttaque=646 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Vif roc', puissance=40, précision=100, type=14, genre=1, description='Attaque toujours en premier' WHERE idAttaque=647 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Blockhaus', puissance=0, précision=0, type=12, genre=3, description='Protège et empoisonne tout ennemi touchant le Pokémon' WHERE idAttaque=648 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Lame solaire', puissance=125, précision=100, type=11, genre=1, description='Attaque en deux tours' WHERE idAttaque=649 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Vol-force', puissance=0, précision=100, type=11, genre=3, description='Se soigne et baisse l''attaque ennemie' WHERE idAttaque=650 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Botte sucrette', puissance=70, précision=100, type=11, genre=1, description='Baisse l''attaque ennemie' WHERE idAttaque=651 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Soin floral', puissance=0, précision=0, type=6, genre=3, description='Soigne 50% des PV du lanceur, soigne plus si un champ herbu est en place' WHERE idAttaque=652 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Sommation', puissance=0, précision=0, type=13, genre=3, description='Oblige la cible à lancer à nouveau la dernière capacité qu''elle a utilisée' WHERE idAttaque=653 AND idSerie=15;
UPDATE Attaque_Serie SET nom='(First Impression)', puissance=90, précision=100, type=9, genre=1, description='Ne peut être utilisée que le tour où le Pokémon entre dans le combat' WHERE idAttaque=654 AND idSerie=15;
UPDATE Attaque_Serie SET nom='(Shore Up)', puissance=0, précision=0, type=15, genre=3, description='Soigne 50% des PV du lanceur, soigne plus si une tempête de sable est en place' WHERE idAttaque=655 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Purification', puissance=0, précision=0, type=12, genre=3, description='Soigne le statut de la cible, et soigne les PV du lanceur' WHERE idAttaque=656 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Carapiège', puissance=150, précision=100, type=7, genre=2, description='Ne fait des dégats que si un ennemi touche le Pokémon pendant le tour' WHERE idAttaque=658 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Electrikipik', puissance=80, précision=100, type=5, genre=1, description='Peut apeurer' WHERE idAttaque=659 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Ancrage', puissance=80, précision=100, type=1, genre=1, description='Empêche l''ennemi de fuir' WHERE idAttaque=660 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Vibrécaille', puissance=110, précision=100, type=3, genre=2, description='Baisse la défense du lanceur' WHERE idAttaque=661 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Ire de la nature', puissance=0, précision=90, type=6, genre=2, description='Réduit de 50% les PV de la cible' WHERE idAttaque=662 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Choc météore', puissance=120, précision=100, type=7, genre=1, description='Ignore le talent de la cible' WHERE idAttaque=663 AND idSerie=15;
UPDATE Attaque_Serie SET nom='Rayon spectral', puissance=100, précision=100, type=16, genre=2, description='Ignore le talent de la cible' WHERE idAttaque=664 AND idSerie=15;
//Descriptions longues
UPDATE Attaque_Serie SET descriptionLongue=description WHERE descriptionLongue='';
//Pierre glace
DELETE FROM Objet WHERE id = 111;
INSERT INTO Objet VALUES (111,'Pierre glace');
DELETE FROM Objet_Serie WHERE idObjet = 111;
INSERT INTO Objet_Serie VALUES (111,15,'_01_11_pierre_glace','Pierre glace','Pierre évolution', 'Permet de faire évoluer certains Pokémon','Ice Stone');
//Nectars
DELETE FROM Objet WHERE id = 112;
INSERT INTO Objet VALUES (112,'Nectar mauve');
DELETE FROM Objet_Serie WHERE idObjet = 112;
INSERT INTO Objet_Serie VALUES (112,15,'_01_12_nectar_mauve','Nectar mauve','Objet d''évolution', 'Permet à Plumeline de changer de forme','Purple Nectar');
DELETE FROM Objet WHERE id = 113;
INSERT INTO Objet VALUES (113,'Nectar rouge');
DELETE FROM Objet_Serie WHERE idObjet = 113;
INSERT INTO Objet_Serie VALUES (113,15,'_01_13_nectar_rouge','Nectar rouge','Objet d''évolution', 'Permet à Plumeline de changer de forme','Red Nectar');
DELETE FROM Objet WHERE id = 114;
INSERT INTO Objet VALUES (114,'Nectar jaune');
DELETE FROM Objet_Serie WHERE idObjet = 114;
INSERT INTO Objet_Serie VALUES (114,15,'_01_14_nectar_jaune','Nectar jaune','Objet d''évolution', 'Permet à Plumeline de changer de forme','Yellow Nectar');
DELETE FROM Objet WHERE id = 115;
INSERT INTO Objet VALUES (115,'Nectar rose');
DELETE FROM Objet_Serie WHERE idObjet = 115;
INSERT INTO Objet_Serie VALUES (115,15,'_01_15_nectar_rose','Nectar rose','Objet d''évolution', 'Permet à Plumeline de changer de forme','Pink Nectar');
//Lien entre les formes alola
//[Rattata] Alola Form
DELETE FROM Forme_GroupeOeuf WHERE idForme=2185;
INSERT INTO Forme_GroupeOeuf VALUES (2185, 15, 4, 0);
DELETE FROM Evolution WHERE idForme=2185 OR idEvolution=2185;
INSERT INTO Evolution VALUES (2185, 2185, 'Reproduction', '', 3, 15);
//[Raticate] Alola Form
DELETE FROM Forme_GroupeOeuf WHERE idForme=2186;
INSERT INTO Forme_GroupeOeuf VALUES (2186, 15, 4, 0);
DELETE FROM Evolution WHERE idForme=2186 OR idEvolution=2186;
INSERT INTO Evolution VALUES (2186, 2185, 'Reproduction', '', 3, 15);
INSERT INTO Evolution VALUES (2185, 2186, 'Par niveau de nuit', '1:20;8:0', 1, 15);
//[Raichu] Alola Form
DELETE FROM Forme_GroupeOeuf WHERE idForme=2191;
INSERT INTO Forme_GroupeOeuf VALUES (2191, 15, 4, 5);
DELETE FROM Evolution WHERE idForme=2191 OR idEvolution=2191;
INSERT INTO Evolution VALUES (2191, 172, 'Reproduction', '', 3, 15);
INSERT INTO Evolution VALUES (25, 2191, 'Dans les jeux Soleil et Lune', '5:105;12:0', 1, 15);
//[Sandshrew] Alola Form
DELETE FROM Forme_GroupeOeuf WHERE idForme=2187;
INSERT INTO Forme_GroupeOeuf VALUES (2187, 15, 4, 0);
DELETE FROM Evolution WHERE idForme=2187 OR idEvolution=2187;
INSERT INTO Evolution VALUES (2187, 2187, 'Reproduction', '', 3, 15);
//[Sandslash] Alola Form
DELETE FROM Forme_GroupeOeuf WHERE idForme=2188;
INSERT INTO Forme_GroupeOeuf VALUES (2188, 15, 4, 0);
DELETE FROM Evolution WHERE idForme=2188 OR idEvolution=2188;
INSERT INTO Evolution VALUES (2188, 2187, 'Reproduction', '', 3, 15);
INSERT INTO Evolution VALUES (2187, 2188, 'Par pierre', '5:111', 1, 15);
//[Vulpix] Alola Form
DELETE FROM Forme_GroupeOeuf WHERE idForme=2183;
INSERT INTO Forme_GroupeOeuf VALUES (2183, 15, 4, 0);
DELETE FROM Evolution WHERE idForme=2183 OR idEvolution=2183;
INSERT INTO Evolution VALUES (2183, 2183, 'Reproduction', '', 3, 15);
//[Ninetales] Alola Form
DELETE FROM Forme_GroupeOeuf WHERE idForme=2184;
INSERT INTO Forme_GroupeOeuf VALUES (2184, 15, 4, 0);
DELETE FROM Evolution WHERE idForme=2184 OR idEvolution=2184;
INSERT INTO Evolution VALUES (2184, 2183, 'Reproduction', '', 3, 15);
INSERT INTO Evolution VALUES (2183, 2184, 'Par pierre', '5:111', 1, 15);
//[Meowth] Alola Form
DELETE FROM Forme_GroupeOeuf WHERE idForme=2192;
INSERT INTO Forme_GroupeOeuf VALUES (2192, 15, 4, 0);
DELETE FROM Evolution WHERE idForme=2192 OR idEvolution=2192;
INSERT INTO Evolution VALUES (2192, 2192, 'Reproduction', '', 3, 15);
//[Persian] Alola Form
DELETE FROM Forme_GroupeOeuf WHERE idForme=2202;
INSERT INTO Forme_GroupeOeuf VALUES (2202, 15, 4, 0);
DELETE FROM Evolution WHERE idForme=2202 OR idEvolution=2202;
INSERT INTO Evolution VALUES (2202, 2192, 'Reproduction', '', 3, 15);
INSERT INTO Evolution VALUES (2192, 2202, 'Par bonheur', '13:0;6:0', 1, 15);
//[Geodude] Alola Form
DELETE FROM Forme_GroupeOeuf WHERE idForme=2203;
INSERT INTO Forme_GroupeOeuf VALUES (2203, 15, 10, 0);
DELETE FROM Evolution WHERE idForme=2203 OR idEvolution=2203;
INSERT INTO Evolution VALUES (2203, 2203, 'Reproduction', '', 3, 15);
//[Graveler] Alola Form
DELETE FROM Forme_GroupeOeuf WHERE idForme=2204;
INSERT INTO Forme_GroupeOeuf VALUES (2204, 15, 10, 0);
DELETE FROM Evolution WHERE idForme=2204 OR idEvolution=2204;
INSERT INTO Evolution VALUES (2204, 2203, 'Reproduction', '', 3, 15);
INSERT INTO Evolution VALUES (2203, 2204, 'Par niveau', '1:25', 1, 15);
//[Golem] Alola Form
DELETE FROM Forme_GroupeOeuf WHERE idForme=2205;
INSERT INTO Forme_GroupeOeuf VALUES (2205, 15, 10, 0);
DELETE FROM Evolution WHERE idForme=2205 OR idEvolution=2205;
INSERT INTO Evolution VALUES (2205, 2203, 'Reproduction', '', 3, 15);
INSERT INTO Evolution VALUES (2204, 2205, 'Par échange', '4:0', 1, 15);
//[Grimer] Alola Form
DELETE FROM Forme_GroupeOeuf WHERE idForme=2194;
INSERT INTO Forme_GroupeOeuf VALUES (2194, 15, 11, 0);
DELETE FROM Evolution WHERE idForme=2194 OR idEvolution=2194;
INSERT INTO Evolution VALUES (2194, 2194, 'Reproduction', '', 3, 15);
//[Muk] Alola Form
DELETE FROM Forme_GroupeOeuf WHERE idForme=2195;
INSERT INTO Forme_GroupeOeuf VALUES (2195, 15, 11, 0);
DELETE FROM Evolution WHERE idForme=2195 OR idEvolution=2195;
INSERT INTO Evolution VALUES (2195, 2194, 'Reproduction', '', 3, 15);
INSERT INTO Evolution VALUES (2194, 2195, 'Par niveau', '1:38', 1, 15);
//[Exeggutor] Alola Form
DELETE FROM Forme_GroupeOeuf WHERE idForme=2189;
INSERT INTO Forme_GroupeOeuf VALUES (2189, 15, 6, 0);
DELETE FROM Evolution WHERE idForme=2189 OR idEvolution=2189;
INSERT INTO Evolution VALUES (2189, 102, 'Reproduction', '', 3, 15);
INSERT INTO Evolution VALUES (102, 2189, 'Dans les jeux Soleil et Lune', '5:108;12:0', 1, 15);
//[Marowak] Alola Form
DELETE FROM Forme_GroupeOeuf WHERE idForme=2190;
INSERT INTO Forme_GroupeOeuf VALUES (2190, 15, 1, 0);
DELETE FROM Evolution WHERE idForme=2190 OR idEvolution=2190;
INSERT INTO Evolution VALUES (2190, 104, 'Reproduction', '', 3, 15);
INSERT INTO Evolution VALUES (104, 2190, 'Dans les jeux Soleil et Lune', '1:28;8:0;12:0', 1, 15);
//[Diglett] Alola Form
DELETE FROM Forme_GroupeOeuf WHERE idForme=2206;
INSERT INTO Forme_GroupeOeuf VALUES (2206, 15, 4, 0);
DELETE FROM Evolution WHERE idForme=2206 OR idEvolution=2206;
INSERT INTO Evolution VALUES (2206, 2206, 'Reproduction', '', 3, 15);
//[Dugtrio] Alola Form
DELETE FROM Forme_GroupeOeuf WHERE idForme=2207;
INSERT INTO Forme_GroupeOeuf VALUES (2207, 15, 4, 0);
DELETE FROM Evolution WHERE idForme=2207 OR idEvolution=2207;
INSERT INTO Evolution VALUES (2207, 2206, 'Reproduction', '', 3, 15);
INSERT INTO Evolution VALUES (2206, 2207, 'Par niveau', '1:26', 1, 15);
//Evolution Chrysapile
DELETE FROM Evolution WHERE idForme=737 AND type=1;
INSERT INTO Evolution VALUES (737,738, 'Dans le canyon de Poni', '13:0;12:0', 1, 15);
//Evolution Crabagarre
DELETE FROM Evolution WHERE idForme=739 AND type=1;
INSERT INTO Evolution VALUES (739,740, 'S''il neige', '13:0;12:0', 1, 15);
//Formes plumeline
DELETE FROM Evolution WHERE idForme IN (741,2196,2197,2198) AND type IN (1, 2);
INSERT INTO Evolution VALUES (2196,741, 'Par objet', '5:112', 2, 15);
INSERT INTO Evolution VALUES (2197,741, 'Par objet', '5:112', 2, 15);
INSERT INTO Evolution VALUES (2198,741, 'Par objet', '5:112', 2, 15);
INSERT INTO Evolution VALUES (741,2196, 'Par objet', '5:113', 2, 15);
INSERT INTO Evolution VALUES (2197,2196, 'Par objet', '5:113', 2, 15);
INSERT INTO Evolution VALUES (2198,2196, 'Par objet', '5:113', 2, 15);
INSERT INTO Evolution VALUES (741,2197, 'Par objet', '5:115', 2, 15);
INSERT INTO Evolution VALUES (2196,2197, 'Par objet', '5:115', 2, 15);
INSERT INTO Evolution VALUES (2198,2197, 'Par objet', '5:115', 2, 15);
INSERT INTO Evolution VALUES (741,2198, 'Par objet', '5:114', 2, 15);
INSERT INTO Evolution VALUES (2196,2198, 'Par objet', '5:114', 2, 15);
INSERT INTO Evolution VALUES (2197,2198, 'Par objet', '5:114', 2, 15);
//Evolutions rocabot
DELETE FROM Evolution WHERE idForme=744 AND type=1;
INSERT INTO Evolution VALUES (744,745, 'Dans Pokémon Soleil', '1:25;7:0;12:0', 1, 15);
INSERT INTO Evolution VALUES (744,2199, 'Dans Pokémon Lune', '1:25;8:0;12:0', 1, 15);
//Reproduction et formes Froussardine
DELETE FROM Evolution WHERE idForme IN (746,2200) AND type IN (1, 2, 3);
INSERT INTO Evolution VALUES (746, 746, 'Reproduction', '', 3, 15);
INSERT INTO Evolution VALUES (2200, 746, 'Reproduction', '', 3, 15);
INSERT INTO Evolution VALUES (746,2200, 'Au dessus de 25% PV', '1:20;12:0', 2, 15);
INSERT INTO Evolution VALUES (2200,746, 'En dessous de 25% PV', '12:0', 2, 15);
//Evolution Sucreine
DELETE FROM Evolution WHERE idForme=762 AND type=1;
INSERT INTO Evolution VALUES (762,763, 'En connaissant Ecrasement', '13:0;12:0', 1, 15);
//Forme Météno
DELETE FROM Evolution WHERE idForme IN (774, 2201) AND type=2;
INSERT INTO Evolution VALUES (746,2201, 'En dessous de 50% PV', '12:0', 2, 15);
INSERT INTO Evolution VALUES (2201,746, 'Au dessus de 50% PV, en dehors du combat', '12:0', 2, 15);
//Attaques Plumeline, Meteno et Froussardine
DELETE FROM Forme_Attaque WHERE idForme IN (2198,2196,2197,2200,2201) AND idSerie = 15;
INSERT INTO Forme_Attaque SELECT 2198,idSerie,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=741 AND idSerie=15;
INSERT INTO Forme_Attaque SELECT 2196,idSerie,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=741 AND idSerie=15;
INSERT INTO Forme_Attaque SELECT 2197,idSerie,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=741 AND idSerie=15;
INSERT INTO Forme_Attaque SELECT 2200,idSerie,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=746 AND idSerie=15;
INSERT INTO Forme_Attaque SELECT 2201,idSerie,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=774 AND idSerie=15;
//Attaques Lougaroc nocturne
DELETE FROM Forme_Attaque WHERE idForme=2199 AND idSerie=15;
INSERT INTO Forme_Attaque VALUES (2199,15,90,10,'Evolution');
INSERT INTO Forme_Attaque VALUES (2199,15,90,1,'Nv  1');
INSERT INTO Forme_Attaque VALUES (2199,15,218,1,'Nv  1');
INSERT INTO Forme_Attaque VALUES (2199,15,225,1,'Nv  1');
INSERT INTO Forme_Attaque VALUES (2199,15,1,1,'Nv  1');
INSERT INTO Forme_Attaque VALUES (2199,15,233,1,'Nv  1');
INSERT INTO Forme_Attaque VALUES (2199,15,204,1,'Nv  1');
INSERT INTO Forme_Attaque VALUES (2199,15,83,1,'Nv  1');
INSERT INTO Forme_Attaque VALUES (2199,15,204,1,'Nv  4');
INSERT INTO Forme_Attaque VALUES (2199,15,83,1,'Nv  7');
INSERT INTO Forme_Attaque VALUES (2199,15,339,1,'Nv 12');
INSERT INTO Forme_Attaque VALUES (2199,15,427,1,'Nv 15');
INSERT INTO Forme_Attaque VALUES (2199,15,370,1,'Nv 18');
INSERT INTO Forme_Attaque VALUES (2199,15,103,1,'Nv 23');
INSERT INTO Forme_Attaque VALUES (2199,15,65,1,'Nv 26');
INSERT INTO Forme_Attaque VALUES (2199,15,287,1,'Nv 29');
INSERT INTO Forme_Attaque VALUES (2199,15,111,1,'Nv 34');
INSERT INTO Forme_Attaque VALUES (2199,15,74,1,'Nv 37');
INSERT INTO Forme_Attaque VALUES (2199,15,86,1,'Nv 40');
INSERT INTO Forme_Attaque VALUES (2199,15,284,1,'Nv 45');
INSERT INTO Forme_Attaque VALUES (2199,15,288,1,'Nv 48');
INSERT INTO Forme_Attaque VALUES (2199,15,65,4,'CT 05');
INSERT INTO Forme_Attaque VALUES (2199,15,33,4,'CT 06');
INSERT INTO Forme_Attaque VALUES (2199,15,389,4,'CT 08');
INSERT INTO Forme_Attaque VALUES (2199,15,35,4,'CT 10');
INSERT INTO Forme_Attaque VALUES (2199,15,225,4,'CT 12');
INSERT INTO Forme_Attaque VALUES (2199,15,38,4,'CT 17');
INSERT INTO Forme_Attaque VALUES (2199,15,40,4,'CT 21');
INSERT INTO Forme_Attaque VALUES (2199,15,42,4,'CT 27');
INSERT INTO Forme_Attaque VALUES (2199,15,101,4,'CT 31');
INSERT INTO Forme_Attaque VALUES (2199,15,43,4,'CT 32');
INSERT INTO Forme_Attaque VALUES (2199,15,103,4,'CT 39');
INSERT INTO Forme_Attaque VALUES (2199,15,45,4,'CT 42');
INSERT INTO Forme_Attaque VALUES (2199,15,46,4,'CT 44');
INSERT INTO Forme_Attaque VALUES (2199,15,47,4,'CT 45');
INSERT INTO Forme_Attaque VALUES (2199,15,48,4,'CT 48');
INSERT INTO Forme_Attaque VALUES (2199,15,49,4,'CT 49');
INSERT INTO Forme_Attaque VALUES (2199,15,426,4,'CT 69');
INSERT INTO Forme_Attaque VALUES (2199,15,288,4,'CT 71');
INSERT INTO Forme_Attaque VALUES (2199,15,52,4,'CT 75');
INSERT INTO Forme_Attaque VALUES (2199,15,111,4,'CT 80');
INSERT INTO Forme_Attaque VALUES (2199,15,54,4,'CT 87');
INSERT INTO Forme_Attaque VALUES (2199,15,55,4,'CT 88');
INSERT INTO Forme_Attaque VALUES (2199,15,56,4,'CT 90');
INSERT INTO Forme_Attaque VALUES (2199,15,390,4,'CT 95');
INSERT INTO Forme_Attaque VALUES (2199,15,58,4,'CT100');
//Talents
UPDATE Talent_Serie SET nom='Mèche rebelle' WHERE idTalent=229;
UPDATE Talent_Serie SET nom='Peau électrique' WHERE idTalent=228;
UPDATE Talent_Serie SET nom='Osmose' WHERE idTalent=227;
UPDATE Talent_Serie SET nom='Chasse-neige' WHERE idTalent=226;
UPDATE Talent_Serie SET nom='Expert Acier' WHERE idTalent=225;
UPDATE Talent_Serie SET nom='Corps coloré' WHERE idTalent=224;
UPDATE Talent_Serie SET nom='Fantômasque' WHERE idTalent=223;
UPDATE Talent_Serie SET nom='Bouclier-Carcan' WHERE idTalent=222;
UPDATE Talent_Serie SET nom='Expuls''Organes' WHERE idTalent=221;
UPDATE Talent_Serie SET nom='Repli tactique' WHERE idTalent=219;
UPDATE Talent_Serie SET nom='Escampette' WHERE idTalent=218;
UPDATE Talent_Serie SET nom='Prioguérison' WHERE idTalent=217;
UPDATE Talent_Serie SET nom='Prestance royale' WHERE idTalent=216;
UPDATE Talent_Serie SET nom='Boule de poils' WHERE idTalent=214;
UPDATE Talent_Serie SET nom='Aquabulle' WHERE idTalent=210;
UPDATE Talent_Serie SET nom='Endurance' WHERE idTalent=209;
UPDATE Talent_Serie SET nom='Cruauté' WHERE idTalent=208;
UPDATE Talent_Serie SET nom='Banc' WHERE idTalent=207;
UPDATE Talent_Serie SET nom='Danseuse' WHERE idTalent=204;
UPDATE Talent_Serie SET nom='Batterie' WHERE idTalent=201;
UPDATE Talent_Serie SET nom='(Liquid Voice)' WHERE idTalent=197;
UPDATE Talent_Serie SET nom='(Long Reach)' WHERE idTalent=195;
//Description longue des talents
UPDATE Talent_Serie SET astuce=description WHERE astuce='';
//Correction talent de formes
UPDATE Forme_Talent SET idTalentS = 0 WHERE idForme IN (722,723,724,725,726,727,728,729,730) AND idSerie=15;
UPDATE Forme_Talent SET idTalentI = 192, idTalent1 = 186 WHERE idForme = 2181 AND idSerie=15;
DELETE FROM Forme_Talent WHERE idForme=718 AND idSerie=15;
INSERT INTO Forme_Talent VALUES (718,186,0,0,192,15);