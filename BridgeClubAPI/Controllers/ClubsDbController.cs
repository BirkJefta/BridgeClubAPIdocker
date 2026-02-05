using BridgeClubLib.Clubs;
using BridgeClubLib.Members;
using Microsoft.AspNetCore.Mvc;

namespace BridgeClubAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClubsDbController : ControllerBase
    {
        private readonly ClubRepositoryDb _clubRepositoryDb;

        public ClubsDbController(ClubRepositoryDb clubRepositoryDb)
        {
            _clubRepositoryDb = clubRepositoryDb;
        }

        // ===========================================
        // GET: api/clubsdb
        // ===========================================
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult<IEnumerable<Club>> Get()
        {
            var clubs = _clubRepositoryDb.GetAllClubs();
            if (clubs == null || clubs.Count == 0)
                return NoContent();
            return Ok(clubs);
        }

        // ===========================================
        // GET: api/membersdb/{id}
        // ===========================================
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Club> Get(int id)
        {
            var club = _clubRepositoryDb.GetById(id);
            if (club == null)
                return NotFound($"No such club, id: {id}");
            return Ok(club);
        }

        // ===========================================
        // GET: api/clubs/{clubId}/members
        // ===========================================
        [HttpGet("{clubId}/members")]
        public IActionResult GetClubMembers(int clubId)
        {
            var members = _clubRepositoryDb.GetClubMembers(clubId);
            if (members == null || members.Count == 0)
                return NotFound("Ingen medlemmer fundet for denne klub.");

            return Ok(members);
        }

        // ===========================================
        // POST: api/membersdb
        // ===========================================
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<Club> Post([FromBody] CreateClubDto dto)
        {
            if (dto == null)
                return BadRequest("Club data is required.");

            var club = new Club
            {
                NameofClub = dto.Name,
                Address1 = dto.Address,
                Email = dto.Email,
                Gameday = dto.Gameday,
            };

            try
                {
                var added = _clubRepositoryDb.Add(club);
                return CreatedAtAction(nameof(Get), new { id = added.Id }, added);
            }
            catch (ArgumentException ex)
            {
                return BadRequest($"Validation error: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest($"Error creating member: {ex.Message}");
            }

        }

        // ===========================================
        // Delete: api/membersdb
        // ===========================================
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Club> Delete(int id)
        {
            var club = _clubRepositoryDb.Delete(id);
            if (club == null)
                return NotFound($"No such club, id: {id}");
            return Ok(club);
        }

        // ===========================================
        // Put: api/membersdb
        // ===========================================
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<Club> Put(int id, [FromBody] CreateClubDto dto)
        {
            if (dto == null)
                return BadRequest("Club data is required.");
            var club = new Club
            {
                Id = id,
                NameofClub = dto.Name,
                Address1 = dto.Address,
                Email = dto.Email,
                Gameday = dto.Gameday,
            };
            try
            {
                var updatedClub = _clubRepositoryDb.Update(club);
                return Ok(updatedClub);
            }
            catch (ArgumentException ex)
            {
                return BadRequest($"Validation error: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest($"Error updating club: {ex.Message}");
            }
        }
    }
}
