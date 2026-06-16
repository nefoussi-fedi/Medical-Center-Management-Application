using CliniqueVeterinaire;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace frame
{
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
        }

        private void Register_Load(object sender, EventArgs e)
        {

        }
        private bool ChampVide(TextBox txt, string nomChamp)
        {
            if (txt.Text.Trim() == "")
            {
                MessageBox.Show("Le champ " + nomChamp + " est vide !");
                txt.Focus();
                return true;
            }
            return false;
        }

        private bool UsernameExiste(string username)
        {
            using (OracleConnection con = Connexion.GetConnection())
            {
                con.Open();

                OracleCommand cmd =
                    new OracleCommand(
                        "SELECT COUNT(*) FROM utilisateur WHERE username=:u", con);

                cmd.Parameters.Add(":u", username);

                int nb = Convert.ToInt32(cmd.ExecuteScalar());

                return nb > 0;
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            // ---------- Vérification champs vides ----------
            if (ChampVide(txtNom, "Nom")) return;
            if (ChampVide(txtPrenom, "Prénom")) return;
            if (ChampVide(txtUsername, "Username")) return;
            if (ChampVide(txtPassword, "Mot de passe")) return;

            if (comboRole.Text == "")
            {
                MessageBox.Show("Choisissez un rôle !");
                comboRole.Focus();
                return;
            }

            // ---------- Vérification username déjà utilisé ----------
            if (UsernameExiste(txtUsername.Text))
            {
                MessageBox.Show("Ce username existe déjà !");
                txtUsername.Focus();
                return;
            }

            // ---------- Enregistrement ----------
            using (OracleConnection con = Connexion.GetConnection())
            {
                con.Open();

                string sql = @"INSERT INTO utilisateur
                (nom, prenom, username, motdepasse, role)
                VALUES (:n,:p,:u,:m,:r)";

                OracleCommand cmd = new OracleCommand(sql, con);

                cmd.Parameters.Add(":n", txtNom.Text);
                cmd.Parameters.Add(":p", txtPrenom.Text);
                cmd.Parameters.Add(":u", txtUsername.Text);
                cmd.Parameters.Add(":m", txtPassword.Text);
                cmd.Parameters.Add(":r", comboRole.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Compte créé avec succès !");

                this.Hide();
                Login f = new Login();
                f.Show();
            }
        }
    }
}
