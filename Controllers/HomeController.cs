using Microsoft.AspNetCore.Mvc;
using Todo.Data;
using Todo.Models;

namespace Todo.Controllers;

[ApiController]
public class HomeController : ControllerBase
{

    [HttpGet("v1/{Id:int}")]
    public IActionResult GetById([FromRoute] int id, [FromServices] AppDbContext context)
    {
        var model = context.Todos.FirstOrDefault(x => x.Id == id);
        if (model == null)
            return NotFound();
        return Ok(model);
    }

    [HttpGet("/")]
    public IActionResult Get( [FromServices] AppDbContext context)
    {

        var todos = context.Todos.ToList();

        return Ok(todos);

    }

    
    [HttpPost("v1/")]
    public IActionResult Post([FromBody] TodoModel model, [FromServices] AppDbContext context)
    {
        context.Todos.Add(model);
        context.SaveChanges();

        return Created("v1/{model.Id}", model);
    }

    [HttpPut("v1/{Id:int}")]
    public IActionResult Put([FromRoute] int id, [FromServices] AppDbContext context, [FromBody] TodoModel model)
    {
        var todo = context.Todos.FirstOrDefault(x => x.Id == id);
        if (todo == null)
            return NotFound();

        todo.Title = model.Title;
        todo.Done = model.Done;

        context.Todos.Update(todo);
        context.SaveChanges();

        return Ok(todo);
    }

    [HttpDelete("v1/{id:int}")]
    public IActionResult Delete([FromRoute] int id, [FromServices] AppDbContext context)
    {
        var todo = context.Todos.FirstOrDefault(x => x.Id == id);
        if (todo == null)
            return NotFound();
        context.Todos.Remove(todo);
        context.SaveChanges();

        return Ok(todo);
    }

}