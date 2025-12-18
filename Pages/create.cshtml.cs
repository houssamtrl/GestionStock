using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;
using System.Data.SqlClient;

namespace GestionStock.Pages.Clients
{
    public class CreateModel : PageModel
    {
        // Objet qui contiendra les informations saisies dans le formulaire
        public ClientInfo clientInfo = new ClientInfo();

        // Messages pour l'affichage (erreur / succès)
        public string errorMessage = "";
        public string successMessage = "";

        public void OnGet()
        {
        }

        public void OnPost()
        {
            try
            {
                // récupération des champs (laisser ton code existant)
                clientInfo.nom = Request.Form["nom"];
                clientInfo.email = Request.Form["email"];
                clientInfo.telephone = Request.Form["telephone"];
                clientInfo.adresse = Request.Form["adresse"];

                string connectionString = @"Data Source=HOUSSAM\SQLEXPRESS;Initial Catalog=GestionStockDB;Integrated Security=True;";

                using (var con = new System.Data.SqlClient.SqlConnection(connectionString))
                {
                    con.Open(); // si ça échoue on verra l'exception complète ci-dessous

                    string sql = @"INSERT INTO Client (nom, Email, Telephone, Adresse)
                           VALUES (@nom, @Email, @Telephone, @Adresse);";

                    using (var cmd = new System.Data.SqlClient.SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@nom", clientInfo.nom);
                        cmd.Parameters.AddWithValue("@Email", clientInfo.email);
                        cmd.Parameters.AddWithValue("@Telephone", clientInfo.telephone);
                        cmd.Parameters.AddWithValue("@Adresse", clientInfo.adresse);
                        int rows = cmd.ExecuteNonQuery();
                        successMessage = $"Rows inserted: {rows}";
                    }
                }
            }
            catch (Exception ex)
            {
                // affiche l'exception complète pour debug
                errorMessage = "DEBUG EXCEPTION: " + ex.ToString();
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return;
            }
        }
    }
}