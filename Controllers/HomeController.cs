using Microsoft.AspNetCore.Mvc;
using MvcTodoApp.Models;
using System.Collections.Generic;
using System.Linq;

namespace MvcTodoApp.Controllers
{
    public class HomeController : Controller
    {
        // قائمة محاكاة لقاعدة البيانات
        private static List<TaskItem> tasks = new List<TaskItem>
        {
            new TaskItem { Id = 1, Title = "تعلم MVC", IsComplete = false },
            new TaskItem { Id = 2, Title = "تعلم N-tier", IsComplete = false },
            new TaskItem { Id = 3, Title = "تعلم Git", IsComplete = false },
        };

        // عرض الصفحة الرئيسية
        public IActionResult Index()
        {
            return View(tasks);
        }

        // إضافة مهمة جديدة
        [HttpPost]
        public IActionResult AddTask(string title)
        {
            if (!string.IsNullOrEmpty(title))
            {
                int newId = tasks.Max(t => t.Id) + 1;

                var newTask = new TaskItem
                {
                    Id = newId,
                    Title = title,
                    IsComplete = false
                };

                tasks.Add(newTask);
            }

            return RedirectToAction("Index");
        }

        // إكمال المهمة
        [HttpPost]
        public IActionResult CompleteTask(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);

            if (task != null)
            {
                task.IsComplete = true;
            }

            return RedirectToAction("Index");
        }
        //تعديل عنوان  المهمة
        [HttpPost]
        public IActionResult EditTask(int id, string newTitle)
        {
          // البحث عن المهمة
          var task = tasks.FirstOrDefault(t => t.Id == id);

           // التأكد أن المهمة موجودة وأن العنوان غير فارغ
          if (task != null && !string.IsNullOrEmpty(newTitle))
            {
                // تعديل العنوان
               task.Title = newTitle;
            }

          return RedirectToAction("Index");
        }
    }
}