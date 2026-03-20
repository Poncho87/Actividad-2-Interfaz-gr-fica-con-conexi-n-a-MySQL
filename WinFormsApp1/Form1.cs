using MySql.Data.MySqlClient;
using System.Data;
using System.Runtime.InteropServices.JavaScript;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string host = txtHost.Text;
            string user = txtUsuario.Text;
            string password = txtContraseña.Text;
            string puerto = txtPuerto.Text;
            string database = txtBaseDeDatos.Text;

            string connectionString = $"Server={host};Port={puerto};Database={database};Uid={user};Pwd={password};";

            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                try
                {
                    con.Open();

                    MySqlDataAdapter adapter = new MySqlDataAdapter("SELECT * FROM CatPersonal", con);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ha ocurrido un error: " + ex.Message);
                }
            }
        }

        private void txtHost_TextChanged(object sender, EventArgs e)
        {

        }

        private void txUsuario_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtContraseña_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtBaseDeDatos_TextChanged(object sender, EventArgs e)
        {

        }
    }
}