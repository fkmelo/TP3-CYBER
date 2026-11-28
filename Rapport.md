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
J'ai remplacé le hachage MD5 sans sel par bcrypt (via le paquet NuGet `BCrypt.Net-Next`) dans les méthodes HacherLeMotDePasse et VerifierLeMotDePasse. Contrairement à MD5, bcrypt intègre automatiquement un sel aléatoire par mot de passe et un facteur de coût calculatoire, ce qui ralentit les attaques par force brute.

- Lien commit : 


#### 3. Preuve que l'attaque ne fonctionne plus
1. J'ai fait une copie de la nouvelle base de données générée après le correctif et inspecté la table des utilisateurs : les mots de passe ont désormais le format Bcrypt 
![alt text](image-3.png)


![alt text](image-4.png)