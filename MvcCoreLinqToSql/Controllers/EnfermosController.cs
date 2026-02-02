using Microsoft.AspNetCore.Mvc;
using MvcCoreLinqToSql.Models;
using MvcCoreLinqToSql.Repositories;

namespace MvcCoreLinqToSql.Controllers
{
    public class EnfermosController : Controller
    {
        private RepositoryEnfermos repo;

        public EnfermosController()
        {
            this.repo = new RepositoryEnfermos();
        }
        public IActionResult Index()
        {
            List<Enfermos> enfermos = this.repo.GetEnfermos();
            return View(enfermos);
        }

        public IActionResult DetailsEnfermo(string inscripcion)
        {
            Enfermos enfermo = this.repo.FindEnfermo(inscripcion);
            return View(enfermo);
        }

        public async Task<IActionResult> DeleteEnfermo(string inscripcion)
        {
            await this.repo.DeleteEnfermo(inscripcion);
            return RedirectToAction("Index");//lo mandamos para que actualice
        }

    }
}
