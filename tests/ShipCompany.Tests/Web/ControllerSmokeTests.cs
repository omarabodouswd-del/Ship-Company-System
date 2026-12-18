using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShipCompany.Web.Controllers;
using ShipCompany.Web.Models;

namespace ShipCompany.Tests.Web;

public class ControllerSmokeTests
{
    [Fact]
    public void Home_Index_ReturnsViewWithBreadcrumb()
    {
        var controller = new HomeController();

        var result = controller.Index();

        var view = Assert.IsType<ViewResult>(result);
        Assert.Null(view.ViewName);
        Assert.NotNull(view.ViewData["Breadcrumb"]);
    }

    [Fact]
    public void Home_Error_ReturnsErrorViewModelWithRequestId()
    {
        var controller = new HomeController();
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };

        var result = controller.Error();

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<ErrorViewModel>(view.Model);
        Assert.True(model.ShowRequestId);
    }

    [Fact]
    public void Account_Login_Get_ReturnsViewWithModel()
    {
        var controller = new AccountController();

        var result = controller.Login();

        var view = Assert.IsType<ViewResult>(result);
        Assert.IsType<LoginViewModel>(view.Model);
    }

    [Fact]
    public void Account_Login_Post_InvalidModel_ReturnsViewWithModel()
    {
        var controller = new AccountController();
        controller.ModelState.AddModelError("UserName", "Required");

        var result = controller.Login(new LoginViewModel());

        var view = Assert.IsType<ViewResult>(result);
        Assert.IsType<LoginViewModel>(view.Model);
    }

    [Fact]
    public void Account_AccessDenied_ReturnsView()
    {
        var controller = new AccountController();

        var result = controller.AccessDenied();

        Assert.IsType<ViewResult>(result);
    }
}
