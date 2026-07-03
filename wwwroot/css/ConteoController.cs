using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EC.wwwroot.css
{
    public class ConteoController : Controller
    {
        // GET: ConteoController
        public ActionResult Index()
        {
            return View();
        }

        // GET: ConteoController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ConteoController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ConteoController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ConteoController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: ConteoController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ConteoController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ConteoController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
