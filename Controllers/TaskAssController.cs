using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace MyApiApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskAssController : ControllerBase
    {
        public class TaskItem
        {
            [Required, Range(1, 200, ErrorMessage = "Id must be a positive integer")]
            public int Id { get; set; }

            [Required(ErrorMessage = "Title is required")]
            [StringLength(50, MinimumLength = 3, ErrorMessage = "Title cannot be longer than 50 characters and not lesser than 3")]
            public string? Title { get; set; }

            [Required(ErrorMessage = "Status is required")]
            public bool IsCompleted { get; set; }
        }

        private static List<TaskItem> taskItems = new List<TaskItem>();


        /*-----------------------Get All Task----------------*/
        [HttpGet]
        public IEnumerable<TaskItem> GetAllTasks()
        {
            return taskItems;
        }

        /*-----------------------Get Task by Id----------------*/
        [HttpGet("{id}")]
        public ActionResult<TaskItem> GetTaskById(int id)
        {

            if (taskItems.Count != 0)
            {
                var task = taskItems.FirstOrDefault(t => t.Id == id);

                if (task != null)
                {
                    return Ok(task);
                }
                else
                {
                    return NotFound($"Task with Id {id} not found(task error)");
                }
            }
            else
            {
                return NotFound($"Task list is empty(taskItems error)");
            }


        }

        /*-----------------------POST a new Task----------------*/
        [HttpPost]
        public ActionResult AddTask([FromBody] TaskItem task)
        {
            if (taskItems.Any(t => t.Id == task.Id))
            {
                return Conflict($"Task with Id {task.Id} already exists(task error)");
            }
            taskItems.Add(task);
            return Ok($"Task with Id {task.Id} added successfully");
        }

        /*-----------------------PUT to update a Task----------------*/
        [HttpPut("{id}")]
        public ActionResult UpdateTask(int id, [FromBody] TaskItem updatedTask)
        {
            var existingTask = taskItems.FirstOrDefault(t => t.Id == id);
            if (existingTask == null)
            {
                return NotFound($"Task with Id {id} not found(existing task error)");
            }

            if (id != updatedTask.Id && taskItems.Any(t => t.Id == updatedTask.Id))
            {
                return Conflict($"Task with Id {updatedTask.Id} already exists(task error)");
            }

            existingTask.Title = updatedTask.Title;
            existingTask.IsCompleted = updatedTask.IsCompleted;

            return Ok($"Task with Id {id} updated successfully");
        }

        /*-----------------------Delete a Task----------------*/
        [HttpDelete("{id}")]
        public ActionResult DeleteTask(int id)
        {
            var task = taskItems.FirstOrDefault(t => t.Id == id);
            if (task == null)
            {
                return NotFound($"Task with Id {id} not found(task error)");
            }

            taskItems.Remove(task);
            return Ok($"Task with Id {id} deleted successfully");
        }







    }
}