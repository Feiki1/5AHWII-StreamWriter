using Microsoft.AspNetCore.Mvc;

namespace StreamWriter.Web.Controllers
{
    [Route("daily-challenge")]
    [ApiController]
    public class DailyChallengeController : ControllerBase
    {
        private readonly IDailyChallengeTextGenerator _dailyChallengeTextGenerator;

        public DailyChallengeController(IDailyChallengeTextGenerator dailyChallengeTextGenerator)
        {
            _dailyChallengeTextGenerator = dailyChallengeTextGenerator;
        }

        [HttpGet("text")]
        public async Task<IActionResult> GetDailyChallengeText()
        {
            try
            {
                string text = await _dailyChallengeTextGenerator.GetText();
                return Ok(text);
            }
            catch (InvalidOperationException exception)
            {
                return Problem(
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Daily challenge text generation failed.",
                    detail: exception.Message);
            }
        }
    }
}
