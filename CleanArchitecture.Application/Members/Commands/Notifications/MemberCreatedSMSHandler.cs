using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.Members.Commands.Notifications
{
    public class MemberCreatedSMSHandler : INotificationHandler<MemberCreatedNotification>
    {
        private readonly ILogger<MemberCreatedSMSHandler>? _logger;

        public MemberCreatedSMSHandler(ILogger<MemberCreatedSMSHandler>? logger)
        {
            _logger = logger;
        }

        public Task Handle(MemberCreatedNotification notification, CancellationToken cancellationToken)
        {

            // Send a confirmation email
            _logger.LogInformation($"Confirmation sms sent for : {notification.Member.FirstName}");

            //lógica para enviar email   

            return Task.CompletedTask;
        }
    }
}
