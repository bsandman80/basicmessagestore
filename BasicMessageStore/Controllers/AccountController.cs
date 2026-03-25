using System.Collections.Generic;
using System.Threading.Tasks;
using BasicMessageStore.Models.Users;
using BasicMessageStore.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BasicMessageStore.Controllers
{
    [Route("api/[controller]")]
    public class AccountController : RepositoryController<User>
    {
        private readonly IClientProvider _clientProvider;

        public AccountController(IUserRepository userRepository, IClientProvider clientProvider) : base(userRepository)
        {
            _clientProvider = clientProvider;
        }

        /// <summary>
        /// Returns only the current user's own account data.
        /// </summary>
        [HttpGet]
        public override async Task<IActionResult> GetAsync()
        {
            var currentUser = _clientProvider.CurrentUser;
            var user = await Repository.GetByIdAsync(currentUser.Id);
            return Ok(new List<User> { user });
        }

        /// <summary>
        /// Users can only delete their own account.
        /// </summary>
        [HttpDelete("{id}")]
        public override async Task<IActionResult> Delete(int id)
        {
            var currentUser = _clientProvider.CurrentUser;
            if (currentUser.Id != id)
            {
                return Unauthorized();
            }

            await Repository.DeleteAsync(id);
            return Ok();
        }

        [HttpPost]
        [AllowAnonymous]
        public  async Task<IActionResult> AddAsync([FromBody]User user)
        {
            user = new User {Username = user.Username, Password = user.Password};
            user = await Repository.AddAsync(user);
            return CreatedAtAction(nameof(GetAsync), new {id = user.Id}, user);
        }
    }
}