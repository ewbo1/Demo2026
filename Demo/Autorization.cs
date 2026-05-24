using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Sql;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;


namespace Demo
{
    public partial class Autorization : Form
    {
        public Autorization()
        {
            InitializeComponent();
        }

        static string connectonString = @"Data Source=DESKTOP-SQAR689;Initial Catalog=demoDB;Integrated Security=True;Trust Server Certificate=True";
        SqlConnection myConnection = new SqlConnection(connectonString);
        Form tovar = new Tovar();

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string login = textBoxLogin.Text.Trim();
            string password = textBoxPassword.Text.Trim();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectonString))
                {
                    connection.Open();
                    string sql = @"select top 1 [Role] as Role, LTRIM(RTRIM(isnull([UserSurname],'')))+' '+ LTRIM(RTRIM(isnull([UserName],'')))+' '+ LTRIM(RTRIM(isnull([UserPatronymic],''))) as fio from [User$] where [Login] = @Login and [Password] = @Password";
                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@Login", login);
                        cmd.Parameters.AddWithValue("@Password", password);
                        using (var r = cmd.ExecuteReader())
                            if (r.Read())
                            {
                                string roleName = Convert.ToString(r["Role"]);
                                string fio = Convert.ToString(r["fio"]);
                                ///
                                LoginClass.UserName = string.IsNullOrWhiteSpace(fio) ? login : fio;
                                LoginClass.Role = ParseRole(roleName);
                                ///
                                MessageBox.Show("Успех");
                                tovar.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Неверный логин или пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения/запроса " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void buttonGuest_Click(object sender, EventArgs e)
        {
            tovar.Show();
            this.Hide();
        }

        private LoginClass.UserRole ParseRole(string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName)) return LoginClass.UserRole.Guest;
            roleName = roleName.Trim().ToLower();
            if (roleName.Contains("администратор")) return LoginClass.UserRole.Admin;
            if (roleName.Contains("менеджер")) return LoginClass.UserRole.Manager;
            if (roleName.Contains("авторизованный клиент")) return LoginClass.UserRole.Client;
            return LoginClass.UserRole.Guest;

        }
    }
}