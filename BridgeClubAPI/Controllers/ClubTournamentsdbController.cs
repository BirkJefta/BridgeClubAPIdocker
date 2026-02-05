using BridgeClubLib.ClubTournaments;
using Microsoft.AspNetCore.Mvc;

namespace BridgeClubApi.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class ClubTournamentsDbController : ControllerBase
	{
		private readonly ClubTournamentRepositoryDb _tournamentRepository;

		public ClubTournamentsDbController(ClubTournamentRepositoryDb tournamentRepository)
		{
			_tournamentRepository = tournamentRepository;
		}

        // -------------------------------------------------------------
        // GET ALL TOURNAMENTS
        // -------------------------------------------------------------
        //[HttpGet]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status204NoContent)]
        //public ActionResult<IEnumerable<ClubTournament>> GetAll()
        //{
        //	var tournaments = _tournamentRepository.GetAll();
        //	if (tournaments.Count == 0)
        //		return NoContent();

        //	return Ok(tournaments);
        //}
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult<List<ClubTournamentReadDto>> GetAll()
        {
            return Ok(_tournamentRepository.GetAll());
        }

        // -------------------------------------------------------------
        // GET TOURNAMENT BY ID
        // -------------------------------------------------------------
  //      [HttpGet("{id}")]
		//[ProducesResponseType(StatusCodes.Status200OK)]
		//[ProducesResponseType(StatusCodes.Status404NotFound)]
		//public ActionResult<ClubTournament> GetById(int id)
		//{
		//	var tournament = _tournamentRepository.GetById(id);
		//	if (tournament == null)
		//		return NotFound($"No tournament found with id: {id}");

		//	return Ok(tournament);
		//}

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetById(int id)
        {
            var tournament = _tournamentRepository.GetById(id);
            if (tournament == null)
                return NotFound();

            return Ok(tournament);
        }

        // -------------------------------------------------------------
        // GET ALL PAIRS TOURNAMENTS
        // -------------------------------------------------------------
        [HttpGet("pairs")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		public ActionResult<IEnumerable<ClubTournament>> GetAllPairs()
		{
			var tournaments = _tournamentRepository.GetAllPairs();
			if (tournaments.Count == 0)
				return NoContent();

			return Ok(tournaments);
		}

		// -------------------------------------------------------------
		// GET TOURNAMENT ROWS WITH PAIRS
		// -------------------------------------------------------------
		[HttpGet("pairs/{tournamentId}/rows")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public ActionResult<ClubTournamentPairDTO> GetTournamentRowsWithPairs(int tournamentId)
		{
			var dto = _tournamentRepository.GetTournamentRowsWithPairs(tournamentId);
			if (dto == null)
				return NotFound($"No pair data found for tournament ID {tournamentId}");

			return Ok(dto);
		}

		// -------------------------------------------------------------
		// GET ALL TEAMS TOURNAMENTS
		// -------------------------------------------------------------
		[HttpGet("teams")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		public ActionResult<IEnumerable<ClubTournament>> GetAllTeams()
		{
			var tournaments = _tournamentRepository.GetAllTeams();
			if (tournaments.Count == 0)
				return NoContent();

			return Ok(tournaments);
		}

		// -------------------------------------------------------------
		// GET TOURNAMENT ROWS WITH TEAMS
		// -------------------------------------------------------------
		[HttpGet("teams/{tournamentId}/rows")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public ActionResult<ClubTournamentTeamDTO> GetTournamentRowsWithTeams(int tournamentId)
		{
			var dto = _tournamentRepository.GetTournamentRowsWithTeams(tournamentId);
			if (dto == null)
				return NotFound($"No team data found for tournament ID {tournamentId}");

			return Ok(dto);
		}

        //// -------------------------------------------------------------
        //// ADD NEW TOURNAMENT
        //// -------------------------------------------------------------
        //[HttpPost]
        //[ProducesResponseType(StatusCodes.Status201Created)]
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //public ActionResult<ClubTournament> Add([FromBody] ClubTournament tournament)
        //{
        //	try
        //	{
        //		var added = _tournamentRepository.Add(tournament);
        //		return CreatedAtAction(nameof(GetById), new { id = added.Id }, added);
        //	}
        //	catch (ArgumentException ex)
        //	{
        //		return BadRequest($"Validation error: {ex.Message}");
        //	}
        //	catch (Exception ex)
        //	{
        //		return BadRequest($"Error adding tournament: {ex.Message}");
        //	}
        //}

        // -------------------------------------------------------------
        // ADD NEW TOURNAMENT DTO
        // -------------------------------------------------------------
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult CreateTournament([FromBody] TournamentCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var tournament = new ClubTournament
                {
                    TournamentName = dto.TournamentName,
                    TournamentDescription = dto.TournamentDescription,
                    Location = dto.Location,
                    TournamentFormat = dto.TournamentFormat,
                    ClubId = dto.ClubId,
                    MasterPointTypeId = dto.MasterPointTypeId,
                    TournamentDates = dto.TournamentDates,
                    RoundFormatId = dto.RoundFormatId
                };

                var created = _tournamentRepository.Add(tournament);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = created.Id },
                    created
                );
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }



        // -------------------------------------------------------------
        // UPDATE EXISTING TOURNAMENT
        // -------------------------------------------------------------
        [HttpPut("{id}")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public ActionResult<ClubTournament> Update(int id, [FromBody] ClubTournament tournament)
		{
			if (id != tournament.Id)
				return BadRequest("Tournament ID mismatch.");

			var existing = _tournamentRepository.GetById(id);
			if (existing == null)
				return NotFound($"No tournament found with id: {id}");

			try
			{

                var updated = _tournamentRepository.Update(tournament);

				return Ok(updated);
			}
			catch (Exception ex)
			{
				return BadRequest($"Error updating tournament: {ex.Message}");
			}
		}

		// -------------------------------------------------------------
		// DELETE TOURNAMENT
		// -------------------------------------------------------------
		//[HttpDelete("{id}")]
		//[ProducesResponseType(StatusCodes.Status200OK)]
		//[ProducesResponseType(StatusCodes.Status404NotFound)]
		//public ActionResult<ClubTournament> Delete(int id)
		//{
		//	var deleted = _tournamentRepository.Delete(id);
		//	if (deleted == null)
		//		return NotFound($"No tournament found with id: {id}");

		//	return Ok(deleted);
		//}

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Delete(int id)
        {
            bool deleted = _tournamentRepository.Delete(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
