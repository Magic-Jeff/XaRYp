//Changer version
UPDATE Version SET version=1041;
//Corriger ;DT
UPDATE Forme_Attaque SET data=REPLACE(data,';DT','DT') WHERE data LIKE ';;;DT%';
UPDATE Forme_Attaque SET data=REPLACE(data,';DT','DT') WHERE data LIKE ';;DT%';
UPDATE Forme_Attaque SET data=REPLACE(data,';DT','DT') WHERE data LIKE ';DT%';
//Corriger les _ dans les talents et les capacités
UPDATE Attaque_Serie SET description=REPLACE(description,'_','');
UPDATE Talent_Serie SET description=REPLACE(description,'_','');
//Enlever TC à giga dracaufeu, giga pikachu, giga miaouss, giga evoli
UPDATE Forme_Talent SET idTalentS=0 WHERE idForme IN (2225,2227,2228,2233);
//Corriger noms dans table Pokemon
UPDATE Pokemon SET Nom='Bekaglaçon' WHERE PokedexNational=875;
UPDATE Pokemon SET Nom='Wimessir' WHERE PokedexNational=876;
UPDATE Pokemon SET Nom='Morpeko' WHERE PokedexNational=877;
//Corriger les noms de forme
UPDATE Forme SET Nom='Necrozma Aile de l''aurore' WHERE id=2209;
UPDATE Forme SET Nom='Necrozma Crinière du couchant' WHERE id=2210;
//Corriger les noms SD dans Forme
UPDATE Forme SET NomSD='Melmetal-Gmax' WHERE id=2236;
UPDATE Forme SET NomSD='Corviknight-Gmax' WHERE id=2237;
UPDATE Forme SET NomSD='Orbeetle-Gmax' WHERE id=2238;
UPDATE Forme SET NomSD='Drednaw-Gmax' WHERE id=2239;
UPDATE Forme SET NomSD='Coalossal-Gmax' WHERE id=2240;
UPDATE Forme SET NomSD='Flapple-Gmax' WHERE id=2241;
UPDATE Forme SET NomSD='Appletun-Gmax' WHERE id=2242;
UPDATE Forme SET NomSD='Sandaconda-Gmax' WHERE id=2243;
UPDATE Forme SET NomSD='Toxtricity-Low-Key' WHERE id=2252;
UPDATE Forme SET NomSD='Toxtricity-Gmax' WHERE id=2244;
UPDATE Forme SET NomSD='Centiskorch-Gmax' WHERE id=2245;
UPDATE Forme SET NomSD='Hatterene-Gmax' WHERE id=2246;
UPDATE Forme SET NomSD='Grimmsnarl-Gmax' WHERE id=2247;
UPDATE Forme SET NomSD='Alcremie-Gmax' WHERE id=2248;
UPDATE Forme SET NomSD='Eiscue-Noice' WHERE id=2253;
UPDATE Forme SET NomSD='Indeedee-F' WHERE id=876;
UPDATE Forme SET NomSD='Indeedee' WHERE id=2254;
UPDATE Forme SET NomSD='Morpeko-Hangry' WHERE id=2255;
UPDATE Forme SET NomSD='Copperajah-Gmax' WHERE id=2249;
UPDATE Forme SET NomSD='Duraludon-Gmax' WHERE id=2250;
UPDATE Forme SET NomSD='Zacian-Crowned' WHERE id=2256;
UPDATE Forme SET NomSD='Zamazenta-Crowned' WHERE id=2257;
UPDATE Forme SET NomSD='Eternatus-Eternamax' WHERE id=2258;
UPDATE Forme SET NomSD='Giga-Charizard'WHERE id=2225;
UPDATE Forme SET NomSD='Giga-Butterfree'WHERE id=2226;
UPDATE Forme SET NomSD='Giga-Pikachu'WHERE id=2227;
UPDATE Forme SET NomSD='Giga-Meowth'WHERE id=2228;
UPDATE Forme SET NomSD='Giga-Machamp'WHERE id=2229;
UPDATE Forme SET NomSD='Giga-Gengar'WHERE id=2230;
UPDATE Forme SET NomSD='Giga-Kingler'WHERE id=2231;
UPDATE Forme SET NomSD='Giga-Lapras'WHERE id=2232;
UPDATE Forme SET NomSD='Giga-Eevee'WHERE id=2233;
UPDATE Forme SET NomSD='Giga-Snorlax'WHERE id=2234;
UPDATE Forme SET NomSD='Giga-Garbodor'WHERE id=2235;
//Modifier les cartes
UPDATE Serie SET carte = '1;maps_kanto' WHERE id=1;
UPDATE Serie SET carte = '1;maps_kanto' WHERE id=2;
UPDATE Serie SET carte = '0;not' WHERE id=3;
UPDATE Serie SET carte = '0;not' WHERE id=4;
UPDATE Serie SET carte = '0;not' WHERE id=5;
UPDATE Serie SET carte = '0;not' WHERE id=6;
UPDATE Serie SET carte = '0;not' WHERE id=7;
UPDATE Serie SET carte = '0;not' WHERE id=8;
UPDATE Serie SET carte = '0;not' WHERE id=9;
UPDATE Serie SET carte = '0;not' WHERE id=10;
UPDATE Serie SET carte = '0;maps_unys' WHERE id=11;
UPDATE Serie SET carte = '1;maps_unys2' WHERE id=12;
UPDATE Serie SET carte = '1;maps_kalos' WHERE id=13;
UPDATE Serie SET carte = '1;maps_hoenn_6G' WHERE id=14;
UPDATE Serie SET carte = '0;not' WHERE id=15;
UPDATE Serie SET carte = '0;not' WHERE id=16;
UPDATE Serie SET carte = '0;not' WHERE id=17;
UPDATE Serie SET carte = '0;not' WHERE id=18;
//Correction images
UPDATE Pokemon SET Nom='Hexadron' WHERE PokedexNational=870;
UPDATE Forme SET Nom='Hexadron', ImageMini='_870_hexadron_small', Image='_870_hexadron' WHERE id=870;
UPDATE Pokemon SET Nom='Beldeneige' WHERE PokedexNational=873;
UPDATE Forme SET Nom='Beldeneige', ImageMini='_873_beldeneige_small', Image='_873_beldeneige' WHERE id=873;
UPDATE Forme SET Image='_875_bekaglacon_tete_de_gel' WHERE id=875;
UPDATE Pokemon SET Nom='Duralugon' WHERE PokedexNational=884;
UPDATE Forme SET Nom='Duralugon', ImageMini='_884_duralugon_small', Image='_884_duralugon', NomSD='Duralugon' WHERE id=884;
UPDATE Forme SET Nom='Giga Duralugon', ImageMini='__2250_giga_duralugon_small', Image='__2250_giga_duralugon', NomSD='Duralugon-Gmax' WHERE id=2250;
//Correction type toile gluante
UPDATE Attaque_Serie SET genre=3 WHERE idAttaque=521;
//Correction Cuiller tordue
UPDATE Objet_Serie SET nomSD='Twisted Spoon' WHERE idObjet=425;
//Modification dream ball
DELETE FROM Objet_Serie WHERE idObjet=1313 AND idSerie=18;
INSERT INTO Objet_Serie VALUES (1313,18,'_13_13_reveball','Rêve Ball','PokéBall','Une ball plus efficace sur un Pokémon endormi','Dream Ball');
//Mise à jour talents
DELETE FROM Talent_Serie WHERE idTalent IN (223,32,85,37,36,22,128,64,65,100,94,144,113,55) AND idSerie=18;
UPDATE Talent_Serie SET terrain='Divise par deux le nombre de pas nécessaires à l''éclosion d''un oeuf' WHERE idTalent=247;
INSERT INTO Talent_Serie VALUES (223,18,'Fantômasque','Le déguisement qui recouvre le corps du Pokémon est capable de le protéger d''une attaque.','Le Pokémon peut encaisser un coup en ne prenant qu''un huitième des dégats. Quand cela arrive, son déguisement tombe. Si le Pokémon est ensuite remplacé et ensuite revient dans le combat, il ne sera pas protégé d''un autre coup.','','','Disguise');
INSERT INTO Talent_Serie SELECT idTalent,18,nom,description,astuce,'Si le Pokémon est en tête d''équipe, les chances de rencontrer un Pokémon sauvage de type Feu augmentent de 50%',immunite,nomSD FROM Talent_Serie WHERE idTalent=32 AND idSerie=5;
INSERT INTO Talent_Serie SELECT idTalent,18,nom,description,astuce,'Si le Pokémon est en tête d''équipe, les chances de rencontrer un Pokémon sauvage de type Plante augmentent de 50%',immunite,nomSD FROM Talent_Serie WHERE idTalent=85 AND idSerie=11;
INSERT INTO Talent_Serie SELECT idTalent,18,nom,description,astuce,'Si le Pokémon est placé en tête d''équipe, les chances de rencontrer des Pokémon sauvages diminuent',immunite,nomSD FROM Talent_Serie WHERE idTalent=37 AND idSerie=13;
INSERT INTO Talent_Serie SELECT idTalent,18,nom,description,'Le Pokémon ne peut pas être apeuré. Ce talent empêche également la statistique d''attaque d''être baissée à cause du talent Intimidation',terrain,immunite,nomSD FROM Talent_Serie WHERE idTalent=36 AND idSerie=5;
INSERT INTO Talent_Serie SELECT idTalent,18,nom,description,astuce,'Si le Pokémon est en tête d''équipe, les chances de rencontrer un Pokémon sauvage de type Electrik augmentent de 50%',immunite,nomSD FROM Talent_Serie WHERE idTalent=22 AND idSerie=5;
INSERT INTO Talent_Serie SELECT idTalent,18,nom,description,'A la fin de chaque tour, le Pokémon muni de Lunatique verra aléatoirement une de ses statistiques augmenter de deux niveaux, et une autre baisser d''un niveau. Cela ne concerne pas l''esquive et la précision',terrain,immunite,nomSD FROM Talent_Serie WHERE idTalent=128 AND idSerie=11;
INSERT INTO Talent_Serie SELECT idTalent,18,nom,description,'Le Pokémon est immunisé des effets des capacités Attraction, Séduction, Provoc et des talents Joli sourire et Intimidation.',terrain,immunite,nomSD FROM Talent_Serie WHERE idTalent=64 AND idSerie=13;
INSERT INTO Talent_Serie SELECT idTalent,18,nom,description,'Tempo perso empêche le Pokémon d''être confus. Ce talent empêche également la statistique d''attaque d''être baissée à cause du talent Intimidation',terrain,immunite,nomSD FROM Talent_Serie WHERE idTalent=65 AND idSerie=5;
UPDATE Talent_Serie SET description = 'Si le Pokémon muni de Phobique est touché par une capacité de type Spectre, Ténèbres ou Insecte, sa statistique de Vitesse est alors augmentée d''un niveau', astuce = 'Si le Pokémon muni de Phobique est touché par une capacité de type Spectre, Ténèbres ou Insecte, sa statistique de Vitesse est alors augmentée d''un niveau' WHERE idTalent=100;
INSERT INTO Talent_Serie SELECT idTalent,18,nom,'Si le Pokémon muni de Phobique est touché par une capacité de type Spectre, Ténèbres ou Insecte ou par le talent Intimidation, sa statistique de Vitesse est alors augmentée d''un niveau','Si le Pokémon muni de Phobique est touché par une capacité de type Spectre, Ténèbres ou Insecte ou par le talent Intimidation, sa statistique de Vitesse est alors augmentée d''un niveau',terrain,immunite,nomSD FROM Talent_Serie WHERE idTalent=100 AND idSerie=11;
INSERT INTO Talent_Serie SELECT idTalent,18,nom,description,'Les capacités de type Normal ou Combat utilisées par ce Pokémon peuvent toucher les Pokémon de type Spectre. Ce talent empêche également la statistique d''attaque d''être baissée à cause du talent Intimidation',terrain,immunite,nomSD FROM Talent_Serie WHERE idTalent=94 AND idSerie=8;
INSERT INTO Talent_Serie SELECT idTalent,18,nom,description,astuce,'Si le Pokémon est en tête d''équipe, les chances de rencontrer un Pokémon sauvage de type Eau augmentent de 50%',immunite,nomSD FROM Talent_Serie WHERE idTalent=144 AND idSerie=8;
INSERT INTO Talent_Serie SELECT idTalent,18,nom,description,astuce,'Si le Pokémon en tête d''équipe a Oeil composé, les Pokémon sauvages ont plus de chances de tenir un objet',immunite,nomSD FROM Talent_Serie WHERE idTalent=113 AND idSerie=5;
INSERT INTO Talent_Serie SELECT idTalent,18,nom,description,astuce,'Si le Pokémon en tête d''équipe a Synchro, les Pokémon sauvages auront la même nature',immunite,nomSD FROM Talent_Serie WHERE idTalent=55 AND idSerie=5;
UPDATE Talent_Serie SET terrain='Aucun effet hors combat' WHERE terrain='';
//Mise à jour Capacités
DELETE FROM Attaque_Serie WHERE idAttaque IN (657,126,585,339,352) AND idSerie=18;
INSERT INTO Attaque_Serie SELECT idAttaque, 18,nom,120,effet,précision,effet2,précision2,type,genre,pp,description,descriptionLongue,categorie,nomSD FROM Attaque_Serie WHERE idAttaque = 657 AND idSerie=15;
INSERT INTO Attaque_Serie SELECT idAttaque, 18,nom,50,',0,76,5,',précision,effet2,précision2,type,genre,pp,'Frappe l''ennemi en tournant sur soi-même. Enlève des pièges et augmente la vitesse','En plus de faire un peu de dégats, cette capacité retire les effets de Vampigraine et des capacités piégeante comme Danse Flamme. Augmente aussi la vitesse d''un niveau',categorie,nomSD FROM Attaque_Serie WHERE idAttaque = 126 AND idSerie=3;
UPDATE Attaque_Serie SET effet=',60,24,' WHERE idAttaque=585;
INSERT INTO Attaque_Serie SELECT idAttaque, 18,nom,puissance,',60,9,',précision,effet2,précision2,type,genre,pp,'Protège le pokémon des dégâts reçus et diminue l''Attaque de tout autre pokémon touchant le lanceur d''un niveau.','Protège le pokémon des dégâts reçus et diminue l''Attaque de tout autre pokémon touchant le lanceur d''un niveau.',categorie,nomSD FROM Attaque_Serie WHERE idAttaque = 585 AND idSerie=13;
INSERT INTO Attaque_Serie SELECT idAttaque, 18,nom,puissance,effet,précision,effet2,précision2,type,genre,pp,'Grogne pour se rassurer et booster l''Attaque d''un niveau de tous les alliés.','Grogne pour se rassurer et booster l''Attaque d''un niveau de tous les alliés.',categorie,nomSD FROM Attaque_Serie WHERE idAttaque = 339 AND idSerie=11;
DELETE FROM Attaque_Effet WHERE id=143;
INSERT INTO Attaque_Effet VALUES (143,'Enlève le champ au sol',54,'');
INSERT INTO Attaque_Serie SELECT idAttaque, 18,nom,puissance,',14,76,72,143,',précision,effet2,précision2,type,genre,pp,'Un grand coup de vent qui disperse les artifices sur le terrain. Diminue aussi son esquive.','Diminue l''esquive de l''adversaire.<br/>Enlève également :<ul><li>Les murs de protection de l''adversaire ;</li><li>Les pièges posés sur tout le terrain ;</li><li>Les champs posés au sol.</li></ul>',categorie,nomSD FROM Attaque_Serie WHERE idAttaque = 352 AND idSerie=11;
//Correction fire lash
UPDATE Attaque_Serie SET nom='Fouet de feu', description='Frappe la cible avec un fouet incandescent et baisse sa Défense', descriptionLongue='Baisse la défense de la cible d''un niveau' WHERE idAttaque=638;