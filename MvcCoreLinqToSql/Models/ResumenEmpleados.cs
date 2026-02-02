namespace MvcCoreLinqToSql.Models
{
    public class ResumenEmpleados
    {
        public int Personas { get; set; }
        public int MaximoSalario { get; set; }
        public double MediaSalarial { get; set; }//SABEMOS QUE LA MEDIA SERÁ DECIMAL,LO PONEMOS DOUBLE

        public List<Empleado> Empleados { get; set; }

        public ResumenEmpleados()//declaramos
        {
            this.Empleados = new List<Empleado>();
        }

    }
}
