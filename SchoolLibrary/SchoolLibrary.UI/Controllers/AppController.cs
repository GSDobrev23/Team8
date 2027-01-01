using Microsoft.AspNetCore.Mvc;
using SchoolLibrary.Services;

namespace SchoolLibrary.UI.Controllers;

public abstract class AppController : Controller
{
    protected void Notify(OperationResult result)
    {
        TempData["NotificationMessage"] = result.Message;
        TempData["NotificationType"] = result.Success
            ? "success"
            : "error";
    }
}