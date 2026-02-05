using BridgeClubLib;
using BridgeClubLib.Members;
using Microsoft.AspNetCore.Mvc;

namespace BridgeClubApi.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class MembersDbController : ControllerBase
	{
		private readonly MemberRepositoryDb _memberRepositoryDb;

		public MembersDbController(MemberRepositoryDb memberRepositoryDb)
		{
			_memberRepositoryDb = memberRepositoryDb;
		}

		// ===========================================
		// GET: api/membersdb
		// ===========================================
		[HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		public ActionResult<IEnumerable<Member>> Get()
		{
			var members = _memberRepositoryDb.GetAll();
			if (members == null || members.Count == 0)
				return NoContent();

			return Ok(members);
		}

		// ===========================================
		// GET: api/membersdb/{id}
		// ===========================================
		[HttpGet("{id}")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public ActionResult<Member> Get(int id)
		{
			var member = _memberRepositoryDb.GetById(id);
			if (member == null)
				return NotFound($"No such member, id: {id}");

			return Ok(member);
		}

		// ===========================================
		// POST: api/membersdb
		// ===========================================
		[HttpPost]
		[ProducesResponseType(StatusCodes.Status201Created)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public ActionResult<Member> Post([FromBody] CreateMemberDto dto)
		{
			if (dto == null)
				return BadRequest("Member data is required.");

			if (string.IsNullOrWhiteSpace(dto.Password))
				return BadRequest("Password is required.");

			var member = new Member
			{
				FirstName = dto.FirstName,
				SurName = dto.SurName,
				Email = dto.Email,
				PhoneNumber = dto.PhoneNumber,
				Address1 = dto.Address1,
				PostCode = dto.PostCode,
				DateOfBirth = dto.DateOfBirth,
				HAC = dto.HAC
            };

			try
			{
				var createdMember = _memberRepositoryDb.Add(member, dto.Password);
				return CreatedAtAction(nameof(Get), new { id = createdMember.Id }, createdMember);
			}
			catch (InvalidOperationException ex)
			{
				return BadRequest($"Error creating member: {ex.Message}");
			}
			catch (Exception ex)
			{
				return BadRequest($"Unexpected error: {ex.Message}");
			}
		}

		[HttpDelete("{id}")]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public ActionResult Delete(int id)
		{
			try
			{
				_memberRepositoryDb.Delete(id);
				return NoContent();
			}
			catch (InvalidOperationException ex)
			{
				return NotFound(ex.Message);
			}
			catch (Exception ex)
			{
				return BadRequest($"Error deleting member: {ex.Message}");
            }
        }
    }
}
