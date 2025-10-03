using Application.Commands.DailyTasks.ChangeStatusDailyTask;
using Application.Commands.DailyTasks.CreateDailyTask;
using Application.Commands.DailyTasks.DeleteDailyTask;
using Application.Commands.DailyTasks.UpdateDailyTask;
using Application.Dtos;
using Application.Queries.DailyTasks.GetAll;
using Application.Queries.DailyTasks.GetById;
using Application.Queries.DailyTasks.Search;
using Domain.Entites;
using Domain.Utils;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Authorizations;
using Presentation.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [Route("api/daily-task")]
    public class DailyTaskController : BaseApiController
    {
        public DailyTaskController(ISender sender) : base(sender)
        {
        }
        [Authorize]
        [HttpGet("get-all")]
        public async Task<IActionResult> GetAllDailyTasks([FromQuery]GetAllDailyTaskQuery query, CancellationToken cancellationToken)
        {
            var response =await _sender.Send(query);
            return Ok(response);
        }
  
        [Authorize]
        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetDailyTaskById([FromQuery]GetDailyTaskQuery query,CancellationToken cancellationToken)
        {
            Result<DailyTask> response =await _sender.Send(query);
           
            return Ok(response);
        }

        [Authorize]
        [HttpPost("create")]
        public async Task<IActionResult>CreateDailyTask(CreateNewDailyTaskDto dto,CancellationToken cancellationToken)
        {
            // Extract user id from token
            var userId = GetUserIdFromToken();
            var enrichedCommand = new CreateDailyTaskCommand
            {
                UserId= userId,
                Name = dto.Name,
                Description = dto.Description,
                PriorityId = dto.PriorityId,
                TaskStatusId = dto.TaskStatusId,
                CategoriesId = dto.CategoriesId
            };

            Result<DailyTaskDto> response =await _sender.Send(enrichedCommand);
            
            return Ok(response);

        }
        [Authorize(Policy = "Owner")]
        [HttpPost("update")]
        public async Task<IActionResult> UpdateDailyTask(UpdateDailyTaskDto update, CancellationToken cancellationToken)
        {
            var userId= GetUserIdFromToken();
            var command = new UpdateDailyTaskCommand
            {
                CategoriesId = update.CategoriesId,
                PriorityId = update.PriorityId,
                TaskStatusId = update.TaskStatusId,
                UserId = userId,
                Description = update.Description,
                Id = update.Id,
                Name = update.Name,
            };
            var response = await _sender.Send(command);

            return Ok(response);
        }
        [Authorize(Policy="Owner")]
        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteDailyTask(DeleteDailyTaskDto delete, CancellationToken cancellationToken)
        {
            var userId= GetUserIdFromToken();
            var command = new DeleteDailyTaskCommand
            {
                UserId = userId,
                DailyTaskId = delete.DailyTaskId,
            };
            var response = await _sender.Send(command);
            return Ok(response);
        }

        [Authorize(Policy = "Owner")]

        [HttpPost("change-status")]
        public async Task<IActionResult> ChangeStatusDailyTask(ChangeStatusDailyTaskDto change, CancellationToken cancellationToken)
        {
            var userId= GetUserIdFromToken();
            var command = new ChangeStatusDailyTaskCommand
            {
DailyTaskId= change.DailyTaskId,
StatusId= change.StatusId,
UserId= userId,
            };
            var response = await _sender.Send(command);
            return Ok(response);
        }

        [Authorize]
        [HttpPost("filter")]
        public async Task<IActionResult> Search( FilterDailyTaskQuery query, CancellationToken cancellationToken)
        {
            var response = await _sender.Send(query);
            return Ok(response);
        }
        private int GetUserIdFromToken()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                throw new UnauthorizedAccessException("UserId not found in token");

            return int.Parse(userIdClaim.Value);
        }
    }
}
