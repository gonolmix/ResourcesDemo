using Company.Resources.Application.IServices;
using Company.Resources.Core.DTO;
using Company.Resources.Web.Controllers;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace Resources.Tests
{
    public class ResourceControllerTests
    {
        private readonly Mock<IResourceService> _resourceService;
        private readonly Mock<IGostService> _gostService;
        private readonly ResourceController _controller;

        public ResourceControllerTests()
        {
            _resourceService = new Mock<IResourceService>();
            _gostService = new Mock<IGostService>();

            _controller = new ResourceController(_resourceService.Object, _gostService.Object);
            ControllerTestHelper.SetUser(_controller);
        }

        [Fact]
        public async Task Index_ReturnsView()
        {
            _resourceService.Setup(s => s.GetAllResourcesAsync())
                .ReturnsAsync(new List<ResourceDto>());

            var result = await _controller.Index(null, null, null, null);

            result.Should().BeOfType<ViewResult>();
        }

        [Fact]
        public async Task Details_NotFound()
        {
            _resourceService.Setup(s => s.GetResourceByIdAsync(1))
                .ReturnsAsync((ResourceDto)null);

            var result = await _controller.Details(1);
            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task Create_Post_Valid_Adds()
        {
            var dto = new CreateResourceDto { Name = "Ресурс" };

            var result = await _controller.Create(dto);

            _resourceService.Verify(s => s.AddResourceAsync(dto), Times.Once);
            result.Should().BeOfType<RedirectToActionResult>();
        }

        [Fact]
        public async Task Edit_Post_Updates()
        {
            var dto = new UpdateResourceDto { Id = 1, Name = "New" };

            var result = await _controller.Edit(1, dto);

            _resourceService.Verify(s => s.UpdateResourceAsync(1, dto), Times.Once);
            result.Should().BeOfType<RedirectToActionResult>();
        }

        [Fact]
        public async Task DeleteConfirmed_Deletes()
        {
            var result = await _controller.DeleteConfirmed(1);

            _resourceService.Verify(s => s.DeleteResourceAsync(1), Times.Once);
            result.Should().BeOfType<RedirectToActionResult>();
        }
    }
}
