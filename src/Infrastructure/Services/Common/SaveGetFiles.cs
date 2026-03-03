using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;

namespace Infrastructure.Services.Common
{
    [TransientService]
    public class SaveGetFiles : ISaveGetFiles
    {
        private readonly ISitePreferenceService _sitePreferenceService;
        private readonly IFileOperationService _fileOperationService;
        private readonly ICurrentUserService _currentUserService;

        public SaveGetFiles
        (
            ICurrentUserService currentUserService,
            ISitePreferenceService sitePreferenceService,
            IFileOperationService fileOperationService
        )
        {
            _currentUserService = currentUserService;
            _sitePreferenceService = sitePreferenceService;
            _fileOperationService = fileOperationService;
        }

        public string SaveRawImage(string base64Image)
        {
            var options = _sitePreferenceService
                .GetPreferenceObject<AwsS3OptionsDto>(SitePreferenceOptions.aws_s3_options);

            if (options == null || !options.IsValid() || string.IsNullOrWhiteSpace(base64Image))
                return null;

            var imageName = _fileOperationService.SaveRawFile(options, base64Image);

            return imageName;
        }

        public string GetRawImage(string ImageName)
        {
            var options = _sitePreferenceService
                    .GetPreferenceObject<AwsS3OptionsDto>(SitePreferenceOptions.aws_s3_options);

            if (options == null || !options.IsValid() || string.IsNullOrWhiteSpace(ImageName))
                return null;

            var fileDetail = _fileOperationService.GetRawFile(options, ImageName);

            //var fileDetailInstance = new FileDetailDto
            //{
            //    FileData = fileDetail.FileData,
            //    ContentType = fileDetail.ContentType,
            //    FileName = fileDetail.FileName
            //};

            ImageName = fileDetail.ToBase64String();

            return ImageName;
        }

        public string SavePatientDocuments(string base64Image, int clientId)
        {
            var options = _sitePreferenceService
                .GetPreferenceObject<AwsS3OptionsDto>(SitePreferenceOptions.aws_s3_options);

            if (options == null || !options.IsValid() || string.IsNullOrWhiteSpace(base64Image))
                return null;

            var imageName = _fileOperationService.SavePatientFile(options, _currentUserService.OrganizationId, clientId, base64Image);

            return imageName;
        }

        public string GetPatientDocuments(string ImageName, int clientId)
        {
            var options = _sitePreferenceService
                    .GetPreferenceObject<AwsS3OptionsDto>(SitePreferenceOptions.aws_s3_options);

            if (options == null || !options.IsValid() || string.IsNullOrWhiteSpace(ImageName))
                return null;

            var fileDetail = _fileOperationService.GetPatientFile(options, _currentUserService.OrganizationId, clientId, ImageName);
            //var fileDetailInstance = new FileDetailDto
            //{
            //    FileData = fileDetail.FileData,
            //    ContentType = fileDetail.ContentType,
            //    FileName = fileDetail.FileName
            //};

            ImageName = fileDetail.ToBase64String();

            return ImageName;
        }

        public string SaveUserDocuments(string base64Image, int userId)
        {
            var options = _sitePreferenceService
                    .GetPreferenceObject<AwsS3OptionsDto>(SitePreferenceOptions.aws_s3_options);

            if (options == null || !options.IsValid() || string.IsNullOrWhiteSpace(base64Image))
                return null;

            var imageName = _fileOperationService.SaveUserFile(options, _currentUserService.OrganizationId, userId, base64Image);

            return imageName;
        }

        public string GetUserDocuments(string ImageName, int userId)
        {
            var options = _sitePreferenceService
                    .GetPreferenceObject<AwsS3OptionsDto>(SitePreferenceOptions.aws_s3_options);

            if (options == null || !options.IsValid() || string.IsNullOrWhiteSpace(ImageName))
                return null;

            var fileDetail = _fileOperationService.GetUserFile(options, _currentUserService.OrganizationId, userId, ImageName);

            //var fileDetailInstance = new FileDetailDto
            //{
            //    FileData = fileDetail.FileData,
            //    ContentType = fileDetail.ContentType,
            //    FileName = fileDetail.FileName
            //};

            ImageName = fileDetail.ToBase64String();

            return ImageName;
        }

        public FileDetailDto GetUserDocumentsFile(string ImageName, int userId)
        {
            var options = _sitePreferenceService
                .GetPreferenceObject<AwsS3OptionsDto>(SitePreferenceOptions.aws_s3_options);

            if (options == null || !options.IsValid() || string.IsNullOrWhiteSpace(ImageName))
                return null;

            var fileDetail = _fileOperationService.GetUserFile(options, _currentUserService.OrganizationId, userId, ImageName);

            return fileDetail;
        }

        public string GetFileSize(string ImageName)
        {
            var options = _sitePreferenceService
                .GetPreferenceObject<AwsS3OptionsDto>(SitePreferenceOptions.aws_s3_options);

            if (options == null || !options.IsValid() || string.IsNullOrWhiteSpace(ImageName))
                return null;

            var fileSize = _fileOperationService
                .GetUserFile(options, _currentUserService.OrganizationId, _currentUserService.UserId, ImageName);

            return fileSize.FileSizeInKb;
        }
    }
}
