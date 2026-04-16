using Microsoft.AspNetCore.Mvc;
using UniBet.DTOs.Users;
using UniBet.DTOs.Users.Filters;
using UniBet.Entities.Users;
using UniBet.Interfaces.IServices.Users;
using UniBet.UseCases.Users;

namespace UniBet.Controllers.Users
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;
        private readonly ChangeProfileUseCase _changeProfileUseCase;
        private readonly UpdatePasswordUseCase _updatePasswordUseCase;

        public UserController(
            IUserService service,
            ChangeProfileUseCase changeProfileUseCase,
            UpdatePasswordUseCase updatePasswordUseCase)
        {
            _service = service;
            _changeProfileUseCase = changeProfileUseCase;
            _updatePasswordUseCase = updatePasswordUseCase;
        }

        [HttpGet]
        public IActionResult ListUsers()
        {
            List<User> list = _service.ListUsers();
            return Ok(list);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            try
            {
                User user = _service.GetById(id);
                return Ok(user);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost("Paginate")]
        public IActionResult Paginate([FromBody] UserFilter filter)
        {
            try
            {
                var result = _service.Paginate(filter);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateUser([FromBody] CreateUserDTO dto)
        {
            try
            {
                _service.CreateUser(dto);
                return Created();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}/profile")]
        public IActionResult ChangeProfile(Guid id, [FromBody] ChangeProfileDTO dto)
        {
            try
            {
                _changeProfileUseCase.Run(dto.FirstName, dto.LastName, dto.Email, id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPatch("{id}/password")]
        public IActionResult UpdatePassword(Guid id, [FromBody] UpdatePasswordDTO dto)
        {
            try
            {
                _updatePasswordUseCase.Run(dto.NewPassword, id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            try
            {
                _service.DeleteUser(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
