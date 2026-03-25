using System.Threading.Tasks;
using BasicMessageStore.Models.Messages;
using BasicMessageStore.Security;
using Microsoft.AspNetCore.Mvc;

namespace BasicMessageStore.Controllers
{
    [Route("api/[controller]")]
    public class MessageController : RepositoryController<Message>
    {
        private readonly IMessageRepository _messageRepository;
        private readonly IClientProvider _clientProvider;

        public MessageController(IMessageRepository messageRepository, IClientProvider clientProvider) : base(messageRepository)
        {
            _messageRepository = messageRepository;
            _clientProvider = clientProvider;
        }

        /// <summary>
        /// Returns only messages belonging to the current user.
        /// </summary>
        [HttpGet]
        public override async Task<IActionResult> GetAsync()
        {
            var currentUser = _clientProvider.CurrentUser;
            var messages = await _messageRepository.GetByUserAsync(currentUser.Id);
            return Ok(messages);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody]Message message)
        {            
            var existingMessage = await Repository.GetByIdAsync(id);
            existingMessage.Header = message.Header;
            existingMessage.Body = message.Body;
            
            await Repository.UpdateAsync(existingMessage);
            return Ok();
        }
        
        [HttpPost]
        public  async Task<IActionResult> AddAsync([FromBody]Message message)
        {
            message = new Message {Header = message.Header, Body = message.Body};
            message = await Repository.AddAsync(message);
            return CreatedAtAction(nameof(GetAsync), new {id = message.Id}, message);
        }
    }
}