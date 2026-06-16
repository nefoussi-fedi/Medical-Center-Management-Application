using frame;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Windows.Forms;

namespace CliniqueVeterinaire
{
    public partial class Login : Form

    {
        public Login()
        {
            InitializeComponent();
        }


        private void btnLogin_Click(object sender, EventArgs e)
        {
            OracleConnection con = Connexion.GetConnection();

            try
            {
                con.Open();

                string query = "SELECT role FROM utilisateur WHERE username=:u AND motdepasse=:p";

                OracleCommand cmd = new OracleCommand(query, con);
                cmd.Parameters.Add(":u", txtUser.Text);
                cmd.Parameters.Add(":p", txtPass.Text);



                object role = cmd.ExecuteScalar();

                if (role != null)
                {
                    MessageBox.Show("Connexion réussie");

                    string r = role.ToString();

                    if (r == "ADMIN")
                    {
                        FormAdmin f = new FormAdmin();
                        f.Show();
                    }
                    else if (r == "SECRETAIRE")
                    {
                        FormSecretaire f = new FormSecretaire();
                        f.Show();
                    }
                    else if (r == "VETERINAIRE")
                    {
                        FormVeterinaire f = new FormVeterinaire();
                        f.Show();
                    }

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Login incorrect");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            con.Close();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            Register f = new Register();
            f.Show();
            this.Hide();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}