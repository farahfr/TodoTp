using TodoTp.Models;
using TodoTp.ViewModels;

namespace TodoTp.Mappers
{
    public class TodoMapper
    {
        public static Todo GetTodoFromTodoAddVM(TodoAddVM vm)
        {
            Todo todo = new Todo();
            todo.Libelle = vm.Libelle;
            todo.DateLimite = vm.DateLimite;
            todo.Statut = vm.Statut;
            todo.Description = vm.Description;

            return todo;
        }
    }
}
