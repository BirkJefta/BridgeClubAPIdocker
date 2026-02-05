using BridgeClubLib.Clubs;
using BridgeClubLib.Members;
using BridgeClubLib.Memberships;
using BridgeClubLib.TournamentTeams;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Data.SqlClient;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BridgeClubAPI.Controllers {
    [Route("api/[controller]")]
    [ApiController] 
    public class MembershipsController : ControllerBase { 

        private readonly MembershipRepositoryDb _membershipRepositoryDb;

        public MembershipsController(MembershipRepositoryDb membershipRepository)
        {
            _membershipRepositoryDb = membershipRepository;
        }

        //// GET api/<MembershipsController>/5
        [HttpGet("{MemberId}/{ClubId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Membership> GetById(int MemberId, int ClubId)
        {
            var membership = _membershipRepositoryDb.GetById(MemberId, ClubId);
            if (membership == null)
                return NotFound($"No membership found with id: {MemberId}, {ClubId}");

            return Ok(membership);
        }
        //post api/<MembershipsController>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<Membership> Add([FromBody] Membership membership)
        {
            if (membership == null)
                return BadRequest("membership data is required.");

            try
            {
                var addedMembership = _membershipRepositoryDb.Add(membership);
                return CreatedAtAction(nameof(GetById), new { memberId = membership.MemberId, membership.ClubId }, addedMembership);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error adding membership: {ex.Message}");
            }
        }


        // POST api/<MembershipsController>/bulk
        [HttpPost("batch")]
        [ProducesResponseType(StatusCodes.Status201Created)]           // only if all were added successfully
        [ProducesResponseType(StatusCodes.Status207MultiStatus)]  // When some were added and some failed
        [ProducesResponseType(StatusCodes.Status400BadRequest)] 
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<List<Membership>> AddBatch([FromBody] List<Membership> memberships)
        {
            if (memberships == null || memberships.Count == 0)
            {
                return BadRequest("Ingen memberships blev sendt.");
            }
            try
            {
                List<Membership> failedToAdd = _membershipRepositoryDb.AddBatch(memberships);
                if (failedToAdd.Count == 0)
                {
                    //successfully added all memberships
                    return Created("", memberships);
                }
                else
                {
                    // some memberships failed to add
                    return StatusCode(207, new
                    {
                        Message = "These members weren't added because of an error",
                        FailedMemberships = failedToAdd
                    });
                }
            }
            catch (Exception ex)
            {
                return BadRequest("Something went wrong while trying to add the batch");
            }

        }



        //Put
        [HttpPut("{MemberId}/{ClubId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<MembershipDTO> Update([FromBody] MembershipDTO NewMembership, int MemberId, int ClubId)
        {

            try
            {
                _membershipRepositoryDb.Update(NewMembership, MemberId, ClubId);
                return NoContent();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 50001)
                {
                    return BadRequest(ex.Message);
                }

                if (ex.Number == 50002)
                {
                    return NotFound(ex.Message);
                }

                return BadRequest($"Database error: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error updating membership: {ex.Message}");
            }
        }

        /// <param name="StartDate" example="2024-05-27">Startdato i formatet YYYY-MM-DD</param>
        [HttpDelete("{MemberId}/{ClubId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult Delete(int MemberId, int ClubId, [FromQuery, BindRequired] DateTime StartDate)
        {
            try
            {
                _membershipRepositoryDb.Delete(StartDate, MemberId, ClubId);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 50001)
                {
                    return BadRequest(ex.Message); 
                }

                if (ex.Number == 50003) 
                {
                    return NotFound(ex.Message); 
                }

                return BadRequest($"Database error: {ex.Message}");
            }
            catch (Exception ex)
            {
                return BadRequest($"Unexpected error: {ex.Message}");
            }



            return Ok();
        }
    }
}
