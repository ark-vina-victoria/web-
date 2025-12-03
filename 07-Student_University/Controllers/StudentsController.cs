using _07_Student_University.Models;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace _07_Student_University.Controllers
{
    public class StudentsController : Controller
    {
        private readonly AppDbContext db = new AppDbContext();
        private const int PageSize = 3;

        public ActionResult Index(string sortOrder, int page = 1)
        {
            // 排序逻辑
            ViewBag.CurrentSort = sortOrder;
            ViewBag.NameSortParm = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewBag.CampusSortParm = sortOrder == "Campus" ? "campus_desc" : "Campus";

            var students = db.Students.Include(s => s.Campus);

            // 根据排序参数排序
            switch (sortOrder)
            {
                case "name_desc":
                    students = students.OrderByDescending(s => s.Name);
                    break;
                case "Campus":
                    students = students.OrderBy(s => s.Campus.Name);
                    break;
                case "campus_desc":
                    students = students.OrderByDescending(s => s.Campus.Name);
                    break;
                default:
                    students = students.OrderBy(s => s.Name);
                    break;
            }

            // 分页逻辑
            var totalItems = students.Count();
            var totalPages = (int)System.Math.Ceiling(totalItems / (double)PageSize);

            ViewBag.TotalPages = totalPages;
            ViewBag.CurrentPage = page;

            var paginatedStudents = students.Skip((page - 1) * PageSize).Take(PageSize).ToList();

            return View(paginatedStudents);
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