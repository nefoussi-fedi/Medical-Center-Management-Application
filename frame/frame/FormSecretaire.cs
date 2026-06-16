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
    public partial class FormSecretaire : Form
    {
        public FormSecretaire()
        {
            InitializeComponent();
        }

        private void gridProp_CellContentClick(object sender, DataGridViewCellEventArgs e)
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

        private bool EmailValide(string email)
        {
            return email.Contains("@") && email.Contains(".");
        }

        // =====================================================
        // PROPRIÉTAIRE
        // =====================================================

        private void btnLoadProp_Click(object sender, EventArgs e)
        {
            using (OracleConnection con = Connexion.GetConnection())
            {
                con.Open();

                OracleDataAdapter da =
                    new OracleDataAdapter("SELECT * FROM proprietaire", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                gridProp.DataSource = dt;
            }
        }

        private void btnAddProp_Click(object sender, EventArgs e)
        {
            if (ChampVide(txtNom, "Nom")) return;
            if (ChampVide(txtPrenom, "Prénom")) return;
            if (ChampVide(txtTel, "Téléphone")) return;
            if (ChampVide(txtEmail, "Email")) return;
            if (ChampVide(txtAdresse, "Adresse")) return;

            if (!EmailValide(txtEmail.Text))
            {
                MessageBox.Show("Email invalide !");
                return;
            }

            using (OracleConnection con = Connexion.GetConnection())
            {
                con.Open();

                string sql = @"INSERT INTO proprietaire
                (nom, prenom, telephone, email, adresse)
                VALUES (:n,:p,:t,:e,:a)";

                OracleCommand cmd = new OracleCommand(sql, con);

                cmd.Parameters.Add(":n", txtNom.Text);
                cmd.Parameters.Add(":p", txtPrenom.Text);
                cmd.Parameters.Add(":t", txtTel.Text);
                cmd.Parameters.Add(":e", txtEmail.Text);
                cmd.Parameters.Add(":a", txtAdresse.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Propriétaire ajouté !");
                btnLoadProp_Click(null, null);
            }
        }

        private void btnUpdateProp_Click(object sender, EventArgs e)
        {
            if (gridProp.CurrentRow == null)
            {
                MessageBox.Show("Sélectionnez un propriétaire.");
                return;
            }

            if (ChampVide(txtNom, "Nom")) return;
            if (ChampVide(txtPrenom, "Prénom")) return;
            if (ChampVide(txtTel, "Téléphone")) return;
            if (ChampVide(txtEmail, "Email")) return;
            if (ChampVide(txtAdresse, "Adresse")) return;

            int id = Convert.ToInt32(gridProp.CurrentRow.Cells["ID_PROP"].Value);

            using (OracleConnection con = Connexion.GetConnection())
            {
                con.Open();

                string sql = @"UPDATE proprietaire SET
                nom=:n,
                prenom=:p,
                telephone=:t,
                email=:e,
                adresse=:a
                WHERE id_prop=:id";

                OracleCommand cmd = new OracleCommand(sql, con);

                cmd.Parameters.Add(":n", txtNom.Text);
                cmd.Parameters.Add(":p", txtPrenom.Text);
                cmd.Parameters.Add(":t", txtTel.Text);
                cmd.Parameters.Add(":e", txtEmail.Text);
                cmd.Parameters.Add(":a", txtAdresse.Text);
                cmd.Parameters.Add(":id", id);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Propriétaire modifié !");
                btnLoadProp_Click(null, null);
            }
        }

        private void btnDeleteProp_Click(object sender, EventArgs e)
        {
            if (gridProp.CurrentRow == null)
            {
                MessageBox.Show("Sélectionnez un propriétaire.");
                return;
            }

            int id = Convert.ToInt32(gridProp.CurrentRow.Cells["ID_PROP"].Value);

            using (OracleConnection con = Connexion.GetConnection())
            {
                con.Open();

                OracleCommand cmd =
                    new OracleCommand("DELETE FROM proprietaire WHERE id_prop=:id", con);

                cmd.Parameters.Add(":id", id);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Propriétaire supprimé !");
                btnLoadProp_Click(null, null);
            }
        }

        // =====================================================
        // ANIMAL
        // =====================================================

        private void btnLoadAnimal_Click(object sender, EventArgs e)
        {
            using (OracleConnection con = Connexion.GetConnection())
            {
                con.Open();

                OracleDataAdapter da =
                    new OracleDataAdapter("SELECT * FROM animal", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                gridAnimal.DataSource = dt;
            }
        }

        private void btnAddAnimal_Click(object sender, EventArgs e)
        {
            if (ChampVide(txtNomAnimal, "Nom Animal")) return;
            if (ChampVide(txtEspece, "Espèce")) return;
            if (ChampVide(txtRace, "Race")) return;
            if (ChampVide(txtSexe, "Sexe")) return;
            if (ChampVide(txtPoids, "Poids")) return;
            if (ChampVide(txtIdProp, "ID Propriétaire")) return;

            if (!EstNombre(txtPoids.Text))
            {
                MessageBox.Show("Poids invalide !");
                return;
            }

            using (OracleConnection con = Connexion.GetConnection())
            {
                con.Open();

                string sql = @"INSERT INTO animal
                (nom, espece, race, sexe, date_naissance, poids, id_prop)
                VALUES (:n,:e,:r,:s,:d,:p,:idp)";

                OracleCommand cmd = new OracleCommand(sql, con);

                cmd.Parameters.Add(":n", txtNomAnimal.Text);
                cmd.Parameters.Add(":e", txtEspece.Text);
                cmd.Parameters.Add(":r", txtRace.Text);
                cmd.Parameters.Add(":s", txtSexe.Text);
                cmd.Parameters.Add(":d", dtNaissance.Value);
                cmd.Parameters.Add(":p", txtPoids.Text);
                cmd.Parameters.Add(":idp", txtIdProp.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Animal ajouté !");
                btnLoadAnimal_Click(null, null);
            }
        }

        private void btnDeleteAnimal_Click(object sender, EventArgs e)
        {
            if (gridAnimal.CurrentRow == null)
            {
                MessageBox.Show("Sélectionnez un animal.");
                return;
            }

            int id = Convert.ToInt32(gridAnimal.CurrentRow.Cells["ID_ANIMAL"].Value);

            using (OracleConnection con = Connexion.GetConnection())
            {
                con.Open();

                OracleCommand cmd =
                    new OracleCommand("DELETE FROM animal WHERE id_animal=:id", con);

                cmd.Parameters.Add(":id", id);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Animal supprimé !");
                btnLoadAnimal_Click(null, null);
            }
        }

        // =====================================================
        // RENDEZ-VOUS
        // =====================================================

        private void btnLoadRDV_Click(object sender, EventArgs e)
        {
            using (OracleConnection con = Connexion.GetConnection())
            {
                con.Open();

                OracleDataAdapter da =
                    new OracleDataAdapter("SELECT * FROM rendezvous", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                gridRDV.DataSource = dt;
            }
        }

        private void btnAddRDV_Click(object sender, EventArgs e)
        {
            if (ChampVide(txtHeure, "Heure")) return;
            if (ChampVide(txtMotif, "Motif")) return;
            if (ChampVide(txtIdAnimal, "ID Animal")) return;
            if (ChampVide(txtIdVet, "ID Vétérinaire")) return;

            using (OracleConnection con = Connexion.GetConnection())
            {
                con.Open();

                string sql = @"INSERT INTO rendezvous
                (date_rdv, heure, motif, statut, id_animal, id_vet)
                VALUES (:d,:h,:m,'PLANIFIE',:a,:v)";

                OracleCommand cmd = new OracleCommand(sql, con);

                cmd.Parameters.Add(":d", dtDate.Value);
                cmd.Parameters.Add(":h", txtHeure.Text);
                cmd.Parameters.Add(":m", txtMotif.Text);
                cmd.Parameters.Add(":a", txtIdAnimal.Text);
                cmd.Parameters.Add(":v", txtIdVet.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Rendez-vous ajouté !");
                btnLoadRDV_Click(null, null);
            }
        }

        private void btnDeleteRDV_Click(object sender, EventArgs e)
        {
            if (gridRDV.CurrentRow == null)
            {
                MessageBox.Show("Sélectionnez un rendez-vous.");
                return;
            }

            int id = Convert.ToInt32(gridRDV.CurrentRow.Cells["ID_RDV"].Value);

            using (OracleConnection con = Connexion.GetConnection())
            {
                con.Open();

                OracleCommand cmd =
                    new OracleCommand("DELETE FROM rendezvous WHERE id_rdv=:id", con);

                cmd.Parameters.Add(":id", id);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Rendez-vous supprimé !");
                btnLoadRDV_Click(null, null);
            }
        }

        // =====================================================
        // FACTURE
        // =====================================================

        private void btnLoadFacture_Click(object sender, EventArgs e)
        {
            using (OracleConnection con = Connexion.GetConnection())
            {
                con.Open();

                OracleDataAdapter da =
                    new OracleDataAdapter("SELECT * FROM facture", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                gridFacture.DataSource = dt;
            }
        }

        private void btnAddFacture_Click(object sender, EventArgs e)
        {
            if (ChampVide(txtMontant, "Montant")) return;
            if (ChampVide(txtIdPro, "ID Propriétaire")) return;

            if (!EstNombre(txtMontant.Text))
            {
                MessageBox.Show("Montant invalide !");
                return;
            }

            using (OracleConnection con = Connexion.GetConnection())
            {
                con.Open();

                string sql = @"INSERT INTO facture
                (date_facture, montant, statut, id_prop)
                VALUES (SYSDATE,:m,'NON PAYEE',:id)";

                OracleCommand cmd = new OracleCommand(sql, con);

                cmd.Parameters.Add(":m", txtMontant.Text);
                cmd.Parameters.Add(":id", txtIdPro.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Facture créée !");
                btnLoadFacture_Click(null, null);
            }
        }

        private void tabPage4_Click(object sender, EventArgs e)
        {

        }

        private void FormSecretaire_Load(object sender, EventArgs e)
        {

        }

        private void label31_Click(object sender, EventArgs e)
        {

        }

        private void label34_Click(object sender, EventArgs e)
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

        private void btnRechercheMulti_Click(object sender, EventArgs e)
        {
            using (OracleConnection con = Connexion.GetConnection())
            {
                con.Open();

                string sql = @"
        SELECT r.*
        FROM rendezvous r
        JOIN animal a ON r.id_animal = a.id_animal
        JOIN proprietaire p ON a.id_prop = p.id_prop
        WHERE p.nom LIKE :nom
        AND a.nom LIKE :animal
        AND TO_CHAR(r.date_rdv,'YYYY-MM-DD') LIKE :date";

                OracleCommand cmd = new OracleCommand(sql, con);

                cmd.Parameters.Add(":nom", "%" + txtNomProprietaire.Text + "%");
                cmd.Parameters.Add(":animal", "%" + txtNomAnimal.Text + "%");
                cmd.Parameters.Add(":date", "%" + txtDateRDV.Text + "%");

                OracleDataAdapter da = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gridRecherche.DataSource = dt;
            }
        }
    }
}


