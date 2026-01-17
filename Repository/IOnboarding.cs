using WebApis.Model;

namespace WebApis.Repository
{
    public interface IOnboarding
    {
        public  Task createAdvisor(CreateAdvisorDTO objAdvisor, int adminUserId);
    }
}
