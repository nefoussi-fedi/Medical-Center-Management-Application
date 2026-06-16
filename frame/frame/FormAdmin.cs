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
    public partial class FormAdmin : Form
    {
        public FormAdmin()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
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

        private bool EstNombre(string valeur)
        {
            double n;
            return double.TryParse(valeur, out n);
        }
        // =====================================================
        // UTILISATEURS
        // =====================================================

        private void btnLoadUsers_Click(object sender, EventArgs e)
        {
            using (OracleConnection con = Connexion.GetConnection())
            {
                con.Open();

                OracleDataAdapter da =
                    new OracleDataAdapter("SELECT * FROM utilisateur", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                gridUsers.DataSource = dt;
            }
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            if (ChampVide(txtNom, "Nom")) return;
            if (ChampVide(txtPrenom, "Prénom")) return;
            if (ChampVide(txtUsername, "Username")) return;
            if (ChampVide(txtPassword, "Mot de passe")) return;

            if (cmbRole.Text == "")
            {
                MessageBox.Show("Choisir un rôle !");
                return;
            }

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
                cmd.Parameters.Add(":r", cmbRole.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Utilisateur ajouté !");
                btnLoadUsers_Click(null, null);
            }
        }

        private void btnUpdateUser_Click(object sender, EventArgs e)
        {
            if (gridUsers.CurrentRow == null)
            {
                MessageBox.Show("Sélectionnez un utilisateur.");
                return;
            }

            if (ChampVide(txtNom, "Nom")) return;
            if (ChampVide(txtPrenom, "Prénom")) return;
            if (ChampVide(txtUsername, "Username")) return;
            if (ChampVide(txtPassword, "Mot de passe")) return;

            int id = Convert.ToInt32(
                gridUsers.CurrentRow.Cells["ID_USER"].Value);

            using (OracleConnection con = Connexion.GetConnection())
            {
                con.Open();

                string sql = @"UPDATE utilisateur SET
                nom=:n,
                prenom=:p,
                username=:u,
                motdepasse=:m,
                role=:r
                WHERE id_user=:id";

                OracleCommand cmd = new OracleCommand(sql, con);

                cmd.Parameters.Add(":n", txtNom.Text);
                cmd.Parameters.Add(":p", txtPrenom.Text);
                cmd.Parameters.Add(":u", txtUsername.Text);
                cmd.Parameters.Add(":m", txtPassword.Text);
                cmd.Parameters.Add(":r", cmbRole.Text);
                cmd.Parameters.Add(":id", id);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Utilisateur modifié !");
                btnLoadUsers_Click(null, null);
            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (gridUsers.CurrentRow == null)
            {
                MessageBox.Show("Sélectionnez un utilisateur.");
                return;
            }

            int id = Convert.ToInt32(
                gridUsers.CurrentRow.Cells["ID_USER"].Value);

            using (OracleConnection con = Connexion.GetConnection())
            {
                con.Open();

                OracleCommand cmd =
                    new OracleCommand(
                        "DELETE FROM utilisateur WHERE id_user=:id", con);

                cmd.Parameters.Add(":id", id);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Utilisateur supprimé !");
                btnLoadUsers_Click(null, null);
            }
        }

        // =====================================================
        // MÉDICAMENTS
        // =====================================================

        private void btnLoadMed_Click(object sender, EventArgs e)
        {
            using (OracleConnection con = Connexion.GetConnection())
            {
                con.Open();

                OracleDataAdapter da =
                    new OracleDataAdapter("SELECT * FROM medicament", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                gridMed.DataSource = dt;
            }
        }

        private void btnAddMed_Click(object sender, EventArgs e)
        {
            if (ChampVide(txtNomMed, "Nom médicament")) return;
            if (ChampVide(txtQte, "Quantité")) return;
            if (ChampVide(txtPrix, "Prix")) return;

            if (!EstNombre(txtQte.Text))
            {
                MessageBox.Show("Quantité invalide !");
                return;
            }

            if (!EstNombre(txtPrix.Text))
            {
                MessageBox.Show("Prix invalide !");
                return;
            }

            using (OracleConnection con = Connexion.GetConnection())
            {
                con.Open();

                string sql = @"INSERT INTO medicament
                (nom_med, quantite, date_expiration, prix)
                VALUES (:n,:q,:d,:p)";

                OracleCommand cmd = new OracleCommand(sql, con);

                cmd.Parameters.Add(":n", txtNomMed.Text);
                cmd.Parameters.Add(":q", txtQte.Text);
                cmd.Parameters.Add(":d", dtExpiration.Value);
                cmd.Parameters.Add(":p", txtPrix.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Médicament ajouté !");
                btnLoadMed_Click(null, null);
            }
        }

        private void btnDeleteMed_Click(object sender, EventArgs e)
        {
            if (gridMed.CurrentRow == null)
            {
                MessageBox.Show("Sélectionnez un médicament.");
                return;
            }

            int id = Convert.ToInt32(
                gridMed.CurrentRow.Cells["ID_MED"].Value);

            using (OracleConnection con = Connexion.GetConnection())
            {
                con.Open();

                OracleCommand cmd =
                    new OracleCommand(
                        "DELETE FROM medicament WHERE id_med=:id", con);

                cmd.Parameters.Add(":id", id);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Médicament supprimé !");
                btnLoadMed_Click(null, null);
            }
        }

        private void FormAdmin_Load(object sender, EventArgs e)
        {

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "Voulez-vous vous déconnecter ?",
        "Déconnexion",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Hide();
                Login login = new Login();
                login.Show();
                this.Close();
            }
        }

        private void btnLoadDashboard_Click(object sender, EventArgs e)
        {
            using (OracleConnection con = Connexion.GetConnection())
            {
                con.Open();

                // ================= RDV COUNT =================
                OracleCommand cmd1 = new OracleCommand("SELECT COUNT(*) FROM rendezvous", con);
                int rdvCount = Convert.ToInt32(cmd1.ExecuteScalar());
                lblRDVCount.Text = rdvCount.ToString();

                // ================= CONSULT COUNT =================
                OracleCommand cmd2 = new OracleCommand("SELECT COUNT(*) FROM consultation", con);
                int consultCount = Convert.ToInt32(cmd2.ExecuteScalar());
                lblConsultCount.Text = consultCount.ToString();

                // ================= REVENUE =================
                OracleCommand cmd3 = new OracleCommand("SELECT NVL(SUM(montant),0) FROM facture", con);
                decimal revenue = Convert.ToDecimal(cmd3.ExecuteScalar());
                lblRevenue.Text = revenue + " DT";
            }
        }

        private void btnRechercher_Click(object sender, EventArgs e)
        {
            using (OracleConnection con = Connexion.GetConnection())
            {
                con.Open();

                string sql = "";

                if (cmbTypeRecherche.SelectedItem.ToString() == "Animaux")
                {
                    sql = "SELECT * FROM animal WHERE nom LIKE :val";
                }
                else if (cmbTypeRecherche.SelectedItem.ToString() == "Consultations")
                {
                    sql = "SELECT * FROM consultation WHERE diagnostic LIKE :val";
                }
                else if (cmbTypeRecherche.SelectedItem.ToString() == "Factures")
                {
                    sql = "SELECT * FROM facture WHERE id_facture LIKE :val";
                }

                OracleCommand cmd = new OracleCommand(sql, con);
                cmd.Parameters.Add(":val", "%" + txtRecherche.Text + "%");

                OracleDataAdapter da = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gridAdminRecherche.DataSource = dt;
            }
        }
    }
}

