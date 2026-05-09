using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySqlConnector;

namespace Projeto
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        const string DADOS_CONEXAO =
        "Server=localhost;user=root;password=;database=projeto_banco_csharp";

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            string campoNome = txtNome.Text;
            string campoServico = cbServico.Text;
            string campoData = dtpData.Text;

            DateTime dataConverida = DateTime.Parse(campoData);

            int controleLinhasAfetadas = 0;

           // MessageBox.Show(
               //$"nome: {campoNome}\n" +
               // $"serviço: {campoServico}\n" +
               //$"data: {campoData}\n" +
               //$"data Convertida: {dataConverida}");

            string dadosConexao = 
                "server=localhost;user=root;password=;database=projeto_banco_csharp";
            using (MySqlConnection conn = new MySqlConnection(DADOS_CONEXAO) )
            {// utilizo das informações
                conn.Open();
                string scriptInsert = "INSERT INTO tb_cadastro (nome, serviço, data serviço) + " +
                                                          "VALUE (@nome, @serviço, @data_servico)";

                using (MySqlCommand comando = new MySqlCommand(scriptInsert,conn))
                {
                    comando.Parameters.AddWithValue("@nome", campoNome);
                    comando.Parameters.AddWithValue("@servico", campoServico);
                    comando.Parameters.AddWithValue("@data_servico", dataConverida);

                    controleLinhasAfetadas = comando.ExecuteNonQuery();
                }
                conn.Close();
            }//MysqlConnection

            if (controleLinhasAfetadas > 0)
            {
                MessageBox.Show("Dados salvo com sucesso!");
            } else
            {
                MessageBox.Show("Ops. Algo deu errado!!!");
            }

        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            string idConsulta = txtId.Text;

            using (MySqlConnection conn = new MySqlConnection(DADOS_CONEXAO))
            {

                conn.Open();
                string scriptConsultaIndividual = "SELECT * FROM tb_cadastro WHERE id = 1";

                using (MySqlCommand comando = new MySqlCommand(scriptConsultaIndividual, conn))
                {
                    comando.Parameters.AddWithValue("@id", idConsulta);

                    var dadosResultado = comando.ExecuteReader();

                    while (dadosResultado.Read())
                    {
                        lbIdResultado.Text = dadosResultado["id"].ToString();
                        lbNomeResultado.Text = dadosResultado["nome"].ToString();
                        lbServicoResultado.Text = dadosResultado["servico"].ToString();
                        lbDataResultado.Text = dadosResultado["data_servico"].ToString();
                    }
                }
            }
        }


        private void btnConsultarLista_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(DADOS_CONEXAO))
            {
                conn.Open();

                string campoServico = cbServico.Text;
                string scriptConsulta = "";
                if (campoServico != "")
                {
                    scriptConsulta = "SELECT * FROM tb_cadastro WHRE servico = @servico";
                } else
                {
                    scriptConsulta = "SELECT * FROM tb_cadastro";
                }
                //string scripConsulta = "SELECT * FROM tb_cadastro";

                using (MySqlCommand comando = new MySqlCommand(scriptConsulta, conn))
                {
                    if (campoServico != "")
                    {
                        comando.Parameters.AddWithValue("@servico", campoServico);
                    }

                    MySqlDataAdapter resultadoConsultaMysql = new MySqlDataAdapter(comando);
                    DataTable dt = new DataTable(); 
                    resultadoConsultaMysql.Fill(dt);
                    dgvListarTudo.DataSource = dt;


                }

                conn.Close();

            }
        }
    }
}
