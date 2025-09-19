using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using ToDoList_API.Models;

namespace ToDoList_API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class TarefasController : ControllerBase
    {
        private static List<Tarefa> tarefas = new List<Tarefa>();
        private static int contadorId = 1;

        [HttpGet("ListarTarefas")]
        public ActionResult<IEnumerable<Tarefa>> GetAllTasks()
        {
            try
            {
                if (tarefas is null)
                {
                    return NotFound("Não existem tarefas");
                }
                return tarefas.ToList();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Ocorreu um erro na sua solicitação");
            }
        }

        [HttpGet("{id:int:min(1)}", Name = "ObterTarefa")]
        public ActionResult<Tarefa> GetTaskById(int id)
        {
            try
            {
                var tarefa = tarefas.FirstOrDefault(x => x.Id == id);
                if (tarefa is null)
                {
                    return NotFound("Tarefa não encontrada ou inexistente");
                }
                return tarefa;
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Ocorreu um erro na sua solicitação");
            }
        }

        [HttpPost("CriarTarefa")]
        public ActionResult AddTask(Tarefa tarefa)
        {
            try
            {
                if (tarefa is null)
                {
                    return BadRequest();
                }
                tarefa.Id = contadorId++;
                tarefa.Concluida = false;
                tarefas.Add(tarefa);
                return new CreatedAtRouteResult("ObterTarefa", new { id = tarefa.Id }, tarefa);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Ocorreu um erro na sua solicitação");
            }
        }

        [HttpPut("{id:int}")]
        public ActionResult ChangeTask(int id, Tarefa tarefaAtualizada)
        {
            try
            {
                var tarefa = tarefas.FirstOrDefault(x => x.Id == id); if (id != tarefa.Id)
                {
                    return BadRequest();
                }
                tarefa.Titulo = tarefaAtualizada.Titulo;
                tarefa.Descricao = tarefaAtualizada.Descricao;
                tarefa.Concluida = tarefaAtualizada.Concluida;
                return Ok(tarefa);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Ocorreu um erro na sua solicitação");
            }
        }

        [HttpDelete("{id:int}")]
        public ActionResult DeleteTask(int id)
        {
            var tarefa = tarefas.FirstOrDefault(x => x.Id == id);
            if (tarefa is null)
            {
                return NotFound();
            }
            tarefas.Remove(tarefa);
            return Ok(tarefa);
        }
    }
}
