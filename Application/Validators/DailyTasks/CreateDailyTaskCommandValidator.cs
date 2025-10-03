using Application.Commands.DailyTasks.CreateDailyTask;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Validators.DailyTasks
{
    public class CreateDailyTaskCommandValidator : AbstractValidator<CreateDailyTaskCommand>
    {
        public CreateDailyTaskCommandValidator()
        {

            RuleFor(e => e.Name).NotEmpty().WithMessage("NAME_SHOULD_NOT_BE_EMPTY");
            RuleFor(e=>e.Description).NotEmpty().WithMessage("DESCRIPTION_SHOULD_NOT_BE_EMPTY");
            RuleFor(e => e.TaskStatusId).NotEmpty().WithMessage("NO_SELECTED_STATUS");
            RuleFor(e => e.CategoriesId).NotEmpty().WithMessage("NO_SELECTED_CATEGORY");
            RuleFor(e => e.PriorityId).NotEmpty().WithMessage("NO_SELECTED_PRIORITY");




        }
    }
}
