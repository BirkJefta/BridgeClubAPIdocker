using BridgeClubLib.ManageTournamentRows;
using Microsoft.AspNetCore.Mvc;

namespace BridgeClubApi.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class ManageTournamentRowsController : ControllerBase
	{
		private readonly ManageTournamentRowRepositoryDb _repository;

		public ManageTournamentRowsController(ManageTournamentRowRepositoryDb repository)
		{
			_repository = repository;
		}

		/// <summary>
		/// Tilføjer en række til en turnering i databasen.
		/// </summary>
		/// <param name="tournamentId">Turnerings-ID</param>
		/// <response code="204">Række blev tilføjet til turneringen</response>
		/// <response code="400">Forkert input eller databasefejl</response>
		[HttpPost("{tournamentId}")]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public IActionResult AddRowToTournament(int tournamentId)
		{
			if (tournamentId <= 0)
				return BadRequest("Invalid tournament ID.");

			try
			{
				_repository.AddRowToTournament(tournamentId);
				return NoContent(); // 204 når handlingen er udført uden returdata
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
		/// Fjerner en række fra en turnering i databasen.
		/// </summary>
		/// <param name="tournamentId">Turnerings-ID</param>
		/// <response code="204">Række blev fjernet fra turneringen</response>
		/// <response code="400">Forkert input eller databasefejl</response>
		[HttpDelete("{tournamentId}")]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public IActionResult RemoveRowFromTournament(int tournamentId)
		{
			if (tournamentId <= 0)
				return BadRequest("Invalid tournament ID.");

			try
			{
				_repository.RemoveRowFromTournament(tournamentId);
				return NoContent(); // 204 OK når handlingen lykkes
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

