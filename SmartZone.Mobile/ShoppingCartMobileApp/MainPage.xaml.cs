using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace ShoppingCartMobileApp
    {
    public partial class MainPage : ContentPage
        {
            public MainPage()
            {
                InitializeComponent();
            }

        private string HashPass(string plainText)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(plainText));
            return Convert.ToBase64String(bytes);
        }

        private void OnLoginClicked(object sender, EventArgs e) // login button
                {

                    if(string.IsNullOrWhiteSpace(username.Text) || string.IsNullOrEmpty(password.Text))
                    {
                        DisplayAlert("Alert", "Enter username and password", "OK");
                        return;
                    }
                    string paa = HashPass(password.Text);

                    SqlConnection con = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=IS345_StoreDB;Integrated Security=True;Connect Timeout=30;Encrypt=True");

                    String sql = "SELECT * FROM usersaccounts where name = '" + username.Text + "' " +
                            " and pass = '" + paa + "'";
                    SqlCommand comm = new SqlCommand(sql, con);
                    con.Open();
                    SqlDataReader reader = comm.ExecuteReader();

                    if (reader.Read())
                    {
                        Preferences.Set("Name", username.Text.Trim());
                        Navigation.PushAsync(new ItemsPage());
                    }
                    else
                        DisplayAlert("Alert", "Wrong username or password", "OK");

                    reader.Close();
                    con.Close();
                }

            }
        }
