using SchoolMVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SchoolMVC.Controllers
{
    public class StudentsController : Controller
    {
        // GET: Students
        SchoolDBEntities db = new SchoolDBEntities(); // edmx context

        // GET: Students
        public ActionResult Index()
        {
            // Pehle 20 students fetch karein
            var students = db.Students.OrderBy(s => s.StudentId).Take(20).ToList();
            return View(students);
        }

        // AJAX call ke liye
        public ActionResult LoadMore(int skip)
        {
            var students = db.Students.OrderBy(s => s.StudentId)
                                      .Skip(skip)   // skip already fetched records
                                      .Take(20)
                                      .ToList();

            return PartialView("_StudentList", students); // partial view mein return
        }
    }
}