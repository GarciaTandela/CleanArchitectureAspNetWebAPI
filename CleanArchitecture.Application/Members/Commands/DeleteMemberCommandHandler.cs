using CleanArchitecture.Domain.Abstractions;
using CleanArchitecture.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.Members.Commands
{
    public class DeleteMemberCommandHandler : IRequestHandler<DeleteMemberCommand, Member>
    {
        private readonly IUnitOfWork _unitOfWork;
        public DeleteMemberCommandHandler(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
        }

        public async Task<Member> Handle(DeleteMemberCommand request, CancellationToken cancellationToken)
        {
            var deleteMember = await _unitOfWork.MemberRepository.DeleteMember(request.Id);

            if (deleteMember == null) 
            {
                throw new InvalidOperationException("Member not found");
            }

            await _unitOfWork.CommitAsync();

            return deleteMember;

        }
    }
}
