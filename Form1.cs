using CRUD;
using MySql.Data.MySqlClient;
using System.Data;

namespace ExemploBDUpdate
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void bnt_AtivarBusca_Click(object sender, EventArgs e)
        {
            lbl_Codigo.Enabled = true;
            txt_Codigo.Enabled = true;
            btn_Buscar.Enabled = true;


        }

        private void btn_MostrarDados_Click(object sender, EventArgs e)
        {
            string conexao = "Server=localhost;Database=db_usuarios;Uid=root;Pwd=root;";
            string query = "SELECT id, nome, email FROM tb_usuarios";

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
                //conn.Close();
            }
        }

        private void btn_Buscar_Click(object sender, EventArgs e)
        {


            // 1. Informações de conexão (iguais às que você já está usando)
            string conexao = "Server=localhost;Database=db_usuarios;Uid=root;Pwd=root;";

            // 2. Crie a query de DELETE
            // A cláusula WHERE é ESSENCIAL para garantir que apenas o registro com este ID será apagado.
            string query = "DELETE FROM tb_usuarios WHERE id = @id_usuario";

            using (MySqlConnection conn = new MySqlConnection(conexao))
            {
                try
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    // 3. Adicione o parâmetro do ID
                    cmd.Parameters.AddWithValue("@id_usuario", txt_Codigo.Text);

                    // 4. Executa o comando e armazena o número de linhas afetadas
                    int linhasAfetadas = cmd.ExecuteNonQuery();

                    // 5. Verifica o resultado
                    if (linhasAfetadas > 0)
                    {
                        MessageBox.Show("O usuário com ID " + txt_Codigo.Text + " foi excluído com sucesso!");
                    }
                    else
                    {
                        MessageBox.Show("Nenhum usuário encontrado com este ID para ser excluído.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao tentar deletar o registro: " + ex.Message);
                }
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            this.Hide();
            home.ShowDialog();
        }
    }
}
