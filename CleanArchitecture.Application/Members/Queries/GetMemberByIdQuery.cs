using CleanArchitecture.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.Members.Queries
{
    public class GetMemberByIdQuery: IRequest<Member>
    {
        public int Id { get; set; }
    }
}
