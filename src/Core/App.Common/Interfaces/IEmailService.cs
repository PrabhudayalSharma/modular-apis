using App.Common.Models;
using System.Threading.Tasks;

namespace App.Common.Interfaces
{
    public interface IEmailService
    {
        Task<bool> SendEmailAsync(EmailOptions emailOptions);
    }
}
