using dotenv.net;
using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WFPraktikum1 {
    public partial class HalLogin : Form {
        List<User> users;
        public HalLogin(List<User> users) {
            InitializeComponent(); 
            this.users = users;
        }

        private void BtnLogin_Click(object sender, EventArgs e) {
            string username = TBUsername.Text;
            string password = TBPassword.Text;
            bool status = false;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password)) {
                MessageBox.Show("Username atau password harus diisi!", "Tidak Valid!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            try {
                DatabaseLogin db = new DatabaseLogin();
                var exist = db.Register(username, password);

                if (exist) {
                    MessageBox.Show("Selamat anda berhasil login!");
                    TBUsername.Clear();
                    TBPassword.Clear();

                    HalLogin hallogin = new HalLogin(users);
                    Form1 form1 = new Form1();
                    this.Hide();
                    hallogin.Show();
                }
                else {
                    MessageBox.Show("Hayya anda gagal login...");
                }
            }
            catch (Exception err) {
                MessageBox.Show($"{err}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //foreach (User user in users) {
            //    if ((user.Username == username) && (user.Password == password)) {
            //        status = true;
            //        break;
            //    }
            //}
            //if (status) {
            //    MessageBox.Show("Selamat anda berhasil login dan selesaiii");
            //}
        }
    }
    public class DatabaseLogin {
        NpgsqlConnection conn;

        public DatabaseLogin() {
            DotEnv.Read();
            string env = "Host=localhost;Port=5432;Database=PBO1;Username=postgres;Password=lia241105";
            conn = new NpgsqlConnection(env);
            conn.Open();
        }

        public bool Register(string username, string password) {
            string query = "SELECT * FROM users WHERE username=@username AND password=@password";
            NpgsqlCommand cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@password", password);
            var reader = cmd.ExecuteReader();
            var exist = reader.Read();
            reader.Close();
            cmd.Dispose();

            return exist;
        }
    }
}
