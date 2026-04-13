using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyBuddy.Application.Features.Progress.Commands.SaveProgress;
using StudyBuddy.Application.Features.Progress.Queries.GetUserProgress;
using StudyBuddy.Application.Features.Progress.Queries.GetUserProgressSummary;

namespace StudyBuddy.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProgressController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProgressController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] SaveProgressCommand command)
        {
            var id = await _mediator.Send(command);
            return Ok(new { progressId = id });
        }

        [HttpGet("user/{userId:int}")]
        public async Task<IActionResult> GetUserProgress(int userId)
        {
            var result = await _mediator.Send(new GetUserProgressQuery { UserId = userId });
            return Ok(result);
        }

        [HttpGet("user/{userId:int}/summary")]
        public async Task<IActionResult> GetUserSummary(int userId)
        {
            var result = await _mediator.Send(new GetUserProgressSummaryQuery { UserId = userId });
            return Ok(result);
        }
    }
}
