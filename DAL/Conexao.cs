using System.Data.SqlClient;

namespace AtividadePraticaFinal.DAL
{
    public class Conexao
    {
        private string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=PlataformaCursos;Trusted_Connection=True;";

        public SqlConnection ObterConexao()
        {
            return new SqlConnection(connectionString);
        }
    }
}