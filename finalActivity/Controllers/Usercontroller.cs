using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Mvc; 


[ApiController]
[Route("/api/[controller]")]
public class UserController: ControllerBase
{
    public List<User> users = new List<User>()
    {
        new User{Id=1, Name="Daryl"}, 
        new User{Id=2, Name="Frank"}, 
        new User{Id=3, Name="Daniel"}, 
        new User{Id=4, Name="Royco"} 
    }; 


    [HttpGet]
    
    public ActionResult<List<User>> GetAllUsers()
    {
        return Ok(users); 
    }

    [HttpGet("{id:int}")]
    public ActionResult<User> GetAllUsers(int id)
    {
        var user = users.FirstOrDefault(u => u.Id == id); 

        if(user != null)
        {
            return Ok(user); 
        }
        return NotFound($"No User with ID: {id}"); 
    }

    [HttpPost]
    public ActionResult CreateUser([FromBody] User user)
    {
        users.Add(user); 
        return Created($"/api/user/{user.Id}", user); 
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteUser(int id)
    {
        var user = users.FirstOrDefault(u => u.Id == id); 

        if(user != null)
        {
            users.Remove(user); 
            return NoContent();  
        }
        return NotFound();
    }
    
    [HttpPut("{id}")]
    public  ActionResult Update(int id, [FromBody] User user)
    {
        var index = users.FindIndex(u => u.Id == id); 
        
        if(index != -1)
        {
            users[index] = user; 
            return NoContent(); 
        }
        return NotFound(); 
    }
}