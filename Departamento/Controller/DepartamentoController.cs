using Microsoft.AspNetCore.Mvc;
using Departamento.Models;



namespace Departamento.Controllers
{
    public class DepartamentoController : Controller
    {
        private static List<DepartamentoModel> _departamentos = new List<DepartamentoModel>();

        public IActionResult Index()
        {
            return View(_departamentos);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DepartamentoModel departamento)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    departamento.DepartamentoID = _departamentos.Select(d => d.DepartamentoID).DefaultIfEmpty(0).Max() + 1;
                    _departamentos.Add(departamento);
                    return RedirectToAction(nameof(Index));
                }
                return View(departamento);
            }
            catch
            {
                return View(departamento);
            }
        }

        public IActionResult Edit(int id)
        {
            var departamento = _departamentos.FirstOrDefault(d => d.DepartamentoID == id);
            if (departamento == null)
            {
                return NotFound();
            }
            return View(departamento);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(DepartamentoModel departamento)
        {
            if (ModelState.IsValid)
            {
                _departamentos.Remove(_departamentos.First(d => d.DepartamentoID == departamento.DepartamentoID));
                _departamentos.Add(departamento);
                return RedirectToAction(nameof(Index));
            }
            return View(departamento);
        }

        public IActionResult Details(int id)
        {
            var departamento = _departamentos.FirstOrDefault(d => d.DepartamentoID == id);
            if (departamento == null)
            {
                return NotFound();
            }
            return View(departamento);
        }

        public IActionResult Delete(int id)
        {
            var departamento = _departamentos.FirstOrDefault(d => d.DepartamentoID == id);
            if (departamento == null)
            {
                return NotFound();
            }
            return View(departamento);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                var departamento = _departamentos.FirstOrDefault(d => d.DepartamentoID == id);
                if (departamento == null)
                {
                    return NotFound();
                }
                _departamentos.Remove(departamento);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(_departamentos);
            }
        }
    }
}
