using App.Common.Interfaces;
using System;

namespace Infrastructure.Services.Common
{
    internal sealed class SaltService : ISaltService
    {
        public string GenerateSalt()
        {
            var saltText = Guid
               .NewGuid()
               .ToString()
               .Replace("-", string.Empty);

            return saltText;
        }
    }
}
