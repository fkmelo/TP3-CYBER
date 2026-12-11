 Rapport TP3 de Cybersec Franklin Tiojip

Attaque 1 : BD fuitée et mots de passe


### Étapes de l'attaque

1. **Repérage et extraction de la BD locale**
   Grace a Procmon, j'ai localisé le fichier .DB local ou l'appli stocke ses données

  ![alt text](image.png)

2. **Extraction des hashes MD5 des utilisateurs**
   J'ai ouvert la copie de la BD avec DataGrip pour trouver les mots de passe Hashés des premiers ministres.
![alt text](image-2.png)

3. **Craquage des mots de passe via CrackStation**
   J'ai soumis les hashes extraits à CrackStation afin de vérifier si les mots de passe en clair figuraient dans sa base de données précalculées.
![alt text](image-1.png)

### Correctif implanté

#### 1. Modification du code et commit

- Lien commit : https://github.com/fkmelo/TP3-CYBER/tree/d53a4c36bc520667d4a926c30444f31ee7964bd0

![alt text](image-29.png)

J'ai remplacé le hachage MD5 sans sel par bcrypt (via le paquet NuGet BCrypt) dans les méthodes HacherLeMotDePasse et VerifierLeMotDePasse. Contrairement à MD5, bcrypt intègre automatiquement un sel aléatoire par mot de passe et un facteur de coût calculatoire, ce qui ralentit les attaques par force brute.



#### 3. Preuve que l'attaque ne fonctionne plus
1. J'ai fait une copie de la nouvelle base de données générée après le correctif et inspecté la table des utilisateurs : les mots de passe ont désormais le format Bcrypt 

![alt text](image-30.png)

![alt text](image-31.png)


Il est donc pratiquement impossible d'obtenir une correspondance dans la base de données de tables précalculées de CrackStation

![alt text](image-4.png)


Attaque 2: BD fuitée et chiffrement


1- Préparation avec un compte de test
   J'ai chargé les comptes des premiers ministres, ajouté un compte de test avec un NAS predeterminée

![alt text](image-5.png)

2- Analyse du NAS chiffrée
   Acceder a la BD fuitée pour lire comment la NAS a été engristrer une fois quel s'est fait chiffré.A pair de l'analyse on deduit que le chiffrement a été fait par la methode de substitution


![alt text](image-6.png)


3- Etablir une table de traduction
Utiliser la NAS connue et sa valeur chiffrée dans la BD
BASE   : 123456789
Chiffré: bdfhjlnpr
1 -> b
2 -> d
3 -> f
4 -> h
5 -> j
6 -> l
7 -> n
8 -> p
9 -> r

4- Déchiffrement des NAS des premiers ministres
   J'ai appliqué la même méthode de déchiffrement aux enregistrements des premiers ministres dans la BD fuitée afin d'obtenir leurs NAS en clair.
| NAS chiffrée | NAS déchiffré |
| :--- | :--- |
| `bbbbbbbbb` | `111111111` |
| `bdfhjlbdf` | `123456123` |
| `hjlhjlhlj` | `456456456` |
| `rpnrpnrpn` | `987987987` |
| `bdfbdfbdf` | `123123123` |
| `lllrrrlll` | `666999666` |


### Correctif implanté


Le chiffrement par substitution a été remplacé par un chiffrement AES-256-CBC avec padding PKCS7.<>
La methode AES otient un IV aléatoire généré à chaque chiffrement et la clé nest pas codé en dur dans le code source du logiciel.
Lien vers le commit : 


Où est stockée la clé et pourquoi ?
La clé AES n'est plus codée en dur dans le code source.
Elle est stockée dans une variable d'environnement nommée :NAS_KEY
Cette approche a été choisie plusieurs raisons :

- la clé n'apparaît plus dans le dépôt Git ;
- la clé n'est plus visible directement dans les fichiers source ;
- la décompilation de l'application ne permet plus de récupérer immédiatement la clé ;
- des clés différentes peuvent être utilisées selon l'environnement d'exécution.
Seule la lecture de la variable d'environnement est visible, mais la valeur réelle de la clé n'est pas présente dans le code.


