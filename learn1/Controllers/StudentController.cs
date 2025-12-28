using learn1.Dal;
using learn1.Models;
using Microsoft.AspNetCore.Mvc;

namespace learn1.Controllers;

public class StudentController : Controller
{

    public readonly ApplicationDbContext db;

    public StudentController(ApplicationDbContext db)
    {
        this.db = db;
    }

    public IActionResult Index()
    {

        var list = db.students.ToList();
        return View(list);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(StudentModel student)
    {
        db.Add(student);
        db.SaveChanges();
        return RedirectToAction("index");
    }

    public IActionResult Edit(int StudentId)
    {
        StudentModel Student = db.students.Find(StudentId);
        return View(Student);
    }
    [HttpPost]
    public IActionResult Edit(StudentModel student)
    {
        db.Update(student);
        db.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int StudentId)
    {
        var std = db.students.Find(StudentId);
        db.Remove(std);
        db.SaveChanges();
        return RedirectToAction("index");

    }
}
