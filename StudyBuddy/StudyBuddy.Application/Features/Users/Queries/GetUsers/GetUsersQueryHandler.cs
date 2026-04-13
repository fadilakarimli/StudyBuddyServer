using AutoMapper;
using MediatR;
using StudyBuddy.Application.DTOs;
using StudyBuddy.Application.Interfaces;
using StudyBuddy.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudyBuddy.Application.Features.Users.Queries.GetUsers
{
    public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, List<UserDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public GetUsersQueryHandler(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<List<UserDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
        {
            var users = await _userRepository.GetAllAsync();

            return _mapper.Map<List<UserDto>>(users);
        }
    }
}
