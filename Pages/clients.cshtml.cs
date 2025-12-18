using Microsoft.AspNetCore.Mvc.RazorPages;

using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace GestionStock.Pages.Clients
{
    public class ClientsModel : PageModel
    {
        public List<ClientInfo> listClients { get; set; } = new List<ClientInfo>();
        public string ErrorMessage { get; private set; }

        public void OnGet()
        {
            try
            {
                // Mets ici exactement ton server name vu dans SSMS
                string connectionString =
                    @"Data Source=up\SQLEXPRESS04;Initial Catalog=GestionStockDB;Integrated Security=True;";

                using (var con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string sql = "SELECT Id, nom, Email, Telephone, Adresse FROM dbo.Client";

                    using (var cmd = new SqlCommand(sql, con))
                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            var client = new ClientInfo
                            {
                                id = rd.GetInt32(0),
                                nom = rd.GetString(1),
                                email = rd.GetString(2),
                                telephone = rd.GetString(3),
                                adresse = rd.IsDBNull(4) ? "" : rd.GetString(4)
                            };
                            listClients.Add(client);
                        }

                    }
                }

            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message + (ex.InnerException != null ? " — " + ex.InnerException.Message : "");
                System.Diagnostics.Debug.WriteLine("Erreur OnGet Clients: " + ErrorMessage);
            }
        }
    }

    public class ClientInfo
    {
        public int id { get; set; }
        public string nom { get; set; }
        public string email { get; set; }
        public string telephone { get; set; }
        public string adresse { get; set; }
    }
}
