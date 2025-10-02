using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRUD
{
    public partial class selectId : Form
    {
        public selectId()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string conexao = "Server=localhost; Database=db_usuarios;Uid=root;Pwd=root;";
            string query = "Select nome, email From tb_usuarios WHERE id = @id";
            using (MySqlConnection conn = new MySqlConnection(conexao))
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    conn.Open();
                    cmd.Parameters.AddWithValue("@id", txt_id.Text);

                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string nome = reader["nome"].ToString();
                        string email = reader["email"].ToString();
                        txt_nome.Text = nome;
                        txt_email.Text = email;
                        MessageBox.Show("Dados Carregados!");
                    }
                    else
                    {
                        MessageBox.Show("Nenhum usuário com esse Id");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro: " + ex.Message);
                }
            }
        }

        private void btn_atualizar_Click(object sender, EventArgs e)
        {
            Update update = new Update();
            this.Hide();
            update.ShowDialog();
        }

        private void btn_voltar_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            this.Hide();
            home.ShowDialog();
        }
    }
}
