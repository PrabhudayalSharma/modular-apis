using System.Collections.Generic;
namespace App.Core.Models.Agency
{

    public class MemberProfileResponseDto
    {
        public MemberProfileDto OrgMemeberDetail { get; set; }
        public OrgMemberEduAndCred OrgMemberEduAndCreds { get; set; }
        public OrgMemberContact OrgMemberContacts { get; set; }
        public IList<OrgMemberContactLocation> OrgMemberContactLocations { get; set; }
        public IList<OrgMemberSpeciality> OrgMemberSpecialities { get; set; }
        public IList<OrgMemberServices> OrgMemberServices { get; set; }
    }

}
