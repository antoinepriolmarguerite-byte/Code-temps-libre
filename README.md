# Projets C#

Applications console en C#.
Pour lancer un projet : ouvrir son fichier .slnx dans Visual Studio, puis F5.

## Fourmi de Langton
Simulation d'un automate cellulaire, affichée en couleur dans la console.
- Version classique : une fourmi, arrêt au bord de la grille
- Version avancée : plusieurs fourmis, bords opposés reliés
- Taille de la grille et nombre de cycles au choix, Échap pour arrêter

## Jeu des mots glissés
Jeu à deux : trouver des mots en partant de la ligne du bas.
Les lettres utilisées disparaissent et celles du dessus descendent.
- Grille chargée depuis un fichier CSV ou générée aléatoirement
- Chronomètre par tour et par partie
- Dictionnaire français (tri fusion et recherche dichotomique)
- Score selon les lettres utilisées

## Simulation d'incendie
Propagation d'un feu, tour par tour, dans une forêt générée aléatoirement.

## Gestion d'auto-école
Application console en C# (.NET 8) reliée à une base MySQL : élèves, moniteurs, véhicules et leçons.
Projet réalisé à trois dans le cadre de l'ESILV.
Pour le lancer : créer la base avec `bdd.sql`, puis ouvrir le fichier `.sln` dans Visual Studio.
