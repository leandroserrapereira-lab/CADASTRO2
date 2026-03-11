using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cadastroprofessor
{
    public partial class frnprincipal : Form
    {
        Conexao conexao = new Conexao();
        string sql;
        MySqlCommand comando;


        public frnprincipal()
        {
            InitializeComponent();
        }

        private void lbltelefone_Click(object sender, EventArgs e)
        {

        }

        private void btncadastrar_Click(object sender, EventArgs e)

        {  
            

            try
            {
                conexao.abriconexao();// aqui vamos abrir a  conexão  com  o banco de dados  através  do método Abrirconexão() da classe conexão.
                sql = "INSERT INTO professor (nome, dataNascimento, telefone) VALUES (@nome, @dataNascimento, @telefone)";
                comando = new MySqlCommand(sql, conexao.conexao);
                comando.Parameters.AddWithValue("@nome", textBox2.Text);
                comando.Parameters.AddWithValue("@dataNascimento", textnascimento.Text);
                comando.Parameters.AddWithValue("@telefone", texttelefone.Text);
                comando.ExecuteNonQuery();
                MessageBox.Show("professor  cadastrado com sucesso");
                limpacampo();
            }
            catch (Exception ex)
            {

                MessageBox.Show("professor não cadastrado.erro:" + ex.Message);
            }

            finally {
                conexao.fecharconexao();
            }

        }

        public void limpacampo()
        {
            textBox2.Clear();
            textnascimento.Clear();
            texttelefone.Clear();
        }

        private void bindingNavigator1_RefreshItems(object sender, EventArgs e)
        {

        }

        private void textnome_TextChanged(object sender, EventArgs e)
        {

        }

        private void texttelefone_TextChanged(object sender, EventArgs e)
        {

        }
    }
    }       
            
       
        
    