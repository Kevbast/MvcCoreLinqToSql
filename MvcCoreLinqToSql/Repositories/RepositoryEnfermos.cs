using Microsoft.Data.SqlClient;
using MvcCoreLinqToSql.Models;
using System.Data;

namespace MvcCoreLinqToSql.Repositories
{
    public class RepositoryEnfermos
    {
        private SqlConnection cn;
        private SqlCommand com;
        private DataTable tablaEnfermos;

        public RepositoryEnfermos()
        {
            string connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=Hospital;Persist Security Info=True;User ID=SA;Encrypt=True;Trust Server Certificate=True";
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;

            string sql = "select * from ENFERMO";    
            //CREAMOS EL ADAPTADOR PUENTE ENTRE SQL SERVER Y LINQ
            SqlDataAdapter ad = new SqlDataAdapter(sql, this.cn);//es lo mismo que connectionstring aqui
            this.tablaEnfermos = new DataTable();
            ad.Fill(this.tablaEnfermos);

        }

        public List<Enfermos> GetEnfermos()
        {
            var consulta= from datos in this.tablaEnfermos.AsEnumerable()
                          select datos;
            List<Enfermos> enfermos = new List<Enfermos>();

            foreach (var row in consulta)
            {
                Enfermos enf = new Enfermos();
                enf.Inscripcion = row.Field<string>("INSCRIPCION");
                enf.Apellido = row.Field<string>("APELLIDO");
                enf.Direccion = row.Field<string>("DIRECCION");
                enf.FechaNacimiento = row.Field<DateTime>("FECHA_NAC");
                enf.Genero = row.Field<string>("S");
                enf.Nss = row.Field<string>("NSS");
                enfermos.Add(enf);//añadimos
            }
            return enfermos;

        }
        public Enfermos FindEnfermo(string inscripcion)
        {
            //FILTRAMOS NUESTRA CONSULTA
            var consulta = from datos in this.tablaEnfermos.AsEnumerable()
                           where datos.Field<string>("INSCRIPCION") == inscripcion
                           select datos;
            if (consulta.Count() == 0)
            {
                return null;
            }
            else
            {
                //DEVUELVE SOLA UNA FILA,PERO LINQ SIEMPRE DEVUELVE UN CONJUNTO
                //DENTRO DE ESTE CONJUTO TENEMOS MÉTODOS LAMBDA PARA HACER COSITAS QUE YA IREMOS VIENDO
                //POR EJEMPLO PODRIAMOS CONTAR,PODRIAMOS SABER EL MAXIMO O RECUPERAR EL PRIMER ELEMENTO DEL CONJUNTO
                var row = consulta.First();
                Enfermos enf = new Enfermos();
                enf.Inscripcion = row.Field<string>("INSCRIPCION");
                enf.Apellido = row.Field<string>("APELLIDO");
                enf.Direccion = row.Field<string>("DIRECCION");
                enf.FechaNacimiento = row.Field<DateTime>("FECHA_NAC");
                enf.Genero = row.Field<string>("S");
                enf.Nss = row.Field<string>("NSS");

                return enf;
            }
        }

        public async Task DeleteEnfermo(string inscripcion)
        {
            string sql = "DELETE from ENFERMO where INSCRIPCION=@inscripcion";
            this.com.Parameters.AddWithValue("@inscripcion", inscripcion);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;

            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            //LIMPIAMOS PARAMETROS SIEMPRE
            this.com.Parameters.Clear();
        }







    }
}
