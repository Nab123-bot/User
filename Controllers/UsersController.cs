using Microsoft.AspNetCore.Mvc;
using UserApi.Data;
using UserApi.DTOs;
using UserApi.Models;

namespace UserApi.Controllers
{
    [ApiController]
    [Route("users")]
    public class UsersController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(UserStore.GetAll());
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var user = UserStore.GetById(id);
            if (user == null) return NotFound(new { message = $"User with id {id} not found." });
            return Ok(user);
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateUserDto dto)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            if (UserStore.EmailExists(dto.Email))
                return BadRequest(new { message = "Email already exists." });

            var newUser = new User
            {
                Name = dto.Name.Trim(),
                Email = dto.Email.Trim(),
                Age = dto.Age
            };

            var created = UserStore.Add(newUser);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] UpdateUserDto dto)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var existing = UserStore.GetById(id);
            if (existing == null) return NotFound(new { message = $"User with id {id} not found." });

            if (UserStore.EmailExists(dto.Email, excludeId: id))
                return BadRequest(new { message = "Email already exists." });

            var updated = new User
            {
                Id = id,
                Name = dto.Name.Trim(),
                Email = dto.Email.Trim(),
                Age = dto.Age
            };

            UserStore.Update(id, updated);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var ok = UserStore.Delete(id);
            if (!ok) return NotFound(new { message = $"User with id {id} not found." });

            return NoContent();
        }
    }
}
