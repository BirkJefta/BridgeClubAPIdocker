using BridgeClubLib.TournamentPairs;
using Microsoft.AspNetCore.Mvc;

namespace BridgeClubApi.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class TournamentPairsDbController : ControllerBase
	{
		private readonly TournamentPairRepositoryDb _pairRepository;

		public TournamentPairsDbController(TournamentPairRepositoryDb pairRepository)
		{
			_pairRepository = pairRepository;
		}

		// ===========================================
		// GET: api/tournamentpairsdb
		// ===========================================
		[HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		public ActionResult<IEnumerable<TournamentPair>> Get()
		{
			var pairs = _pairRepository.GetAll();
			if (pairs == null || pairs.Count == 0)
				return NoContent();

			return Ok(pairs);
		}

		// ===========================================
		// GET: api/tournamentpairsdb/false
		// ===========================================
		[HttpGet("false")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		public ActionResult<IEnumerable<TournamentPair>> GetAllFalse()
		{
			var pairs = _pairRepository.GetAllFalse();
			if (pairs == null || pairs.Count == 0)
				return NoContent();

			return Ok(pairs);
		}

		// ===========================================
		// GET: api/tournamentpairsdb/true
		// ===========================================
		[HttpGet("true")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		public ActionResult<IEnumerable<TournamentPair>> GetAllTrue()
		{
			var pairs = _pairRepository.GetAllTrue();
			if (pairs == null || pairs.Count == 0)
				return NoContent();

			return Ok(pairs);
		}

		// ===========================================
		// GET: api/tournamentpairsdb/5
		// ===========================================
		[HttpGet("{id}")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public ActionResult<TournamentPair> Get(int id)
		{
			var pair = _pairRepository.GetById(id);
			if (pair == null)
				return NotFound($"No such pair, id: {id}");

			return Ok(pair);
		}

        // ===========================================
        // GET: api/tournamentpairsdb/for-tournament/5
        // ===========================================
        [HttpGet("for-tournament/{tournamentId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public IActionResult GetPairsForTournament(int tournamentId)
        {
            var pairs = _pairRepository.GetPairsForTournament(tournamentId);

            if (!pairs.Any())
                return NoContent();

            return Ok(pairs);
        }

        // ===========================================
        // POST: api/tournamentpairsdb
        // ===========================================
        [HttpPost]
		[ProducesResponseType(StatusCodes.Status201Created)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public ActionResult<TournamentPair> Post([FromBody] TournamentPair pair)
		{
			if (pair == null)
				return BadRequest("Pair data is required.");

			try
			{
				var createdPair = _pairRepository.Add(pair);
				return CreatedAtAction(nameof(Get), new { id = createdPair.Id }, createdPair);
			}
			catch (Exception ex)
			{
				return BadRequest($"Error adding pair: {ex.Message}");
			}
		}

		// ===========================================
		// PUT: api/tournamentpairsdb/5/agree
		// ===========================================
		[HttpPut("{id}/agree")]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public IActionResult AgreePair(int id)
		{
			var pair = _pairRepository.GetById(id);
			if (pair == null)
				return NotFound($"No such pair, id: {id}");

			try
			{
				_pairRepository.AgreePair(id);
				return NoContent(); // 204: Success, no content returned
			}
			catch (Exception ex)
			{
				return BadRequest($"Error agreeing pair: {ex.Message}");
			}
		}

		// ===========================================
		// DELETE: api/tournamentpairsdb/5
		// ===========================================
		[HttpDelete("{id}")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public ActionResult<TournamentPair> Delete(int id)
		{
			var deletedPair = _pairRepository.Delete(id);
			if (deletedPair == null)
				return NotFound($"No such pair, id: {id}");

			return Ok(deletedPair);
		}
	}
}
