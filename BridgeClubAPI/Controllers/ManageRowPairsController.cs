using BridgeClubLib.ManageRowPairs;
using Microsoft.AspNetCore.Mvc;

namespace BridgeClubApi.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ManageRowPairsController : ControllerBase
	{
		private readonly ManageRowPairRepositoryDb _rowPairRepository;

		public ManageRowPairsController(ManageRowPairRepositoryDb rowPairRepository)
		{
			_rowPairRepository = rowPairRepository;
		}

		/// <summary>
		/// Tilføjer et par til en række i turneringen.
		/// </summary>
		/// <param name="pairId">Id for parret</param>
		/// <param name="rowId">Id for rækken</param>
		/// <response code="200">Parret blev tilføjet til rækken</response>
		/// <response code="400">Forkert input eller databasefejl</response>
		[HttpPost("{pairId}/rows/{rowId}")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public IActionResult AddPairToRow(int pairId, int rowId)
		{
			if (pairId <= 0 || rowId <= 0)
				return BadRequest("Ugyldigt par- eller række-ID.");

			try
			{
				_rowPairRepository.AddPairToRow(pairId, rowId);
				return Ok($"Par {pairId} blev tilføjet til række {rowId}.");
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
		/// Fjerner et par fra en række i turneringen.
		/// </summary>
		/// <param name="pairId">Id for parret</param>
		/// <param name="rowId">Id for rækken</param>
		/// <response code="200">Parret blev fjernet fra rækken</response>
		/// <response code="400">Forkert input eller databasefejl</response>
		[HttpDelete("{pairId}/rows/{rowId}")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public IActionResult RemovePairFromRow(int pairId, int rowId)
		{
			if (pairId <= 0 || rowId <= 0)
				return BadRequest("Ugyldigt par- eller række-ID.");

			try
			{
				_rowPairRepository.RemovePairFromRow(pairId, rowId);
				return Ok($"Par {pairId} blev fjernet fra række {rowId}.");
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
