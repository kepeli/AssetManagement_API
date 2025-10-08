using System.Security.Claims;

namespace Asset_Management_Application.Services.Staff
{
    public class StaffService : IStaffService
    {
        private IHttpContextAccessor _httpContextAccessor;

        public StaffService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string GetCurrentUserName()
        {
            if(_httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated == true)
            {
                return _httpContextAccessor.HttpContext.User.Identity.Name;
            }
            return null;
        }

        // Get User ID
        //public string GetCurrentUserId()
        //{
        //    if (_httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated == true)
        //    {
        //        return _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        //    }
        //    return null;
        //}
    }
}
