using System.IO;

namespace App.Core.Models.InternalMail
{
    public class DownloadMessageDocumentModel
    {
        public int MessageId { get; set; }
        public MemoryStream File { get; set; }
        public string Name { get; set; }
        public string ApplicationType { get; set; }
        public string Extenstion { get; set; }
    }
}
