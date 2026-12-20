using FluentValidation;
using NVProjectLab.Application.DTOs.Users;

namespace NVProjectLab.Application.Validators.Users;

public class UpdateUserRoleDtoValidator
    : AbstractValidator<UpdateUserRoleDto>
{
    public UpdateUserRoleDtoValidator()
    {
        RuleFor(x => x.Role)
            .IsInEnum()
            .WithMessage("Invalid user role.");
    }
}