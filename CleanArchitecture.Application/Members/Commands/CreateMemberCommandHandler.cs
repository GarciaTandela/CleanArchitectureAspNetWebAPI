using CleanArchitecture.Application.Members.Commands.Notifications;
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
    public class CreateMemberCommandHandler : IRequestHandler<CreateMemberCommand, Member>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMediator _mediator;

        public CreateMemberCommandHandler(IUnitOfWork unitOfWork, IMediator mediator)
        {
            this._unitOfWork = unitOfWork;
            this._mediator = mediator;
        }

        public async Task<Member> Handle(CreateMemberCommand request, CancellationToken cancellationToken)
        {
            Member newMember = new Member
            (
                firstName: request.FirstName,
                lastName: request.LastName,
                gender: request.Gender,
                email: request.Email,
                isActive: request.IsActive
            );

            await _unitOfWork.MemberRepository.AddMember(newMember);
            await _unitOfWork.CommitAsync();

            await _mediator.Publish(new MemberCreatedNotification(newMember), cancellationToken);

            return newMember;

        }
    }
}
