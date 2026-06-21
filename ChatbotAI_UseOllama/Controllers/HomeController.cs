using ChatbotAI_UseOllama.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;
using System.Diagnostics;

namespace ChatbotAI_UseOllama.Controllers
{
    public class HomeController : Controller
    {
        private readonly IChatClient _chatClient;

        public HomeController( IChatClient chatClient)
        {
                _chatClient = chatClient;
        }

        [HttpPost]
        public async Task<IActionResult> GetBotResponse(string userMessage)
        {
            if (string.IsNullOrEmpty(userMessage))
            {
                return Json(new { success = false, response = "कृपया कुछ टाइप करें।" });
            }

            try
            {
                var chatMessages = new List<ChatMessage>
        {
            //new ChatMessage(ChatRole.System, "You are a helpful AI assistant. Always reply in Hindi language."),
            new ChatMessage(ChatRole.System, "You are a helpful AI assistant. Respond in the same language the user uses to ask the question (Hindi or English)."),
            new ChatMessage(ChatRole.User, userMessage)
        };

                var response = await _chatClient.GetResponseAsync(chatMessages);
                return Json(new { success = true, response = response.Text });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, response = "त्रुटि: " + ex.Message });
            }
        }


        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
