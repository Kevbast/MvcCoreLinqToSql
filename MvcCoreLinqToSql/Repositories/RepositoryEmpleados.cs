using Microsoft.Data.SqlClient;
using MvcCoreLinqToSql.Models;
using System.Data;
using System.Security.Cryptography;

namespace MvcCoreLinqToSql.Repositories
{
    public class RepositoryEmpleados
    {

        private DataTable tablaEmpleados;

        public RepositoryEmpleados()
        {
            string connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=Hospital;Persist Security Info=True;User ID=SA;Encrypt=True;Trust Server Certificate=True";
            string sql = "select * from EMP";
            
            //CREAMOS EL ADAPTADOR PUENTE ENTRE SQL SERVER Y LINQ
            SqlDataAdapter ad = new SqlDataAdapter(sql,connectionString);
            this.tablaEmpleados = new DataTable();
            //TRAEMOS LOS DATOS PARA LINQ
            ad.Fill(this.tablaEmpleados);
        }

        //METODO PARA RECUPERAR TODOS LOS EMPLEADOS
        public List<Empleado> GetEmpleados()
        {
            //LOS GENERICOS SE ALMACENAN EN CONSULTAS
            var consulta = from datos in this.tablaEmpleados.AsEnumerable()
                           select datos;//seleccionamos todos los datos
            //AHORA MISMO TENEMOS DENTRO DE CONSULTA LA INFORMACION DE LLOS EMPLEADOS LOS DATOS VIENEN EN FORMATO TABLA,CADA ELEMENTO
            //DE UNA TABLA ES UNA FILA(DataRow)
            //DEBE,OS RECORRER LAS FILAS,EXTRAERLAS Y CONVERTIRLAS A NUESTRO MODEL Empleado
            List<Empleado> empleados = new List<Empleado>();
            //RECORREMOS CADA FILA DE LAS CONSULTAS
            foreach (var row in consulta)
            {
                //PARA EXTRAER DATOS DE UN DataRow
                //DataRow.Field<tipodato>("COLUMNA")
                Empleado emp = new Empleado();
                emp.IdEmpleado = row.Field<int>("EMP_NO");
                emp.Apellido = row.Field<string>("APELLIDO");
                emp.Oficio = row.Field<string>("OFICIO");
                emp.Salario = row.Field<int>("SALARIO");
                emp.IdDepartamento = row.Field<int>("DEPT_NO");
                empleados.Add(emp);
            }

            return empleados;

        }

        public Empleado FindEmpleado(int idEmpleado)
        {
            //FILTRAMOS NUESTRA CONSULTA
            var consulta = from datos in this.tablaEmpleados.AsEnumerable()
                           where datos.Field<int>("EMP_NO") == idEmpleado
                           select datos;
            //DEVUELVE SOLA UNA FILA,PERO LINQ SIEMPRE DEVUELVE UN CONJUNTO
            //DENTRO DE ESTE CONJUTO TENEMOS MÉTODOS LAMBDA PARA HACER COSITAS QUE YA IREMOS VIENDO
            //POR EJEMPLO PODRIAMOS CONTAR,PODRIAMOS SABER EL MAXIMO O RECUPERAR EL PRIMER ELEMENTO DEL CONJUNTO
            var row = consulta.First();
            Empleado empleado = new Empleado();
            empleado.IdEmpleado = row.Field<int>("EMP_NO");
            empleado.Apellido = row.Field<string>("APELLIDO");
            empleado.Oficio = row.Field<string>("OFICIO");
            empleado.Salario = row.Field<int>("SALARIO");
            empleado.IdDepartamento = row.Field<int>("DEPT_NO");

            return empleado;
        }

        public List<Empleado> GetEmpleadosOficioSalario(string oficio,int salario)
        {
            var consulta = from datos in this.tablaEmpleados.AsEnumerable()
                           where datos.Field<string>("OFICIO") == oficio && datos.Field<int>("SALARIO") >= salario
                           select datos;
            //comprobamos si la consuta devuelve algo
            if (consulta.Count() == 0)
            {
                //siempre devolvemos null
                return null;
            }
            else
            {
            //Extraemos los datos
                List<Empleado> empleados = new List<Empleado>();
                foreach (var row in consulta)
                {
                    Empleado emp = new Empleado
                    { //otra forma de añadirlos
                        IdEmpleado = row.Field<int>("EMP_NO"),
                        Apellido = row.Field<string>("APELLIDO"),
                        Oficio = row.Field<string>("OFICIO"),
                        Salario = row.Field<int>("SALARIO"),
                        IdDepartamento = row.Field<int>("DEPT_NO"),

                    };
                    empleados.Add(emp);

                }//fin foreach

                return empleados;
            }
                

        }//final getEmpleados

        public ResumenEmpleados GetEmpleadosOficio(string oficio)//DEVOLVEMOS UN RESUMEN DE LOS EMPLEADOS
        {
            //Consulta 
            var consulta = from datos in this.tablaEmpleados.AsEnumerable()
                           where datos.Field<string>("OFICIO") == oficio
                           select datos;
            


            if (consulta.Count() == 0)
            {
                //HAREMOS QUE DEVUELVA DATOS NEUTROS
                //Creamos nuestro resumen empleados
                ResumenEmpleados model = new ResumenEmpleados();
                model.Personas = 0;
                model.MaximoSalario = 0;
                model.MediaSalarial = 0;
                model.Empleados = null;//los empleados de la consulta
                return model;
            }
            else
            {
                //QUIERO ORDENAR LAS PERSONAS POR SU SALARIO

                //Filtramos por filas,puesto q es lo que nos da la consulta
                consulta.OrderBy(p => p.Field<int>("SALARIO"));
                int personas = consulta.Count();
                int maximo = consulta.Max(x=>x.Field<int>("SALARIO"));//SE LO TENEMOS QUE INDICAR CON LAMBDA
                double media = consulta.Average(x => x.Field<int>("SALARIO"));
                //cogemos una coleecion de empleado
                List<Empleado> empleados = new List<Empleado>();

                foreach (var row in consulta)
                {
                    Empleado emp = new Empleado { 
                    IdEmpleado=row.Field<int>("EMP_NO"),
                    Apellido=row.Field<string>("APELLIDO"),
                    Oficio=row.Field<string>("OFICIO"),
                    Salario=row.Field<int>("SALARIO"),
                    IdDepartamento=row.Field<int>("DEPT_NO"),
                    };
                    empleados.Add(emp);
                }
                //Creamos nuestro resumen empleados
                ResumenEmpleados model = new ResumenEmpleados();
                model.Personas = personas;
                model.MaximoSalario = maximo;
                model.MediaSalarial = media;
                model.Empleados = empleados;//los empleados de la consulta
                return model;

            }

        }

        public List<string> GetOficios()
        {
            var consulta = (from datos in tablaEmpleados.AsEnumerable()
                           select datos.Field<string>("OFICIO")).Distinct();//se aplica en la consulta el filtro
            //AHORA MISMO YA TENEMOS LO QUE NECESITAMOS,UN CONJUNTO DE STRING
            //LA NORMA SUELE SER DEVOLVER LA COLECCIÓN GENERICA List<t>
            return consulta.ToList();
        }



    }
}
