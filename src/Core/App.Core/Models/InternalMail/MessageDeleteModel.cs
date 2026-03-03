using System.Collections.Generic;

namespace App.Core.Models.InternalMail
{
    public class MessageDeleteModel
    {
        public List<int> Id { get; set; }
        public bool? Flag { get; set; }
    }
}
