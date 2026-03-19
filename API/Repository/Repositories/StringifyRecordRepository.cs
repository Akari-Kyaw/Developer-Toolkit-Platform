
using API.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Repositories
{
    public class StringifyRecordRepository : IStringifyRecordRepository
    {
        private readonly AppDbContext _context;

        public StringifyRecordRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<StringifyRecord> AddAsync(StringifyRecord record)
        {
            _context.StringifyRecords.Add(record);
            await _context.SaveChangesAsync();
            return record;
        }

        public async Task<IEnumerable<StringifyRecord>> GetAllAsync()
        {
            return await _context.StringifyRecords.ToListAsync();
        }

        public async Task<IEnumerable<StringifyRecord>> GetByUsernameAsync(string username)
        {
            return await _context.StringifyRecords
                .Where(x => x.Username == username)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }
    }
}