using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace QuocDatMVC.Hubs
{
    [Authorize] // Allow both Staff and Lecturer to connect
    public class NewsHub : Hub
    {
        public async Task JoinNewsGroup()
        {
            var userRole = Context.User?.FindFirstValue(ClaimTypes.Role);
            var userName = Context.User?.FindFirstValue(ClaimTypes.Name) ?? "Unknown";

            string groupName;
            string userType;

            if (userRole == "1") // Staff
            {
                groupName = "NewsStaff";
                userType = "Staff";
            }
            else if (userRole == "2") // Lecturer
            {
                groupName = "NewsLecturer";
                userType = "Lecturer";
            }
            else
            {
                // Admin or other roles - join staff group
                groupName = "NewsStaff";
                userType = "Admin";
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);

            // Notify other users about the connection
            await Clients.Group(groupName).SendAsync("UserConnected", userName, userType);

            Console.WriteLine($"User {userName} ({userType}) joined group {groupName}");
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userRole = Context.User?.FindFirstValue(ClaimTypes.Role);
            var userName = Context.User?.FindFirstValue(ClaimTypes.Name) ?? "Unknown";

            string groupName;
            string userType;

            if (userRole == "1") // Staff
            {
                groupName = "NewsStaff";
                userType = "Staff";
            }
            else if (userRole == "2") // Lecturer
            {
                groupName = "NewsLecturer";
                userType = "Lecturer";
            }
            else
            {
                groupName = "NewsStaff";
                userType = "Admin";
            }

            // Notify other users about the disconnection
            await Clients.Group(groupName).SendAsync("UserDisconnected", userName, userType);

            Console.WriteLine($"User {userName} ({userType}) disconnected from group {groupName}");

            await base.OnDisconnectedAsync(exception);
        }
    }
}
