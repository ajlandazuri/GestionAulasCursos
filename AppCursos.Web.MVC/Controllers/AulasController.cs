using AppAula.ConsumeAPI;
using AppAula.Entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace AppAula.MVC.Controllers
{
    public class CursosController : Controller
    {
        private readonly string _urlApi;

        public CursosController(IConfiguration configuration)
        {
            _urlApi = configuration.GetValue<string>("ApiUrlBase") + "/Cursos";
        }

        // GET: CursosController
        public ActionResult Index()
        {
            var data = Crud<Cursos>.Read(_urlApi);
            return View(data);
        }

        // GET: CursosController/Details/5
        public ActionResult Details(int id)
        {
            var data = Crud<Cursos>.Read_ById(_urlApi, id);
            return View(data);
        }

        // GET: CursosController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CursosController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Cursos data)
        {
            try
            {
                var newData = Crud<Cursos>.Create(_urlApi, data);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(data);
            }
        }

        // GET: CursosController/Edit/5
        public ActionResult Edit(int id)
        {
            var data = Crud<Cursos>.Read_ById(_urlApi, id);
            return View(data);
        }

        // POST: CursosController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Cursos data)
        {
            try
            {
                Crud<Cursos>.Update(_urlApi, id, data);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(data);
            }
        }

        // GET: CursosController/Delete/5
        public ActionResult Delete(int id)
        {
            var data = Crud<Cursos>.Read_ById(_urlApi, id);
            return View(data);
        }

        // POST: CursosController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Cursos data)
        {
            try
            {
                Crud<Cursos>.Delete(_urlApi, id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(data);
            }
        }
    }
}
