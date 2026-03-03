using App.Common.Models;

namespace App.Common.Interfaces
{
    public interface ISaveGetFiles
    {
        string SaveRawImage(string base64Image);
        string GetRawImage(string ImageName);
        string SavePatientDocuments(string base64Image, int clientId);
        string GetPatientDocuments(string ImageName, int clientId);
        string SaveUserDocuments(string base64Image, int userId);
        string GetUserDocuments(string ImageName, int userId);
        string GetFileSize(string ImageName);
        FileDetailDto GetUserDocumentsFile(string ImageName, int userId);
    }
}
