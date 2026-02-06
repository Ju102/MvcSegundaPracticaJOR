using System.Data;
using Microsoft.Data.SqlClient;
using MvcSegundaPracticaJOR.Models;

namespace MvcSegundaPracticaJOR.Repositories
{
    public class RepositoryComics
    {
        private SqlConnection cn;
        private SqlCommand com;
        private DataTable tablaComics;

        public RepositoryComics()
        {
            string connectionString =
                @"Data Source=localhost\developer;Initial Catalog=COMICS;User ID=sa;Trust Server Certificate=True";
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;

            string sql = "select * from COMICS";
            SqlDataAdapter adapter = new SqlDataAdapter(sql, this.cn);
            this.tablaComics = new DataTable();
            adapter.Fill(tablaComics);
        }

        public List<Comic> GetListaComics()
        {
            var consulta = from datos in this.tablaComics.AsEnumerable() select datos;

            List<Comic> comics = new List<Comic>();

            foreach (var row in consulta)
            {
                Comic comic = new Comic()
                {
                    IdComic = row.Field<int>("IDCOMIC"),
                    Nombre = row.Field<string>("NOMBRE"),
                    Descripcion = row.Field<string>("DESCRIPCION"),
                    ImagenUrl = row.Field<string>("IMAGEN"),
                };

                comics.Add(comic);
            }

            return comics;
        }

        public Comic GetComicById(int idComic)
        {
            var consulta =
                from datos in this.tablaComics.AsEnumerable()
                where datos.Field<int>("IDCOMIC") == idComic
                select datos;

            var row = consulta.First();

            Comic comic = new Comic()
            {
                IdComic = row.Field<int>("IDCOMIC"),
                Nombre = row.Field<string>("NOMBRE"),
                Descripcion = row.Field<string>("DESCRIPCION"),
                ImagenUrl = row.Field<string>("IMAGEN"),
            };

            return comic;
        }

        public async Task CreateComic(string nombre, string descripcion, string imagen)
        {
            var consulta = from datos in this.tablaComics.AsEnumerable() select datos;

            int maxId = consulta.Max(c => c.Field<int>("IDCOMIC"));

            string sql = "insert into COMICS values(@id, @nombre, @imagen, @descripcion)";

            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;

            this.com.Parameters.AddWithValue("@id", maxId + 1);
            this.com.Parameters.AddWithValue("@nombre", nombre);
            this.com.Parameters.AddWithValue("@imagen", imagen);
            this.com.Parameters.AddWithValue("@descripcion", descripcion);

            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();

            this.com.Parameters.Clear();
        }
    }
}
