using API.Models;

namespace API.Repositories
{
    public interface IStringifyRecordRepository
    {
        Task<StringifyRecord> AddAsync(StringifyRecord record);
        Task<IEnumerable<StringifyRecord>> GetAllAsync();
        Task<IEnumerable<StringifyRecord>> GetByUsernameAsync(string username);
    }
}