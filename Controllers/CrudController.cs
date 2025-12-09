//using System.Diagnostics;
//using Microsoft.AspNetCore.Mvc;
//using crud.Models;
//namespace crud.Controllers;


//public class CrudController: Controller
//{

//    public IActionResult Index()
//    {
//        var students = crudStore.Students;
//        return View(students);
//    }
//    [HttpGet]
//    public IActionResult Get()
//    {
//        return Ok(crudStore.Students);
//    }
//    [HttpGet("{id}")]
//    public IActionResult GetById(int id)
//    {
//        var student = crudStore.Students.FirstOrDefault(s => s.ID == id);
//        if (student == null) { return NotFound(); }
//        return Ok(student);
//    }

//    [HttpPost]
//    public IActionResult Post(student std)
//    {
//        std.ID = crudStore.Students.Max(s => s.ID)+1;
//        crudStore.Students.Add(std);
//        return Ok(crudStore.Students);

//    }
//    [HttpPut("{id}")]
//    public IActionResult Put(int id, student upStd) 
//    {
//        var std = crudStore.Students.Find(s => s.ID == id);
//        if (std == null) { return NotFound(); }
//        std.Name = upStd.Name;
//        std.Course = upStd.Course;

//        return Ok(std);
//    }
//    [HttpDelete("{id}")]
//    public IActionResult DeleteById(int id) 
//    {
//        var std = crudStore.Students.Find(s => s.ID == id);
//        if (std == null) { return NotFound(); }

//        crudStore.Students.Remove(std);
//        return Ok(std);
//    }

//} 


using Microsoft.AspNetCore.Mvc;
using crud.Models;

namespace crud.Controllers
{
    public class CrudController : Controller
    {
        // GET: /Crud
        public IActionResult Index()
        {
            return View(crudStore.Students);
        }

        // POST: /Crud/Add
        [HttpPost]
        public IActionResult Add(student std)
        {
            std.ID = crudStore.Students.Max(s => s.ID) + 1;
            crudStore.Students.Add(std);

            return RedirectToAction("Index");
        }

        // POST: /Crud/Edit
        [HttpPost]
        public IActionResult Edit(student upStd)
        {
            var std = crudStore.Students.FirstOrDefault(s => s.ID == upStd.ID);
            if (std == null) return NotFound();

            std.Name = upStd.Name;
            std.Course = upStd.Course;

            return RedirectToAction("Index");
        }

        // GET: /Crud/Delete/3
        public IActionResult Delete(int id)
        {
            var std = crudStore.Students.FirstOrDefault(s => s.ID == id);
            if (std == null) return NotFound();

            crudStore.Students.Remove(std);
            return RedirectToAction("Index");
        }
    }
}
