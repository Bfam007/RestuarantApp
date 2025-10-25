using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RestuarantApp.Models;

namespace RestuarantApp.Controllers
{
    public class StaffsController : Controller
    {
        // GET: StaffsController
        public ActionResult Index()
        {
            var staffs = Staff.staffs.ToList();
            return View(staffs);
        }

        // GET: StaffsController/Details/5
        public ActionResult Details(int id)
        {
            var staff = Staff.staffs.FirstOrDefault(x=> x.Id == id);
            return View(staff);
        }

        // GET: StaffsController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: StaffsController1/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Staff staff )
        {
            try
            {
                staff.Id = Staff.staffs.Count + 1;
                Staff.staffs.Add(staff);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: StaffsController1/Edit/5
        public ActionResult Edit(int id)
        {
            var staff = Staff.staffs.FirstOrDefault(x=> x.Id == id);
            return View(staff);
        }

        // POST: StaffsController1/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Staff staff)
        {
            try
            {
                var worker = Staff.staffs.FirstOrDefault(x => x.Id == id);
                worker.Name = staff.Name;
                worker.Gender = staff.Gender;
                worker.Age = staff.Age;
                worker.Jobtitle = staff.Jobtitle;
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: StaffsController1/Delete/5
        public ActionResult Delete(int id)
        {
            var staff = Staff.staffs.FirstOrDefault(x => x.Id == id);
            return View();
        }

        // POST: StaffsController1/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Staff staff)
        {
            try
            {
                var worker = Staff.staffs.FirstOrDefault(x => x.Id == id);
                Staff.staffs.Remove(worker);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
