using Application.Abstractions;
using Application.Dtos;
using Domain.Abstractions;
using Domain.IRepositories;
using Domain.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Application.Commands.DailyTasks.DeleteDailyTask
{
    public class DeleteDailyTaskCommandHandler : ICommandHandler<DeleteDailyTaskCommand, Result<bool>>
    {

        private readonly IDailyTaskRepository _dailyTaskRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteDailyTaskCommandHandler(IDailyTaskRepository dailyTaskRepository, IUnitOfWork unitOfWork)
        {
            _dailyTaskRepository = dailyTaskRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<bool>> Handle(DeleteDailyTaskCommand command, CancellationToken cancellationToken)
        {
            var dailyTask1 = await _dailyTaskRepository.GetByIdWithDetails(command.DailyTaskId);
            if (dailyTask1.User.Id != command.UserId)
            {
                return Result<bool>.Error("YOU_ARE_NOT_THE_OWNER_FOR_THIS_TASK", false);
            }

            var dailyTask = _dailyTaskRepository.GetById(command.DailyTaskId);
            if (dailyTask == null)
            {
                return Result<bool>.Error("DAILY_TASK_DOES_NOT_EXIST", false);
            }
            _dailyTaskRepository.Delete(command.DailyTaskId);
            await _unitOfWork.SaveChangesAsync();
            return Result<bool>.Ok("DAILY_TASK_DELETED_SUCCESSFULLY", true);
        }

    }
}
