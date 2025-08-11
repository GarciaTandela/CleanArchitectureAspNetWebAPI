using CleanArchitecture.Domain.Abstractions;
using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Infrastructure.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        protected readonly AppDbContext dbContext;
        public MemberRepository(AppDbContext _dbContext)
        {
            this.dbContext = _dbContext;
        }

        public async Task<Member> AddMember(Member member)
        {
            if(member == null)
            {
                throw new ArgumentNullException(nameof(member), "Member cannot be null");
            }

            await dbContext.Members.AddAsync(member);

            return member;
        }

        public async Task<Member?> DeleteMember(int id)
        {
            Member? member = await GetMemberById(id);

            if (member == null)
            {
                throw new KeyNotFoundException($"Member with id {id} not found");
            }

            dbContext.Members.Remove(member);
            return member;
        }

        public async Task<Member?> GetMemberById(int id)
        {
            Member? member = await dbContext.Members.FindAsync(id); ;

            if (member == null)
            {
                throw new KeyNotFoundException($"Member with id {id} not found");
            }

            return member;
        }

        public async Task<IEnumerable<Member>> GetMembers()
        {
            List<Member> memberList = await dbContext.Members.ToListAsync();

            return memberList ?? Enumerable.Empty<Member>();
        }

        public void UpdateMember(Member member)
        {
            if (member == null)
            {
                throw new ArgumentNullException(nameof(member), "Member cannot be null");
            }

            dbContext.Members.Update(member);
        }
    }
}
