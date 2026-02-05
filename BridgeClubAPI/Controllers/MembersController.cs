//using BridgeClubLib;
//using BridgeClubLib.Members;
//using Microsoft.AspNetCore.Mvc;

//// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

//namespace BridgeClubAPI.Controllers
//{
//	[Route("api/[controller]")]
//	[ApiController]
//	public class MembersController : ControllerBase
//	{
//		private MemberRepository _memberRepository;

//		public MembersController(MemberRepository memberRepository)
//		{
//			_memberRepository = memberRepository;
//		}
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[ProducesResponseType(StatusCodes.Status204NoContent)]
//		[HttpGet]
//		public ActionResult<IEnumerable<Member>> Get()
//		{
//			var members = _memberRepository.GetAllMembers();
//			if (members == null)
//			{
//				return NoContent(); // 204 No Content
//			}
//			return Ok(members); // 200 OK
//		}

//		// GET api/<MembersController>/5
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[ProducesResponseType(StatusCodes.Status404NotFound)]
//		[HttpGet("{id}")]

//		public ActionResult<Member> Get(int id)
//		{
//			Member? member = _memberRepository.GetById(id);
//			if (member == null)
//			{
//				return NotFound("No such member, id: " + id);
//			}
//			else
//			{
//				return Ok(member);
//			}
//		}

//		// POST api/<MembersController>
//		[ProducesResponseType(StatusCodes.Status201Created)]
//		[ProducesResponseType(StatusCodes.Status400BadRequest)]
//		[HttpPost]
//		public ActionResult<Member> Post([FromBody] CreateMemberDto dto)
//		{
//			// Simpel validering for password
//			if (string.IsNullOrWhiteSpace(dto.Password))
//			{
//				return BadRequest("Password is required.");
//			}

//			var member = new Member
//			{
//				FirstName = dto.FirstName,
//				SurName = dto.SurName,
//				Email = dto.Email,
//				PhoneNumber = dto.PhoneNumber,
//				Address1 = dto.Address1,
//				PostCode = dto.PostCode,
//			};

//			try
//			{
//				var createdMember = _memberRepository.Add(member, dto.Password);
//				return Created("/" + createdMember.Id, createdMember);
//			}
//			catch (InvalidOperationException ex)
//			{
//				return BadRequest(ex.Message);
//			}
//		}
//	}
//}