#### 3. Preuve que l'attaque ne fonctionne plus

Création de deux comptes possédant le même NAS :

![alt text](image-7.png)

![alt text](image-8.png)


VALEURS STOCKÉES:


![alt text](image-9.png)


Les deux valeurs chiffrées sont différentes malgré un NAS identique.
Cette différence est causée par l'utilisation d'un IV aléatoire généré pour chaque chiffrement.
Il n'est donc plus possible de construire une table de correspondance 





## Attaque 3A: Injection SQL (version originale)

1. J'ai chargé les données premiers ministres, puis afficher la liste des utilisateurs afin de voir les comptes présents avant l'attaque.

![alt text](image-10.png)

2. J'ai provoqué une erreur en tapant une apostrophe `'` dans le champ nom (avec un mdp et un NAS quelconques). L'application affiche une erreur SQL et plante ; ca prouve que l'entrée a été mélangée au code

![alt text](<Sans titre.png>)

3. J'ai tenté de fermer la requete avec `aaaa'); --` dans le champ nom .L’erreur révèle qu’une instruction d’insertion attend trois valeurs, correspondant aux informations demandées par l'application : nom, mot de passe et NAS.

![alt text](image-12.png)

4. Fournir les 3 valeurs attendues par la requete avec `test', 'x', 'x'); --` dans le nom d'utilisateur. Le compte s'est créé sans erreur. je peux donc ajouter mon propre SQL, puis mettre -- pour transformer le reste de la requête d'origine en commentaire

![alt text](image-13.png)

5. Connaitre la table de la DB . la requete `a' || (SELECT sql FROM sqlite_master), 'x', 'x'); --`  place le resultat dans le champ nom. En affichant ensuite les utilisateurs, l’application l'affiche, ce qui a permis d’identifier la table et ses colonnes.

![alt text](image-14.png)
![alt text](image-16.png)

6. Pour finir j'effectue mon injection pour ajouter un compte en double lors de la creation d'un compte.

![alt text](image-18.png)
![alt text](image-17.png)


## Attaque 3B: Injection SQL (Mot de passe)

1. Créez d’abord un compte normal (test a été créé avec le mot de passe erty)

![alt text](image-19.png)

2. J'ai recreer un compte une nouvelle fois mais en fesant une injection de code dans le champ du nom. Elle remplace le mot de passe haché de Justin Trudeau par le hachage du mot de passe du compte test (erty).
![alt text](image-20.png)

3. Je me suis deconnecté du compte que jai crée avec l'injection .Une fois fait Je me suis connecté dans le compte de Justin Trudeau avec le mot de passe modifié.
![alt text](image-21.png)



### Correctif implanté

Description du correctif et lien vers le(s) commit(s).

### A : Appliquer une regle sur les potentiels SQL
1. Ajouter un Element .editorconfig a la racine de la solution

![alt text](image-22.png)

2. crée un fichier avec le nom exact `.editorconfig` dans le dossier qui contient ton fichier .sln, sans l'extension .txt à la fin.

![alt text](image-23.png)

3. Écrire la règle dans le fichier

![alt text](image-24.png)

### B: Effectuer Les requêtes paramétrées

1. Modifier les differents codes signalées comme un avertissemment par la regle

![alt text](image-25.png)
![alt text](image-26.png)
![alt text](image-27.png)


2. Forcer un message generique a l'utilisateur pour empecher qu'il obtiennent des indices grace au erreur SQL

![alt text](image-28.png)


Preuve que l'attaque ne fonctionne plus avec étapes + capture d'écran

Jai essayé une injection au code dans le champs nom comme celle  mon attaque pour pouvoir voir la requete de la base de données ainsi que le nom des tables / colonnes dans Lister Utilisateurs
![alt text](image-32.png)


Desormais la requete affiche le nom de mon injection tel quelle et plus le noms des tables et des colonnes asscociés
![alt text](image-33.png)