using MySql.Data.MySqlClient;
using ProjetAutoEcoleS4.Data;
using ProjetAutoEcoleS4.Models;
using ProjetAutoEcoleS4.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetAutoEcoleS4.Data
{
    internal class Lecon_DAO
    {
        public Database conn;
        public Lecon_DAO(string port, string password)
        {
            conn = new Database(port, password);
        }
        public void AjouterLecon_DAO(Lecon c)
        {
            using (MySqlConnection cn = conn.GetConnection())
            {
                cn.Open();
                string insertTable = "insert into Lecon(id_Lecon,date,eleve,moniteur,vehicule,montantFacture) Values (" + c.id_Lecon + "," + c.date + "," + c.eleve + "," + c.moniteur + "," + c.vehicule + "," + c.montantFacture + ");";
                MySqlCommand con = new MySqlCommand(insertTable, cn);

                Console.WriteLine("Insertion réalisée");

                cn.Dispose();
            }
        }
        public static void AfficherEleve_DAO(string port, string password)
        {
            Database conn = new Database(port, password);
            string requete = "SELECT CodeNEPH, nom,prenom FROM Eleve;";
            MySqlCommand command2 = conn.CreateCommand();
            command2.CommandText = requete;

            MySqlDataReader reader = command2.ExecuteReader();

            string[] valueString = new string[reader.FieldCount];// le nombre de "colonne" dans reader=le nombre de colonne dans le jeu de résultat
            while (reader.Read())

            {
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    valueString[i] = reader.GetValue(i).ToString();
                    Console.Write(valueString[i] + "\t");
                }
                Console.WriteLine();
            }
            reader.Close();
            command2.Dispose();

        }
        public static void AfficherMoniteur_DAO(string port, string password)
        {
            Database conn = new Database(port, password);
            string requete = "SELECT id_Moniteur, nom,prenom FROM Eleve;";
            MySqlCommand command2 = conn.CreateCommand();
            command2.CommandText = requete;

            MySqlDataReader reader = command2.ExecuteReader();

            string[] valueString = new string[reader.FieldCount];// le nombre de "colonne" dans reader=le nombre de colonne dans le jeu de résultat
            while (reader.Read())

            {
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    valueString[i] = reader.GetValue(i).ToString();
                    Console.Write(valueString[i] + "\t");
                }
                Console.WriteLine();
            }
            reader.Close();
            command2.Dispose();

        }
        public static void SupprimerLecon(string port, string password)
        {
            Database conn = new Database(port, password);
            using (MySqlConnection cn = conn.GetConnection())
            {
                cn.Open();
                Console.WriteLine("Quel est l'id de la leçon que vous voulez supprimer ?");
                int id;
                do
                {
                    if (!int.TryParse(Console.ReadLine(), out id))
                    {
                        Console.WriteLine("Veuillez entrer un nombre entier valide :");
                    }
                } while (id == default(int));
                string deleteTable = "DELETE FROM Lecon WHERE id_Lecon = " + id + ";";
                MySqlCommand con = new MySqlCommand(deleteTable, cn);
                con.ExecuteNonQuery();
                Console.WriteLine("Suppression réalisée");
                cn.Dispose();
            }
        }
    }
}
