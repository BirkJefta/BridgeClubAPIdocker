using BridgeClubLib.ManageRowTeams;
using Microsoft.AspNetCore.Mvc;

namespace BridgeClubApi.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class ManageRowTeamsController : ControllerBase
	{
		private readonly ManageRowTeamRepositoryDb _repository;

		public ManageRowTeamsController(ManageRowTeamRepositoryDb repository)
		{
			_repository = repository;
		}

		/// <summary>
		/// Tilføjer et team til en række i turneringen.
		/// </summary>
		/// <param name="teamId">ID på teamet</param>
		/// <param name="rowId">ID på rækken</param>
		/// <response code="200">Team blev tilføjet til rækken</response>
		/// <response code="400">Forkert input eller databasefejl</response>
		[HttpPost("{teamId}/add/{rowId}")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public IActionResult AddTeamToRow(int teamId, int rowId)
		{
			if (teamId <= 0 || rowId <= 0)
				return BadRequest("Ugyldigt team- eller række-ID.");

			try
			{
				_repository.AddTeamToRow(teamId, rowId);
				return Ok($"Team {teamId} blev tilføjet til række {rowId}.");
			}
			catch (InvalidOperationException ex)
			{
				return BadRequest($"Operation error: {ex.Message}");
			}
			catch (Exception ex)
			{
				return BadRequest($"Unexpected error: {ex.Message}");
			}
		}

		/// <summary>
		/// Fjerner et team fra en række i turneringen.
		/// </summary>
		/// <param name="teamId">ID på teamet</param>
		/// <param name="rowId">ID på rækken</param>
		/// <response code="200">Team blev fjernet fra rækken</response>
		/// <response code="400">Forkert input eller databasefejl</response>
		[HttpDelete("{teamId}/remove/{rowId}")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public IActionResult RemoveTeamFromRow(int teamId, int rowId)
		{
			if (teamId <= 0 || rowId <= 0)
				return BadRequest("Ugyldigt team- eller række-ID.");

			try
			{
				_repository.RemoveTeamFromRow(teamId, rowId);
				return Ok($"Team {teamId} blev fjernet fra række {rowId}.");
			}
			catch (InvalidOperationException ex)
			{
				return BadRequest($"Operation error: {ex.Message}");
			}
			catch (Exception ex)
			{
				return BadRequest($"Unexpected error: {ex.Message}");
			}
		}
	}
}
