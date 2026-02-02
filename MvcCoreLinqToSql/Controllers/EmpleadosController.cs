using Microsoft.AspNetCore.Mvc;
using MvcCoreLinqToSql.Models;
using MvcCoreLinqToSql.Repositories;

namespace MvcCoreLinqToSql.Controllers
{
    public class EmpleadosController : Controller
    {
        private RepositoryEmpleados repo;

        public EmpleadosController()
        {
            this.repo = new RepositoryEmpleados();
        }


        public IActionResult Index()
        {
            List<Empleado> empleados = this.repo.GetEmpleados();
            return View(empleados);
        }

        public IActionResult DetailsEmpleado(int idEmpleado)
        {
            Empleado empleados = this.repo.FindEmpleado(idEmpleado);
            return View(empleados);
        }

        public IActionResult BuscadorEmpleados()
        {
            return View();
        }
        [HttpPost]
        public IActionResult BuscadorEmpleados(string oficio,int salario)
        {
            List<Empleado> empleados = this.repo.GetEmpleadosOficioSalario(oficio,salario);
            if (empleados == null)//controlamos lo que recibimos 
            {
                ViewData["MENSAJERROR"] = "No existen empleados con oficio: " + oficio + " y salario igual o mayor a " + salario;
                return View();
            }
            else
            {
                return View(empleados);
            }

        }

        public IActionResult DatosEmpleados()
        {
            List<string> oficios = this.repo.GetOficios();
            //cargamos con viewdata los oficios
            ViewData["OFICIOS"] = oficios;
            return View();
        }
        [HttpPost]
        public IActionResult DatosEmpleados(string oficio)
        {
            List<string> oficios = this.repo.GetOficios();
            //cargamos con viewdata los oficios
            ViewData["OFICIOS"] = oficios;

            ResumenEmpleados model = this.repo.GetEmpleadosOficio(oficio);

            return View(model);

        }




    }
}
