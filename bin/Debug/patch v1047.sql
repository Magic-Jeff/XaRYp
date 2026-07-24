//Changer version
UPDATE Version SET version=1047;
//Corriger capacités Kyurem et Zygarde dans SL
DELETE FROM Forme_Attaque WHERE idForme IN (2181,2182) AND idSerie=15;
INSERT INTO Forme_Attaque SELECT 2181,15,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=718,idSerie=15;
INSERT INTO Forme_Attaque SELECT 2182,15,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=718,idSerie=15;
DELETE FROM Forme_Attaque WHERE idForme IN (2128,2129) AND idSerie=15;
INSERT INTO Forme_Attaque SELECT 2128,15,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=646,idSerie=15;
INSERT INTO Forme_Attaque SELECT 2129,15,idAttaque,apprentissage,data FROM Forme_Attaque WHERE idForme=646,idSerie=15;
DELETE FROM Forme_Attaque WHERE idSerie=15 AND idForme IN (2128,2129) AND data='Nv 43';
INSERT INTO Forme_Attaque VALUES (2128,15,575,1,'Nv 43');
INSERT INTO Forme_Attaque VALUES (2129,15,576,1,'Nv 43');