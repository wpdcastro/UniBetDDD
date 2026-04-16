using Microsoft.AspNetCore.Mvc;
using UniBet.DTOs.Games;
using UniBet.DTOs.Games.Requests;
using UniBet.UseCases.Games;

namespace UniBet.Controllers.Games
{
    [ApiController]
    [Route("[controller]")]
    public class GameController : ControllerBase
    {
        private readonly CreateGameUseCase _createGameUseCase;
        private readonly ListGamesUseCase _listGamesUseCase;
        private readonly UpdateGameUseCase _updateGameUseCase;
        private readonly DeleteGameUseCase _deleteGameUseCase;
        private readonly ActivateGameUseCase _activateGameUseCase;
        private readonly CancelGameUseCase _cancelGameUseCase;
        private readonly FinishGameUseCase _finishGameUseCase;
        private readonly PlaceGameUseCase _placeGameUseCase;

        public GameController(
            CreateGameUseCase createGameUseCase,
            ListGamesUseCase listGamesUseCase,
            UpdateGameUseCase updateGameUseCase,
            DeleteGameUseCase deleteGameUseCase,
            ActivateGameUseCase activateGameUseCase,
            CancelGameUseCase cancelGameUseCase,
            FinishGameUseCase finishGameUseCase,
            PlaceGameUseCase placeGameUseCase)
        {
            _createGameUseCase = createGameUseCase;
            _listGamesUseCase = listGamesUseCase;
            _updateGameUseCase = updateGameUseCase;
            _deleteGameUseCase = deleteGameUseCase;
            _activateGameUseCase = activateGameUseCase;
            _cancelGameUseCase = cancelGameUseCase;
            _finishGameUseCase = finishGameUseCase;
            _placeGameUseCase = placeGameUseCase;
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateGameDTO dto)
        {
            try
            {
                _createGameUseCase.Run(dto);
                return Created();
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

        [HttpPut("{id}")]
        public IActionResult Update(Guid id, [FromBody] UpdateGameDTO dto)
        {
            try
            {
                _updateGameUseCase.Run(id, dto);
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
                _deleteGameUseCase.Run(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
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

        [HttpPatch("{id}/Finish")]
        public IActionResult Finish(Guid id)
        {
            try
            {
                _finishGameUseCase.Run(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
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
    }
}
