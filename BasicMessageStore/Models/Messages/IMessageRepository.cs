using System.Collections.Generic;
using System.Threading.Tasks;

namespace BasicMessageStore.Models.Messages
{
    public interface IMessageRepository : IRepository<Message>
    {
        /// <summary>
        /// Returns messages belonging to the specified user.
        /// </summary>
        Task<IEnumerable<Message>> GetByUserAsync(int userId);
    }
}