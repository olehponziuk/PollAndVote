using MediatR;
using Microsoft.AspNetCore.Mvc;
using VoteAndPoll.Application.Features.Polls.Commands;
using VoteAndPoll.Application.Features.Polls.Queries.GetAllPolls;
using VoteAndPoll.Application.Features.Polls.Queries.GetOnePoll;

namespace VoteAndPoll.Controllers;

[Route("polls")]
public class MangePollsController : ControllerBase
{
    private readonly IMediator _mediator;

    public MangePollsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [Route("new/")]
    [HttpPost]
    public async Task<ActionResult> CreateNewPoll([FromBody]CreatePollCommand request)
    {
        var response = await _mediator.Send(request);
        return Ok(new
        {
            success = true,
            pollId = response
        });
    }
    
    [Route("get/many")]
    [HttpGet]
    public async Task<ActionResult> GetMany([FromQuery]GetAllPollsQuery request)
    {
        var response = await _mediator.Send(request);
        return Ok(new
        {
            success = true,
            data = response
        });
    }
    
    [Route("get/one")]
    [HttpGet]
    public async Task<ActionResult> GetOne([FromQuery]GetOneQuery request)
    {
        var response = await _mediator.Send(request);
        return Ok(new
        {
            success = true,
            data = response
        });
    }
}
