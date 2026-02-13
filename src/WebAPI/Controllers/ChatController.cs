using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.AzureFunction;
using Naava.Application.DTO.Chat;
using Naava.Application.DTO.Message;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;

namespace naava.webAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : NaavaControllerBase
    {
        private readonly IChatService _chatService;
        private readonly IUserInfoForChatService _userInfoForChatService;
        private IWebHostEnvironment _webHostingEnvironment;

        public ChatController(IChatService chatService, IWebHostEnvironment webHostingEnvironment,
            IUserInfoForChatService userInfoForChatService)
        {
            _chatService = chatService;
            _webHostingEnvironment = webHostingEnvironment;
            _userInfoForChatService = userInfoForChatService;
        }

        [HttpPost("register-user")]
        public IActionResult RegisterUser(ChatUserRequest model)
        {
            var result = _chatService.AddUserToList(model);

            return Ok(result.APIResponse);
        }

        [HttpPost("getAllChats")]
        public async Task<IActionResult> GetByCategoryAsync([FromBody] FilterCondition? filterCondition = null)
        {
            var chats = await _chatService.GetChats(filterCondition);
            return Ok(chats.APIResponse);
        }



        [HttpPost("createChat")]
        public async Task<IActionResult> CreateSurveyAsync(ChatRequest model)
        {
            var result = await _chatService.CreateAsync(model);
            return Ok(result);
        }

        [HttpPut("addMessage")]
        public IActionResult AddMessage(MessageRequest model)
        {
            var result = _chatService.Insert(model);
            return Ok(result);
        }

        [HttpPost("syncUsers")]
        public async Task<IActionResult> SyncUsersAsync(TenantIdRequest model)
        {
            var result = await _userInfoForChatService.SynchronizeUserList(model);
            return Ok(result);
        }
    }
}
