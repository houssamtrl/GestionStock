using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Data;
using System.Data.SqlClient;

namespace GestionStock.Pages
{
    public class EditModel : PageModel
    {
        public ClientInfo ClientInfo { get; set; } = new ClientInfo();
        public string ErrorMessage { get; set; } = "";

        // ON GET : id en param
        public void OnGet(int? id)
        {
            if (id == null)
            {
                ErrorMessage = "Id manquant dans l'URL.";
                return;
            }

            try
            {
                // <-- ADAPTE ICI à TON SERVEUR et NOM DE BASE exact
                string connectionString = @"Data Source=up\SQLEXPRESS04;Initial Catalog=GestionStockDB;Integrated Security=True;";
                // si tu utilises DESKTOP... ou GestionStockBD, remplace en conséquence

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string sql = "SELECT id, nom, email, telephone, adresse FROM dbo.Client WHERE id = @id";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id.Value;

                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                ClientInfo.id = rd.IsDBNull(0) ? 0 : rd.GetInt32(0);
                                ClientInfo.nom = rd.IsDBNull(1) ? "" : rd.GetString(1).Trim();
                                ClientInfo.email = rd.IsDBNull(2) ? "" : rd.GetString(2).Trim();
                                ClientInfo.telephone = rd.IsDBNull(3) ? "" : rd.GetString(3).Trim();
                                ClientInfo.adresse = rd.IsDBNull(4) ? "" : rd.GetString(4).Trim();
                            }
                            else
                            {
                                ErrorMessage = $"Aucun client trouvé pour id = {id.Value}";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // afficher l'erreur aussi dans la page pour debug si besoin
                ErrorMessage = "Erreur lecture SQL : " + ex.Message;
                System.Diagnostics.Debug.WriteLine("Edit OnGet error: " + ex.ToString());
            }
        }

        // ON POST : mise à jour
        public IActionResult OnPost()
        {
            try
            {
                int id = int.Parse(Request.Form["id"]);
                string nom = Request.Form["nom"];
                string email = Request.Form["email"];
                string telephone = Request.Form["telephone"];
                string adresse = Request.Form["adresse"];

                if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(email))
                {
                    ErrorMessage = "Nom et Email obligatoires";
                    return Page();
                }

                string connectionString = @"Data Source=up\SQLEXPRESS04;Initial Catalog=GestionStockDB;Integrated Security=True;";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string sql = @"UPDATE dbo.Client
                                   SET nom=@nom, email=@Email, telephone=@Telephone, adresse=@Adresse
                                   WHERE id=@id";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@nom", nom);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Telephone", telephone);
                        cmd.Parameters.AddWithValue("@Adresse", adresse);
                        cmd.Parameters.AddWithValue("@id", id);

                        int rows = cmd.ExecuteNonQuery();
                        if (rows == 0)
                        {
                            ErrorMessage = "Aucune ligne mise à jour (id introuvable).";
                            return Page();
                        }
                    }
                }

                // rediriger vers la liste
                return RedirectToPage("/Clients");
            }
            catch (Exception ex)
            {
                ErrorMessage = "Erreur mise à jour: " + ex.Message;
                return Page();
            }
        }
    }

    // TA CLASSE ClientInfo existante — si tu l'as déjà ailleurs, ne duplique pas
    public class ClientInfo
    {
        public int id { get; set; }
        public string nom { get; set; }
        public string email { get; set; }
        public string telephone { get; set; }
        public string adresse { get; set; }
    }
}
