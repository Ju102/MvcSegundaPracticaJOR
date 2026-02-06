using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MvcSegundaPracticaJOR.Models;
using MvcSegundaPracticaJOR.Repositories;

namespace MvcSegundaPracticaJOR.Controllers
{
    public class HomeController : Controller
    {
        private RepositoryComics repo;

        public HomeController()
        {
            this.repo = new RepositoryComics();
        }

        public IActionResult Index()
        {
            List<Comic> comics = this.repo.GetListaComics();
            return View(comics);
        }

        public IActionResult Details(int idcomic)
        {
            Comic comic = this.repo.GetComicById(idcomic);
            return View(comic);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(string nombre, string descripcion, string imagen)
        {
            await this.repo.CreateComic(nombre, descripcion, imagen);
            return RedirectToAction("Index");
        }
    }
}
