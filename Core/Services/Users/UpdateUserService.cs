using BusinessEntities;
using Common;
using Core.Factories;
using Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Core.Services.Users
{
    [AutoRegister]
    public class UpdateUserService : IUpdateUserService
    {
        private readonly IUserRepository _userRepository;

        public UpdateUserService( IUserRepository userRepository)
        {

            _userRepository = userRepository;
            
        }
        public void Update(User user, string name, string email, int age, UserTypes type, decimal? annualSalary, IEnumerable<string> tags)
        {
            if (_userRepository.Get(null,null, email).ToList()
                .Any(c => c.Id != user.Id && c.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ArgumentException("User with given email already exists.");
            }
            user.SetName(name);
            user.SetEmail(email);
            user.SetType(type);
            user.SetMonthlySalary((annualSalary.HasValue ? annualSalary.Value : 0) / 12);
            user.SetAge(age);           
            user.SetTags(tags);
        }
    }
}