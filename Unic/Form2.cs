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

namespace Unic
{
    public partial class Form2 : Form
    {
        private string connString = "Host=localhost;Port=5432;Database=kval;Username=postgres;Password=1234";
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            button1.Visible = UserSession.Role == UserRole.Admin;
            button2.Visible = UserSession.Role == UserRole.Admin;
            LoadData();
        }
        private void LoadData()
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                string sql = "SELECT * FROM trips ORDER BY id";
                NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new Form4().ShowDialog();
            LoadData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new Form3().ShowDialog();
        }
    }
}
