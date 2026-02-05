using BridgeClubLib.RoundFormats;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BridgeClubAPI.Controllers {
    [Route("api/[controller]")]
    [ApiController]
    public class RoundFormatsController : ControllerBase {

        private readonly RoundFormatRepositoryDb _roundFormatRepositoryDb;

        public RoundFormatsController(RoundFormatRepositoryDb roundFormatRepositoryDb)
        {
            _roundFormatRepositoryDb = roundFormatRepositoryDb;
        }
        // GET: api/<RoundFormatsController>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]

        public ActionResult<List<RoundFormatModel>> Get()
        {
            try
            {
                var roundFormats = _roundFormatRepositoryDb.GetAll();
                if (roundFormats == null || roundFormats.Count == 0)
                {
                    return NoContent();
                }
                return Ok(roundFormats);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving round formats: {ex.Message}");
            }
        }

        // GET api/<RoundFormatsController>/5
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<RoundFormatModel> Get(int id)
        {
            var roundFormat = _roundFormatRepositoryDb.GetById(id);
            if (roundFormat == null)
            {
                return NotFound($"No round format found with id: {id}");
            }

            return Ok(roundFormat);
        }

        // POST api/<RoundFormatsController>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<RoundFormatModel> Post([FromBody] RoundFormatModel roundFormat)
        {
            if (roundFormat == null)
                return BadRequest("Round format data is required.");
            try
            {
                var addedRoundFormat = _roundFormatRepositoryDb.Add(roundFormat);
                return CreatedAtAction(nameof(Get), new { id = addedRoundFormat.Id }, addedRoundFormat);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error adding round format: {ex.Message}");
            }
        }

        // PUT api/<RoundFormatsController>/5
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public ActionResult<RoundFormatModel> Put([FromBody] RoundFormatModel model, int id)
        {
            try
            {
                _roundFormatRepositoryDb.Update(model, id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound($"No round format found with id: {model.Id}");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error updating round format: {ex.Message}");
            }
        }

        // DELETE api/<RoundFormatsController>/5
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public void Delete(int id)
        {
            try
            {
                _roundFormatRepositoryDb.Delete(id);
            }
            catch (Exception ex)
            {
                BadRequest($"Error deleting round format: {ex.Message}");
            }
        }
    }
}
