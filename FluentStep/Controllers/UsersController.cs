using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace FluentStep.Controllers
{
    namespace FluentStep.Controllers
    {
        [Route("api/[controller]")]
        [ApiController]
        public class UsersController : ControllerBase
        {
            private readonly IUserService _userService;

            public UsersController(IUserService userService)
            {
                _userService = userService;
            }

            [HttpGet]
            public async Task<ActionResult<List<User>>> GetAll()
            {
                return Ok(await _userService.GetAllAsync());
            }

            [HttpGet("{id}")]
            public async Task<ActionResult<User>> GetById(int id)
            {
                var user = await _userService.GetByIdAsync(id);
                if (user == null) return NotFound();
                return Ok(user);
            }

            [HttpPost]
            public async Task<ActionResult<User>> Create(User user)
            {
                var created = await _userService.CreateAsync(user);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }

            [HttpPut("{id}")]
            public async Task<ActionResult<User>> Update(int id, UserUpdate user)
            {
                var updated = await _userService.UpdateAsync(id, user);
                if (updated == null) return NotFound();
                return Ok(updated);
            }

            [HttpDelete("{id}")]
            public async Task<ActionResult> Delete(int id)
            {
                var result = await _userService.DeleteAsync(id);
                if (!result) return NotFound();
                return NoContent();
            }
        }
    }
}