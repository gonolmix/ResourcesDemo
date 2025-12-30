using Company.Resources.Core.DTO;
using Company.Resources.Web.Areas.Identity.Data;
using Company.Resources.Web.Controllers;
using Company.Resources.Web.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Resources.Tests
{
    public class AdminControllerTests
    {
        private readonly Mock<UserManager<CompanyResourcesWebUser>> _userManager;
        private readonly Mock<RoleManager<IdentityRole>> _roleManager;
        private readonly AdminController _controller;

        public AdminControllerTests()
        {
            _userManager = IdentityMocks.MockUserManager<CompanyResourcesWebUser>();
            _roleManager = IdentityMocks.MockRoleManager();

            _controller = new AdminController(_userManager.Object, _roleManager.Object);

            // HttpContext + User
            var user = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
            new Claim(ClaimTypes.NameIdentifier, "admin-id")
        }));

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };

        }


        [Fact]
        public async Task Users_ReturnsView_WithPaginatedUsers()
        {
            var users = new List<CompanyResourcesWebUser>
        {
            new() { Id = "1", Email = "a@test.com", UserName = "a" },
            new() { Id = "2", Email = "b@test.com", UserName = "b" }
        }.AsQueryable();

            _userManager.Setup(u => u.Users).Returns(users);
            _userManager.Setup(u => u.GetRolesAsync(It.IsAny<CompanyResourcesWebUser>()))
                .ReturnsAsync(new List<string>());

            var result = await _controller.Users(null);

            var view = result.Should().BeOfType<ViewResult>().Subject;
            view.Model.Should().BeAssignableTo<PaginatedList<UserWithRolesDto>>();
        }


        [Fact]
        public async Task AddToAdmin_UserExists_AddsRole()
        {
            var user = new CompanyResourcesWebUser { Id = "1" };

            _userManager.Setup(u => u.FindByIdAsync("1"))
                .ReturnsAsync(user);

            var result = await _controller.AddToAdmin("1");

            _userManager.Verify(u => u.AddToRoleAsync(user, "Admin"), Times.Once);
            result.Should().BeOfType<RedirectToActionResult>();
        }

        [Fact]
        public async Task AddToAdmin_UserNotFound_DoesNotThrow()
        {
            _userManager.Setup(u => u.FindByIdAsync("1"))
                .ReturnsAsync((CompanyResourcesWebUser)null);

            var result = await _controller.AddToAdmin("1");

            result.Should().BeOfType<RedirectToActionResult>();
        }


        [Fact]
        public async Task RemoveFromAdmin_UserExists_RemovesRole()
        {
            var user = new CompanyResourcesWebUser { Id = "1" };

            _userManager.Setup(u => u.FindByIdAsync("1"))
                .ReturnsAsync(user);

            var result = await _controller.RemoveFromAdmin("1");

            _userManager.Verify(u => u.RemoveFromRoleAsync(user, "Admin"), Times.Once);
            result.Should().BeOfType<RedirectToActionResult>();
        }


        [Fact]
        public async Task Delete_NullId_Redirects()
        {
            var result = await _controller.Delete(null);
            result.Should().BeOfType<RedirectToActionResult>();
        }


        [Fact]
        public async Task Delete_UserExists_DeletesUser()
        {
            var user = new CompanyResourcesWebUser { Id = "2" };

            _userManager.Setup(u => u.FindByIdAsync("2"))
                .ReturnsAsync(user);

            var result = await _controller.Delete("2");

            _userManager.Verify(u => u.DeleteAsync(user), Times.Once);
            result.Should().BeOfType<RedirectToActionResult>();
        }


        [Fact]
        public async Task Edit_Get_UserNotFound_ReturnsNotFound()
        {
            _userManager.Setup(u => u.FindByIdAsync("1"))
                .ReturnsAsync((CompanyResourcesWebUser)null);

            var result = await _controller.Edit("1");

            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task Edit_Get_UserExists_ReturnsView()
        {
            var user = new CompanyResourcesWebUser
            {
                Id = "1",
                Email = "a@test.com",
                UserName = "user"
            };

            _userManager.Setup(u => u.FindByIdAsync("1"))
                .ReturnsAsync(user);

            _userManager.Setup(u => u.GetRolesAsync(user))
                .ReturnsAsync(new List<string> { "Admin" });

            _roleManager.Setup(r => r.Roles)
                .Returns(new List<IdentityRole>
                {
                new IdentityRole("Admin"),
                new IdentityRole("User")
                }.AsQueryable());

            var result = await _controller.Edit("1");

            result.Should().BeOfType<ViewResult>();
        }


        [Fact]
        public async Task Edit_Post_UpdatesUserAndRoles()
        {
            var user = new CompanyResourcesWebUser { Id = "1" };

            _userManager.Setup(u => u.FindByIdAsync("1"))
                .ReturnsAsync(user);

            _userManager.Setup(u => u.GetRolesAsync(user))
                .ReturnsAsync(new List<string> { "User" });

            var model = new EditUserDto
            {
                Id = "1",
                Email = "new@test.com",
                UserName = "new",
                EmailConfirmed = true,
                Roles = new List<string> { "Admin" }
            };

            var result = await _controller.Edit(model);

            _userManager.Verify(u => u.UpdateAsync(user), Times.Once);
            _userManager.Verify(u => u.RemoveFromRolesAsync(user, It.IsAny<IEnumerable<string>>()), Times.Once);
            _userManager.Verify(u => u.AddToRolesAsync(user, model.Roles), Times.Once);

            result.Should().BeOfType<RedirectToActionResult>();
        }


        [Fact]
        public void Create_Get_ReturnsView()
        {
            _roleManager.Setup(r => r.Roles)
                .Returns(new List<IdentityRole>
                {
                new IdentityRole("Admin")
                }.AsQueryable());

            var result = _controller.Create();

            result.Should().BeOfType<ViewResult>();
        }


        [Fact]
        public async Task Create_InvalidModel_ReturnsView()
        {
            _controller.ModelState.AddModelError("Email", "Required");

            var model = new CreateUserDto();

            var result = await _controller.Create(model);

            result.Should().BeOfType<ViewResult>();
        }

        [Fact]
        public async Task Create_ValidModel_CreatesUser()
        {
            var model = new CreateUserDto
            {
                Email = "a@test.com",
                UserName = "user",
                Password = "Qwerty123!",
                Roles = new List<string> { "Admin" }
            };

            _userManager.Setup(u => u.CreateAsync(It.IsAny<CompanyResourcesWebUser>(), model.Password))
                .ReturnsAsync(IdentityResult.Success);

            var result = await _controller.Create(model);

            _userManager.Verify(u => u.CreateAsync(It.IsAny<CompanyResourcesWebUser>(), model.Password), Times.Once);
            _userManager.Verify(u => u.AddToRolesAsync(It.IsAny<CompanyResourcesWebUser>(), model.Roles), Times.Once);

            result.Should().BeOfType<RedirectToActionResult>();
        }

        [Fact]
        public async Task Create_CreateFails_ReturnsViewWithErrors()
        {
            _userManager.Setup(u => u.CreateAsync(It.IsAny<CompanyResourcesWebUser>(), It.IsAny<string>()))
                .ReturnsAsync(IdentityResult.Failed(
                    new IdentityError { Description = "Password too weak" }
                ));

            var model = new CreateUserDto
            {
                Email = "a@test.com",
                UserName = "user",
                Password = "123"
            };

            var result = await _controller.Create(model);

            var view = result.Should().BeOfType<ViewResult>().Subject;
            _controller.ModelState.IsValid.Should().BeFalse();
        }
    }

}
