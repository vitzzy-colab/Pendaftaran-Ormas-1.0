using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;

namespace projek_lks2
{
    public partial class Form1 : Form
    {
        string connStr = ConfigurationManager.ConnectionStrings["ssms"].ConnectionString;
        public Form1()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadKecamatan();
        }

        private void admin_Click(object sender, EventArgs e)
        {

        }

        private void login_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Ambil level user sesuai username & password
                string query = "SELECT id_user, level FROM [user] WHERE username=@username AND password=@password";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@username", Username.Text);
                cmd.Parameters.AddWithValue("@password", password.Text);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    // Ambil id_user dan level dari hasil query
                    int userId = Convert.ToInt32(dr["id_user"]);
                    string userLevel = dr["level"].ToString();

                    // Simpan ke global session
                    GlobalSession.UserId = userId;
                    GlobalSession.Level = userLevel;
                    GlobalSession.Username = Username.Text;

                    MessageBox.Show($"Login Successful! Login sebagai {userLevel} (ID: {userId})");

                    // Contoh pemakaian level
                    if (userLevel == "Ormas")
                    {
                        panel_user_ormas.Visible = true;
                        panel1.Visible = false;
                    }
                    else if (userLevel == "Admin")
                    {
                        panel1.Visible = false;
                    }
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password");
                }
            }
        }

        public static class GlobalSession
        {
            public static int UserId { get; set; }
            public static string Username { get; set; }
            public static string Level { get; set; }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {
            panel_login.Visible = false;
            panel_register.Visible = true;
            panel_register.Refresh();
        }

        private void register_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "INSERT INTO [user] (username, password, nama_lengkap, email, no_hp, level, status) VALUES (@username, @password, @nama_lengkap, @email, @no_hp, @level, @status)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", username_register.Text);
                cmd.Parameters.AddWithValue("@nama_lengkap", nama_lengkap_register.Text);
                cmd.Parameters.AddWithValue("@email", email_register.Text);
                cmd.Parameters.AddWithValue("@no_hp", no_hp_register.Text);
                cmd.Parameters.AddWithValue("@level", "Ormas");
                cmd.Parameters.AddWithValue("@status", "Aktif");
                cmd.Parameters.AddWithValue("@password", password_register.Text);
                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    MessageBox.Show("Registration Successful!");
                    panel_register.Visible = false;
                    panel_login.Visible = true;
                }
                else
                {
                    MessageBox.Show("Registration Failed.");
                }
            }
        }

        private void Login_menu_Click(object sender, EventArgs e)
        {
            panel_login.Visible = true;
            panel_register.Visible = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void daftar_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "INSERT INTO ormas (id_user, nama_ormas, status_legalitas, alamat_kesekretariatan, id_kecamatan, id_kelurahan, nama_ketua, no_hp_ketua, surat_permohonan, status) VALUES (@id_user, @nama_ormas, @status_legalitas, @alamat_kesekretariatan, @id_kecamatan, @id_kelurahan, @nama_ketua, @no_hp_ketua, @surat_permohonan, @status)";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@id_user", GlobalSession.UserId);
                cmd.Parameters.AddWithValue("@nama_ormas", nama_ormas.Text);
                cmd.Parameters.AddWithValue("@status_legalitas", status_legalitas.Text);
                cmd.Parameters.AddWithValue("@alamat_kesekretariatan", alamat_kesekretariatan.Text);
                cmd.Parameters.AddWithValue("@id_kecamatan", kecamatan.SelectedValue);
                cmd.Parameters.AddWithValue("@id_kelurahan", kelurahan.SelectedValue);
                cmd.Parameters.AddWithValue("@nama_ketua", nama_ketua.Text);
                cmd.Parameters.AddWithValue("@no_hp_ketua", no_hp_ketua.Text);
                cmd.Parameters.AddWithValue("@surat_permohonan", surat_permohonan.Text);
                cmd.Parameters.AddWithValue("@status", "Daftar");

                SqlDataReader rd = cmd.ExecuteReader();

            }
        }

        private void kecamatan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (kecamatan.SelectedValue != null)
            {
                int idKecamatan = Convert.ToInt32(kecamatan.SelectedValue);
                LoadKelurahan(idKecamatan);
            }
        }

        private void LoadKecamatan()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT id_kecamatan, nama_kecamatan FROM kecamatan";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                kecamatan.DataSource = dt;
                kecamatan.DisplayMember = "nama_kecamatan";
                kecamatan.ValueMember = "id_kecamatan";
            }
        }

        private void LoadKelurahan(int idKecamatan)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT id_kelurahan, nama_kelurahan FROM kelurahan WHERE id_kecamatan=@id";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@id", idKecamatan);

                DataTable dt = new DataTable();
                da.Fill(dt);

                kelurahan.DataSource = dt;
                kelurahan.DisplayMember = "nama_kelurahan";
                kelurahan.ValueMember = "id_kelurahan";
            }
        }

        private void chk_status_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT status FROM ormas WHERE id_user = @id";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@id", GlobalSession.UserId);

                if (da.Fill(new DataTable()) > 0)
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    string status = dt.Rows[0]["status"].ToString();
                    MessageBox.Show($"Status Anda: {status}");
                }
                else
                {
                    MessageBox.Show("Data ormas tidak ditemukan.");
                }
            }
        }
    }
}
