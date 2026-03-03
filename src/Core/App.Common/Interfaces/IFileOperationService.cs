using App.Common.Models;

namespace App.Common.Interfaces
{
    public interface IFileOperationService
    {
        string SaveRawFile(AwsS3OptionsDto s3Otions, string base64FileData);
        FileDetailDto GetRawFile(AwsS3OptionsDto s3Otions, string uniqueFileName);
        string SaveProfileFile(AwsS3OptionsDto s3Otions, string base64FileData);
        FileDetailDto GetPofileFile(AwsS3OptionsDto s3Otions, string uniqueFileName);
        string SavePatientFile(AwsS3OptionsDto s3Otions, int organizationId, int patientId, string base64FileData);
        FileDetailDto GetPatientFile(AwsS3OptionsDto s3Otions, int organizationId, int patientId, string uniqueFileName);
        string SaveUserFile(AwsS3OptionsDto s3Otions, int organizationId, int userId, string base64FileData);
        FileDetailDto GetUserFile(AwsS3OptionsDto s3Otions, int organizationId, int userId, string uniqueFileName);
    }
}
