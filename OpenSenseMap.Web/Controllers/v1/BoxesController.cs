using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using ServiceContracts;
using ServiceContracts.DTO;

namespace OpenSenseMap.Web.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{api-version:apiVersion}/[controller]")]
    [ApiController]
    public class BoxesController : ControllerBase
    {
        private readonly ISenseBoxCreation _senseBoxCreation;
        private readonly ISenseBoxRetrievalById _senseBoxRetrievalById;

        public BoxesController(ISenseBoxCreation senseBoxCreation, ISenseBoxRetrievalById senseBoxRetrievalById)
        {
            _senseBoxCreation = senseBoxCreation;
            _senseBoxRetrievalById = senseBoxRetrievalById;
        }

        [HttpPost("NewSenseBox")]
        public async Task<IActionResult> NewSenseBox([FromBody] CreateNewSenseBoxRequest createNewSenseBoxRequest)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var response = await _senseBoxCreation.CreateNewSenseBox(createNewSenseBoxRequest);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("GetSenseBoxById/{senseBoxId:required}")]
        public async Task<IActionResult> GetSenseBoxById(string senseBoxId, [FromQuery] string? format)
        {
            var getSenseBoxByIdRequest = new GetSenseBoxByIdRequest
            {
                SenseBoxId = senseBoxId,
                Format = format
            };

            try
            {
                var response = await _senseBoxRetrievalById.GetSenseBoxById(getSenseBoxByIdRequest);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
