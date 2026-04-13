using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyBuddy.Application.DTOs;
using StudyBuddy.Application.Features.AI.Commands.DeleteQuiz;
using StudyBuddy.Application.Features.AI.Commands.GenerateQuiz;
using StudyBuddy.Application.Features.AI.Commands.SubmitQuiz;
using StudyBuddy.Application.Features.AI.Queries.GenerateChat;
using StudyBuddy.Application.Features.AI.Queries.GenerateLesson;
using StudyBuddy.Application.Features.AI.Queries.GetUserQuizById;
using StudyBuddy.Application.Features.AI.Queries.GetUserQuizzes;
using StudyBuddy.Application.Features.AI.Queries.GetQuizResult;

namespace StudyBuddy.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AIController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AIController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("lesson")]
        public async Task<IActionResult> GenerateLesson([FromBody] GenerateLessonQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost("quiz")]
        public async Task<IActionResult> GenerateQuiz([FromBody] GenerateQuizCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPost("quiz/submit")]
        public async Task<IActionResult> SubmitQuiz([FromBody] SubmitQuizCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("quiz/user/{userId:int}/{quizId:int}")]
        public async Task<IActionResult> DeleteQuiz(int userId, int quizId)
        {
            var isDeleted = await _mediator.Send(new DeleteQuizCommand
            {
                UserId = userId,
                QuizId = quizId
            });

            if (!isDeleted)
            {
                return NotFound(new { message = "Quiz tapılmadı" });
            }

            return Ok(new { message = "Quiz silindi" });
        }

        [HttpGet("quiz/user/{userId:int}")]
        public async Task<IActionResult> GetUserQuizzes(int userId)
        {
            var result = await _mediator.Send(new GetUserQuizzesQuery { UserId = userId });
            return Ok(result);
        }

        [HttpGet("quiz/user/{userId:int}/{quizId:int}")]
        public async Task<IActionResult> GetUserQuizById(int userId, int quizId)
        {
            var result = await _mediator.Send(new GetUserQuizByIdQuery
            {
                UserId = userId,
                QuizId = quizId
            });

            return Ok(result);
        }

        [HttpGet("quiz/result/user/{userId:int}/{quizId:int}")]
        public async Task<IActionResult> GetQuizResult(int userId, int quizId)
        {
            var result = await _mediator.Send(new GetQuizResultQuery
            {
                UserId = userId,
                QuizId = quizId
            });

            return Ok(result);
        }

        [HttpPost("chat")]
        public async Task<IActionResult> Chat([FromBody] ChatRequestDto request)
        {
            var result = await _mediator.Send(new GenerateChatQuery
            {
                Message = request.Message
            });

            return Ok(result);
        }
    }
}
