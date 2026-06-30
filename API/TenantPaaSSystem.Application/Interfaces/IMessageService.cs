using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TenantPaaSSystem.Application.DTOs.Dashboard;
using TenantPaaSSystem.Application.DTOs.Messages;

namespace TenantPaaSSystem.Application.Interfaces
{
    public interface IMessageService
    {
        Task<long> SendEmailAsync(
      SendEmailRequest request);

        Task<long> SendSmsAsync(
            SendSmsRequest request);

        Task<List<MessageResponse>>
            GetAllAsync();

        Task<MessageResponse?>
            GetByIdAsync(long id);
        Task<List<MessageLogResponse>>GetLogsAsync(long messageId);
    }
}
