using System.ComponentModel.DataAnnotations;
using TodoTp.Enums;

namespace TodoTp.ViewModels
{
    public class TodoAddVM
    {

        [Required(ErrorMessage="Le Libelle est obligatoire .")]
        public string Libelle {  get; set; }
        [Required(ErrorMessage = "La Description est obligatoire .")]
        public string Description {  get; set; }
        [DataType(DataType.Date)]
        public DateTime DateLimite {  get; set; }
        [Required(ErrorMessage = "Le Statut est obligatoire .")]
        public State Statut {  get; set; }
    }
}
