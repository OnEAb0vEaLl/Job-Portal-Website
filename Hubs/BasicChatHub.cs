using findmejob.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace YourNamespace.Hubs
{
    [Authorize]
    public class BasicChatHub : Hub
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public BasicChatHub(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public override async Task OnConnectedAsync()
        {
            var user = await GetCurrentUser();
            if (user == null) Context.Abort();
            await base.OnConnectedAsync();
        }

        public async Task JoinGroup()
        {
            var user = await GetCurrentUser();
            if (user == null) return;

            foreach (var role in await _userManager.GetRolesAsync(user))
            {
                if (!string.IsNullOrEmpty(role))
                {
                    await Groups.AddToGroupAsync(Context.ConnectionId, role);
                }
            }
        }

        private async Task<ApplicationUser?> GetCurrentUser()
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return userId != null ? await _userManager.FindByIdAsync(userId) : null;
        }
    }
}