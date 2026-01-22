using AppointmentAPI.Data;
using AppointmentAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace AppointmentAPI.Repository
{
    public class UserRepository
    {
        private readonly AppDbContext appDbContext;

        public UserRepository(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        public async Task<User>? GetUserByEmailAsync(string email)
        {
            var user =  await appDbContext.Users.FirstOrDefaultAsync(u => u.Email == email);
            return user!;
            
        }

        public async Task<User> CreateUserAsync(User user)
        {
            var result = await appDbContext.Users.AddAsync(user);
            await appDbContext.SaveChangesAsync();
            return result.Entity;
        }
    }
}
