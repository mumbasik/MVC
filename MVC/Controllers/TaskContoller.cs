using Microsoft.AspNetCore.Mvc;
using MVC.Models;
using System.Text;
using System;
using System.IO;
using System.Linq;


namespace MVC.Controllers
{
    public class TaskController : Controller
    {
        
        [HttpGet]
        public IActionResult Index(string keyword, string status, string sort)
        {
            var tasks = TaskRepository.Tasks.AsEnumerable();

            
            if (!TaskRepository.Tasks.Any())
            {
                return Content("No tasks available.");
            }


           
            if (!string.IsNullOrEmpty(keyword))
            {


                tasks = tasks.Where(t => t.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) || t.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase));
            }

           
            if (!string.IsNullOrEmpty(status))
            {
                if (status.Equals("completed", StringComparison.OrdinalIgnoreCase))
                    tasks = tasks.Where(t => t.IsCompleted);


                else if (status.Equals("active", StringComparison.OrdinalIgnoreCase))
                    tasks = tasks.Where(t => !t.IsCompleted);
            }

       
            if (sort == "desc")
            {
                tasks = tasks.OrderByDescending(t => t.CreatedAt);
            }
            else
            {
                tasks = tasks.OrderBy(t => t.CreatedAt);
            }

            ViewBag.CurrentKeyword = keyword;
            ViewBag.CurrentStatus = status;


            ViewBag.CurrentSort = sort;

            return View(tasks.ToList());
        }

        
        [HttpGet]
        public IActionResult Details(int id)
        {
            var task = TaskRepository.Tasks.FirstOrDefault(t => t.Id == id);

           
            if (task == null)
            {
                return NotFound($"Task with ID {id} not found in the planner.");
            }

            return View(task);
        }

   
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

     
        [HttpPost]
        public IActionResult Create(TodoTask newTask)
        {
           

            if (string.IsNullOrEmpty(newTask.Title))

            {
                return BadRequest("Error 400: Task title (Title) cannot be empty.");
            }

            if (!ModelState.IsValid)
            {
                return View(newTask);
            }

            
            int nextId = TaskRepository.Tasks.Any() ? TaskRepository.Tasks.Max(t => t.Id) + 1 : 1;
            newTask.Id = nextId;
            newTask.CreatedAt = DateTime.Now;

            TaskRepository.Tasks.Add(newTask);

            


            return RedirectToAction(nameof(Index));

        }

     
        public IActionResult Complete(int id)
        {
            var task = TaskRepository.Tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                task.IsCompleted = true;




            }


            return RedirectToAction(nameof(Index));
        }

  
        public IActionResult Delete(int id)
        {
            var task = TaskRepository.Tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)

            {
                TaskRepository.Tasks.Remove(task);
            }
            return RedirectToAction(nameof(Index));
        }

       
        [HttpGet]
        public IActionResult GetTasksJson()
        {

            return Json(TaskRepository.Tasks);
        }

        
        [HttpGet]
        public IActionResult DownloadTxt()
        {
            var sb = new StringBuilder();
            sb.AppendLine("Task Planner");


            sb.AppendLine($"Export Date: {DateTime.Now:dd.MM.yyyy HH:mm}\n");



            foreach (var task in TaskRepository.Tasks)
            {
                string status = task.IsCompleted ? "[X] Completed" : "[ ] Active";
                sb.AppendLine($"{task.Id}. {status} | {task.Title}");


                sb.AppendLine($"   Description: {task.Description}");
                sb.AppendLine($"   Created At: {task.CreatedAt:dd.MM.yyyy HH:mm}");

                sb.AppendLine(new string('-', 40));
            }

            byte[] fileBytes = Encoding.UTF8.GetBytes(sb.ToString());

            string fileName = "TodoList.txt";

            
            return File(fileBytes, "text/plain", fileName);
        }
    }
}
