// ChatController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using findmejob.Models;
using YourNamespace.Hubs;

namespace YourNamespace.Controllers
{
    [Authorize]
    public class ChatController : Controller
    {
        private readonly IHubContext<Hubs.BasicChatHub> _basicChatHub;
        private readonly UserManager<ApplicationUser> _userManager;

        public ChatController(
            IHubContext<BasicChatHub> basicChatHub,
            UserManager<ApplicationUser> userManager)
        {
            _basicChatHub = basicChatHub;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var model = new RoleViewModel();
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                var roles = await _userManager.GetRolesAsync(user);
                model.UserRoles = roles;
            }
            return View(model);
        }

        [HttpGet("SendMessageToAll")]
        public async Task<IActionResult> SendMessageToAll(string user, string message)
        {
            await _basicChatHub.Clients.All.SendAsync("MessageReceived", user, message);
            return Ok();
        }

        [HttpGet("SendMessageToReceiver")]
        public async Task<IActionResult> SendMessageToReceiver(string sender, string receiver, string message)
        {
            var userId = _userManager.Users.FirstOrDefault(u => u.Email == receiver)?.Id;
            if (!string.IsNullOrEmpty(userId))
            {
                await _basicChatHub.Clients.User(userId).SendAsync("MessageReceived", sender, message);
            }
            return Ok();
        }

        [HttpGet("SendMessageToGroup")]
        public async Task<IActionResult> SendMessageToGroup(string message)
        {
            var user = await _userManager.GetUserAsync(User);
            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault();

            if (!string.IsNullOrEmpty(role))
            {
                await _basicChatHub.Clients.Group(role).SendAsync("MessageReceived", user.Email, message);
            }
            return Ok();
        }
    }
}