using AppAula.ConsumeAPI;
using AppAula.Entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace AppCursos.WEB.MVC.Controllers
{
    public class EstudiantesController : Controller
    {
        private readonly string _urlApi;

        public EstudiantesController(IConfiguration configuration)
        {
            _urlApi = configuration.GetValue<string>("ApiUrlBase") + "/Estudiantes";
        }

        // GET: EstudiantesController
        public ActionResult Index()
        {
            var data = Crud<Estudiantes>.Read(_urlApi);
            return View(data);
        }

        // GET: EstudiantesController/Details/5
        public ActionResult Details(int id)
        {
            var data = Crud<Estudiantes>.Read_ById(_urlApi, id);
            return View(data);
        }

        // GET: EstudiantesController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: EstudiantesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Estudiantes data)
        {
            try
            {
                var newData = Crud<Estudiantes>.Create(_urlApi, data);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(data);
            }
        }

        // GET: EstudiantesController/Edit/5
        public ActionResult Edit(int id)
        {
            var data = Crud<Estudiantes>.Read_ById(_urlApi, id);
            return View(data);
        }

        // POST: EstudiantesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Estudiantes data)
        {
            try
            {
                Crud<Estudiantes>.Update(_urlApi, id, data);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(data);
            }
        }

        // GET: EstudiantesController/Delete/5
        public ActionResult Delete(int id)
        {
            var data = Crud<Estudiantes>.Read_ById(_urlApi, id);
            return View(data);
        }

        // POST: EstudiantesController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Estudiantes data)
        {
            try
            {
                Crud<Estudiantes>.Delete(_urlApi, id);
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
