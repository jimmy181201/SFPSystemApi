using Microsoft.EntityFrameworkCore;
using WebApis.Data;
using WebApis.Model;

namespace WebApis.Repository
{
    public class OnBoardingRepo : IOnboarding
    {
        private readonly ApiDbContext dbContext;
        public OnBoardingRepo(ApiDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public async Task createAdvisor(CreateAdvisorDTO objAdvisor, int adminUserId)
        {
            bool isExist =  await dbContext.tblUserDetails.AnyAsync(x => x.UserName == objAdvisor.UserName);

            if (isExist)
            {
                throw new Exception("USER ALLREADY EXIST !");
            }
            using var transaction = dbContext.Database.BeginTransaction();
            try
            {
                // Adding procces in user table 
                var user = new UsersEntity()
                {
                    UserName = objAdvisor.UserName,
                    Password = objAdvisor.Password,   // hash later
                    Role = "Advisor",
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow

                };
                await  dbContext.tblUserDetails.AddAsync(user);
                await  dbContext.SaveChangesAsync();

                //Adding Process in adivisor table 

                var advisor = new AdvisorEntity
                {
                    UserId = user.UserId,
                    CreatedByAdminId = adminUserId,
                    Name = objAdvisor.Name,
                    Email = objAdvisor.Email,
                    Mobile = objAdvisor.Mobile,
                    CreatedDate = DateTime.UtcNow
                };
                await  dbContext.tblAdvisorDetails.AddAsync(advisor);
                await dbContext.SaveChangesAsync();
                await transaction.CommitAsync();



            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw;


            }

           
        }
    }
}
