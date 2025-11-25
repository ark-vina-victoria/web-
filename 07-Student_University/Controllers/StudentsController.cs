using _07_Student_University.Models;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace _07_Student_University.Controllers
{
    public class StudentsController : Controller
    {
        private readonly AppDbContext db = new AppDbContext();

        public ActionResult Index()
        {
            var students = db.Students.Include(s => s.Campus);
            return View(students.ToList());
        }

        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            var student = db.Students.Include(s => s.Campus).FirstOrDefault(s => s.Id == id);
            if (student == null) return HttpNotFound();
            return View(student);
        }

        public ActionResult Create()
        {
            ViewBag.CampusId = new SelectList(db.Campuses, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Name,Address,CampusId")] Student student)
        {
            if (ModelState.IsValid)
            {
                db.Students.Add(student);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.CampusId = new SelectList(db.Campuses, "Id", "Name", student.CampusId);
            return View(student);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            var student = db.Students.Find(id);
            if (student == null) return HttpNotFound();
            ViewBag.CampusId = new SelectList(db.Campuses, "Id", "Name", student.CampusId);
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Name,Address,CampusId")] Student student)
        {
            if (ModelState.IsValid)
            {
                db.Entry(student).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.CampusId = new SelectList(db.Campuses, "Id", "Name", student.CampusId);
            return View(student);
        }
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            var student = db.Students.Include(s => s.Campus).FirstOrDefault(s => s.Id == id);
            if (student == null) return HttpNotFound();
            return View(student);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var student = db.Students.Find(id);
            db.Students.Remove(student);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}