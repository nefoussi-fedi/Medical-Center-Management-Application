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
    public partial class FormVeterinaire : Form
    {
        public FormVeterinaire()
        {
            InitializeComponent();
        }

        private void FormVeterinaire_Load(object sender, EventArgs e)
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
            int n;
            return int.TryParse(valeur, out n);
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

        // =====================================================
        // CONSULTATION
        // =====================================================

        private void btnAddConsult_Click(object sender, EventArgs e)
        {
            if (ChampVide(txtDiag, "Diagnostic")) return;
            if (ChampVide(txtTraitement, "Traitement")) return;
            if (ChampVide(txtRemarques, "Remarques")) return;
            if (ChampVide(txtIdAnimal, "ID Animal")) return;

            if (!EstNombre(txtIdAnimal.Text))
            {
                MessageBox.Show("ID Animal invalide !");
                return;
            }

            using (OracleConnection con = Connexion.GetConnection())
            {
                con.Open();

                string sql = @"INSERT INTO consultation
                (date_cons, diagnostic, traitement, remarques, id_animal)
                VALUES (SYSDATE,:d,:t,:r,:a)";

                OracleCommand cmd = new OracleCommand(sql, con);

                cmd.Parameters.Add(":d", txtDiag.Text);
                cmd.Parameters.Add(":t", txtTraitement.Text);
                cmd.Parameters.Add(":r", txtRemarques.Text);
                cmd.Parameters.Add(":a", txtIdAnimal.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Consultation enregistrée !");
            }
        }

        // =====================================================
        // VACCINATION
        // =====================================================

        private void btnAddVaccin_Click(object sender, EventArgs e)
        {
            if (ChampVide(txtVaccin, "Nom Vaccin")) return;
            if (ChampVide(txtIdAnima, "ID Animal")) return;

            if (!EstNombre(txtIdAnima.Text))
            {
                MessageBox.Show("ID Animal invalide !");
                return;
            }

            using (OracleConnection con = Connexion.GetConnection())
            {
                con.Open();

                string sql = @"INSERT INTO vaccination
                (nom_vaccin, date_vaccin, date_rappel, id_animal)
                VALUES (:n,:d,:r,:a)";

                OracleCommand cmd = new OracleCommand(sql, con);

                cmd.Parameters.Add(":n", txtVaccin.Text);
                cmd.Parameters.Add(":d", dtVaccin.Value);
                cmd.Parameters.Add(":r", dtRappel.Value);
                cmd.Parameters.Add(":a", txtIdAnima.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Vaccin ajouté !");
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "Voulez-vous vraiment vous déconnecter ?",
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

        private void btnLoadMed_Click(object sender, EventArgs e)
        {
            using (OracleConnection con = Connexion.GetConnection())
            {
                con.Open();

                OracleDataAdapter da = new OracleDataAdapter(
                    "SELECT * FROM medicament", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                gridMed.DataSource = dt;
            }
        }

        private void btnUtiliserMed_Click(object sender, EventArgs e)
        {
            if (ChampVide(txtIdMed, "ID Médicament")) return;
            if (ChampVide(txtQuantiteUtilisee, "Quantité")) return;

            if (!EstNombre(txtQuantiteUtilisee.Text))
            {
                MessageBox.Show("Quantité invalide !");
                return;
            }

            using (OracleConnection con = Connexion.GetConnection())
            {
                con.Open();

                string sql = @"UPDATE medicament 
                       SET stock = stock - :qte 
                       WHERE id_med = :id";

                OracleCommand cmd = new OracleCommand(sql, con);

                cmd.Parameters.Add(":qte", txtQuantiteUtilisee.Text);
                cmd.Parameters.Add(":id", txtIdMed.Text);

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                    MessageBox.Show("Stock mis à jour !");
                else
                    MessageBox.Show("Médicament introuvable !");
            }
        }
    }
}
 