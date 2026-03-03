namespace App.Core.Models.Agency.EducationContent
{
    public class EducationContentRequestDto
    {

        public int EContentId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string AttachedFileUrl { get; set; } = "";
        public bool IsCommon { get; set; }
        public bool IsActive { get; set; }
        public string CategoryIds { get; set; }
        public string RoleIds { get; set; }
        public string fileData { get; set; } = "";
        public string Action { get; set; }
    }

    public class EducationContentResponseDto
    {

        public int EContentId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string AttachedFileUrl { get; set; }
        public bool IsCommon { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public string Categories { get; set; }
        public string CategoryIds { get; set; }
        public string Roles { get; set; }
        public string RoleIds { get; set; }
        public int TotalRecord { get; set; }
    }

    public class EducationContentListRequestDto
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string? SearchText { get; set; }
        public string? SortOrder { get; set; } = string.Empty;
        public string? SortColumn { get; set; } = string.Empty;
    }
}
