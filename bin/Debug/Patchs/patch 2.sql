//Mega Florizarre
INSERT INTO Forme VALUES (2001,3,'Méga Florizarre','__2001_mega_florizarre_small','__2001_mega_florizarre',13,5120,0);
INSERT INTO Forme_Type VALUES (2001,11,12,13);
INSERT INTO Forme_BS VALUES (2001,13,80,100,123,122,120,80);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2001,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=3;
INSERT INTO Forme_Talent VALUES (2001,70,0,0,13);
INSERT INTO Evolution VALUES (3,2001,2,'Méga évolution','2:0;3:220',13);
//Mega Dracaufeu X
INSERT INTO Forme VALUES (2002,6,'Méga Dracaufeu X','__2002_mega_dracaufeu_x_small','__2002_mega_dracaufeu_x',13,5120,0);
INSERT INTO Forme_Type VALUES (2002,7,3,13);
INSERT INTO Forme_BS VALUES (2002,13,78,130,111,130,85,100);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2002,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=6;
INSERT INTO Forme_Talent VALUES (2002,178,0,0,13);
INSERT INTO Evolution VALUES (6,2002,2,'Méga évolution','2:0;3:214',13);
//Mega Dracaufeu Y
INSERT INTO Forme VALUES (2003,6,'Méga Dracaufeu Y','__2003_mega_dracaufeu_y_small','__2003_mega_dracaufeu_y',13,5120,0);
INSERT INTO Forme_Type VALUES (2003,7,18,13);
INSERT INTO Forme_BS VALUES (2003,13,78,104,78,159,115,100);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2003,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=6;
INSERT INTO Forme_Talent VALUES (2003,33,0,0,13);
INSERT INTO Evolution VALUES (6,2003,2,'Méga évolution','2:0;3:215',13);
//Mega Tortank
INSERT INTO Forme VALUES (2004,9,'Méga Tortank','__2004_mega_tortank_small','__2004_mega_tortank',13,5120,0);
INSERT INTO Forme_Type VALUES (2004,4,0,13);
INSERT INTO Forme_BS VALUES (2004,13,79,103,120,135,115,78);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2004,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=9;
INSERT INTO Forme_Talent VALUES (2004,179,0,0,13);
INSERT INTO Evolution VALUES (9,2004,2,'Méga évolution','2:0;3:246',13);
//Mega Dardargnan
INSERT INTO Forme VALUES (2005,15,'Méga Dardargnan','__2005_mega_dardagnan_small','__2005_mega_dardagnan',14,3840,0);
INSERT INTO Forme_Type VALUES (2005,9,12,14);
INSERT INTO Forme_BS VALUES (2005,14,65,150,40,15,80,145);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2005,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=15;
INSERT INTO Forme_Talent VALUES (2005,102,0,0,14);
INSERT INTO Evolution VALUES (15,2005,2,'Méga évolution','2:0;3:211',14);
//Mega Roucarnage
INSERT INTO Forme VALUES (2006,18,'Méga Roucarnage','__2006_mega_roucarnage_small','__2006_mega_roucarnage',14,3840,0);
INSERT INTO Forme_Type VALUES (2006,10,18,14);
INSERT INTO Forme_BS VALUES (2006,14,83,80,80,135,80,121);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2006,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=18;
INSERT INTO Forme_Talent VALUES (2006,56,0,0,14);
INSERT INTO Evolution VALUES (18,2006,2,'Méga évolution','2:0;3:240',14);
//Mega Alakazam
INSERT INTO Forme VALUES (2007,65,'Méga Alakazam','__2007_mega_alakazam_small','__2007_mega_alakazam',13,5120,0);
INSERT INTO Forme_Type VALUES (2007,13,0,13);
INSERT INTO Forme_BS VALUES (2007,13,55,50,65,175,95,150);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2007,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=65;
INSERT INTO Forme_Talent VALUES (2007,106,0,0,13);
INSERT INTO Evolution VALUES (65,2007,2,'Méga évolution','2:0;3:202',13);
//Mega Flagadoss
INSERT INTO Forme VALUES (2008,80,'Méga Flagadoss','__2008_mega_flagadoss_small','__2008_mega_flagadoss',14,5120,0);
INSERT INTO Forme_Type VALUES (2008,4,13,14);
INSERT INTO Forme_BS VALUES (2008,14,95,75,180,130,80,30);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2008,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=80;
INSERT INTO Forme_Talent VALUES (2008,75,0,0,14);
INSERT INTO Evolution VALUES (80,2008,2,'Méga évolution','2:0;3:219',14);
//Mega Ectoplasma
INSERT INTO Forme VALUES (2009,94,'Méga Ectoplasma','__2009_mega_ectoplasma_small','__2009_mega_ectoplasma',13,5120,0);
INSERT INTO Forme_Type VALUES (2009,16,12,13);
INSERT INTO Forme_BS VALUES (2009,13,60,65,80,170,95,130);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2009,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=94;
INSERT INTO Forme_Talent VALUES (2009,121,0,0,13);
INSERT INTO Evolution VALUES (94,2009,2,'Méga évolution','2:0;3:217',13);
//Mega Kangourex
INSERT INTO Forme VALUES (2010,115,'Méga Kangourex','__2010_mega_kangourex_small','__2010_mega_kangourex',13,5120,0);
INSERT INTO Forme_Type VALUES (2010,10,0,13);
INSERT INTO Forme_BS VALUES (2010,13,105,125,100,60,100,100);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2010,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=115;
INSERT INTO Forme_Talent VALUES (2010,187,0,0,13);
INSERT INTO Evolution VALUES (115,2010,2,'Méga évolution','2:0;3:225',13);
//Mega Scarabrute
INSERT INTO Forme VALUES (2011,127,'Méga Scarabrute','__2011_mega_scarabrute_small','__2011_mega_scarabrute',13,6400,0);
INSERT INTO Forme_Type VALUES (2011,9,18,13);
INSERT INTO Forme_BS VALUES (2011,13,65,155,120,65,90,105);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2011,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=127;
INSERT INTO Forme_Talent VALUES (2011,188,0,0,13);
INSERT INTO Evolution VALUES (127,2011,2,'Méga évolution','2:0;3:241',13);
//Mega Léviator
INSERT INTO Forme VALUES (2012,130,'Méga Léviator','__2012_mega_leviator_small','__2012_mega_leviator',13,1280,0);
INSERT INTO Forme_Type VALUES (2012,4,17,13);
INSERT INTO Forme_BS VALUES (2012,13,95,155,109,70,130,81);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2012,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=130;
INSERT INTO Forme_Talent VALUES (2012,98,0,0,13);
INSERT INTO Evolution VALUES (130,2012,2,'Méga évolution','2:0;3:229',13);
//Mega Ptera
INSERT INTO Forme VALUES (2013,142,'Méga Ptéra','__2013_mega_ptera_small','__2013_mega_ptera',13,8960,0);
INSERT INTO Forme_Type VALUES (2013,14,18,13);
INSERT INTO Forme_BS VALUES (2013,13,80,135,85,70,95,150);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2013,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=142;
INSERT INTO Forme_Talent VALUES (2013,178,0,0,13);
INSERT INTO Evolution VALUES (142,2013,2,'Méga évolution','2:0;3:239',13);
//Mega Mewtwo X
INSERT INTO Forme VALUES (2014,150,'Méga Mewtwo X','__2014_mega_mewtwo_x_small','__2014_mega_mewtwo_x',13,0,0);
INSERT INTO Forme_Type VALUES (2014,13,2,13);
INSERT INTO Forme_BS VALUES (2014,13,106,190,100,154,100,130);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2014,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=150;
INSERT INTO Forme_Talent VALUES (2014,57,0,0,13);
INSERT INTO Evolution VALUES (150,2014,2,'Méga évolution','2:0;3:233',13);
//Mega Mewtwo Y
INSERT INTO Forme VALUES (2015,150,'Méga Mewtwo Y','__2015_mega_mewtwo_y_small','__2015_mega_mewtwo_y',13,0,0);
INSERT INTO Forme_Type VALUES (2015,13,0,13);
INSERT INTO Forme_BS VALUES (2015,13,106,150,70,194,120,140);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2015,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=150;
INSERT INTO Forme_Talent VALUES (2015,80,0,0,13);
INSERT INTO Evolution VALUES (150,2015,2,'Méga évolution','2:0;3:234',13);
//Mega Pharamp
INSERT INTO Forme VALUES (2016,181,'Méga Pharamp','__2016_mega_pharamp_small','__2016_mega_pharamp',13,5120,0);
INSERT INTO Forme_Type VALUES (2016,5,3,13);
INSERT INTO Forme_BS VALUES (2016,13,90,95,105,165,110,45);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2016,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=181;
INSERT INTO Forme_Talent VALUES (2016,98,0,0,13);
INSERT INTO Evolution VALUES (181,2016,2,'Méga évolution','2:0;3:238',13);
//Mega Steelix
INSERT INTO Forme VALUES (2044,208,'Méga Steelix','__2044_mega_steelix_small','__2044_mega_steelix',14,6400,0);
INSERT INTO Forme_Type VALUES (2044,1,15,14);
INSERT INTO Forme_BS VALUES (2044,14,75,125,230,55,95,30);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2044,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=208;
INSERT INTO Forme_Talent VALUES (2044,44,0,0,14);
INSERT INTO Evolution VALUES (208,2044,2,'Méga évolution','2:0;3:244',14);
//Mega Cizayox
INSERT INTO Forme VALUES (2045,212,'Méga Cizayox','__2045_mega_cizayox_small','__2045_mega_cizayox',13,6400,0);
INSERT INTO Forme_Type VALUES (2045,9,1,13);
INSERT INTO Forme_BS VALUES (2045,13,70,150,140,65,100,75);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2045,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=212;
INSERT INTO Forme_Talent VALUES (2045,46,0,0,13);
INSERT INTO Evolution VALUES (212,2045,2,'Méga évolution','2:0;3:210',13);
//Mega Scarhino
INSERT INTO Forme VALUES (2046,214,'Méga Scarhino','__2046_mega_scarhino_small','__2046_mega_scarhino',13,6400,0);
INSERT INTO Forme_Type VALUES (2046,9,2,13);
INSERT INTO Forme_BS VALUES (2046,13,80,185,115,40,105,75);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2046,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=214;
INSERT INTO Forme_Talent VALUES (2046,76,0,0,13);
INSERT INTO Evolution VALUES (214,2046,2,'Méga évolution','2:0;3:242',13);
//Mega Demolosse
INSERT INTO Forme VALUES (2047,229,'Méga Démolosse','__2047_mega_demolosse_small','__2047_mega_demolosse',13,5120,0);
INSERT INTO Forme_Type VALUES (2047,17,7,13);
INSERT INTO Forme_BS VALUES (2047,13,75,90,90,140,90,115);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2047,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=229;
INSERT INTO Forme_Talent VALUES (2047,4,0,0,13);
INSERT INTO Evolution VALUES (229,2047,2,'Méga évolution','2:0;3:212',13);
//Mega Tyranocif
INSERT INTO Forme VALUES (2048,248,'Méga Tyranocif','__2048_mega_tyranocif_small','__2048_mega_tyranocif',13,10240,0);
INSERT INTO Forme_Type VALUES (2048,14,17,13);
INSERT INTO Forme_BS VALUES (2048,13,100,164,150,95,120,71);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2048,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=248;
INSERT INTO Forme_Talent VALUES (2048,130,0,0,13);
INSERT INTO Evolution VALUES (248,2048,2,'Méga évolution','2:0;3:247',13);
//Mega Jungko
INSERT INTO Forme VALUES (2049,254,'Méga Jungko','__2049_mega_jungko_small','__2049_mega_jungko',14,5120,0);
INSERT INTO Forme_Type VALUES (2049,11,3,14);
INSERT INTO Forme_BS VALUES (2049,14,70,110,75,145,85,145);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2049,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=254;
INSERT INTO Forme_Talent VALUES (2049,22,0,0,14);
INSERT INTO Evolution VALUES (254,2049,2,'Méga évolution','2:0;3:224',14);
//Mega Braségali
INSERT INTO Forme VALUES (2050,257,'Méga Braségali','__2050_mega_brasegali_small','__2050_mega_brasegali',13,5120,0);
INSERT INTO Forme_Type VALUES (2050,7,2,13);
INSERT INTO Forme_BS VALUES (2050,13,80,160,80,130,80,100);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2050,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=257;
INSERT INTO Forme_Talent VALUES (2050,119,0,0,13);
INSERT INTO Evolution VALUES (257,2050,2,'Méga évolution','2:0;3:206',13);
//Mega Laggron
INSERT INTO Forme VALUES (2051,260,'Méga Laggron','__2051_mega_laggron_small','__2051_mega_laggron',14,5120,0);
INSERT INTO Forme_Type VALUES (2051,4,15,14);
INSERT INTO Forme_BS VALUES (2051,14,100,150,110,95,110,70);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2051,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=260;
INSERT INTO Forme_Talent VALUES (2051,49,0,0,14);
INSERT INTO Evolution VALUES (260,2051,2,'Méga évolution','2:0;3:226',14);
//Mega Gardevoir
INSERT INTO Forme VALUES (2052,282,'Méga Gardevoir','__2052_mega_gardevoir_small','__2052_mega_gardevoir',13,5120,0);
INSERT INTO Forme_Type VALUES (2052,13,6,13);
INSERT INTO Forme_BS VALUES (2052,13,68,85,65,165,135,100);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2052,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=282;
INSERT INTO Forme_Talent VALUES (2052,182,0,0,13);
INSERT INTO Evolution VALUES (282,2052,2,'Méga évolution','2:0;3:223',13);
//Mega Ténéfix
INSERT INTO Forme VALUES (2053,302,'Méga Ténéfix','__2053_mega_tenefix_small','__2053_mega_tenefix',14,6400,0);
INSERT INTO Forme_Type VALUES (2053,17,16,14);
INSERT INTO Forme_BS VALUES (2053,14,50,85,125,85,115,20);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2053,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=302;
INSERT INTO Forme_Talent VALUES (2053,114,0,0,14);
INSERT INTO Evolution VALUES (302,2053,2,'Méga évolution','2:0;3:245',14);
//Mega Mysdibule
INSERT INTO Forme VALUES (2054,303,'Méga Mysdibule','__2054_mega_mysdibule_small','__2054_mega_mysdibule',13,5120,0);
INSERT INTO Forme_Type VALUES (2054,1,6,13);
INSERT INTO Forme_BS VALUES (2054,13,50,105,125,55,95,50);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2054,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=303;
INSERT INTO Forme_Talent VALUES (2054,116,0,0,13);
INSERT INTO Evolution VALUES (303,2054,2,'Méga évolution','2:0;3:235',13);
//Mega Galeking
INSERT INTO Forme VALUES (2055,306,'Méga Galeking','__2055_mega_galeking_small','__2055_mega_galeking',13,8960,0);
INSERT INTO Forme_Type VALUES (2055,1,0,13);
INSERT INTO Forme_BS VALUES (2055,13,70,140,230,60,80,50);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2055,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=306;
INSERT INTO Forme_Talent VALUES (2055,97,0,0,13);
INSERT INTO Evolution VALUES (306,2055,2,'Méga évolution','2:0;3:221',13);
//Mega Charmina
INSERT INTO Forme VALUES (2056,308,'Méga Charmina','__2056_mega_charmina_small','__2056_mega_charmina',13,5120,0);
INSERT INTO Forme_Type VALUES (2056,2,13,13);
INSERT INTO Forme_BS VALUES (2056,13,60,100,85,80,85,100);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2056,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=308;
INSERT INTO Forme_Talent VALUES (2056,137,0,0,13);
INSERT INTO Evolution VALUES (308,2056,2,'Méga évolution','2:0;3:209',13);
//Mega Elecsprint
INSERT INTO Forme VALUES (2057,310,'Méga Elecsprint','__2057_mega_elecsprint_small','__2057_mega_elecsprint',13,5120,0);
INSERT INTO Forme_Type VALUES (2057,5,0,13);
INSERT INTO Forme_BS VALUES (2057,13,70,75,80,135,80,135);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2057,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=310;
INSERT INTO Forme_Talent VALUES (2057,19,0,0,13);
INSERT INTO Evolution VALUES (310,2057,2,'Méga évolution','2:0;3:218',13);
//Mega Sharpedo
INSERT INTO Forme VALUES (2058,319,'Méga Sharpedo','__2058_mega_sharpedo_small','__2058_mega_sharpedo',14,5120,0);
INSERT INTO Forme_Type VALUES (2058,4,17,14);
INSERT INTO Forme_BS VALUES (2058,14,70,140,70,110,65,105);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2058,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=319;
INSERT INTO Forme_Talent VALUES (2058,180,0,0,14);
INSERT INTO Evolution VALUES (319,2058,2,'Méga évolution','2:0;3:243',14);
//Mega Camerupt
INSERT INTO Forme VALUES (2059,323,'Méga Camerupt','__2059_mega_camerupt_small','__2059_mega_camerupt',14,5120,0);
INSERT INTO Forme_Type VALUES (2059,7,15,14);
INSERT INTO Forme_BS VALUES (2059,14,70,120,100,145,105,20);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2059,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=323;
INSERT INTO Forme_Talent VALUES (2059,27,0,0,14);
INSERT INTO Evolution VALUES (323,2059,2,'Méga évolution','2:0;3:207',14);
//Mega Altaria
INSERT INTO Forme VALUES (2060,334,'Méga Altaria','__2060_mega_altaria_small','__2060_mega_altaria',14,5120,0);
INSERT INTO Forme_Type VALUES (2060,3,6,14);
INSERT INTO Forme_BS VALUES (2060,14,75,110,110,110,105,80);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2060,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=334;
INSERT INTO Forme_Talent VALUES (2060,182,0,0,14);
INSERT INTO Evolution VALUES (334,2060,2,'Méga évolution','2:0;3:203',14);
//Mega Branette
INSERT INTO Forme VALUES (2064,354,'Méga Branette','__2064_mega_branette_small','__2064_mega_branette',13,6400,0);
INSERT INTO Forme_Type VALUES (2064,16,0,13);
INSERT INTO Forme_BS VALUES (2064,13,64,165,75,93,83,75);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2064,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=354;
INSERT INTO Forme_Talent VALUES (2064,120,0,0,13);
INSERT INTO Evolution VALUES (354,2064,2,'Méga évolution','2:0;3:205',13);
//Mega Absol
INSERT INTO Forme VALUES (2065,359,'Méga Absol','__2065_mega_absol_small','__2065_mega_absol',13,6400,0);
INSERT INTO Forme_Type VALUES (2065,17,0,13);
INSERT INTO Forme_BS VALUES (2065,13,65,150,60,115,60,115);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2065,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=359;
INSERT INTO Forme_Talent VALUES (2065,114,0,0,13);
INSERT INTO Evolution VALUES (359,2065,2,'Méga évolution','2:0;3:201',13);
//Mega Oniglali
INSERT INTO Forme VALUES (2066,362,'Méga Oniglali','__2066_mega_oniglali_small','__2066_mega_oniglali',14,5120,0);
INSERT INTO Forme_Type VALUES (2066,8,0,14);
INSERT INTO Forme_BS VALUES (2066,14,80,120,80,120,80,100);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2066,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=362;
INSERT INTO Forme_Talent VALUES (2066,181,0,0,14);
INSERT INTO Evolution VALUES (362,2066,2,'Méga évolution','2:0;3:237',14);
//Mega Drattak
INSERT INTO Forme VALUES (2067,373,'Méga Drattak','__2067_mega_drattak_small','__2067_mega_drattak',14,10240,0);
INSERT INTO Forme_Type VALUES (2067,3,18,14);
INSERT INTO Forme_BS VALUES (2067,14,95,145,130,120,90,120);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2067,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=373;
INSERT INTO Forme_Talent VALUES (2067,188,0,0,14);
INSERT INTO Evolution VALUES (373,2067,2,'Méga évolution','2:0;3:216',14);
//Mega Metalosse
INSERT INTO Forme VALUES (2068,376,'Méga Metalosse','__2068_mega_metalosse_small','__2068_mega_metalosse',14,10240,0);
INSERT INTO Forme_Type VALUES (2068,1,13,14);
INSERT INTO Forme_BS VALUES (2068,14,80,145,150,105,110,110);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2068,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=376;
INSERT INTO Forme_Talent VALUES (2068,178,0,0,14);
INSERT INTO Evolution VALUES (376,2068,2,'Méga évolution','2:0;3:232',14);
//Mega Latias
INSERT INTO Forme VALUES (2069,380,'Méga Latias','__2069_mega_latias_small','__2069_mega_latias',13,0,0);
INSERT INTO Forme_Type VALUES (2069,3,13,13);
INSERT INTO Forme_BS VALUES (2069,13,80,100,120,140,150,110);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2069,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=380;
INSERT INTO Forme_Talent VALUES (2069,78,0,0,13);
INSERT INTO Evolution VALUES (380,2069,2,'Méga évolution','2:0;3:227',13);
//Mega Latios
INSERT INTO Forme VALUES (2070,381,'Méga Latios','__2070_mega_latios_small','__2070_mega_latios',13,0,0);
INSERT INTO Forme_Type VALUES (2070,3,13,13);
INSERT INTO Forme_BS VALUES (2070,13,80,130,100,160,120,110);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2070,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=381;
INSERT INTO Forme_Talent VALUES (2070,78,0,0,13);
INSERT INTO Evolution VALUES (381,2070,2,'Méga évolution','2:0;3:228',13);
//Primo Kyogre
INSERT INTO Forme VALUES (2071,382,'Primo Kyogre','__2071_primo_kyogre_small','__2071_primo_kyogre',14,0,0);
INSERT INTO Forme_Type VALUES (2071,4,0,14);
INSERT INTO Forme_BS VALUES (2071,14,100,150,90,180,160,90);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2071,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=382;
INSERT INTO Forme_Talent VALUES (2071,189,0,0,14);
INSERT INTO Evolution VALUES (382,2071,2,'Primo-résurgence','12:0;3:248',14);
//Primo Groudon
INSERT INTO Forme VALUES (2072,383,'Primo Groudon','__2072_primo_groudon_small','__2072_primo_groudon',14,0,0);
INSERT INTO Forme_Type VALUES (2072,15,7,14);
INSERT INTO Forme_BS VALUES (2072,14,100,180,160,150,90,90);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2072,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=383;
INSERT INTO Forme_Talent VALUES (2072,190,0,0,14);
INSERT INTO Evolution VALUES (383,2072,2,'Primo-résurgence','12:0;3:249',14);
//Mega Rayquaza
INSERT INTO Forme VALUES (2073,384,'Méga Rayquaza','__2073_mega_rayquaza_small','__2073_mega_rayquaza',14,0,0);
INSERT INTO Forme_Type VALUES (2073,3,18,14);
INSERT INTO Forme_BS VALUES (2073,14,105,180,100,180,100,115);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2073,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=384;
INSERT INTO Forme_Talent VALUES (2073,191,0,0,14);
INSERT INTO Evolution VALUES (384,2073,2,'En connaissant la capacité Draco ascension','2:0;12:0',14);
//Ceriflor
INSERT INTO Forme VALUES (2081,421,'Ceriflor soleil','__2081_ceriflor_soleil_small','__2081_ceriflor_soleil',13,5120,0);
INSERT INTO Forme_Type VALUES (2081,11,0,13);
INSERT INTO Forme_BS VALUES (2081,13,70,60,70,87,78,85);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2081,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=421;
INSERT INTO Forme_Talent VALUES (2081,150,0,0,13);
INSERT INTO Evolution VALUES (421,2081,2,'Sous le soleil','12:0',13);
INSERT INTO Evolution VALUES (2081,421,2,'Sans soleil','12:0',13);
//Mega Lockpin
INSERT INTO Forme VALUES (2084,428,'Méga Lockpin','__2084_mega_lockpin_small','__2084_mega_lockpin',14,5120,0);
INSERT INTO Forme_Type VALUES (2084,10,2,14);
INSERT INTO Forme_BS VALUES (2084,14,65,136,94,54,96,135);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2084,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=428;
INSERT INTO Forme_Talent VALUES (2084,94,0,0,14);
INSERT INTO Evolution VALUES (428,2084,2,'Méga évolution','2:0;3:230',14);
//Mega Carchacrok
INSERT INTO Forme VALUES (2085,445,'Méga Carchacrok','__2085_mega_carchacrok_small','__2085_mega_carchacrok',13,10240,0);
INSERT INTO Forme_Type VALUES (2085,3,15,13);
INSERT INTO Forme_BS VALUES (2085,13,108,170,115,120,95,92);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2085,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=445;
INSERT INTO Forme_Talent VALUES (2085,44,0,0,13);
INSERT INTO Evolution VALUES (445,2085,2,'Méga évolution','2:0;3:208',13);
//Mega Lucario
INSERT INTO Forme VALUES (2086,448,'Méga Lucario','__2086_mega_lucario_small','__2086_mega_lucario',13,6400,0);
INSERT INTO Forme_Type VALUES (2086,2,1,13);
INSERT INTO Forme_BS VALUES (2086,13,70,145,88,140,70,112);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2086,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=448;
INSERT INTO Forme_Talent VALUES (2086,102,0,0,13);
INSERT INTO Evolution VALUES (448,2086,2,'Méga évolution','2:0;3:231',13);
//Mega Blizzaroi
INSERT INTO Forme VALUES (2087,460,'Méga Blizzaroi','__2087_mega_blizzaroi_small','__2087_mega_blizzaroi',13,5120,0);
INSERT INTO Forme_Type VALUES (2087,11,8,13);
INSERT INTO Forme_BS VALUES (2087,13,90,132,105,132,105,30);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2087,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=460;
INSERT INTO Forme_Talent VALUES (2087,154,0,0,13);
INSERT INTO Evolution VALUES (460,2087,2,'Méga évolution','2:0;3:204',13);
//Mega Gallame
INSERT INTO Forme VALUES (2088,475,'Méga Gallame','__2088_mega_gallame_small','__2088_mega_gallame',14,5120,0);
INSERT INTO Forme_Type VALUES (2088,13,2,14);
INSERT INTO Forme_BS VALUES (2088,14,68,165,95,65,115,110);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2088,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=475;
INSERT INTO Forme_Talent VALUES (2088,36,0,0,14);
INSERT INTO Evolution VALUES (475,2088,2,'Méga évolution','2:0;3:222',14);
//Déflaisan
INSERT INTO Forme VALUES (2113,521,'Déflaisan mâle','__2113_deflaisan_male_small','__2113_deflaisan_male',13,3840,0);
INSERT INTO Forme_Type VALUES (2113,10,18,13);
INSERT INTO Forme_BS VALUES (2113,13,80,115,80,65,55,93);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2113,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=521;
INSERT INTO Forme_Talent VALUES (2113,16,113,26,13);
INSERT INTO Evolution VALUES (520,2113,1,'Par niveau','1:32;9:0',11);
INSERT INTO Evolution VALUES (2113,519,3,'Reproduction','',13);
INSERT INTO Forme_GroupeOeuf VALUES (2113,11,3,0);
//Mega Nanmeouie
INSERT INTO Forme VALUES (2114,531,'Méga Nanméouïe','__2114_mega_nanmeouie_small','__2114_mega_nanmeouie',14,5120,0);
INSERT INTO Forme_Type VALUES (2114,10,6,14);
INSERT INTO Forme_BS VALUES (2114,14,103,60,126,80,126,50);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2114,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=531;
INSERT INTO Forme_Talent VALUES (2114,92,0,0,14);
INSERT INTO Evolution VALUES (531,2114,2,'Méga évolution','2:0;3:236',14);
//Bargantua
INSERT INTO Forme VALUES (2115,550,'Bargantua rouge','__2115_bargantua_rouge_small','__2115_bargantua_rouge',13,10240,0);
INSERT INTO Forme_Type VALUES (2115,4,0,13);
INSERT INTO Forme_BS VALUES (2115,13,70,92,65,80,55,98);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2115,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=550;
INSERT INTO Forme_Talent VALUES (2115,61,102,98,13);
INSERT INTO Evolution VALUES (2115,2115,3,'Reproduction','',13);
INSERT INTO Forme_GroupeOeuf VALUES (2115,11,12,0);
//Darumacho
INSERT INTO Forme VALUES (2116,555,'Darumacho transe','__2116_darumacho_transe_small','__2116_darumacho_transe',13,5120,0);
INSERT INTO Forme_Type VALUES (2116,7,13,13);
INSERT INTO Forme_BS VALUES (2116,13,105,30,105,140,105,55);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2116,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=555;
INSERT INTO Forme_Talent VALUES (2116,160,0,0,13);
INSERT INTO Evolution VALUES (555,2116,2,'Avec le talent Mode transe, quand les PV < 50%','12:0',14);
INSERT INTO Evolution VALUES (2116,555,2,'Sans le talent Mode transe, ou quand les PV > 50%','12:0',14);
//Boréas
INSERT INTO Forme VALUES (2125,641,'Boréas totemique','__2125_boreas_totemique_small','__2125_boreas_totemique',13,0,0);
INSERT INTO Forme_Type VALUES (2125,18,0,13);
INSERT INTO Forme_BS VALUES (2125,13,79,100,80,110,90,121);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2125,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=641;
INSERT INTO Forme_Talent VALUES (2125,66,0,0,13);
INSERT INTO Evolution VALUES (641,2125,2,'Avec le miroir sacré','12:0',13);
INSERT INTO Evolution VALUES (2125,641,2,'Avec le miroir sacré','12:0',13);
//Fulguris
INSERT INTO Forme VALUES (2126,642,'Fulguris totemique','__2126_fulguris_totemique_small','__2126_fulguris_totemique',13,0,0);
INSERT INTO Forme_Type VALUES (2126,5,18,13);
INSERT INTO Forme_BS VALUES (2126,13,79,105,70,145,80,101);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2126,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=642;
INSERT INTO Forme_Talent VALUES (2126,104,0,0,13);
INSERT INTO Evolution VALUES (642,2126,2,'Avec le miroir sacré','12:0',13);
INSERT INTO Evolution VALUES (2126,642,2,'Avec le miroir sacré','12:0',13);
//Démétéros
INSERT INTO Forme VALUES (2127,645,'Démétéros totemique','__2127_demeteros_totemique_small','__2127_demeteros_totemique',13,0,0);
INSERT INTO Forme_Type VALUES (2127,15,18,13);
INSERT INTO Forme_BS VALUES (2127,13,89,145,90,105,80,91);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2127,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=645;
INSERT INTO Forme_Talent VALUES (2127,19,0,0,13);
INSERT INTO Evolution VALUES (645,2127,2,'Avec le miroir sacré','12:0',13);
INSERT INTO Evolution VALUES (2127,645,2,'Avec le miroir sacré','12:0',13);
//Kyurem
INSERT INTO Forme VALUES (2128,646,'Kyurem blanc','__2128_kyurem_blanc_small','__2128_kyurem_blanc',13,0,0);
INSERT INTO Forme VALUES (2129,646,'Kyurem noir','__2129_kyurem_noir_small','__2129_kyurem_noir',13,0,0);
INSERT INTO Forme_Type VALUES (2128,3,8,13);
INSERT INTO Forme_Type VALUES (2129,3,8,13);
INSERT INTO Forme_BS VALUES (2128,13,125,120,90,170,100,95);
INSERT INTO Forme_BS VALUES (2129,13,125,170,100,120,90,95);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2128,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=646;
DELETE FROM Forme_Attaque WHERE idForme=2128 AND idAttaque=74;
DELETE FROM Forme_Attaque WHERE idForme=2128 AND idAttaque=579;
INSERT INTO Forme_Attaque VALUES (2128,14,575,1,'Nv 43');
INSERT INTO Forme_Attaque VALUES (2128,14,611,1,'Nv 50');
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2129,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=646;
DELETE FROM Forme_Attaque WHERE idForme=2129 AND idAttaque=74;
DELETE FROM Forme_Attaque WHERE idForme=2129 AND idAttaque=579;
INSERT INTO Forme_Attaque VALUES (2129,14,577,1,'Nv 43');
INSERT INTO Forme_Attaque VALUES (2129,14,612,1,'Nv 50');
INSERT INTO Forme_Talent VALUES (2128,165,0,0,13);
INSERT INTO Forme_Talent VALUES (2129,166,0,0,13);
INSERT INTO Evolution VALUES (646,2128,2,'Avec le pointeau ADN et Reshiram','12:0',12);
INSERT INTO Evolution VALUES (646,2129,2,'Avec le pointeau ADN et Zekrom','12:0',12);
INSERT INTO Evolution VALUES (2128,646,2,'Avec le pointeau ADN','12:0',12);
INSERT INTO Evolution VALUES (2129,646,2,'Avec le pointeau ADN','12:0',12);
//Keldeo
INSERT INTO Forme VALUES (2130,647,'Keldeo décidé','__2130_keldeo_decide_small','__2130_keldeo_decide',13,0,0);
INSERT INTO Forme_Type VALUES (2130,4,2,13);
INSERT INTO Forme_BS VALUES (2130,13,91,72,90,129,90,108);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2130,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=647;
INSERT INTO Forme_Talent VALUES (2130,53,0,0,13);
INSERT INTO Evolution VALUES (647,2130,2,'En connaissant la capacité Lame Ointe','12:0',11);
INSERT INTO Evolution VALUES (2130,647,2,'En oubliant la capacité Lame Ointe','12:0',11);
//Meloetta
INSERT INTO Forme VALUES (2131,648,'Meloetta danse','__2131_meloetta_danse_small','__2131_meloetta_danse',13,0,0);
INSERT INTO Forme_Type VALUES (2131,10,2,13);
INSERT INTO Forme_BS VALUES (2131,13,100,128,90,77,77,128);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2131,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=648;
INSERT INTO Forme_Talent VALUES (2131,91,0,0,13);
INSERT INTO Evolution VALUES (648,2131,2,'En éxécutant la capacité Chant antique','12:0',11);
INSERT INTO Evolution VALUES (2131,648,2,'En éxécutant la capacité Chant antique','12:0',11);
//Nemelios
INSERT INTO Forme VALUES (2151,668,'Némélios mâle','__2151_nemelios_male_small','__2151_nemelios_male',13,5120,0);
INSERT INTO Forme_Type VALUES (2151,7,10,13);
INSERT INTO Forme_BS VALUES (2151,13,86,68,72,109,66,106);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2151,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=668;
INSERT INTO Forme_Talent VALUES (2151,26,20,99,13);
INSERT INTO Evolution VALUES (667,2151,1,'Par niveau','1:35;9:0',13); 
INSERT INTO Evolution VALUES (2151,667,3,'Reproduction','',13);
INSERT INTO Forme_GroupeOeuf VALUES (2151,13,4,0);
//Exagide
INSERT INTO Forme VALUES (2165,681,'Exagide assaut','__2165_exagide_assaut_small','__2165_exagide_assaut',13,0,0);
INSERT INTO Forme_Type VALUES (2165,1,16,13);
INSERT INTO Forme_BS VALUES (2165,13,60,150,50,150,50,60);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2165,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=681;
INSERT INTO Forme_Talent VALUES (2165,175,0,0,13);
INSERT INTO Evolution VALUES (2165,681,2,'En éxécutant la capacité Bouclier royal','12:0',13);
INSERT INTO Evolution VALUES (681,2165,2,'En éxécutant une capacité offensive','12:0',13);
//Xerneas
INSERT INTO Forme VALUES (2172,716,'Xerneas déchainé','__2172_xerneas_dechaine_small','__2172_xerneas_dechaine',13,0,0);
INSERT INTO Forme_Type VALUES (2172,6,0,13);
INSERT INTO Forme_BS VALUES (2172,13,126,131,95,131,98,99);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2172,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=716;
INSERT INTO Forme_Talent VALUES (2172,184,0,0,13);
INSERT INTO Evolution VALUES (716,2172,2,'En entrant en combat','12:0',13);
INSERT INTO Evolution VALUES (2172,716,2,'Hors du combat','12:0',13);
//Mega Diancie
INSERT INTO Forme VALUES (2173,719,'Méga Diancie','__2173_mega_diancie_small','__2173_mega_diancie',14,0,0);
INSERT INTO Forme_Type VALUES (2173,14,6,14);
INSERT INTO Forme_BS VALUES (2173,14,50,160,110,160,110,110);
INSERT INTO Forme_Attaque(idForme,idSerie,idAttaque,apprentissage,data) SELECT 2173,14,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=719;
INSERT INTO Forme_Talent VALUES (2173,114,0,0,14);
INSERT INTO Evolution VALUES (719,2173,2,'Méga évolution','2:0;3:213',14);
//Répartition genre
UPDATE Forme SET Genre=125 WHERE idPokemon=1
UPDATE Forme SET Genre=125 WHERE idPokemon=2
UPDATE Forme SET Genre=125 WHERE idPokemon=3
UPDATE Forme SET Genre=125 WHERE idPokemon=4
UPDATE Forme SET Genre=125 WHERE idPokemon=5
UPDATE Forme SET Genre=125 WHERE idPokemon=6
UPDATE Forme SET Genre=125 WHERE idPokemon=7
UPDATE Forme SET Genre=125 WHERE idPokemon=8
UPDATE Forme SET Genre=125 WHERE idPokemon=9
UPDATE Forme SET Genre=500 WHERE idPokemon=10
UPDATE Forme SET Genre=500 WHERE idPokemon=11
UPDATE Forme SET Genre=500 WHERE idPokemon=12
UPDATE Forme SET Genre=500 WHERE idPokemon=13
UPDATE Forme SET Genre=500 WHERE idPokemon=14
UPDATE Forme SET Genre=500 WHERE idPokemon=15
UPDATE Forme SET Genre=500 WHERE idPokemon=16
UPDATE Forme SET Genre=500 WHERE idPokemon=17
UPDATE Forme SET Genre=500 WHERE idPokemon=18
UPDATE Forme SET Genre=500 WHERE idPokemon=19
UPDATE Forme SET Genre=500 WHERE idPokemon=20
UPDATE Forme SET Genre=500 WHERE idPokemon=21
UPDATE Forme SET Genre=500 WHERE idPokemon=22
UPDATE Forme SET Genre=500 WHERE idPokemon=23
UPDATE Forme SET Genre=500 WHERE idPokemon=24
UPDATE Forme SET Genre=500 WHERE idPokemon=25
UPDATE Forme SET Genre=500 WHERE idPokemon=26
UPDATE Forme SET Genre=500 WHERE idPokemon=27
UPDATE Forme SET Genre=500 WHERE idPokemon=28
UPDATE Forme SET Genre=1000 WHERE idPokemon=29
UPDATE Forme SET Genre=1000 WHERE idPokemon=30
UPDATE Forme SET Genre=1000 WHERE idPokemon=31
UPDATE Forme SET Genre=0 WHERE idPokemon=32
UPDATE Forme SET Genre=0 WHERE idPokemon=33
UPDATE Forme SET Genre=0 WHERE idPokemon=34
UPDATE Forme SET Genre=750 WHERE idPokemon=35
UPDATE Forme SET Genre=750 WHERE idPokemon=36
UPDATE Forme SET Genre=750 WHERE idPokemon=37
UPDATE Forme SET Genre=750 WHERE idPokemon=38
UPDATE Forme SET Genre=750 WHERE idPokemon=39
UPDATE Forme SET Genre=750 WHERE idPokemon=40
UPDATE Forme SET Genre=500 WHERE idPokemon=41
UPDATE Forme SET Genre=500 WHERE idPokemon=42
UPDATE Forme SET Genre=500 WHERE idPokemon=43
UPDATE Forme SET Genre=500 WHERE idPokemon=44
UPDATE Forme SET Genre=500 WHERE idPokemon=45
UPDATE Forme SET Genre=500 WHERE idPokemon=46
UPDATE Forme SET Genre=500 WHERE idPokemon=47
UPDATE Forme SET Genre=500 WHERE idPokemon=48
UPDATE Forme SET Genre=500 WHERE idPokemon=49
UPDATE Forme SET Genre=500 WHERE idPokemon=50
UPDATE Forme SET Genre=500 WHERE idPokemon=51
UPDATE Forme SET Genre=500 WHERE idPokemon=52
UPDATE Forme SET Genre=500 WHERE idPokemon=53
UPDATE Forme SET Genre=500 WHERE idPokemon=54
UPDATE Forme SET Genre=500 WHERE idPokemon=55
UPDATE Forme SET Genre=500 WHERE idPokemon=56
UPDATE Forme SET Genre=500 WHERE idPokemon=57
UPDATE Forme SET Genre=250 WHERE idPokemon=58
UPDATE Forme SET Genre=250 WHERE idPokemon=59
UPDATE Forme SET Genre=500 WHERE idPokemon=60
UPDATE Forme SET Genre=500 WHERE idPokemon=61
UPDATE Forme SET Genre=500 WHERE idPokemon=62
UPDATE Forme SET Genre=250 WHERE idPokemon=63
UPDATE Forme SET Genre=250 WHERE idPokemon=64
UPDATE Forme SET Genre=250 WHERE idPokemon=65
UPDATE Forme SET Genre=250 WHERE idPokemon=66
UPDATE Forme SET Genre=250 WHERE idPokemon=67
UPDATE Forme SET Genre=250 WHERE idPokemon=68
UPDATE Forme SET Genre=500 WHERE idPokemon=69
UPDATE Forme SET Genre=500 WHERE idPokemon=70
UPDATE Forme SET Genre=500 WHERE idPokemon=71
UPDATE Forme SET Genre=500 WHERE idPokemon=72
UPDATE Forme SET Genre=500 WHERE idPokemon=73
UPDATE Forme SET Genre=500 WHERE idPokemon=74
UPDATE Forme SET Genre=500 WHERE idPokemon=75
UPDATE Forme SET Genre=500 WHERE idPokemon=76
UPDATE Forme SET Genre=500 WHERE idPokemon=77
UPDATE Forme SET Genre=500 WHERE idPokemon=78
UPDATE Forme SET Genre=500 WHERE idPokemon=79
UPDATE Forme SET Genre=500 WHERE idPokemon=80
UPDATE Forme SET Genre=9999 WHERE idPokemon=81
UPDATE Forme SET Genre=9999 WHERE idPokemon=82
UPDATE Forme SET Genre=500 WHERE idPokemon=83
UPDATE Forme SET Genre=500 WHERE idPokemon=84
UPDATE Forme SET Genre=500 WHERE idPokemon=85
UPDATE Forme SET Genre=500 WHERE idPokemon=86
UPDATE Forme SET Genre=500 WHERE idPokemon=87
UPDATE Forme SET Genre=500 WHERE idPokemon=88
UPDATE Forme SET Genre=500 WHERE idPokemon=89
UPDATE Forme SET Genre=500 WHERE idPokemon=90
UPDATE Forme SET Genre=500 WHERE idPokemon=91
UPDATE Forme SET Genre=500 WHERE idPokemon=92
UPDATE Forme SET Genre=500 WHERE idPokemon=93
UPDATE Forme SET Genre=500 WHERE idPokemon=94
UPDATE Forme SET Genre=500 WHERE idPokemon=95
UPDATE Forme SET Genre=500 WHERE idPokemon=96
UPDATE Forme SET Genre=500 WHERE idPokemon=97
UPDATE Forme SET Genre=500 WHERE idPokemon=98
UPDATE Forme SET Genre=500 WHERE idPokemon=99
UPDATE Forme SET Genre=9999 WHERE idPokemon=100
UPDATE Forme SET Genre=9999 WHERE idPokemon=101
UPDATE Forme SET Genre=500 WHERE idPokemon=102
UPDATE Forme SET Genre=500 WHERE idPokemon=103
UPDATE Forme SET Genre=500 WHERE idPokemon=104
UPDATE Forme SET Genre=500 WHERE idPokemon=105
UPDATE Forme SET Genre=0 WHERE idPokemon=106
UPDATE Forme SET Genre=0 WHERE idPokemon=107
UPDATE Forme SET Genre=500 WHERE idPokemon=108
UPDATE Forme SET Genre=500 WHERE idPokemon=109
UPDATE Forme SET Genre=500 WHERE idPokemon=110
UPDATE Forme SET Genre=500 WHERE idPokemon=111
UPDATE Forme SET Genre=500 WHERE idPokemon=112
UPDATE Forme SET Genre=1000 WHERE idPokemon=113
UPDATE Forme SET Genre=500 WHERE idPokemon=114
UPDATE Forme SET Genre=1000 WHERE idPokemon=115
UPDATE Forme SET Genre=500 WHERE idPokemon=116
UPDATE Forme SET Genre=500 WHERE idPokemon=117
UPDATE Forme SET Genre=500 WHERE idPokemon=118
UPDATE Forme SET Genre=500 WHERE idPokemon=119
UPDATE Forme SET Genre=9999 WHERE idPokemon=120
UPDATE Forme SET Genre=9999 WHERE idPokemon=121
UPDATE Forme SET Genre=500 WHERE idPokemon=122
UPDATE Forme SET Genre=500 WHERE idPokemon=123
UPDATE Forme SET Genre=1000 WHERE idPokemon=124
UPDATE Forme SET Genre=250 WHERE idPokemon=125
UPDATE Forme SET Genre=250 WHERE idPokemon=126
UPDATE Forme SET Genre=500 WHERE idPokemon=127
UPDATE Forme SET Genre=0 WHERE idPokemon=128
UPDATE Forme SET Genre=500 WHERE idPokemon=129
UPDATE Forme SET Genre=500 WHERE idPokemon=130
UPDATE Forme SET Genre=500 WHERE idPokemon=131
UPDATE Forme SET Genre=125 WHERE idPokemon=133
UPDATE Forme SET Genre=125 WHERE idPokemon=134
UPDATE Forme SET Genre=125 WHERE idPokemon=135
UPDATE Forme SET Genre=125 WHERE idPokemon=136
UPDATE Forme SET Genre=9999 WHERE idPokemon=137
UPDATE Forme SET Genre=125 WHERE idPokemon=138
UPDATE Forme SET Genre=125 WHERE idPokemon=139
UPDATE Forme SET Genre=125 WHERE idPokemon=140
UPDATE Forme SET Genre=125 WHERE idPokemon=141
UPDATE Forme SET Genre=125 WHERE idPokemon=142
UPDATE Forme SET Genre=125 WHERE idPokemon=143
UPDATE Forme SET Genre=9999 WHERE idPokemon=144
UPDATE Forme SET Genre=9999 WHERE idPokemon=145
UPDATE Forme SET Genre=9999 WHERE idPokemon=146
UPDATE Forme SET Genre=500 WHERE idPokemon=147
UPDATE Forme SET Genre=500 WHERE idPokemon=148
UPDATE Forme SET Genre=500 WHERE idPokemon=149
UPDATE Forme SET Genre=9999 WHERE idPokemon=150
UPDATE Forme SET Genre=9999 WHERE idPokemon=151
UPDATE Forme SET Genre=125 WHERE idPokemon=152
UPDATE Forme SET Genre=125 WHERE idPokemon=153
UPDATE Forme SET Genre=125 WHERE idPokemon=154
UPDATE Forme SET Genre=125 WHERE idPokemon=155
UPDATE Forme SET Genre=125 WHERE idPokemon=156
UPDATE Forme SET Genre=125 WHERE idPokemon=157
UPDATE Forme SET Genre=125 WHERE idPokemon=158
UPDATE Forme SET Genre=125 WHERE idPokemon=159
UPDATE Forme SET Genre=125 WHERE idPokemon=160
UPDATE Forme SET Genre=500 WHERE idPokemon=161
UPDATE Forme SET Genre=500 WHERE idPokemon=162
UPDATE Forme SET Genre=500 WHERE idPokemon=163
UPDATE Forme SET Genre=500 WHERE idPokemon=164
UPDATE Forme SET Genre=500 WHERE idPokemon=165
UPDATE Forme SET Genre=500 WHERE idPokemon=166
UPDATE Forme SET Genre=500 WHERE idPokemon=167
UPDATE Forme SET Genre=500 WHERE idPokemon=168
UPDATE Forme SET Genre=500 WHERE idPokemon=169
UPDATE Forme SET Genre=500 WHERE idPokemon=170
UPDATE Forme SET Genre=500 WHERE idPokemon=171
UPDATE Forme SET Genre=500 WHERE idPokemon=172
UPDATE Forme SET Genre=750 WHERE idPokemon=173
UPDATE Forme SET Genre=750 WHERE idPokemon=174
UPDATE Forme SET Genre=125 WHERE idPokemon=175
UPDATE Forme SET Genre=125 WHERE idPokemon=176
UPDATE Forme SET Genre=500 WHERE idPokemon=177
UPDATE Forme SET Genre=500 WHERE idPokemon=178
UPDATE Forme SET Genre=500 WHERE idPokemon=179
UPDATE Forme SET Genre=500 WHERE idPokemon=180
UPDATE Forme SET Genre=500 WHERE idPokemon=181
UPDATE Forme SET Genre=500 WHERE idPokemon=182
UPDATE Forme SET Genre=500 WHERE idPokemon=183
UPDATE Forme SET Genre=500 WHERE idPokemon=184
UPDATE Forme SET Genre=500 WHERE idPokemon=185
UPDATE Forme SET Genre=500 WHERE idPokemon=186
UPDATE Forme SET Genre=500 WHERE idPokemon=187
UPDATE Forme SET Genre=500 WHERE idPokemon=188
UPDATE Forme SET Genre=500 WHERE idPokemon=189
UPDATE Forme SET Genre=500 WHERE idPokemon=190
UPDATE Forme SET Genre=500 WHERE idPokemon=191
UPDATE Forme SET Genre=500 WHERE idPokemon=192
UPDATE Forme SET Genre=500 WHERE idPokemon=193
UPDATE Forme SET Genre=500 WHERE idPokemon=194
UPDATE Forme SET Genre=500 WHERE idPokemon=195
UPDATE Forme SET Genre=125 WHERE idPokemon=196
UPDATE Forme SET Genre=125 WHERE idPokemon=197
UPDATE Forme SET Genre=500 WHERE idPokemon=198
UPDATE Forme SET Genre=500 WHERE idPokemon=199
UPDATE Forme SET Genre=500 WHERE idPokemon=200
UPDATE Forme SET Genre=9999 WHERE idPokemon=201
UPDATE Forme SET Genre=500 WHERE idPokemon=202
UPDATE Forme SET Genre=500 WHERE idPokemon=203
UPDATE Forme SET Genre=500 WHERE idPokemon=204
UPDATE Forme SET Genre=500 WHERE idPokemon=205
UPDATE Forme SET Genre=500 WHERE idPokemon=206
UPDATE Forme SET Genre=500 WHERE idPokemon=207
UPDATE Forme SET Genre=500 WHERE idPokemon=208
UPDATE Forme SET Genre=750 WHERE idPokemon=209
UPDATE Forme SET Genre=750 WHERE idPokemon=210
UPDATE Forme SET Genre=500 WHERE idPokemon=211
UPDATE Forme SET Genre=500 WHERE idPokemon=212
UPDATE Forme SET Genre=500 WHERE idPokemon=213
UPDATE Forme SET Genre=500 WHERE idPokemon=214
UPDATE Forme SET Genre=500 WHERE idPokemon=215
UPDATE Forme SET Genre=500 WHERE idPokemon=216
UPDATE Forme SET Genre=500 WHERE idPokemon=217
UPDATE Forme SET Genre=500 WHERE idPokemon=218
UPDATE Forme SET Genre=500 WHERE idPokemon=219
UPDATE Forme SET Genre=500 WHERE idPokemon=220
UPDATE Forme SET Genre=500 WHERE idPokemon=221
UPDATE Forme SET Genre=750 WHERE idPokemon=222
UPDATE Forme SET Genre=500 WHERE idPokemon=223
UPDATE Forme SET Genre=500 WHERE idPokemon=224
UPDATE Forme SET Genre=500 WHERE idPokemon=225
UPDATE Forme SET Genre=500 WHERE idPokemon=226
UPDATE Forme SET Genre=500 WHERE idPokemon=227
UPDATE Forme SET Genre=500 WHERE idPokemon=228
UPDATE Forme SET Genre=500 WHERE idPokemon=229
UPDATE Forme SET Genre=500 WHERE idPokemon=230
UPDATE Forme SET Genre=500 WHERE idPokemon=231
UPDATE Forme SET Genre=500 WHERE idPokemon=232
UPDATE Forme SET Genre=500 WHERE idPokemon=233
UPDATE Forme SET Genre=9999 WHERE idPokemon=233
UPDATE Forme SET Genre=500 WHERE idPokemon=234
UPDATE Forme SET Genre=500 WHERE idPokemon=235
UPDATE Forme SET Genre=0 WHERE idPokemon=236
UPDATE Forme SET Genre=0 WHERE idPokemon=237
UPDATE Forme SET Genre=1000 WHERE idPokemon=238
UPDATE Forme SET Genre=250 WHERE idPokemon=239
UPDATE Forme SET Genre=250 WHERE idPokemon=240
UPDATE Forme SET Genre=1000 WHERE idPokemon=241
UPDATE Forme SET Genre=1000 WHERE idPokemon=242
UPDATE Forme SET Genre=9999 WHERE idPokemon=243
UPDATE Forme SET Genre=9999 WHERE idPokemon=244
UPDATE Forme SET Genre=9999 WHERE idPokemon=245
UPDATE Forme SET Genre=500 WHERE idPokemon=246
UPDATE Forme SET Genre=500 WHERE idPokemon=247
UPDATE Forme SET Genre=500 WHERE idPokemon=248
UPDATE Forme SET Genre=9999 WHERE idPokemon=249
UPDATE Forme SET Genre=9999 WHERE idPokemon=250
UPDATE Forme SET Genre=9999 WHERE idPokemon=251
UPDATE Forme SET Genre=125 WHERE idPokemon=252
UPDATE Forme SET Genre=125 WHERE idPokemon=253
UPDATE Forme SET Genre=125 WHERE idPokemon=254
UPDATE Forme SET Genre=125 WHERE idPokemon=255
UPDATE Forme SET Genre=125 WHERE idPokemon=256
UPDATE Forme SET Genre=125 WHERE idPokemon=257
UPDATE Forme SET Genre=125 WHERE idPokemon=258
UPDATE Forme SET Genre=125 WHERE idPokemon=259
UPDATE Forme SET Genre=125 WHERE idPokemon=260
UPDATE Forme SET Genre=500 WHERE idPokemon=261
UPDATE Forme SET Genre=500 WHERE idPokemon=262
UPDATE Forme SET Genre=500 WHERE idPokemon=263
UPDATE Forme SET Genre=500 WHERE idPokemon=264
UPDATE Forme SET Genre=500 WHERE idPokemon=265
UPDATE Forme SET Genre=500 WHERE idPokemon=266
UPDATE Forme SET Genre=500 WHERE idPokemon=267
UPDATE Forme SET Genre=500 WHERE idPokemon=268
UPDATE Forme SET Genre=500 WHERE idPokemon=269
UPDATE Forme SET Genre=500 WHERE idPokemon=270
UPDATE Forme SET Genre=500 WHERE idPokemon=271
UPDATE Forme SET Genre=500 WHERE idPokemon=272
UPDATE Forme SET Genre=500 WHERE idPokemon=273
UPDATE Forme SET Genre=500 WHERE idPokemon=274
UPDATE Forme SET Genre=500 WHERE idPokemon=275
UPDATE Forme SET Genre=500 WHERE idPokemon=276
UPDATE Forme SET Genre=500 WHERE idPokemon=277
UPDATE Forme SET Genre=500 WHERE idPokemon=278
UPDATE Forme SET Genre=500 WHERE idPokemon=279
UPDATE Forme SET Genre=500 WHERE idPokemon=280
UPDATE Forme SET Genre=500 WHERE idPokemon=281
UPDATE Forme SET Genre=500 WHERE idPokemon=282
UPDATE Forme SET Genre=500 WHERE idPokemon=283
UPDATE Forme SET Genre=500 WHERE idPokemon=284
UPDATE Forme SET Genre=500 WHERE idPokemon=285
UPDATE Forme SET Genre=500 WHERE idPokemon=286
UPDATE Forme SET Genre=500 WHERE idPokemon=287
UPDATE Forme SET Genre=500 WHERE idPokemon=288
UPDATE Forme SET Genre=500 WHERE idPokemon=289
UPDATE Forme SET Genre=500 WHERE idPokemon=290
UPDATE Forme SET Genre=500 WHERE idPokemon=291
UPDATE Forme SET Genre=500 WHERE idPokemon=292
UPDATE Forme SET Genre=9999 WHERE idPokemon=292
UPDATE Forme SET Genre=500 WHERE idPokemon=293
UPDATE Forme SET Genre=500 WHERE idPokemon=294
UPDATE Forme SET Genre=500 WHERE idPokemon=295
UPDATE Forme SET Genre=250 WHERE idPokemon=296
UPDATE Forme SET Genre=250 WHERE idPokemon=297
UPDATE Forme SET Genre=750 WHERE idPokemon=298
UPDATE Forme SET Genre=500 WHERE idPokemon=299
UPDATE Forme SET Genre=750 WHERE idPokemon=300
UPDATE Forme SET Genre=750 WHERE idPokemon=301
UPDATE Forme SET Genre=500 WHERE idPokemon=302
UPDATE Forme SET Genre=500 WHERE idPokemon=303
UPDATE Forme SET Genre=500 WHERE idPokemon=304
UPDATE Forme SET Genre=500 WHERE idPokemon=305
UPDATE Forme SET Genre=500 WHERE idPokemon=306
UPDATE Forme SET Genre=500 WHERE idPokemon=307
UPDATE Forme SET Genre=500 WHERE idPokemon=308
UPDATE Forme SET Genre=500 WHERE idPokemon=309
UPDATE Forme SET Genre=500 WHERE idPokemon=310
UPDATE Forme SET Genre=500 WHERE idPokemon=311
UPDATE Forme SET Genre=500 WHERE idPokemon=312
UPDATE Forme SET Genre=0 WHERE idPokemon=313
UPDATE Forme SET Genre=1000 WHERE idPokemon=314
UPDATE Forme SET Genre=500 WHERE idPokemon=315
UPDATE Forme SET Genre=500 WHERE idPokemon=316
UPDATE Forme SET Genre=500 WHERE idPokemon=317
UPDATE Forme SET Genre=500 WHERE idPokemon=318
UPDATE Forme SET Genre=500 WHERE idPokemon=319
UPDATE Forme SET Genre=500 WHERE idPokemon=320
UPDATE Forme SET Genre=500 WHERE idPokemon=321
UPDATE Forme SET Genre=500 WHERE idPokemon=322
UPDATE Forme SET Genre=500 WHERE idPokemon=323
UPDATE Forme SET Genre=500 WHERE idPokemon=324
UPDATE Forme SET Genre=500 WHERE idPokemon=325
UPDATE Forme SET Genre=500 WHERE idPokemon=326
UPDATE Forme SET Genre=500 WHERE idPokemon=327
UPDATE Forme SET Genre=500 WHERE idPokemon=328
UPDATE Forme SET Genre=500 WHERE idPokemon=329
UPDATE Forme SET Genre=500 WHERE idPokemon=330
UPDATE Forme SET Genre=500 WHERE idPokemon=331
UPDATE Forme SET Genre=500 WHERE idPokemon=332
UPDATE Forme SET Genre=500 WHERE idPokemon=333
UPDATE Forme SET Genre=500 WHERE idPokemon=334
UPDATE Forme SET Genre=500 WHERE idPokemon=335
UPDATE Forme SET Genre=500 WHERE idPokemon=336
UPDATE Forme SET Genre=9999 WHERE idPokemon=337
UPDATE Forme SET Genre=9999 WHERE idPokemon=338
UPDATE Forme SET Genre=500 WHERE idPokemon=339
UPDATE Forme SET Genre=500 WHERE idPokemon=340
UPDATE Forme SET Genre=500 WHERE idPokemon=341
UPDATE Forme SET Genre=500 WHERE idPokemon=342
UPDATE Forme SET Genre=9999 WHERE idPokemon=343
UPDATE Forme SET Genre=9999 WHERE idPokemon=344
UPDATE Forme SET Genre=125 WHERE idPokemon=345
UPDATE Forme SET Genre=125 WHERE idPokemon=346
UPDATE Forme SET Genre=125 WHERE idPokemon=347
UPDATE Forme SET Genre=125 WHERE idPokemon=348
UPDATE Forme SET Genre=500 WHERE idPokemon=349
UPDATE Forme SET Genre=500 WHERE idPokemon=350
UPDATE Forme SET Genre=500 WHERE idPokemon=351
UPDATE Forme SET Genre=500 WHERE idPokemon=352
UPDATE Forme SET Genre=500 WHERE idPokemon=353
UPDATE Forme SET Genre=500 WHERE idPokemon=354
UPDATE Forme SET Genre=500 WHERE idPokemon=355
UPDATE Forme SET Genre=500 WHERE idPokemon=356
UPDATE Forme SET Genre=500 WHERE idPokemon=357
UPDATE Forme SET Genre=500 WHERE idPokemon=358
UPDATE Forme SET Genre=500 WHERE idPokemon=359
UPDATE Forme SET Genre=500 WHERE idPokemon=360
UPDATE Forme SET Genre=500 WHERE idPokemon=361
UPDATE Forme SET Genre=500 WHERE idPokemon=362
UPDATE Forme SET Genre=500 WHERE idPokemon=363
UPDATE Forme SET Genre=500 WHERE idPokemon=364
UPDATE Forme SET Genre=500 WHERE idPokemon=365
UPDATE Forme SET Genre=500 WHERE idPokemon=366
UPDATE Forme SET Genre=500 WHERE idPokemon=367
UPDATE Forme SET Genre=500 WHERE idPokemon=368
UPDATE Forme SET Genre=125 WHERE idPokemon=369
UPDATE Forme SET Genre=750 WHERE idPokemon=370
UPDATE Forme SET Genre=500 WHERE idPokemon=371
UPDATE Forme SET Genre=500 WHERE idPokemon=372
UPDATE Forme SET Genre=500 WHERE idPokemon=373
UPDATE Forme SET Genre=9999 WHERE idPokemon=374
UPDATE Forme SET Genre=9999 WHERE idPokemon=375
UPDATE Forme SET Genre=9999 WHERE idPokemon=376
UPDATE Forme SET Genre=9999 WHERE idPokemon=377
UPDATE Forme SET Genre=9999 WHERE idPokemon=378
UPDATE Forme SET Genre=9999 WHERE idPokemon=379
UPDATE Forme SET Genre=1000 WHERE idPokemon=380
UPDATE Forme SET Genre=0 WHERE idPokemon=381
UPDATE Forme SET Genre=9999 WHERE idPokemon=382
UPDATE Forme SET Genre=9999 WHERE idPokemon=383
UPDATE Forme SET Genre=9999 WHERE idPokemon=384
UPDATE Forme SET Genre=9999 WHERE idPokemon=385
UPDATE Forme SET Genre=9999 WHERE idPokemon=386
UPDATE Forme SET Genre=125 WHERE idPokemon=387
UPDATE Forme SET Genre=125 WHERE idPokemon=388
UPDATE Forme SET Genre=125 WHERE idPokemon=389
UPDATE Forme SET Genre=125 WHERE idPokemon=390
UPDATE Forme SET Genre=125 WHERE idPokemon=391
UPDATE Forme SET Genre=125 WHERE idPokemon=392
UPDATE Forme SET Genre=125 WHERE idPokemon=393
UPDATE Forme SET Genre=125 WHERE idPokemon=394
UPDATE Forme SET Genre=125 WHERE idPokemon=395
UPDATE Forme SET Genre=500 WHERE idPokemon=396
UPDATE Forme SET Genre=500 WHERE idPokemon=397
UPDATE Forme SET Genre=500 WHERE idPokemon=398
UPDATE Forme SET Genre=500 WHERE idPokemon=399
UPDATE Forme SET Genre=500 WHERE idPokemon=400
UPDATE Forme SET Genre=500 WHERE idPokemon=401
UPDATE Forme SET Genre=500 WHERE idPokemon=402
UPDATE Forme SET Genre=500 WHERE idPokemon=403
UPDATE Forme SET Genre=500 WHERE idPokemon=404
UPDATE Forme SET Genre=500 WHERE idPokemon=405
UPDATE Forme SET Genre=500 WHERE idPokemon=406
UPDATE Forme SET Genre=500 WHERE idPokemon=407
UPDATE Forme SET Genre=125 WHERE idPokemon=408
UPDATE Forme SET Genre=125 WHERE idPokemon=409
UPDATE Forme SET Genre=125 WHERE idPokemon=410
UPDATE Forme SET Genre=125 WHERE idPokemon=411
UPDATE Forme SET Genre=500 WHERE idPokemon=412
UPDATE Forme SET Genre=1000 WHERE idPokemon=413
UPDATE Forme SET Genre=0 WHERE idPokemon=414
UPDATE Forme SET Genre=125 WHERE idPokemon=415
UPDATE Forme SET Genre=1000 WHERE idPokemon=416
UPDATE Forme SET Genre=500 WHERE idPokemon=417
UPDATE Forme SET Genre=500 WHERE idPokemon=418
UPDATE Forme SET Genre=500 WHERE idPokemon=419
UPDATE Forme SET Genre=500 WHERE idPokemon=420
UPDATE Forme SET Genre=500 WHERE idPokemon=421
UPDATE Forme SET Genre=500 WHERE idPokemon=422
UPDATE Forme SET Genre=500 WHERE idPokemon=423
UPDATE Forme SET Genre=500 WHERE idPokemon=424
UPDATE Forme SET Genre=500 WHERE idPokemon=425
UPDATE Forme SET Genre=500 WHERE idPokemon=426
UPDATE Forme SET Genre=500 WHERE idPokemon=427
UPDATE Forme SET Genre=500 WHERE idPokemon=428
UPDATE Forme SET Genre=500 WHERE idPokemon=429
UPDATE Forme SET Genre=500 WHERE idPokemon=430
UPDATE Forme SET Genre=750 WHERE idPokemon=431
UPDATE Forme SET Genre=500 WHERE idPokemon=431
UPDATE Forme SET Genre=750 WHERE idPokemon=432
UPDATE Forme SET Genre=500 WHERE idPokemon=432
UPDATE Forme SET Genre=500 WHERE idPokemon=433
UPDATE Forme SET Genre=500 WHERE idPokemon=434
UPDATE Forme SET Genre=500 WHERE idPokemon=435
UPDATE Forme SET Genre=9999 WHERE idPokemon=436
UPDATE Forme SET Genre=9999 WHERE idPokemon=437
UPDATE Forme SET Genre=500 WHERE idPokemon=438
UPDATE Forme SET Genre=500 WHERE idPokemon=439
UPDATE Forme SET Genre=1000 WHERE idPokemon=440
UPDATE Forme SET Genre=500 WHERE idPokemon=441
UPDATE Forme SET Genre=500 WHERE idPokemon=442
UPDATE Forme SET Genre=500 WHERE idPokemon=443
UPDATE Forme SET Genre=500 WHERE idPokemon=444
UPDATE Forme SET Genre=500 WHERE idPokemon=445
UPDATE Forme SET Genre=125 WHERE idPokemon=446
UPDATE Forme SET Genre=125 WHERE idPokemon=447
UPDATE Forme SET Genre=125 WHERE idPokemon=448
UPDATE Forme SET Genre=500 WHERE idPokemon=449
UPDATE Forme SET Genre=500 WHERE idPokemon=450
UPDATE Forme SET Genre=500 WHERE idPokemon=451
UPDATE Forme SET Genre=500 WHERE idPokemon=452
UPDATE Forme SET Genre=500 WHERE idPokemon=453
UPDATE Forme SET Genre=500 WHERE idPokemon=454
UPDATE Forme SET Genre=500 WHERE idPokemon=455
UPDATE Forme SET Genre=500 WHERE idPokemon=456
UPDATE Forme SET Genre=500 WHERE idPokemon=457
UPDATE Forme SET Genre=500 WHERE idPokemon=458
UPDATE Forme SET Genre=500 WHERE idPokemon=459
UPDATE Forme SET Genre=500 WHERE idPokemon=460
UPDATE Forme SET Genre=500 WHERE idPokemon=461
UPDATE Forme SET Genre=9999 WHERE idPokemon=462
UPDATE Forme SET Genre=500 WHERE idPokemon=463
UPDATE Forme SET Genre=500 WHERE idPokemon=464
UPDATE Forme SET Genre=500 WHERE idPokemon=465
UPDATE Forme SET Genre=250 WHERE idPokemon=466
UPDATE Forme SET Genre=250 WHERE idPokemon=467
UPDATE Forme SET Genre=125 WHERE idPokemon=468
UPDATE Forme SET Genre=500 WHERE idPokemon=469
UPDATE Forme SET Genre=125 WHERE idPokemon=470
UPDATE Forme SET Genre=125 WHERE idPokemon=471
UPDATE Forme SET Genre=500 WHERE idPokemon=472
UPDATE Forme SET Genre=500 WHERE idPokemon=473
UPDATE Forme SET Genre=9999 WHERE idPokemon=474
UPDATE Forme SET Genre=0 WHERE idPokemon=475
UPDATE Forme SET Genre=500 WHERE idPokemon=476
UPDATE Forme SET Genre=500 WHERE idPokemon=477
UPDATE Forme SET Genre=1000 WHERE idPokemon=478
UPDATE Forme SET Genre=9999 WHERE idPokemon=479
UPDATE Forme SET Genre=9999 WHERE idPokemon=480
UPDATE Forme SET Genre=9999 WHERE idPokemon=481
UPDATE Forme SET Genre=9999 WHERE idPokemon=482
UPDATE Forme SET Genre=9999 WHERE idPokemon=483
UPDATE Forme SET Genre=9999 WHERE idPokemon=484
UPDATE Forme SET Genre=500 WHERE idPokemon=485
UPDATE Forme SET Genre=9999 WHERE idPokemon=486
UPDATE Forme SET Genre=9999 WHERE idPokemon=487
UPDATE Forme SET Genre=1000 WHERE idPokemon=488
UPDATE Forme SET Genre=9999 WHERE idPokemon=489
UPDATE Forme SET Genre=9999 WHERE idPokemon=490
UPDATE Forme SET Genre=9999 WHERE idPokemon=491
UPDATE Forme SET Genre=9999 WHERE idPokemon=492
UPDATE Forme SET Genre=9999 WHERE idPokemon=493
UPDATE Forme SET Genre=125 WHERE idPokemon=495
UPDATE Forme SET Genre=125 WHERE idPokemon=496
UPDATE Forme SET Genre=125 WHERE idPokemon=497
UPDATE Forme SET Genre=125 WHERE idPokemon=498
UPDATE Forme SET Genre=125 WHERE idPokemon=499
UPDATE Forme SET Genre=125 WHERE idPokemon=500
UPDATE Forme SET Genre=125 WHERE idPokemon=501
UPDATE Forme SET Genre=125 WHERE idPokemon=502
UPDATE Forme SET Genre=125 WHERE idPokemon=503
UPDATE Forme SET Genre=500 WHERE idPokemon=504
UPDATE Forme SET Genre=500 WHERE idPokemon=505
UPDATE Forme SET Genre=500 WHERE idPokemon=506
UPDATE Forme SET Genre=500 WHERE idPokemon=507
UPDATE Forme SET Genre=500 WHERE idPokemon=508
UPDATE Forme SET Genre=500 WHERE idPokemon=509
UPDATE Forme SET Genre=500 WHERE idPokemon=510
UPDATE Forme SET Genre=125 WHERE idPokemon=511
UPDATE Forme SET Genre=125 WHERE idPokemon=512
UPDATE Forme SET Genre=125 WHERE idPokemon=513
UPDATE Forme SET Genre=125 WHERE idPokemon=514
UPDATE Forme SET Genre=125 WHERE idPokemon=515
UPDATE Forme SET Genre=125 WHERE idPokemon=516
UPDATE Forme SET Genre=500 WHERE idPokemon=517
UPDATE Forme SET Genre=500 WHERE idPokemon=518
UPDATE Forme SET Genre=500 WHERE idPokemon=519
UPDATE Forme SET Genre=500 WHERE idPokemon=520
UPDATE Forme SET Genre=1000 WHERE id=521
UPDATE Forme SET Genre=500 WHERE idPokemon=522
UPDATE Forme SET Genre=500 WHERE idPokemon=523
UPDATE Forme SET Genre=500 WHERE idPokemon=524
UPDATE Forme SET Genre=500 WHERE idPokemon=525
UPDATE Forme SET Genre=500 WHERE idPokemon=526
UPDATE Forme SET Genre=500 WHERE idPokemon=527
UPDATE Forme SET Genre=500 WHERE idPokemon=528
UPDATE Forme SET Genre=500 WHERE idPokemon=529
UPDATE Forme SET Genre=500 WHERE idPokemon=530
UPDATE Forme SET Genre=500 WHERE idPokemon=531
UPDATE Forme SET Genre=250 WHERE idPokemon=532
UPDATE Forme SET Genre=250 WHERE idPokemon=533
UPDATE Forme SET Genre=250 WHERE idPokemon=534
UPDATE Forme SET Genre=500 WHERE idPokemon=535
UPDATE Forme SET Genre=500 WHERE idPokemon=536
UPDATE Forme SET Genre=500 WHERE idPokemon=537
UPDATE Forme SET Genre=0 WHERE idPokemon=538
UPDATE Forme SET Genre=0 WHERE idPokemon=539
UPDATE Forme SET Genre=500 WHERE idPokemon=540
UPDATE Forme SET Genre=500 WHERE idPokemon=541
UPDATE Forme SET Genre=500 WHERE idPokemon=542
UPDATE Forme SET Genre=500 WHERE idPokemon=543
UPDATE Forme SET Genre=500 WHERE idPokemon=544
UPDATE Forme SET Genre=500 WHERE idPokemon=545
UPDATE Forme SET Genre=500 WHERE idPokemon=546
UPDATE Forme SET Genre=500 WHERE idPokemon=547
UPDATE Forme SET Genre=1000 WHERE idPokemon=548
UPDATE Forme SET Genre=1000 WHERE idPokemon=549
UPDATE Forme SET Genre=500 WHERE idPokemon=550
UPDATE Forme SET Genre=500 WHERE idPokemon=551
UPDATE Forme SET Genre=500 WHERE idPokemon=552
UPDATE Forme SET Genre=500 WHERE idPokemon=553
UPDATE Forme SET Genre=500 WHERE idPokemon=554
UPDATE Forme SET Genre=500 WHERE idPokemon=555
UPDATE Forme SET Genre=500 WHERE idPokemon=556
UPDATE Forme SET Genre=500 WHERE idPokemon=557
UPDATE Forme SET Genre=500 WHERE idPokemon=558
UPDATE Forme SET Genre=500 WHERE idPokemon=559
UPDATE Forme SET Genre=500 WHERE idPokemon=560
UPDATE Forme SET Genre=500 WHERE idPokemon=561
UPDATE Forme SET Genre=500 WHERE idPokemon=562
UPDATE Forme SET Genre=500 WHERE idPokemon=563
UPDATE Forme SET Genre=125 WHERE idPokemon=564
UPDATE Forme SET Genre=125 WHERE idPokemon=565
UPDATE Forme SET Genre=125 WHERE idPokemon=566
UPDATE Forme SET Genre=125 WHERE idPokemon=567
UPDATE Forme SET Genre=500 WHERE idPokemon=568
UPDATE Forme SET Genre=500 WHERE idPokemon=569
UPDATE Forme SET Genre=125 WHERE idPokemon=570
UPDATE Forme SET Genre=125 WHERE idPokemon=571
UPDATE Forme SET Genre=750 WHERE idPokemon=572
UPDATE Forme SET Genre=750 WHERE idPokemon=573
UPDATE Forme SET Genre=750 WHERE idPokemon=574
UPDATE Forme SET Genre=750 WHERE idPokemon=575
UPDATE Forme SET Genre=750 WHERE idPokemon=576
UPDATE Forme SET Genre=500 WHERE idPokemon=577
UPDATE Forme SET Genre=500 WHERE idPokemon=578
UPDATE Forme SET Genre=500 WHERE idPokemon=579
UPDATE Forme SET Genre=500 WHERE idPokemon=580
UPDATE Forme SET Genre=500 WHERE idPokemon=581
UPDATE Forme SET Genre=500 WHERE idPokemon=582
UPDATE Forme SET Genre=500 WHERE idPokemon=583
UPDATE Forme SET Genre=500 WHERE idPokemon=584
UPDATE Forme SET Genre=500 WHERE idPokemon=585
UPDATE Forme SET Genre=500 WHERE idPokemon=586
UPDATE Forme SET Genre=500 WHERE idPokemon=587
UPDATE Forme SET Genre=500 WHERE idPokemon=588
UPDATE Forme SET Genre=500 WHERE idPokemon=589
UPDATE Forme SET Genre=500 WHERE idPokemon=590
UPDATE Forme SET Genre=500 WHERE idPokemon=591
UPDATE Forme SET Genre=1000 WHERE id=592
UPDATE Forme SET Genre=1000 WHERE id=593
UPDATE Forme SET Genre=500 WHERE idPokemon=594
UPDATE Forme SET Genre=500 WHERE idPokemon=595
UPDATE Forme SET Genre=500 WHERE idPokemon=596
UPDATE Forme SET Genre=500 WHERE idPokemon=597
UPDATE Forme SET Genre=500 WHERE idPokemon=598
UPDATE Forme SET Genre=9999 WHERE idPokemon=599
UPDATE Forme SET Genre=9999 WHERE idPokemon=600
UPDATE Forme SET Genre=9999 WHERE idPokemon=601
UPDATE Forme SET Genre=500 WHERE idPokemon=602
UPDATE Forme SET Genre=500 WHERE idPokemon=603
UPDATE Forme SET Genre=500 WHERE idPokemon=604
UPDATE Forme SET Genre=500 WHERE idPokemon=605
UPDATE Forme SET Genre=500 WHERE idPokemon=606
UPDATE Forme SET Genre=500 WHERE idPokemon=607
UPDATE Forme SET Genre=500 WHERE idPokemon=608
UPDATE Forme SET Genre=500 WHERE idPokemon=609
UPDATE Forme SET Genre=500 WHERE idPokemon=610
UPDATE Forme SET Genre=500 WHERE idPokemon=611
UPDATE Forme SET Genre=500 WHERE idPokemon=612
UPDATE Forme SET Genre=500 WHERE idPokemon=613
UPDATE Forme SET Genre=500 WHERE idPokemon=614
UPDATE Forme SET Genre=9999 WHERE idPokemon=615
UPDATE Forme SET Genre=500 WHERE idPokemon=616
UPDATE Forme SET Genre=500 WHERE idPokemon=617
UPDATE Forme SET Genre=500 WHERE idPokemon=618
UPDATE Forme SET Genre=500 WHERE idPokemon=619
UPDATE Forme SET Genre=500 WHERE idPokemon=620
UPDATE Forme SET Genre=500 WHERE idPokemon=621
UPDATE Forme SET Genre=9999 WHERE idPokemon=622
UPDATE Forme SET Genre=9999 WHERE idPokemon=623
UPDATE Forme SET Genre=500 WHERE idPokemon=624
UPDATE Forme SET Genre=500 WHERE idPokemon=625
UPDATE Forme SET Genre=500 WHERE idPokemon=626
UPDATE Forme SET Genre=0 WHERE idPokemon=627
UPDATE Forme SET Genre=0 WHERE idPokemon=628
UPDATE Forme SET Genre=1000 WHERE idPokemon=629
UPDATE Forme SET Genre=1000 WHERE idPokemon=630
UPDATE Forme SET Genre=500 WHERE idPokemon=631
UPDATE Forme SET Genre=500 WHERE idPokemon=632
UPDATE Forme SET Genre=500 WHERE idPokemon=633
UPDATE Forme SET Genre=500 WHERE idPokemon=634
UPDATE Forme SET Genre=500 WHERE idPokemon=635
UPDATE Forme SET Genre=500 WHERE idPokemon=636
UPDATE Forme SET Genre=500 WHERE idPokemon=637
UPDATE Forme SET Genre=9999 WHERE idPokemon=638
UPDATE Forme SET Genre=9999 WHERE idPokemon=639
UPDATE Forme SET Genre=9999 WHERE idPokemon=640
UPDATE Forme SET Genre=0 WHERE idPokemon=642
UPDATE Forme SET Genre=0 WHERE idPokemon=642
UPDATE Forme SET Genre=9999 WHERE idPokemon=643
UPDATE Forme SET Genre=9999 WHERE idPokemon=644
UPDATE Forme SET Genre=0 WHERE idPokemon=645
UPDATE Forme SET Genre=9999 WHERE idPokemon=646
UPDATE Forme SET Genre=9999 WHERE idPokemon=647
UPDATE Forme SET Genre=9999 WHERE idPokemon=648
UPDATE Forme SET Genre=9999 WHERE idPokemon=649
UPDATE Forme SET Genre=125 WHERE idPokemon=650
UPDATE Forme SET Genre=125 WHERE idPokemon=651
UPDATE Forme SET Genre=125 WHERE idPokemon=652
UPDATE Forme SET Genre=125 WHERE idPokemon=653
UPDATE Forme SET Genre=125 WHERE idPokemon=654
UPDATE Forme SET Genre=125 WHERE idPokemon=655
UPDATE Forme SET Genre=125 WHERE idPokemon=656
UPDATE Forme SET Genre=125 WHERE idPokemon=657
UPDATE Forme SET Genre=125 WHERE idPokemon=658
UPDATE Forme SET Genre=500 WHERE idPokemon=659
UPDATE Forme SET Genre=500 WHERE idPokemon=660
UPDATE Forme SET Genre=500 WHERE idPokemon=661
UPDATE Forme SET Genre=500 WHERE idPokemon=662
UPDATE Forme SET Genre=500 WHERE idPokemon=663
UPDATE Forme SET Genre=500 WHERE idPokemon=664
UPDATE Forme SET Genre=500 WHERE idPokemon=665
UPDATE Forme SET Genre=500 WHERE idPokemon=666
UPDATE Forme SET Genre=500 WHERE idPokemon=667
UPDATE Forme SET Genre=500 WHERE idPokemon=668
UPDATE Forme SET Genre=1000 WHERE idPokemon=669
UPDATE Forme SET Genre=1000 WHERE idPokemon=670
UPDATE Forme SET Genre=1000 WHERE idPokemon=671
UPDATE Forme SET Genre=500 WHERE idPokemon=672
UPDATE Forme SET Genre=500 WHERE idPokemon=673
UPDATE Forme SET Genre=500 WHERE idPokemon=674
UPDATE Forme SET Genre=500 WHERE idPokemon=675
UPDATE Forme SET Genre=500 WHERE idPokemon=676
UPDATE Forme SET Genre=500 WHERE idPokemon=677
UPDATE Forme SET Genre=1000 WHERE id=678
UPDATE Forme SET Genre=500 WHERE idPokemon=679
UPDATE Forme SET Genre=500 WHERE idPokemon=680
UPDATE Forme SET Genre=500 WHERE idPokemon=681
UPDATE Forme SET Genre=500 WHERE idPokemon=682
UPDATE Forme SET Genre=500 WHERE idPokemon=683
UPDATE Forme SET Genre=500 WHERE idPokemon=684
UPDATE Forme SET Genre=500 WHERE idPokemon=685
UPDATE Forme SET Genre=500 WHERE idPokemon=686
UPDATE Forme SET Genre=500 WHERE idPokemon=687
UPDATE Forme SET Genre=500 WHERE idPokemon=688
UPDATE Forme SET Genre=500 WHERE idPokemon=689
UPDATE Forme SET Genre=500 WHERE idPokemon=690
UPDATE Forme SET Genre=500 WHERE idPokemon=691
UPDATE Forme SET Genre=500 WHERE idPokemon=692
UPDATE Forme SET Genre=500 WHERE idPokemon=693
UPDATE Forme SET Genre=500 WHERE idPokemon=694
UPDATE Forme SET Genre=500 WHERE idPokemon=695
UPDATE Forme SET Genre=125 WHERE idPokemon=696
UPDATE Forme SET Genre=125 WHERE idPokemon=697
UPDATE Forme SET Genre=125 WHERE idPokemon=698
UPDATE Forme SET Genre=125 WHERE idPokemon=699
UPDATE Forme SET Genre=125 WHERE idPokemon=700
UPDATE Forme SET Genre=500 WHERE idPokemon=701
UPDATE Forme SET Genre=500 WHERE idPokemon=702
UPDATE Forme SET Genre=9999 WHERE idPokemon=703
UPDATE Forme SET Genre=500 WHERE idPokemon=704
UPDATE Forme SET Genre=500 WHERE idPokemon=705
UPDATE Forme SET Genre=500 WHERE idPokemon=706
UPDATE Forme SET Genre=500 WHERE idPokemon=707
UPDATE Forme SET Genre=500 WHERE idPokemon=708
UPDATE Forme SET Genre=500 WHERE idPokemon=709
UPDATE Forme SET Genre=500 WHERE idPokemon=710
UPDATE Forme SET Genre=500 WHERE idPokemon=711
UPDATE Forme SET Genre=500 WHERE idPokemon=712
UPDATE Forme SET Genre=500 WHERE idPokemon=713
UPDATE Forme SET Genre=500 WHERE idPokemon=714
UPDATE Forme SET Genre=500 WHERE idPokemon=715
UPDATE Forme SET Genre=9999 WHERE idPokemon=716
UPDATE Forme SET Genre=9999 WHERE idPokemon=717
UPDATE Forme SET Genre=9999 WHERE idPokemon=718
UPDATE Forme SET Genre=9999 WHERE idPokemon=719