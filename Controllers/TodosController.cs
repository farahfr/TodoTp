using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text.Json.Serialization;
using TodoTp.Filters;
using TodoTp.Mappers;
using TodoTp.Models;
using TodoTp.Services;
using TodoTp.ViewModels;

namespace TodoTp.Controllers
{
    [ThemeFilter]
    [AuthFilter]
    [LogFilter]
    public class TodosController : Controller
    {
        ISessionManagerService session;

        public object VeiwBag { get; private set; }

        public TodosController(ISessionManagerService session)
        {
            this.session = session;
        }
        public IActionResult Index()
        {
            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext);
            ViewBag.TodosList = list ;
            ViewBag.Count = list.Count;
            return View();
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(TodoAddVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            List<Todo> list;
            if (HttpContext.Session.GetString("todos") == null)
            {
                list = new List<Todo>();
            }
            else
            {
                list = session.Get<List<Todo>>("todos", HttpContext);  
            }

            Todo todo = TodoMapper.GetTodoFromTodoAddVM(vm);
            todo.Id = list.Count + 1;
            list.Add(todo);
            session.Add("todos", list, HttpContext);

            return RedirectToAction(nameof(Index));
        }
        public IActionResult Edit(int id)
        {
            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext);
            var todo = list.FirstOrDefault(t => t.Id == id);

            if (todo == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(todo);
        }
        [HttpPost]
        public IActionResult Edit(Todo todo)
        {
            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext);
            var oldTodo = list.FirstOrDefault(t => t.Id == todo.Id);

            if (oldTodo != null)
            {
                oldTodo.Libelle = todo.Libelle;
                oldTodo.Description = todo.Description;
                oldTodo.DateLimite = todo.DateLimite;
                oldTodo.Statut = todo.Statut;

                session.Add("todos", list, HttpContext);
            }

            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(int id)
        {
            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext);
            var todo = list.FirstOrDefault(t => t.Id == id);

            if (todo != null)
            {
                list.Remove(todo);
                session.Add("todos", list, HttpContext);
            }

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [HttpPost]
        public IActionResult SwitchTheme()
        {
            var currentTheme = HttpContext.Session.GetString("Theme") ?? "light";
            var newTheme = currentTheme == "dark" ? "light" : "dark";

            HttpContext.Session.SetString("Theme", newTheme);
            return Redirect(Request.Headers["Referer"].ToString());
        }
    }
}
