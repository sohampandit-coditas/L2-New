using L2_New.DataAccess.Repository.IRepository;
using L2_New.Models;
using Microsoft.AspNetCore.Mvc;

namespace L2_New.Controllers
{
    public class TaskController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public TaskController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            var objTaskList = _unitOfWork.TaskItem.GetAll().ToList();
            return View(objTaskList);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]


        public IActionResult Create(TaskItem obj)
        {
            if (obj.Title == obj.Id.ToString())
            {
                ModelState.AddModelError("name", "Cannot be same as Id");
            }
            if (ModelState.IsValid)
            {
                _unitOfWork.TaskItem.Add(obj);
                _unitOfWork.Save();
                TempData["success"] = "Task was successfully added";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            TaskItem? taskItemFromDb = _unitOfWork.TaskItem.Get(u => u.Id == id);
            if (taskItemFromDb == null)
            {
                return NotFound();
            }
            return View(taskItemFromDb);
        }
        [HttpPost]
        public IActionResult Edit(TaskItem obj)
        {
            if (obj.Title == obj.Id.ToString())
            {
                ModelState.AddModelError("name", "Cannot be same as Id");
            }
            if (ModelState.IsValid)
            {
                _unitOfWork.TaskItem.Update(obj);
                _unitOfWork.Save();
                TempData["success"] = "Task was successfully updated";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            TaskItem? taskItemFromDb = _unitOfWork.TaskItem.Get(u => u.Id == id);
            if (taskItemFromDb == null)
            {
                return NotFound();
            }
            return View(taskItemFromDb);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePOST(int? id)
        {
            TaskItem obj = _unitOfWork.TaskItem.Get(u => u.Id == id);
            if (obj == null)
            {
                return NotFound();
            }
            _unitOfWork.TaskItem.Remove(obj);
            _unitOfWork.Save();
            TempData["success"] = "Task was successfully deleted";
            return RedirectToAction("Index");
        }
    }

}
