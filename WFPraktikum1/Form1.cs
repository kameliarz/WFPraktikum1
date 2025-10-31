using dotenv.net;
using Npgsql;

namespace WFPraktikum1
{
    public partial class Form1 : Form {
        List<User> users = new List<User>();
        public Form1() {
            InitializeComponent();
            //var env = DotEnv.Read();
            //dbText.Text = Environment.GetEnvironmentVariable("CONNECTION_STRING");
        }

        private void BtnRegister_Click(object sender, EventArgs e) {
            string username = TBUsername.Text;
            string password = TBPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password)) {
                MessageBox.Show("Username atau password harus diisi!", "Tidak Valid!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            try {
                Database db = new Database();
                var regis = db.Register(username, password);

                if (regis == 1) {
                    MessageBox.Show("Selamat anda berhasil membuat akun!");
                    TBUsername.Clear();
                    TBPassword.Clear();

                    HalLogin hallogin = new HalLogin(users);
                    Form1 form1 = new Form1();
                    this.Hide();
                    hallogin.Show();
                }
                else {
                    MessageBox.Show("Gagal membuat akun");
                }
            }
            catch (Exception err) {
                MessageBox.Show($"{err}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //users.Add(new User { Username = username, Password = password });

            //ActiveForm.Hide();
            //foreach (User user in users) { 
            //    label4.Text = user.Username;
            //}
        }
    }
}

public class User {
    public string Username { get; set; }
    public string Password { get; set; }
}

public class Database {
    NpgsqlConnection conn;

    public Database() {
        DotEnv.Read();
        string env = "Host=localhost;Port=5432;Database=PBO1;Username=postgres;Password=lia241105";
        conn = new NpgsqlConnection(env);
        conn.Open();
    }

    public int Register(string username, string password) {
        string query = "INSERT INTO users(username, password) VALUES (@username, @password)";
        NpgsqlCommand cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@username", username);
        cmd.Parameters.AddWithValue("@password", password);
        var register = cmd.ExecuteNonQuery();

        return register;
    }
}