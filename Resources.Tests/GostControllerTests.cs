using Company.Resources.Application.IServices;
using Company.Resources.Core.DTO;
using Company.Resources.Web.Controllers;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace Resources.Tests
{
    public class GostControllerTests
    {
        private readonly Mock<IGostService> _gostService;
        private readonly GostController _controller;

        public GostControllerTests()
        {
            _gostService = new Mock<IGostService>();
            _controller = new GostController(_gostService.Object);
            ControllerTestHelper.SetUser(_controller);
        }

        [Fact]
        public async Task Index_ReturnsView()
        {
            _gostService.Setup(s => s.GetAllGostsAsync())
                .ReturnsAsync(new List<GostDto>());

            var result = await _controller.Index(null, null, null, null);

            result.Should().BeOfType<ViewResult>();
        }

        [Fact]
        public async Task Details_NullId_ReturnsNotFound()
        {
            var result = await _controller.Details(null);
            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task Details_NotFound_ReturnsNotFound()
        {
            _gostService.Setup(s => s.GetGostByIdAsync(1))
                .ReturnsAsync((GostDto)null);

            var result = await _controller.Details(1);
            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task Details_Found_ReturnsView()
        {
            _gostService.Setup(s => s.GetGostByIdAsync(1))
                .ReturnsAsync(new GostDto { GostId = 1 });

            var result = await _controller.Details(1);
            result.Should().BeOfType<ViewResult>();
        }

        [Fact]
        public async Task Create_Post_Valid_AddsGost()
        {
            var dto = new CreateGostDto { Name = "ГОСТ" };

            var result = await _controller.Create(dto);

            _gostService.Verify(s => s.AddGostAsync(dto), Times.Once);
            result.Should().BeOfType<RedirectToActionResult>();
        }

        [Fact]
        public async Task Edit_Get_NotFound()
        {
            _gostService.Setup(s => s.GetGostByIdAsync(1))
                .ReturnsAsync((GostDto)null);

            var result = await _controller.Edit(1);
            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task Edit_Post_Valid_Updates()
        {
            var dto = new UpdateGostDto { Id = 1, Name = "New" };

            var result = await _controller.Edit(1, dto);

            _gostService.Verify(s => s.UpdateGostAsync(1, dto), Times.Once);
            result.Should().BeOfType<RedirectToActionResult>();
        }

        [Fact]
        public async Task DeleteConfirmed_Deletes()
        {
            var result = await _controller.DeleteConfirmed(1);

            _gostService.Verify(s => s.DeleteGostAsync(1), Times.Once);
            result.Should().BeOfType<RedirectToActionResult>();
        }
    }
}
