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
    public partial class Form3 : Form
    {
        private string connString = "Host=localhost;Port=5432;Database=kval;Username=postgres;Password=1234";
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                string sql = "SELECT * FROM tickets ORDER BY id";
                NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string fName = textBox2.Text.Trim();
            string mName = textBox3.Text.Trim();
            string lName = textBox1.Text.Trim();

            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                string sql = "SELECT * FROM tickets WHERE 1=1";

                if (fName != "") sql += " AND first_name LIKE '%" + fName + "%'";
                if (mName != "") sql += " AND mid_name LIKE '%" + mName + "%'";
                if (lName != "") sql += " AND last_name LIKE '%" + lName + "%'";

                sql += " ORDER BY id";

                NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
