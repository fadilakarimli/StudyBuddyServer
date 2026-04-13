using MediatR;
using StudyBuddy.Application.DTOs;
using StudyBuddy.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudyBuddy.Application.Features.Users.Queries.GetUsers
{
    public class GetUsersQuery : IRequest<List<UserDto>>
    {
    }
}
