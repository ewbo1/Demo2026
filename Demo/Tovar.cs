using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;


namespace Demo
{
    public partial class Tovar : Form
    {
        public Tovar()
        {
            InitializeComponent();
            
        }
        static string connectonString = @"Data Source=DESKTOP-SQAR689;Initial Catalog=demoDB;Integrated Security=True;Trust Server Certificate=True";
        SqlConnection myConnection = new SqlConnection(connectonString);
        

        private void buttonLogOut_Click(object sender, EventArgs e)
        {
            Autorization auth = new Autorization();
            auth.Show();
            this.Hide();
        }

        private void Tovar_Load(object sender, EventArgs e)
        {
            labelUser.Text = "Пользователь: " + LoginClass.UserName;
            ApplyPoileUi();
        }
        private void ApplyPoileUi()
        {
            bool allowed = LoginClass.Role == LoginClass.UserRole.Admin || LoginClass.Role == LoginClass.UserRole.Manager;
            pTools.Visible = allowed;
        }
    }
}
