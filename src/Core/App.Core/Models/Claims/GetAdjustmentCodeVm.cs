using System.Collections.Generic;

namespace App.Core.Models.Claims
{
    public class GetAdjustmentCodeVm
    {
        public List<GetAdjustmentGroupCodeVm> GroupCodeRes { get; set; }
        public List<GetAdjustmentReasonCodeVm> ReasonCodeRes { get; set; }
    }

    public class GetAdjustmentGroupCodeVm
    {
        public int MasterAdjustmentGroupCodeId { get; set; }

        public string GroupCode { get; set; }
        public string? ReasonCode { get; set; }

        public string CodeDescription { get; set; }
    }

    public class GetAdjustmentReasonCodeVm
    {
        public int MasterAdjustmentGroupCodeId { get; set; }

        public string GroupCode { get; set; }
        public string? ReasonCode { get; set; }

        public string CodeDescription { get; set; }
    }
}
