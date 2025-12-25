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
    public partial class Form4 : Form
    {
        private string connString = "Host=localhost;Port=5432;Database=kval;Username=postgres;Password=1234";
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("SkyVoyage");
            comboBox1.Items.Add("Polaris Fly");
            comboBox1.Items.Add("Aurora Wings");
            comboBox1.Items.Add("SwiftAir");
            comboBox1.Items.Add("Horizon Connect");
            comboBox1.SelectedIndex = 0;
        }

        private int GetCompanyId(string name)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                string sql = $"SELECT id FROM company WHERE name = '{name}'";
                NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

        private void AddTrip(int cId, string fromCity, string toCity, DateTime fromDate, DateTime toDate, int cap)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                string idSql = "SELECT COALESCE(MAX(id), 0) + 1 FROM trips";
                NpgsqlCommand idCmd = new NpgsqlCommand(idSql, conn);
                int newId = Convert.ToInt32(idCmd.ExecuteScalar());

                string sql = $"INSERT INTO trips (id, company_id, city_from, city_to, data_from, data_to, capacity) " +
                            $"VALUES ({newId}, {cId}, '{fromCity}', '{toCity}', '{fromDate:yyyy-MM-dd HH:mm:ss}', '{toDate:yyyy-MM-dd HH:mm:ss}', {cap})";

                NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int cId = GetCompanyId(comboBox1.Text);
            if (cId == 0) return;

            string fromCity = textBox1.Text;
            string toCity = textBox2.Text;
            DateTime fromDate = dateTimePicker1.Value;
            DateTime toDate = dateTimePicker2.Value;

            int cap;
            if (!int.TryParse(textBox3.Text, out cap)) cap = 0;

            AddTrip(cId, fromCity, toCity, fromDate, toDate, cap);

            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
