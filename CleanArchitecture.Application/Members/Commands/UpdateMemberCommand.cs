using CleanArchitecture.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.Members.Commands
{
    public class UpdateMemberCommand : MemberCommandBase
    {
        public int Id { get; set; }
    }
}
