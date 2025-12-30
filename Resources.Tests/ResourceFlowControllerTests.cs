using Company.Resources.Application.IServices;
using Company.Resources.Core.DTO;
using Company.Resources.Web.Controllers;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace Resources.Tests
{
    public class ResourceFlowControllerTests
    {
        private readonly Mock<IResourceFlowService> _flowService;
        private readonly Mock<IResourceService> _resourceService;
        private readonly ResourceFlowController _controller;

        public ResourceFlowControllerTests()
        {
            _flowService = new Mock<IResourceFlowService>();
            _resourceService = new Mock<IResourceService>();

            _controller = new ResourceFlowController(_flowService.Object, _resourceService.Object);
            ControllerTestHelper.SetUser(_controller);
        }

        [Fact]
        public async Task Index_ReturnsView()
        {
            _flowService.Setup(s => s.GetAllResourceFlowsAsync())
                .ReturnsAsync(new List<ResourceFlowDto>());

            var result = await _controller.Index(null, null, null, null);

            result.Should().BeOfType<ViewResult>();
        }

        [Fact]
        public async Task Details_NotFound()
        {
            _flowService.Setup(s => s.GetResourceFlowByIdAsync(1))
                .ReturnsAsync((ResourceFlowDto)null);

            var result = await _controller.Details(1);
            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task Create_Post_Adds()
        {
            var dto = new CreateResourceFlowDto();

            var result = await _controller.Create(dto);

            _flowService.Verify(s => s.AddResourceFlowAsync(dto), Times.Once);
            result.Should().BeOfType<RedirectToActionResult>();
        }

        [Fact]
        public async Task Edit_Post_Updates()
        {
            var dto = new UpdateResourceFlowDto { Id = 1 };

            var result = await _controller.Edit(1, dto);

            _flowService.Verify(s => s.UpdateResourceFlowAsync(1, dto), Times.Once);
            result.Should().BeOfType<RedirectToActionResult>();
        }

        [Fact]
        public async Task DeleteConfirmed_Deletes()
        {
            var result = await _controller.DeleteConfirmed(1);

            _flowService.Verify(s => s.DeleteResourceFlowAsync(1), Times.Once);
            result.Should().BeOfType<RedirectToActionResult>();
        }
    }
}
