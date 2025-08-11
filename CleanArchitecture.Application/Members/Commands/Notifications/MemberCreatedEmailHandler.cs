using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.Members.Commands.Notifications
{
    public class MemberCreatedEmailHandler : INotificationHandler<MemberCreatedNotification>
    {
        private readonly ILogger<MemberCreatedEmailHandler>? _logger;

        public MemberCreatedEmailHandler(ILogger<MemberCreatedEmailHandler>? logger)
        {
            _logger = logger;
        }

        public Task Handle(MemberCreatedNotification notification, CancellationToken cancellationToken)
        {

            // Send a confirmation email
            _logger.LogInformation($"Confirmation email sent for : {notification.Member.FirstName}");

            //lógica para enviar email   

            return Task.CompletedTask;
        }
    }
}
