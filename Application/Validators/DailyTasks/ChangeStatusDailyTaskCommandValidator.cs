using Application.Commands.DailyTasks.ChangeStatusDailyTask;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Validators.DailyTasks
{
    public class ChangeStatusDailyTaskCommandValidator : AbstractValidator<ChangeStatusDailyTaskCommand>
    {
        public ChangeStatusDailyTaskCommandValidator()
        {
            RuleFor(e => e.StatusId).NotEmpty().WithMessage("NO_STATUS");
        }
    }
}
