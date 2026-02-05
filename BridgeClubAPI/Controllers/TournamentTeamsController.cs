using BridgeClubLib.TournamentTeams;
using Microsoft.AspNetCore.Mvc;

namespace BridgeClubApi.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class TournamentTeamsDbController : ControllerBase
	{
		private readonly TournamentTeamRepositoryDb _teamRepository;

		public TournamentTeamsDbController(TournamentTeamRepositoryDb teamRepository)
		{
			_teamRepository = teamRepository;
		}

		// ===========================================
		// GET: api/TournamentTeamsDb
		// ===========================================
		[HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		public ActionResult<IEnumerable<TournamentTeam>> GetAll()
		{
			var teams = _teamRepository.GetAll();
			if (teams == null || teams.Count == 0)
				return NoContent();

			return Ok(teams);
		}

		// ===========================================
		// GET: api/TournamentTeamsDb/false
		// ===========================================
		[HttpGet("false")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		public ActionResult<IEnumerable<TournamentTeam>> GetAllFalse()
		{
			var teams = _teamRepository.GetAllFalse();
			if (teams == null || teams.Count == 0)
				return NoContent();

			return Ok(teams);
		}

		// ===========================================
		// GET: api/TournamentTeamsDb/true
		// ===========================================
		[HttpGet("true")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		public ActionResult<IEnumerable<TournamentTeam>> GetAllTrue()
		{
			var teams = _teamRepository.GetAllTrue();
			if (teams == null || teams.Count == 0)
				return NoContent();

			return Ok(teams);
		}

		// ===========================================
		// GET: api/TournamentTeamsDb/5
		// ===========================================
		[HttpGet("{id}")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public ActionResult<TournamentTeam> GetById(int id)
		{
			var team = _teamRepository.GetById(id);
			if (team == null)
				return NotFound($"No team found with id: {id}");

			return Ok(team);
		}

        // ===========================================
        // GET: api/tournamentteamsdb/for-tournament/5
        // ===========================================
        [HttpGet("for-tournament/{tournamentId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public IActionResult GetTeamsForTournament(int tournamentId)
        {
            var teams = _teamRepository.GetTeamsForTournament(tournamentId);

            if (!teams.Any())
                return NoContent();

            return Ok(teams);
        }

        // ===========================================
        // POST: api/TournamentTeamsDb
        // ===========================================
        [HttpPost]
		[ProducesResponseType(StatusCodes.Status201Created)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public ActionResult<TournamentTeam> Add([FromBody] TournamentTeam team)
		{
			if (team == null)
				return BadRequest("Team data is required.");

			try
			{
				var addedTeam = _teamRepository.Add(team);
				return CreatedAtAction(nameof(GetById), new { id = addedTeam.Id }, addedTeam);
			}
			catch (Exception ex)
			{
				return BadRequest($"Error adding team: {ex.Message}");
			}
		}

		// ===========================================
		// PUT: api/TournamentTeamsDb/5/agree
		// ===========================================
		[HttpPut("{id}/agree")]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public IActionResult AgreeTeam(int id)
		{
			var team = _teamRepository.GetById(id);
			if (team == null)
				return NotFound($"No team found with id: {id}");

			try
			{
				_teamRepository.AgreeTeam(id);
				return NoContent();
			}
			catch (Exception ex)
			{
				return BadRequest($"Error agreeing team: {ex.Message}");
			}
		}

		// ===========================================
		// DELETE: api/TournamentTeamsDb/5
		// ===========================================
		[HttpDelete("{id}")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public ActionResult<TournamentTeam> Delete(int id)
		{
			var deletedTeam = _teamRepository.Delete(id);
			if (deletedTeam == null)
				return NotFound($"No team found with id: {id}");

			return Ok(deletedTeam);
		}
	}
}

