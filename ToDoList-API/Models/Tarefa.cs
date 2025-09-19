using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace ToDoList_API.Models
{
    public class Tarefa
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "O titulo é obrigatório")]
        [StringLength(80)]
        public string? Titulo { get; set; }
        [Required(ErrorMessage = "A descrição é obrigatória")]
        [StringLength(80)]
        public string? Descricao { get; set; }
        public bool Concluida { get; set; }
    }
}


