using CleanArchitecture.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Domain.Abstractions
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetMembers();
        Task<Member?> GetMemberById(int id);
        Task<Member> AddMember(Member member);
        void UpdateMember(Member member);
        Task<Member?> DeleteMember(int id);
    }
}
