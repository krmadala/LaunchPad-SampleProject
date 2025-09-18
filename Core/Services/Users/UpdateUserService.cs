using System.Collections.Generic;
using BusinessEntities;
using Common;

namespace Core.Services.Users
{
    [AutoRegister(AutoRegisterTypes.Singleton)]
    public class UpdateUserService : IUpdateUserService
    {
        public void Update(User user, string name, string email, int age, UserTypes type, decimal? annualSalary, IEnumerable<string> tags)
        {
            user.SetName(name);
            user.SetEmail(email);
            user.SetType(type);
            user.SetMonthlySalary((annualSalary.HasValue ? annualSalary.Value : 0) / 12);
            user.SetAge(age);           
            user.SetTags(tags);
        }
    }
}