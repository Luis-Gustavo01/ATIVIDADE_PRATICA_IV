using AtividadePraticaFinal.Models;
using System;
using System.Data.SqlClient;

namespace AtividadePraticaFinal.DAL
{
    public class CourseDAL
    {
        private Conexao conexao = new Conexao();

        public void Salvar(Course course)
        {
            string sql = @"
                INSERT INTO Course (Name, Price, CourseType)
                VALUES (@Name, @Price, @Type)";

            using (SqlConnection conn = conexao.ObterConexao())
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", course.name);

                    if (course is PaidCourse paidCourse)
                    {
                        cmd.Parameters.AddWithValue("@Price", paidCourse.price);
                        cmd.Parameters.AddWithValue("@Type", "Paid");
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Price", DBNull.Value);
                        cmd.Parameters.AddWithValue("@Type", "Free");
                    }

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}