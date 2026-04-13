using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudyBuddy.Application.Features.Users.Commands.CreateUser
{
    public class CreateUserCommand : IRequest<string>
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
