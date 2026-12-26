// See https://aka.ms/new-console-template for more information

//using MySqlX.XDevAPI;
using System;
using MySql.Data.MySqlClient;
using ProjetAutoEcoleS4.Models;
using ProjetAutoEcoleS4.Data;
using ProjetAutoEcoleS4.Interfaces;
using ProjetAutoEcoleS4.Services;

//==========UTILITÉ FONCTIONNEMENT===========
Console.WriteLine("==========UTILITÉ FONCTIONNEMENT===========");
Console.Write("Veuillez entrer votre port (par defaut, 3306) : ");
string port = Console.ReadLine();
Console.Write("\nVeuillez entrer votre mot de passe (SQL hein) : ");
string sql = Console.ReadLine();
Database db = new Database(port, sql);
Console.WriteLine(db.TestConnection());
Console.WriteLine("\n==========UTILITÉ FONCTIONNEMENT===========");
//==========UTILITÉ FONCTIONNEMENT===========

//Eleve bonjour = new Eleve("Salut");
Console.WriteLine("================ Projet 2026 AutoEcole ================");
string a;
Console.WriteLine("\n\n");
Console.WriteLine("1 - Ajouter une leçon");
Console.WriteLine("2 - Suprimer une leçon");
Console.WriteLine("3 - Voir le planing");
Console.WriteLine("4 - Voir le montant à régler");
Console.WriteLine("5 - Voir le kilométrage d'un véhicule");
Console.WriteLine("6 - Voir le nombre d'heure d'un élève ou d'un moniteur");
Console.WriteLine("7 - Chiffre mensuel de l'auto-école");
do
{
    a = Console.ReadLine();
    if (a != "1" && a != "2" && a != "3" && a != "4" && a != "5" && a != "6" && a != "7" && a != "8" && a != "9") { Console.WriteLine("Veuillez entrer un chiffre entre 1 et 9"); }
} while (a != "1" && a != "2" && a != "3" && a != "4" && a != "5" && a != "6" && a != "7" && a != "8" && a != "9");

switch (a)
{
    case "1":
        Lecon lecon = new Lecon();
        lecon.Ajouterleçon(lecon, port, sql);
        break;
    case "2":
      
        break;
    case "3":
       
        break;
    case "4":
        Eleve eleve = new Eleve();
        EleveDAO dao = new EleveDAO();
        eleve.afficheralleleve(port, sql);

        List<Eleve> liste = dao.GetAll(port, sql);
        Console.WriteLine("Chosisissez le numéro de l'élève que vous souhaitez connaitre le montant à régler");
        int id;
        do
        {
            if (!int.TryParse(Console.ReadLine(), out id) || id < 0)
            {
                Console.WriteLine("Veuillez entrer un montant valide :");
            }
        } while (id < 0 && id > liste.Count);
        eleve = liste[id- 1];
        Console.WriteLine("Le montant à régler pour l'élève " + eleve.Nom + " est de : " + eleve.MontantReglementRestant + "€");
        break;
    case "5":
        Vehicule vehicule = new Vehicule();
        VehiculeDAO vehiculeDAO = new VehiculeDAO();
        vehicule.afficherallvehicule(port, sql);
        List<Vehicule> listeVehicules = vehiculeDAO.GetAll(port, sql);
        Console.WriteLine("Chosisissez le numéro du véhicule que vous souhaitez connaitre le kilométrage");
        int idv;
        do
        {
            if (!int.TryParse(Console.ReadLine(), out idv) || idv < 0)
            {
                Console.WriteLine("Veuillez entrer un montant valide :");
            }
        } while (idv < 0 && idv > listeVehicules.Count);
        vehicule = listeVehicules[idv - 1];
        Console.WriteLine("Le kilométrage du véhicule " + vehicule.marque + " " + vehicule.modele + " est de : " + 0 + "km");
         break;
}
//Database conn = new Database("3312","");//D'abord le port puis le mdp
//Console.WriteLine(conn.TestConnection());
Console.ReadKey();
//HUIEFRHFZHFZIH