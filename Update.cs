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
    public partial class Update : Form
    {
        public Update()
        {
            InitializeComponent();
        }

        private void btn_select_Click(object sender, EventArgs e)
        {
            string conexao = "Server=localhost; Database=db_usuarios;Uid=root;Pwd=root;";
            string query = "Select * From tb_usuarios";
            using (MySqlConnection conn = new MySqlConnection(conexao))
            {
                try
                {
                    conn.Open();
                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro: " + ex.Message);
                }
            }
        }

        private void btn_atualizar_Click(object sender, EventArgs e)
        {
            string conexao = "Server=localhost; Database=db_usuarios;Uid=root;Pwd=root;";
            string query = "UPDATE tb_usuarios SET nome = @nome, email = @email WHERE id = @id";
            using (MySqlConnection conn = new MySqlConnection(conexao))
                try
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", txt_id.Text);
                    cmd.Parameters.AddWithValue("@nome", txt_nome.Text);
                    cmd.Parameters.AddWithValue("@email", txt_email.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Usuário atualizado com sucesso!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro: " + ex.Message);
                }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txt_id.Enabled = true;
            txt_email.Enabled = true;
            txt_nome.Enabled = true;
            lbl_nome.Enabled = true;
            lbl_email.Enabled = true;
            lbl_id.Enabled = true;
            btn_atualizar.Enabled = true;
        }

        private void btn_voltar_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            this.Hide();
            home.ShowDialog();
        }
    }
}
