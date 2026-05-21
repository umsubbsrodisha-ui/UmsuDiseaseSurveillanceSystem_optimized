using Surveillance.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Surveillance.Application.Interfaces.Services
{
    public interface INotificationService
    {
        Task SendNotification(int caseRecordId, NotificationType type);
        Task MarkAsChecked(int id);
        Task NotifyDashboardUpdate();
    }
}
