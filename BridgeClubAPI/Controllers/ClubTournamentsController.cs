//using BridgeClubLib.ClubTournaments;
//using Microsoft.AspNetCore.Mvc;

//namespace BridgeClubAPI.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class ClubTournamentsController : ControllerBase
//    {
//        private readonly ClubTournamentRepository _tournamentRepository;

//        public ClubTournamentsController(ClubTournamentRepository tournamentRepository)
//        {
//            _tournamentRepository = tournamentRepository;
//        }

//        // GET: api/<ClubTournamentsController>
//        [ProducesResponseType(StatusCodes.Status200OK)]
//        [ProducesResponseType(StatusCodes.Status204NoContent)]
//        [HttpGet]
//        public ActionResult<IEnumerable<ClubTournament>> Get()
//        {
//            var tournaments = _tournamentRepository.GetAll();
//            if (tournaments == null || tournaments.Count == 0)
//            {
//                return NoContent(); // 204 No Content
//            }
//            return Ok(tournaments); // 200 OK
//        }

//        // GET api/<ClubTournamentsController>/5
//        [ProducesResponseType(StatusCodes.Status200OK)]
//        [ProducesResponseType(StatusCodes.Status404NotFound)]
//        [HttpGet("{id}")]
//        public ActionResult<ClubTournament> Get(int id)
//        {
//            ClubTournament? tournament = _tournamentRepository.GetById(id);
//            if (tournament == null)
//            {
//                return NotFound("No such tournament, id: " + id);
//            }
//            return Ok(tournament);
//        }

//        // POST api/<ClubTournamentsController>
//        [ProducesResponseType(StatusCodes.Status201Created)]
//        [ProducesResponseType(StatusCodes.Status400BadRequest)]
//        [HttpPost]
//        public ActionResult<ClubTournament> Post([FromBody] ClubTournament tournament)
//        {
//            try
//            {
//                var createdTournament = _tournamentRepository.Add(tournament);
//                return Created("/" + createdTournament.Id, createdTournament);
//            }
//            catch (InvalidOperationException ex)
//            {
//                return BadRequest(ex.Message);
//            }
//        }


//        //// PUT api/<ClubTournamentsController>/5
//        //[ProducesResponseType(StatusCodes.Status200OK)]
//        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
//        //[ProducesResponseType(StatusCodes.Status404NotFound)]
//        //[HttpPut("{id}")]
//        //public ActionResult<ClubTournament> Put(int id, [FromBody] ClubTournament tournament)
//        //{
//        //	try
//        //	{
//        //		if (tournament.Id != id)
//        //		{
//        //			return BadRequest("Tournament ID mismatch.");
//        //		}

//        //		var updatedTournament = _tournamentRepository.Update(tournament);
//        //		return Ok(updatedTournament);
//        //	}
//        //	catch (InvalidOperationException ex)
//        //	{
//        //		return NotFound(ex.Message);
//        //	}
//        //	catch (ArgumentNullException ex)
//        //	{
//        //		return BadRequest(ex.Message);
//        //	}
//        //	catch (ArgumentOutOfRangeException ex)
//        //	{
//        //		return BadRequest(ex.Message);
//        //	}
//        //	catch (ArgumentException ex)
//        //	{
//        //		return BadRequest(ex.Message);
//        //	}
//        //}

//        // DELETE api/<ClubTournamentsController>/5
//        [ProducesResponseType(StatusCodes.Status200OK)]
//        [ProducesResponseType(StatusCodes.Status404NotFound)]
//        [HttpDelete("{id}")]
//        public ActionResult<ClubTournament> Delete(int id)
//        {
//            ClubTournament? deletedTournament = _tournamentRepository.Delete(id);
//            if (deletedTournament == null)
//            {
//                return NotFound("Tournament not found.");
//            }
//            return Ok(deletedTournament);
//        }
//    }
//}