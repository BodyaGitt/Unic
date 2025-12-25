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
    public partial class Form1 : Form
    {
        private Dictionary<string, (string password, UserRole role)> users = new Dictionary<string, (string, UserRole)>
        {
            { "admin", ("admin123", UserRole.Admin) },
            { "client", ("client123", UserRole.Client) }
        };
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text;

            if (users.ContainsKey(username))
            {
                var userData = users[username];

                if (userData.password == password)
                {
                    UserSession.Username = username;
                    UserSession.Role = userData.role;

                    new Form2().ShowDialog();
                }
            }
        }
    }
    public enum UserRole
    {
        Admin,
        Client
    }

    public static class UserSession
    {
        public static UserRole Role { get; set; }
        public static string Username { get; set; }
    }
}
