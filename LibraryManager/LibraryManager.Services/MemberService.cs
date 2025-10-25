using System.Collections.Generic;
using System.Threading.Tasks;
using LibraryManager.Data;
using LibraryManager.Core;
using Microsoft.EntityFrameworkCore;

namespace LibraryManager.Services
{
    public class MemberService
    {
        private readonly LibraryContext _ctx;

        public MemberService(LibraryContext ctx)
        {
            _ctx = ctx;
        }

        public async Task<List<Member>> GetAllAsync()
        {
            return await _ctx.Members.ToListAsync();
        }

        public async Task AddAsync(Member member)
        {
            _ctx.Members.Add(member);
            await _ctx.SaveChangesAsync();
        }

        public async Task UpdateAsync(Member member)
        {
            _ctx.Members.Update(member);
            await _ctx.SaveChangesAsync();
        }

        public async Task DeleteAsync(Member member)
        {
            _ctx.Members.Remove(member);
            await _ctx.SaveChangesAsync();
        }
    }
}
