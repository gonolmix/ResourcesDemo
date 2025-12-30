using Microsoft.AspNetCore.Identity;
using Moq;

namespace Resources.Tests
{
    public static class IdentityMocks
    {
        public static Mock<UserManager<TUser>> MockUserManager<TUser>()
            where TUser : class
        {
            return new Mock<UserManager<TUser>>(
                Mock.Of<IUserStore<TUser>>(),
                null, null, null, null, null, null, null, null);
        }

        public static Mock<RoleManager<IdentityRole>> MockRoleManager()
        {
            return new Mock<RoleManager<IdentityRole>>(
                Mock.Of<IRoleStore<IdentityRole>>(),
                null, null, null, null);
        }
    }

}
