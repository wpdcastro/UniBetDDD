using Microsoft.AspNetCore.Mvc;
using UniBet.DTOs.Requests;
using UniBet.UseCases;

namespace UniBet.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GameController : ControllerBase
    {
        private readonly PlaceGameUseCase _placeGameUseCase;
        private readonly CancelGameUseCase _cancelGameUseCase;
        private readonly ActivateGameUseCase _activateGameUseCase;
        private readonly ListGamesUseCase _listGamesUseCase;

        public GameController(
            PlaceGameUseCase placeGameUseCase,
            CancelGameUseCase cancelGameUseCase,
            ActivateGameUseCase activateGameUseCase,
            ListGamesUseCase listGamesUseCase)
        {
            _placeGameUseCase = placeGameUseCase;
            _cancelGameUseCase = cancelGameUseCase;
            _activateGameUseCase = activateGameUseCase;
            _listGamesUseCase = listGamesUseCase;
        }

        [HttpPost("Place")]
        public IActionResult Place([FromBody] PlaceGameRequest request)
        {
            try
            {
                _placeGameUseCase.Run(request);
                return Created();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPatch("{id}/Cancel")]
        public IActionResult Cancel(Guid id)
        {
            try
            {
                _cancelGameUseCase.Run(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPatch("{id}/Activate")]
        public IActionResult Activate(Guid id)
        {
            try
            {
                _activateGameUseCase.Run(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public IActionResult ListAll()
        {
            try
            {
                var games = _listGamesUseCase.Run();
                return Ok(games);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
