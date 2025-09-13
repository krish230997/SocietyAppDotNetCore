using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sociosphere.Data;
using sociosphere.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace sociosphere.Controllers
{
    public class ChatController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ChatController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var currentUserId = HttpContext.Session.GetString("name");
            var users = await _context.userregs.Where(u => u.name != currentUserId).ToListAsync();
            return View(users);
        }

        public async Task<IActionResult> ChatWith(string userId)
        {
            var currentUserId = HttpContext.Session.GetString("name");
            var messages = await _context.ChatMessages
                .Where(m =>
                    (m.SenderId == currentUserId && m.ReceiverId == userId) ||
                    (m.SenderId == userId && m.ReceiverId == currentUserId))
                .OrderBy(m => m.Timestamp)
                .ToListAsync();

            ViewBag.ChatPartnerId = userId;
            return View(messages);
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage(string receiverId, string content)
        {
            var senderId = HttpContext.Session.GetString("name");
            var message = new ChatMessage
            {
                SenderId = senderId,
                ReceiverId = receiverId,
                Content = content,
                Timestamp = DateTime.Now
            };

            _context.ChatMessages.Add(message);
            await _context.SaveChangesAsync();

            return RedirectToAction("ChatWith", new { userId = receiverId });
        }
    }
}