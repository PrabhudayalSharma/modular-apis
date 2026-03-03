using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Interfaces.Claims;
using App.Core.Models.Claims;
using Dapper;
using Domain.Entities.Claim;
using Domain.Entities.Common;
using Domain.Entities.Master;
using Domain.Entities.Organization;
using Domain.Entities.Patient;
using Domain.Entities.Progress;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using PdfSharpCore.Drawing;
using PdfSharpCore.Drawing.Layout;
using PdfSharpCore.Pdf;
using PdfSharpCore.Pdf.IO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
using Claim = App.Core.Models.Claims.Claim;
using Error = App.Core.Models.Claims.Error;

namespace Infrastructure.Services.Claims
{
    [TransientService]
    public class ClaimMDService : IClaimMDService
    {
        private readonly IWebRootPathProvider _webRootPathProvider;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IAppOrganizationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IDapperContext _dapperContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<ClaimMDService> _logger;
        private readonly IPatientEligibilityCheckService _patientEligibilityCheckService;
        private readonly ClaimMDOptionsDto _claimMDOptions;
        private readonly string _StripeKey;

        public ClaimMDService
        (
            IWebRootPathProvider webRootPathProvider,
            IHttpClientFactory httpClientFactory,
            IAppOrganizationDbContext context,
            IMapper mapper,
            IDapperContext dapperContext,
            ICryptoManager cryptoManager,
            ICurrentUserService currentUserService,
            ILogger<ClaimMDService> logger,
            IPatientEligibilityCheckService patientEligibilityCheckService,
            ISitePreferenceService sitePreferenceService
        )
        {
            _webRootPathProvider = webRootPathProvider;
            _httpClientFactory = httpClientFactory;
            _context = context;
            _mapper = mapper;
            _dapperContext = dapperContext;
            _currentUserService = currentUserService;
            _logger = logger;
            _patientEligibilityCheckService = patientEligibilityCheckService;
            _claimMDOptions = sitePreferenceService
                .GetPreferenceObject<ClaimMDOptionsDto>(SitePreferenceOptions.claim_md_options);
            _StripeKey = sitePreferenceService
                .GetPreferenceValue(SitePreferenceOptions.stripe_options);
        }

        public async Task<EligibilityCheck> AddEligibilityData(int clientId, EligibilityCheckPatientModel eligibilityCheckPatient)
        {
            EligibilityCheck eligibilityCheckObj = new();
            EligibityCheckModel eligibityCheck = await _patientEligibilityCheckService.CheckPatientEligibility(eligibilityCheckPatient);

            if (eligibityCheck.elig == null)
                return eligibilityCheckObj;

            string elgDate = eligibityCheck.elig.plan_begin_date;
            string[] eligiblityDateParts = elgDate.Split('-');
            string startDate = eligiblityDateParts[0];
            string endDate = eligiblityDateParts[1];
            startDate = DateTime.ParseExact(startDate, "yyyyMMdd",
            CultureInfo.InvariantCulture).ToString("yyyy-MM-dd");
            endDate = DateTime.ParseExact(endDate, "yyyyMMdd",
            CultureInfo.InvariantCulture).ToString("yyyy-MM-dd");
            eligibityCheck.elig.plan_begin_date = startDate + "-" + endDate;

            string inputFormat = "YYYMMdd";

            DateTime.TryParseExact(startDate, inputFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime elgStartDate);
            DateTime.TryParseExact(endDate, inputFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime elgEndDate);

            //AddToEligibilityCheckTbl
            _mapper.Map(eligibityCheck.elig, eligibilityCheckObj);
            eligibilityCheckObj.StartDate = DateTime.ParseExact(startDate, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            eligibilityCheckObj.EndDate = DateTime.ParseExact(endDate, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            eligibilityCheckObj.Id = clientId;
            eligibilityCheckObj.IsActive = true;
            eligibilityCheckObj.IsDeleted = false;
            eligibilityCheckObj.CreatedBy = _currentUserService.UserId;
            eligibilityCheckObj.CreatedOn = DateTime.UtcNow;

            await _context.Set<EligibilityCheck>().AddAsync(eligibilityCheckObj);
            await _context.SaveChangesAsync();

            if (eligibityCheck.elig.benefit.Count > 0)
            {
                var benefit = eligibityCheck.elig.benefit
                    .FirstOrDefault(l =>
                        l.benefit_description == "Professional (Physician) Visit - Office"
                            && l.benefit_coverage_description == "Co-Payment"
                            && l.benefit_notes == null
                    );

                Benefits benefits = new()
                {
                    Insurance_type_description = benefit.insurance_type_description,
                    Insurance_type_code = benefit.insurance_type_code,
                    Date_of_last_update = benefit.date_of_last_update,
                    Benefit_code = benefit.benefit_code,
                    Benefit_coverage_description = benefit.benefit_coverage_description,
                    Benefit_notes = benefit.benefit_notes,
                    Insurance_plan = benefit.insurance_plan,
                    Benefit_coverage_code = benefit.benefit_coverage_code,
                    Benefit_description = benefit.benefit_description,
                    Benefit_amount = benefit.benefit_amount,
                    Benefit_level_code = benefit.benefit_level_code,
                    Benefit_period_code = benefit.benefit_period_code,
                    Inplan_network = benefit.inplan_network,
                    Benefit_level_description = benefit.benefit_level_description,
                    Benefit_period_description = benefit.benefit_period_description,
                    EligibilityCheckId = eligibilityCheckObj.EligibilityCheckId,
                    IsActive = true,
                    IsDeleted = false,
                    CreatedBy = _currentUserService.UserId,
                    CreatedOn = DateTime.UtcNow
                };

                await _context.Set<Benefits>().AddAsync(benefits);
                await _context.SaveChangesAsync();
            }

            return eligibilityCheckObj;
        }

        public async Task<AppResponse<EligibilityCheckDto>> EligibilityCheck(int clientId)
        {
            var result = new AppResponse<EligibilityCheckDto>();

            try
            {
                using var connection = _dapperContext.CreateOrganizationConnection();

                var dbParams = new
                {
                    Clientid = clientId,
                };

                var user = await connection.QueryFirstOrDefaultAsync<EligibityPatientDetail>
                (
                    "usp_clmGetEligibilityPatientById",
                    dbParams,
                    commandType: CommandType.StoredProcedure
                );

                string accountKeyContent = _claimMDOptions.AccountKey;
                var elegibilityCheckModel = new EligibilityCheckPatientModel
                {
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    NPI = user.NPI,
                    GroupOrPolicyNo = user.GroupOrPolicyNo,
                    CarrierPayerID = user.CarrierPayerID,
                    ProviderLastName = user.ProviderLastName,
                    ProviderFirstName = user.ProviderFirstName,
                    PatRel = "18",
                    Fdos = DateTime.UtcNow.ToString("yyyyMMdd"),
                    AccountKey = accountKeyContent
                };

                var eligibilityCheckResult = await _context.Set<EligibilityCheck>()
                    .FirstOrDefaultAsync(x => x.Id == clientId && x.ins_number == user.GroupOrPolicyNo);

                if (eligibilityCheckResult == null)
                {

                    EligibilityCheck eligibiltyCheckAfterAdd = await AddEligibilityData(clientId, elegibilityCheckModel);

                    //var eligibiltyCheckAfterAdd = await _context.EligibilityCheck.Where(x => x.PatientId == id.Result).FirstOrDefaultAsync();

                    if (eligibiltyCheckAfterAdd.EligibilityCheckId > 0)
                    {
                        if (eligibiltyCheckAfterAdd.EndDate >= DateTime.Now)
                        {
                            var res = new EligibilityCheckDto
                            {
                                StartDate = eligibiltyCheckAfterAdd.StartDate,
                                EndDate = eligibiltyCheckAfterAdd.EndDate,
                                IsEligible = true
                            };
                            result.Data = res;
                            result.Message = "Eligible for claim";
                            result.StatusCode = (int)HttpStatusCodes.OK;
                        }
                    }
                    else
                    {
                        var res = new EligibilityCheckDto
                        {
                            StartDate = eligibiltyCheckAfterAdd.StartDate,
                            EndDate = eligibiltyCheckAfterAdd.EndDate,
                            IsEligible = false
                        };
                        result.Data = res;
                        result.Message = "Not eligible for claim";
                        result.StatusCode = (int)HttpStatusCodes.OK;
                    }
                }
                else
                {
                    if (eligibilityCheckResult.EndDate >= DateTime.Now)
                    {
                        var res = new EligibilityCheckDto
                        {
                            StartDate = eligibilityCheckResult.StartDate,
                            EndDate = eligibilityCheckResult.EndDate,
                            IsEligible = true
                        };
                        result.Data = res;
                        result.Message = "Eligible for claim";
                        result.StatusCode = (int)HttpStatusCodes.OK;
                    }
                    else
                    {
                        var eligibiltyCheckAfterUpdate = UpdateEligibilityData(clientId, eligibilityCheckResult, elegibilityCheckModel);

                        if (eligibiltyCheckAfterUpdate.Result.EndDate >= DateTime.Now)
                        {
                            var res = new EligibilityCheckDto
                            {
                                StartDate = eligibilityCheckResult.StartDate,
                                EndDate = eligibilityCheckResult.EndDate,
                                IsEligible = true
                            };
                            result.Data = res;
                            result.Message = "Eligible for claim";
                            result.StatusCode = (int)HttpStatusCodes.OK;
                        }
                        else
                        {
                            var res = new EligibilityCheckDto
                            {
                                StartDate = eligibilityCheckResult.StartDate,
                                EndDate = eligibilityCheckResult.EndDate,
                                IsEligible = false
                            };
                            result.Data = res;
                            result.Message = "Not eligible for claim";
                            result.StatusCode = (int)HttpStatusCodes.OK;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }

            return result;
        }

        public async Task<Domain.Entities.Claim.EligibilityCheck> UpdateEligibilityData(int patientId, Domain.Entities.Claim.EligibilityCheck eligibilityCheckObj, EligibilityCheckPatientModel eligibilityCheckPatient)
        {
            try
            {
                EligibityCheckModel eligibityCheck = await _patientEligibilityCheckService.CheckPatientEligibility(eligibilityCheckPatient);

                string elgDate = eligibityCheck.elig.plan_begin_date;
                string[] eligiblityDateParts = elgDate.Split('-');
                string startDate = eligiblityDateParts[0];
                string endDate = eligiblityDateParts[1];
                startDate = DateTime.ParseExact(startDate, "yyyyMMdd",
                CultureInfo.InvariantCulture).ToString("yyyy-MM-dd");
                endDate = DateTime.ParseExact(endDate, "yyyyMMdd",
                CultureInfo.InvariantCulture).ToString("yyyy-MM-dd");
                eligibityCheck.elig.plan_begin_date = startDate + "-" + endDate;
                string inputFormat = "YYYMMdd";
                string outputFormat = "YYY-MM-dd";
                DateTime.TryParseExact(startDate, inputFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime elgStartDate);
                DateTime.TryParseExact(endDate, inputFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime elgEndDate);

                //patientDetail.EligibilityStart = DateTime.Parse(elgStartDate.ToString(outputFormat));
                //patientDetail.EligibilityEnd = DateTime.Parse(elgEndDate.ToString(outputFormat));

                //UpdateToEligibilityCheckTbl
                _mapper.Map(eligibityCheck.elig, eligibilityCheckObj);
                eligibilityCheckObj.StartDate = DateTime.ParseExact(startDate, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                eligibilityCheckObj.EndDate = DateTime.ParseExact(endDate, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                eligibilityCheckObj.CreatedBy = 17;
                eligibilityCheckObj.CreatedOn = DateTime.UtcNow;
                _context.Set<EligibilityCheck>().Update(eligibilityCheckObj);
                await _context.SaveChangesAsync();


                if (eligibityCheck.elig.benefit.Count > 0)
                {
                    var benefit = eligibityCheck.elig.benefit.Where(l => l.benefit_description == "Professional (Physician) Visit - Office" && l.benefit_coverage_description == "Co-Payment" && l.benefit_notes == null).FirstOrDefault();

                    Benefits benefits = new Benefits();
                    benefits.Insurance_type_description = benefit.insurance_type_description;
                    benefits.Insurance_type_code = benefit.insurance_type_code;
                    benefits.Date_of_last_update = benefit.date_of_last_update;
                    benefits.Benefit_code = benefit.benefit_code;
                    benefits.Benefit_coverage_description = benefit.benefit_coverage_description;
                    benefits.Benefit_notes = benefit.benefit_notes;
                    benefits.Insurance_plan = benefit.insurance_plan;
                    benefits.Benefit_coverage_code = benefit.benefit_coverage_code;
                    benefits.Benefit_description = benefit.benefit_description;
                    benefits.Benefit_amount = benefit.benefit_amount;
                    benefits.Benefit_level_code = benefit.benefit_level_code;
                    benefits.Benefit_period_code = benefit.benefit_period_code;
                    benefits.Inplan_network = benefit.inplan_network;
                    benefits.Benefit_level_description = benefit.benefit_level_description;
                    benefits.Benefit_period_description = benefit.benefit_period_description;
                    eligibilityCheckObj.CreatedBy = 17;
                    eligibilityCheckObj.CreatedOn = DateTime.UtcNow;
                    _context.Set<EligibilityCheck>().Update(eligibilityCheckObj);
                    await _context.SaveChangesAsync();
                }
                return eligibilityCheckObj;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<AppResponse<App.Core.Models.Claims.Claim>> UploadBatchFile(ClaimUploadModel claimModelVM)
        {
            try
            {
                var OrgID = _currentUserService.OrganizationId;
                AppResponse<App.Core.Models.Claims.Claim> responseData = new AppResponse<App.Core.Models.Claims.Claim>();
                var serviceLines = await _context.Set<ClaimServiceLine>().Where(x => x.ClaimId == claimModelVM.ClaimId).ToListAsync();

                string resultString = string.Empty;

                var claimModel = new ClaimModel_MD();

                claimModel.fileid = DateTime.Now.ToString("yyyyMMddmmss") + "0" + claimModelVM.AppointmentId.ToString();

                //GET Patients details
                //DynamicParameters dynamicParameters = new DynamicParameters();
                //dynamicParameters.Add("@PatientId", claimModelVM.PatientId.ToString());
                //dynamicParameters.Add("@AppointmentId", claimModelVM.AppointmentId);
                //dynamicParameters.Add("@ClaimId", claimModelVM.ClaimId);
                //dynamicParameters.Add("@InsuranceTypeId", 1);

                //var claim = await _baseRepository.GetFirstOrDefaultAsync<ClaimVM>(DatabaseName.CatalystBehvOrganization,
                //    SQLObjects.usp_clmGetClaimDetailsByPatientId, dynamicParameters, commandType: CommandType.StoredProcedure);

                using var connection = _dapperContext.CreateOrganizationConnection();
                var dbParams = new
                {
                    PatientID = claimModelVM.PatientId,
                    AppointmentId = claimModelVM.AppointmentId,
                    ClaimId = claimModelVM.ClaimId,
                    InsuranceTypeId = 1
                };

                var claim = await connection.QueryFirstOrDefaultAsync<ClaimVM>
                (
                    "usp_clmGetClaimDetailsByPatientId",
                    dbParams,
                    commandType: CommandType.StoredProcedure
                );


                using var connections = _dapperContext.CreateOrganizationConnection();
                var dbClaimParam = new
                {
                    ClaimIds = claimModelVM.ClaimId,
                    UserId = _currentUserService.UserId,
                    PayerPreference = "",
                    SubmissionType = "Batch",
                    TotalClaims = 1,
                    FileName = claimModel.fileid,
                    OrganizationId = OrgID,
                    IPAddress = _currentUserService.IpAddress,
                    InsuranceTypeId = 1

                };
                var batchData = await connections.QueryFirstOrDefaultAsync<BatchIdModel>(
                           "usp_clmGenerateClaimBatchIdForBatchSubmit",
                           dbClaimParam,
                           commandType: CommandType.StoredProcedure);

                List<SubClaimIds> submittedClaimIds = JsonConvert.DeserializeObject<List<SubClaimIds>>(batchData.SubmittedClaimIds);

                _logger.LogInformation("Batch claim submitted by OrgId :" + "" + OrgID);

                claim.pat_dob = Convert.ToDateTime("1988-08-27").ToString("yyyy-MM-dd");
                //claim.bill_npi = claim.prov_npi;
                claim.bill_id = claimModel.fileid;
                claim.pat_sex = claim.pat_sex == "2" ? "F" : claim.pat_sex == "1" ? "M" : "U";
                // claim.bill_name = claim.prov_name_f + " " + claim.prov_name_m + " " + claim.prov_name_l;

                if (serviceLines.Count > 0)
                {
                    claim.diag_1 = serviceLines[0].DiagnosisCodePointer1 ?? "";
                    claim.diag_2 = serviceLines[0].DiagnosisCodePointer2 ?? "";
                    claim.diag_3 = serviceLines[0].DiagnosisCodePointer3 ?? "";
                    claim.diag_4 = serviceLines[0].DiagnosisCodePointer4 ?? "";
                }

                switch (claim.relation)
                {
                    case 7:
                        claim.pat_rel = "18";
                        break;
                    case 1:
                        claim.pat_rel = "19";
                        break;
                    case 4:
                        claim.pat_rel = "01";
                        break;

                }

                //claim.bill_taxid = "873472020";
                claim.bill_taxid_type = "E";

                claim.accept_assign = "Y";
                claim.amount_paid = "0.00";
                claim.auto_accident = "N";
                claim.pcn = submittedClaimIds.FirstOrDefault(x => x.ClaimId == claimModelVM.ClaimId).SubmittedClaimId.ToString();
                claim.ins_number = claim.ins_number;
                claim.ins_dob = Convert.ToDateTime(claim.ins_dob).ToString("yyyy-MM-dd");
                claim.ins_sex = claim.ins_sex == "2" ? "F" : claim.ins_sex == "1" ? "M" : "U";
                claim.remote_claimid = claimModelVM.ClaimId.ToString();
                claim.remote_fileid = claimModel.fileid;
                claim.remote_batchid = batchData.ClaimBatchId.ToString();

                decimal totalCharge = 0;
                claimModel.Charge = new List<Charge>();
                //  var serviceLines = await _context.ClaimServiceLine.Where(x => x.ClaimId == claimModelVM.ClaimId).ToListAsync();

                foreach (var service in serviceLines)
                {
                    string diagRef = "";

                    if (!string.IsNullOrEmpty(service.DiagnosisCodePointer1))
                    {
                        diagRef += "A";
                    }
                    if (!string.IsNullOrEmpty(service.DiagnosisCodePointer2))
                    {
                        diagRef += "B";
                    }
                    if (!string.IsNullOrEmpty(service.DiagnosisCodePointer3))
                    {
                        diagRef += "C";
                    }
                    if (!string.IsNullOrEmpty(service.DiagnosisCodePointer4))
                    {
                        diagRef += "D";
                    }

                    var charge = new Charge()
                    {
                        charge = service.TotalAmount.ToString(),
                        diag_ref = diagRef,
                        from_date = claimModelVM.DOS.ToString("yyyy-MM-dd"),
                        mod1 = service.Modifier1 != null ? service.Modifier1 : "",
                        mod2 = "",
                        mod3 = "",
                        mod4 = "",
                        narrative = "",
                        ndc_code = "",
                        ndc_dosage = "",
                        ndc_measure = "",
                        place_of_service = service.PlaceOfService ?? "",
                        proc_code = service.ServiceCode,
                        remote_chgid = service.ClaimServiceLineId.ToString(),
                        units = service.Quantity.ToString()
                    };
                    claimModel.Charge.Add(charge);
                    totalCharge += service.TotalAmount;
                }

                claim.total_charge = totalCharge.ToString();
                claimModel.claim = claim;


                var claimKeys = claimModel.claim.GetType().GetProperties();
                StringBuilder sb = new StringBuilder();

                #region Create XML file from code

                sb.Append("<claims fileid=\"" + claimModel.fileid + "\">");

                sb.Append("<claim");
                foreach (var claimKey in claimKeys)
                {
                    sb.Append(" " + claimKey.Name + "=\"" + claimKey.GetValue(claimModel.claim, null) + "\"");
                }
                sb.Append(">");

                //charges
                foreach (var chrg in claimModel.Charge)
                {
                    var chargeKeys = chrg.GetType().GetProperties();
                    sb.Append("<charge");
                    foreach (var chargeKey in chargeKeys)
                    {
                        sb.Append(" " + chargeKey.Name + "=\"" + chargeKey.GetValue(chrg, null) + "\"");
                    }
                    sb.Append("/>");
                }
                sb.Append("</claim>");

                sb.Append("</claims>");
                #endregion


                #region Edit XML File code
                //string templateFilePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\ClaimMD\claimTemplate.xml");
                //Create an instance of the XmlTextReader
                //XmlTextReader reader = new XmlTextReader(templateFilePath);

                ////Read through the XML
                //while (reader.Read())
                //{
                //    switch (reader.NodeType)
                //    {
                //        case XmlNodeType.Element: // The node is an element.
                //            sb.Append("<" + reader.Name);

                //            while (reader.MoveToNextAttribute()) // Read the attributes.
                //            {
                //                switch (reader.Name)
                //                {
                //                    case "fileid":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.fileid + "'");
                //                        break;

                //                    //charge
                //                    case "charge":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].charge + "'");
                //                        break;

                //                    case "diag_ref":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].diag_ref + "'");
                //                        break;

                //                    case "from_date":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].from_date + "'");
                //                        break; ;

                //                    case "mod1":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].mod1 + "'");
                //                        break; ;

                //                    case "mod2":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].mod2 + "'");
                //                        break; ;

                //                    case "mod3":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].mod3 + "'");
                //                        break; ;

                //                    case "mod4":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].mod4 + "'");
                //                        break; ;

                //                    case "narrative":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].narrative + "'");
                //                        break; ;

                //                    case "ndc_code":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].ndc_code + "'");
                //                        break; ;

                //                    case "ndc_dosage":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].ndc_dosage + "'");
                //                        break; ;

                //                    case "ndc_measure":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].ndc_measure + "'");
                //                        break;
                //                    case "place_of_service":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].place_of_service + "'");
                //                        break;
                //                    case "proc_code":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].proc_code + "'");
                //                        break;
                //                    case "remote_chgid":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].remote_chgid + "'");
                //                        break;
                //                    case "units":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].units + "'");
                //                        break;
                //                }
                //                foreach (var key in keys)
                //                {
                //                    if (key.Name == reader.Name)
                //                    {
                //                        sb.Append(" " + reader.Name + "='" + key.GetValue(claimModel.claim, null) + "'");
                //                    }
                //                }
                //            }

                //            #region cd
                //            //switch(reader.Name)
                //            //{
                //            //    case "fileid":
                //            //        sb.Append(" " + reader.Name + "='" + fileid + "'");
                //            //        break;

                //            //    case "accept_assign":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.accept_assign + "'");
                //            //        break;

                //            //    case "amount_paid":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.amount_paid + "'");
                //            //        break;

                //            //    case "auto_accident":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.auto_accident + "'");
                //            //        break;

                //            //    case "auto_accident_state":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.auto_accident_state + "'");
                //            //        break;

                //            //    case "bill_addr_1":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_addr_1 + "'");
                //            //        break;

                //            //    case "bill_addr_2":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_addr_2 + "'");
                //            //        break;

                //            //    case "bill_city":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_city + "'");
                //            //        break;

                //            //    case "bill_id":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_id + "'");
                //            //        break;

                //            //    case "bill_name":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_name + "'");
                //            //        break;

                //            //    case "bill_npi":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_npi + "'");
                //            //        break;

                //            //    case "bill_phone":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_phone + "'");
                //            //        break;

                //            //    case "bill_state":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_state + "'");
                //            //        break;

                //            //    case "bill_taxid":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_taxid + "'");
                //            //        break;

                //            //    case "bill_taxid_type":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_taxid_type + "'");
                //            //        break;

                //            //    case "bill_zip":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_zip + "'");
                //            //        break;

                //            //    case "diag_1":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.diag_1 + "'");
                //            //        break; 

                //            //    case "diag_2":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.diag_2 + "'");
                //            //        break; 

                //            //    case "ins_addr_1":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.ins_addr_1 + "'");
                //            //        break; 

                //            //    case "ins_addr_2":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.ins_addr_2 + "'");
                //            //        break; 

                //            //    case "ins_city":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.ins_city + "'");
                //            //        break;

                //            //    case "ins_country":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.ins_country + "'");
                //            //        break;
                //            //    case "ins_dob":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.ins_dob + "'");
                //            //        break;
                //            //    case "ins_employer":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.ins_employer + "'");
                //            //        break;
                //            //    case "ins_group":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.ins_group + "'");
                //            //        break;
                //            //    case "ins_name_f":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "ins_name_l":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "ins_name_m":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "ins_number":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "ins_phone":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "ins_plan":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "ins_sex":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "ins_state":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "ins_zip":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pat_addr_1":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pat_addr_2":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pat_city":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pat_country":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pat_dob":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pat_name_f":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pat_name_l":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pat_name_m":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pat_phone":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pat_rel":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pat_sex":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pat_state":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pat_zip":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pay_addr_1":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pay_addr_2":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pay_city":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "payer_name":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "payerid":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pcn":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "prov_name_f":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "prov_name_l":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "prov_npi":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "total_charge":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;

                //            //    //charge
                //            //    case "charge":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;

                //            //    case "diag_ref":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;

                //            //    case "from_date":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break; ;

                //            //    case "mod1":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break; ;

                //            //    case "mod2":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break; ;

                //            //    case "mod3":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break; ;

                //            //    case "mod4":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break; ;

                //            //    case "narrative":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break; ;

                //            //    case "ndc_code":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break; ;

                //            //    case "ndc_dosage":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break; ;

                //            //    case "ndc_measure":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "place_of_service":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "proc_code":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "remote_chgid":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "units":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //}
                //            #endregion

                //            if (reader.Name != "units")
                //                sb.Append(">");
                //            else
                //                sb.Append("/>");
                //            break;
                //        case XmlNodeType.Text: //Display the text in each element.
                //            sb.Append(claimModel.claim);
                //            break;
                //        case XmlNodeType.EndElement: //Display the end of the element.
                //            sb.Append("</" + reader.Name);
                //            sb.Append(">");
                //            break;
                //    }
                //}
                #endregion

                string fileName = claimModel.fileid + ".xml";
                //Sachin M
                //string latestFilePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\ClaimMD\XmlFiles\" + fileName);
                //StreamWriter sw = new StreamWriter(latestFilePath, true, Encoding.ASCII);

                ////Write out the numbers 1 to 10 on the same line.
                //sw.Write(sb.ToString());

                //close the file
                //sw.Close();

                //DirectoryInfo d = new DirectoryInfo(Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\ClaimMD\XmlFiles"));
                //FileInfo[] Files = d.GetFiles();

                using var c = _httpClientFactory.CreateClient();
                //Sachin M
                //byte[] file_bytes = System.IO.File.ReadAllBytes(latestFilePath);
                byte[] file_bytes = Encoding.ASCII.GetBytes(sb.ToString());

                var accountKeyContent = new StringContent(_claimMDOptions.AccountKey);
                //var uploadUrl = (_configuration["ClaimMD:Upload_URL"]);
                accountKeyContent.Headers.Remove("Content-Type");
                accountKeyContent.Headers.Add("Content-Disposition", "form-data; name=\"AccountKey\"");

                var fileContent = new ByteArrayContent(file_bytes);
                fileContent.Headers.Add("Content-Disposition", $"form-data; name=\"File\"; filename=\"{fileName}\"");
                fileContent.Headers.Add("Content-Type", "text/plain");

                MultipartFormDataContent content = new MultipartFormDataContent();
                content.Add(accountKeyContent);
                content.Add(fileContent);
                using (var response = await c.PostAsync("https://www.claim.md/services/upload/", content))
                {
                    //Console.WriteLine("waiting on response");
                    resultString = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Found Claim Result", resultString);
                    //Console.WriteLine(resultString);
                    App.Core.Models.Claims.Result result = new App.Core.Models.Claims.Result();
                    App.Core.Models.Claims.Claim curClaim = null;
                    using (StringReader sr = new StringReader(resultString))
                    {
                        XmlTextReader xmlReader = new XmlTextReader(sr);
                        while (xmlReader.Read())
                        {
                            if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "result")
                            {
                                if (xmlReader.HasAttributes)
                                {
                                    //Console.WriteLine(xmlReader.GetAttribute("messages"));
                                    //Console.WriteLine("found result");
                                    result.Messages = xmlReader.GetAttribute("messages");

                                }
                            }

                            if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "claim")
                            {
                                if (xmlReader.HasAttributes)
                                {
                                    curClaim = new Claim();
                                    result.Claims.Add(curClaim);
                                    curClaim.BatchId = xmlReader.GetAttribute("batchid");
                                    curClaim.ClaimId = xmlReader.GetAttribute("claimid");
                                    curClaim.ClaimMDId = xmlReader.GetAttribute("claimmd_id");
                                    curClaim.BillNpi = xmlReader.GetAttribute("bill_npi");
                                    curClaim.BillTaxId = xmlReader.GetAttribute("bill_taxid");
                                    curClaim.Fdos = xmlReader.GetAttribute("fdos");
                                    curClaim.Fileid = xmlReader.GetAttribute("fileid");
                                    curClaim.Filename = xmlReader.GetAttribute("filename");
                                    curClaim.InsNumber = xmlReader.GetAttribute("ins_number");
                                    curClaim.PayerId = xmlReader.GetAttribute("claimmd_id");
                                    curClaim.Pcn = xmlReader.GetAttribute("pcn");
                                    curClaim.SenderIcn = xmlReader.GetAttribute("sender_icn");
                                    curClaim.SenderName = xmlReader.GetAttribute("sender_name");
                                    curClaim.SenderId = xmlReader.GetAttribute("sender_id");
                                    curClaim.Status = xmlReader.GetAttribute("status");
                                    curClaim.TotalCharge = double.Parse(xmlReader.GetAttribute("total_charge"));

                                    if (curClaim.Status == "A")
                                    {
                                        await _context.Set<ClaimUploadResponse>().AddAsync(new ClaimUploadResponse()
                                        {
                                            BatchId = curClaim.BatchId,
                                            ClaimId = curClaim.ClaimId,
                                            ClaimMDId = curClaim.ClaimMDId,
                                            BillNpi = curClaim.BillNpi,
                                            BillTaxId = curClaim.BillTaxId,
                                            Fdos = curClaim.Fdos,
                                            Fileid = curClaim.Fileid,
                                            // Sachin M
                                            //Filename = curClaim.Filename,
                                            Filename = sb.ToString(),
                                            InsNumber = curClaim.InsNumber,
                                            PayerId = curClaim.PayerId,
                                            Pcn = curClaim.Pcn,
                                            SenderIcn = curClaim.SenderIcn,
                                            SenderName = curClaim.SenderName,
                                            SenderId = curClaim.SenderId,
                                            Status = curClaim.Status,
                                            TotalCharge = curClaim.TotalCharge,
                                            PatientId = claimModelVM.PatientId,
                                            EncounterId = claimModelVM.AppointmentId > 0 ? claimModelVM.AppointmentId : null,
                                        });
                                        await _context.SaveChangesAsync();

                                        //Commented to uncomment later for submitted claims
                                        DynamicParameters dynamicParameter = new DynamicParameters();
                                        dynamicParameter.Add("@ClaimId", Convert.ToInt64(curClaim.Pcn));
                                        dynamicParameter.Add("@Status", "Submitted");
                                        //var NurseList = await _baseRepository.GetFirstOrDefaultAsync<MessageResponse>(DatabaseName.TriSpireBehvOrganization,
                                        //    SQLObjects.usp_clmUpdateClaimStatus, dynamicParameter, commandType: CommandType.StoredProcedure);


                                        using var conne = _dapperContext.CreateOrganizationConnection();
                                        var dbPara = new
                                        {

                                            ClaimId = curClaim.ClaimId,
                                            Status = curClaim.Status


                                        };
                                        var clmStatusList = await conne.QueryFirstOrDefaultAsync<MessageResponse>(
                                                   "usp_clmUpdateClaimStatus",
                                                   dbPara,
                                                   commandType: CommandType.StoredProcedure);

                                        responseData.Data = curClaim;
                                        responseData.Message = "Claim Uploaded successfully";
                                        responseData.StatusCode = (int)HttpStatusCodes.OK;
                                    }
                                    else
                                    {
                                        await _context.Set<ClaimUploadResponse>().AddAsync(new ClaimUploadResponse()
                                        {
                                            BatchId = curClaim.BatchId,
                                            ClaimId = curClaim.ClaimId,
                                            ClaimMDId = curClaim.ClaimMDId,
                                            BillNpi = curClaim.BillNpi,
                                            BillTaxId = curClaim.BillTaxId,
                                            Fdos = curClaim.Fdos,
                                            Fileid = curClaim.Fileid,
                                            Filename = curClaim.Filename,
                                            InsNumber = curClaim.InsNumber,
                                            PayerId = curClaim.PayerId,
                                            Pcn = submittedClaimIds.FirstOrDefault(x => x.ClaimId == claimModelVM.ClaimId).SubmittedClaimId.ToString(),
                                            SenderIcn = curClaim.SenderIcn,
                                            SenderName = curClaim.SenderName,
                                            SenderId = curClaim.SenderId,
                                            Status = curClaim.Status,
                                            TotalCharge = curClaim.TotalCharge,
                                            PatientId = claimModelVM.PatientId,
                                            EncounterId = claimModelVM.AppointmentId > 0 ? claimModelVM.AppointmentId : null,
                                        });
                                        await _context.SaveChangesAsync();

                                        DynamicParameters dynamicParameter = new DynamicParameters();
                                        dynamicParameter.Add("@ClaimId", Convert.ToInt64(curClaim.Pcn));
                                        dynamicParameter.Add("@Status", "Submitted");
                                        //var NurseList = await _baseRepository.GetFirstOrDefaultAsync<MessageResponse>(DatabaseName.CatalystBehvOrganization,
                                        //    SQLObjects.usp_clmUpdateClaimStatus, dynamicParameter, commandType: CommandType.StoredProcedure);

                                        using var connect = _dapperContext.CreateOrganizationConnection();
                                        var dbParame = new
                                        {
                                            ClaimId = curClaim.ClaimId,
                                            Status = curClaim.Status,

                                        };
                                        var claimList = await connect.QueryFirstOrDefaultAsync<MessageResponse>(
                                                   "usp_clmUpdateClaimStatus",
                                                   dbParame,
                                                   commandType: CommandType.StoredProcedure);

                                        responseData.Data = curClaim;
                                        responseData.Message = "Claim Uploaded successfully";
                                        responseData.StatusCode = (int)HttpStatusCodes.OK;
                                    }
                                };
                            }

                            if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "messages")
                            {
                                if (xmlReader.HasAttributes)
                                {
                                    MessageType message = new MessageType();
                                    message.Fields = xmlReader.GetAttribute("fields");
                                    curClaim.Messages.Add(message);

                                    responseData.Data = curClaim;
                                    responseData.Message = message.Message;
                                    responseData.StatusCode = (int)HttpStatusCodes.OK;
                                }
                            }

                            if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "error")
                            {
                                if (xmlReader.HasAttributes)
                                {
                                    result.Error = new Error();
                                    result.Error.ErrorCode = xmlReader.GetAttribute("error_code");
                                    result.Error.Error_Mesg = xmlReader.GetAttribute("error_mesg");


                                    responseData.Data = null;
                                    responseData.Message = result.Error.Error_Mesg;
                                    responseData.StatusCode = (int)HttpStatusCodes.OK;
                                }
                            }
                        }
                    }

                    //string json = JsonConvert.SerializeObject(result, Newtonsoft.Json.Formatting.Indented);
                }

                return responseData;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error in UploadBatchFile", ex.Message);
                _logger.LogError(ex.StackTrace, ex);
                _logger.LogError(ex.Message, ex);
                throw ex;
            }
        }

        public async Task<AppResponse<App.Core.Models.Claims.Claim>> UploadSecondarySubmissionBatchFile(ClaimSeconderyUploadModel claimSecModel)
        {
            try
            {
                var OrgID = _currentUserService.OrganizationId;
                AppResponse<App.Core.Models.Claims.Claim> responseData = new AppResponse<App.Core.Models.Claims.Claim>();
                var serviceLines = await _context.Set<ClaimServiceLine>().Where(x => x.ClaimServiceLineId == claimSecModel.ClaimServiceLineId).ToListAsync();

                var insuranceInfo = await _context.Set<ClientInsuranceAndSubscriberInfo>().Where(x => x.ClientId == claimSecModel.PatientId && x.InsuranceTypeId == claimSecModel.InsuranceTypeId).FirstOrDefaultAsync();
                var claimInsuInfo = await _context.Set<ClaimInsuranceInfo>().FirstOrDefaultAsync(c => c.ClaimId == claimSecModel.ClaimId && c.InsuranceTypeId == claimSecModel.InsuranceTypeId);
                if (insuranceInfo != null && claimInsuInfo == null)
                {
                    insuranceInfo.InsuranceCompanyName = await _context.Set<InsuranceCompanies>().Where(x => x.InsuranceCompanyId == insuranceInfo.InsuranceCompanyId).Select(y => y.Name).FirstOrDefaultAsync();

                    ClaimInsuranceInfo claimInsuranceInfo = new ClaimInsuranceInfo();
                    claimInsuranceInfo.ClaimId = claimSecModel.ClaimId;
                    claimInsuranceInfo.InsurancePlanName = insuranceInfo.InsurancePlanName;
                    claimInsuranceInfo.InsuranceID = insuranceInfo.InsuranceID;
                    claimInsuranceInfo.InsuranceCompanyName = insuranceInfo.InsuranceCompanyName;
                    claimInsuranceInfo.InsuranceCompanyId = insuranceInfo.InsuranceCompanyId;
                    claimInsuranceInfo.InsuranceEndDate = insuranceInfo.InsuranceEndDate;
                    claimInsuranceInfo.InsuranceIssueDate = insuranceInfo.InsuranceIssueDate;
                    claimInsuranceInfo.IsAndInsuredPersonSame = insuranceInfo.IsClientAndInsuredPersonSame;
                    claimInsuranceInfo.Coinsurance = Convert.ToDecimal(insuranceInfo.Coinsurance != "" ? insuranceInfo.Coinsurance : 0);
                    claimInsuranceInfo.Copay = Convert.ToDecimal(insuranceInfo.Copay != "" ? insuranceInfo.Copay : 0);
                    claimInsuranceInfo.Deductible = insuranceInfo.Deductible;
                    claimInsuranceInfo.PrimaryInsuranceNotes = insuranceInfo.PrimaryInsuranceNotes;
                    claimInsuranceInfo.InsuranceIdNumber = insuranceInfo.InsuranceIdNumber;
                    claimInsuranceInfo.InsuranceCompanyAddress = insuranceInfo.InsuranceCompanyAddress;
                    claimInsuranceInfo.InsuranceGroupName = insuranceInfo.InsuranceGroupName;
                    claimInsuranceInfo.InsuranceTypeId = insuranceInfo.InsuranceTypeId;
                    claimInsuranceInfo.PatientInsuranceId = insuranceInfo.ClientInsuranceAndSubscriberInfoId;

                    await _context.Set<ClaimInsuranceInfo>().AddAsync(claimInsuranceInfo);
                    await _context.SaveChangesAsync();

                }

                string resultString = string.Empty;

                var claimModel = new SecClaimModel_MD();

                var claimData = await _context.Set<Domain.Entities.Claim.Claims>().Where(x => x.ClaimId == claimSecModel.ClaimId).FirstOrDefaultAsync();
                claimSecModel.DOS = claimData.DOS;

                claimModel.fileid = DateTime.Now.ToString("yyyyMMddmmss") + "0" + claimSecModel.AppointmentId.ToString();

                //GET Patients details
                //DynamicParameters dynamicParameters = new DynamicParameters();
                //dynamicParameters.Add("@PatientId", claimModelVM.PatientId.ToString());
                //dynamicParameters.Add("@AppointmentId", claimModelVM.AppointmentId);
                //dynamicParameters.Add("@ClaimId", claimModelVM.ClaimId);
                //dynamicParameters.Add("@InsuranceTypeId", ClaimInsuranceType.Secondary);

                //var claim = await _baseRepository.GetFirstOrDefaultAsync<ClaimVM>(DatabaseName.CatalystBehvOrganization,
                //    SQLObjects.usp_clmGetClaimDetailsSeconderyByPatientId, dynamicParameters, commandType: CommandType.StoredProcedure);

                using var connection = _dapperContext.CreateOrganizationConnection();
                var dbParam = new
                {
                    PatientId = claimSecModel.PatientId,
                    AppointmentId = claimSecModel.AppointmentId,
                    ClaimId = claimSecModel.ClaimId,
                    InsuranceTypeId = insuranceInfo.InsuranceTypeId
                };

                var claim = await connection.QueryFirstOrDefaultAsync<ClaimVM>(
                           "usp_clmGetClaimDetailsSeconderyByPatientId",
                           dbParam,
                           commandType: CommandType.StoredProcedure);


                DynamicParameters secDynamicParameters = new DynamicParameters();
                secDynamicParameters.Add("@ClaimIds", claimSecModel.ClaimId);
                secDynamicParameters.Add("@UserId", _currentUserService.UserId);
                secDynamicParameters.Add("@PayerPreference", " ");
                secDynamicParameters.Add("@SubmissionType", "Batch");
                secDynamicParameters.Add("@TotalClaims", 1);
                secDynamicParameters.Add("@FileName", claimModel.fileid);
                secDynamicParameters.Add("@OrganizationId", OrgID);
                secDynamicParameters.Add("@IpAddress", _currentUserService.IpAddress);
                secDynamicParameters.Add("@InsuranceTypeId", claimSecModel.InsuranceTypeId);


                //var batchData = await _baseRepository.GetFirstOrDefaultAsync<BatchIdModel>(DatabaseName.CatalystBehvOrganization,
                // SQLObjects.usp_clmGenerateClaimBatchIdForBatchSubmit, secDynamicParameters, commandType: CommandType.StoredProcedure);


                using var connect = _dapperContext.CreateOrganizationConnection();
                var dbParame = new
                {
                    ClaimIds = claimSecModel.ClaimId,
                    UserId = _currentUserService.UserId,
                    PayerPreference = "",
                    SubmissionType = "Batch",
                    TotalClaims = 1,
                    FileName = claimModel.fileid,
                    OrganizationId = OrgID,
                    IPAddress = _currentUserService.IpAddress,
                    InsuranceTypeId = claimSecModel.InsuranceTypeId

                };
                var batchData = await connect.QueryFirstOrDefaultAsync<BatchIdModel>(
                           "usp_clmGenerateClaimBatchIdForBatchSubmit",
                           dbParame,
                           commandType: CommandType.StoredProcedure);

                List<SubClaimIds> submittedClaimIds = JsonConvert.DeserializeObject<List<SubClaimIds>>(batchData.SubmittedClaimIds);

                _logger.LogInformation("Batch claim submitted by OrgId :" + "" + OrgID);

                claim.pat_dob = Convert.ToDateTime(claim.pat_dob).ToString("yyyy-MM-dd");
                claim.payer_order = "Secondary";


                //claim.bill_npi = claim.prov_npi;
                claim.bill_id = claimModel.fileid;
                claim.pat_sex = claim.pat_sex == "2" ? "F" : claim.pat_sex == "1" ? "M" : "U";
                // claim.bill_name = claim.prov_name_f + " " + claim.prov_name_m + " " + claim.prov_name_l;

                if (serviceLines.Count > 0)
                {
                    claim.diag_1 = serviceLines[0].DiagnosisCodePointer1 ?? "";
                    claim.diag_2 = serviceLines[0].DiagnosisCodePointer2 ?? "";
                    claim.diag_3 = serviceLines[0].DiagnosisCodePointer3 ?? "";
                    claim.diag_4 = serviceLines[0].DiagnosisCodePointer4 ?? "";
                }

                switch (claim.relation)
                {
                    case 7:
                        claim.pat_rel = "18";
                        break;
                    case 1:
                        claim.pat_rel = "19";
                        break;
                    case 4:
                        claim.pat_rel = "01";
                        break;

                }

                //claim.bill_taxid = "873472020";
                claim.bill_taxid_type = "E";

                claim.accept_assign = "Y";
                claim.amount_paid = "0.00";
                claim.auto_accident = "N";
                claim.pcn = submittedClaimIds.FirstOrDefault(x => x.ClaimId == claimSecModel.ClaimId).SubmittedClaimId.ToString();
                //claim.ins_zip = _cryptoManager.DecryptText($"{claim.ins_zip}");
                //claim.ins_addr_1 = _cryptoManager.DecryptText($"{claim.ins_addr_1}");
                //claim.ins_plan = _cryptoManager.DecryptText($"{claim.ins_plan}");
                claim.ins_number = claim.ins_number;
                //  claim.other_ins_number = claim.ins_number;
                //  claim.other_payer_name = claim.payer_name;
                claim.ins_dob = Convert.ToDateTime(claim.ins_dob).ToString("yyyy-MM-dd");
                //claim.bill_npi = claim.prov_npi;;
                claim.other_ins_name_f = claim.ins_name_f;
                claim.ins_sex = claim.ins_sex == "2" ? "F" : claim.ins_sex == "1" ? "M" : "U";
                //// claim.other_ins_name_l = claim.ins_name_l;

                //claim.ins_group = _cryptoManager.DecryptText($"{claim.ins_group}");
                //claim.ins_city = _cryptoManager.DecryptText($"{claim.ins_city}");
                claim.remote_claimid = claimSecModel.ClaimId.ToString();
                claim.remote_fileid = claimModel.fileid;
                claim.remote_batchid = batchData.ClaimBatchId.ToString();
                claim.amount_paid = "";

                decimal totalCharge = 0;

                //DynamicParameters InsParameters = new DynamicParameters();
                //InsParameters.Add("@ClaimId", claimModelVM.ClaimId);
                //InsParameters.Add("@InsuranceTypeId", ClaimInsuranceType.Primary);
                //var claimInsurance = await _baseRepository.GetFirstOrDefaultAsync<ClaimInsuranceVM>(DatabaseName.CatalystBehvOrganization,
                //    SQLObjects.usp_clmGetClaimInsInfoByClaimId, InsParameters, commandType: CommandType.StoredProcedure);

                using var conne = _dapperContext.CreateOrganizationConnection();
                var dbParams = new
                {
                    ClaimId = claimSecModel.ClaimId,
                    InsuranceTypeId = insuranceInfo.InsuranceTypeId

                };
                var claimInsurance = await conne.QueryFirstOrDefaultAsync<ClaimInsuranceVM>(
                           "usp_clmGetClaimInsInfoByClaimId",
                           dbParams,
                           commandType: CommandType.StoredProcedure);

                // Added Secondery Claim Insurance Info 

                if (claimInsurance != null)
                {
                    claim.other_ins_name_f = claimInsurance.ins_name_f;
                    claim.other_ins_name_l = claimInsurance.ins_name_l;
                    claim.other_ins_number = claimInsurance.ins_number;
                    claim.other_payer_name = claimInsurance.payer_name;

                    switch (claimInsurance.relation)
                    {
                        case 7:
                            claim.other_pat_rel = "18";
                            break;
                        case 1:
                            claim.other_pat_rel = "19";
                            break;
                        case 4:
                            claim.other_pat_rel = "01";
                            break;
                    }
                    claim.other_ins_dob = Convert.ToDateTime(claimInsurance.ins_dob).ToString("yyyy-MM-dd");
                    claim.other_ins_sex = claimInsurance.ins_sex == "2" ? "F" : claimInsurance.ins_sex == "1" ? "M" : "U";

                }

                claimModel.SecCharge = new List<SecCharge>();
                //  var serviceLines = await _context.ClaimServiceLine.Where(x => x.ClaimId == claimModelVM.ClaimId).ToListAsync();

                foreach (var service in serviceLines)
                {
                    string diagRef = "";

                    if (!string.IsNullOrEmpty(service.DiagnosisCodePointer1))
                    {
                        diagRef += "A";
                    }
                    if (!string.IsNullOrEmpty(service.DiagnosisCodePointer2))
                    {
                        diagRef += "B";
                    }
                    if (!string.IsNullOrEmpty(service.DiagnosisCodePointer3))
                    {
                        diagRef += "C";
                    }
                    if (!string.IsNullOrEmpty(service.DiagnosisCodePointer4))
                    {
                        diagRef += "D";
                    }
                    int numAdjustments = 8;

                    // Initialize the dictionary
                    Dictionary<string, string> adjustments = new Dictionary<string, string>();

                    List<GetServiceByclaimServiceLineIdDto> response = null;
                    DynamicParameters dynamicParameters1 = new DynamicParameters();
                    dynamicParameters1.Add("@ClaimServiceLineId", claimSecModel.ClaimServiceLineId);

                    //var res = await _baseRepository.GetListAsync<GetServiceByclaimServiceLineIdDto>(DatabaseName.CatalystBehvOrganization,
                    //   SQLObjects.usp_clmGetChargesPayDetailsByServiceId, dynamicParameters1, commandType: CommandType.StoredProcedure);

                    using var conn = _dapperContext.CreateOrganizationConnection();
                    var dbPar = new
                    {
                        ClaimServiceLineId = claimSecModel.ClaimServiceLineId

                    };
                    var res = await conn.QueryAsync<GetServiceByclaimServiceLineIdDto>(
                               "usp_clmGetChargesPayDetailsByServiceId",
                               dbPar,
                               commandType: CommandType.StoredProcedure);

                    response = res.ToList();

                    var charges = new SecCharge()
                    {
                        charge = service.TotalAmount.ToString(),
                        diag_ref = diagRef,
                        from_date = claimSecModel.DOS.ToString("yyyy-MM-dd"),
                        mod1 = service.Modifier1 != null ? service.Modifier1 : "",
                        mod2 = "",
                        mod3 = "",
                        mod4 = "",
                        narrative = "",
                        ndc_code = "",
                        ndc_dosage = "",
                        ndc_measure = "",
                        place_of_service = service.PlaceOfService ?? "",
                        proc_code = service.ServiceCode,
                        remote_chgid = service.ClaimServiceLineId.ToString(),
                        units = service.Quantity.ToString(),
                        adj_code_1 = "",
                        adj_code_2 = "",
                        adj_code_3 = "",
                        adj_code_4 = "",
                        adj_code_5 = "",
                        adj_code_6 = "",
                        adj_code_7 = "",
                        adj_code_8 = "",
                        adj_amt_1 = "",
                        adj_amt_2 = "",
                        adj_amt_3 = "",
                        adj_amt_4 = "",
                        adj_amt_5 = "",
                        adj_amt_6 = "",
                        adj_amt_7 = "",
                        adj_amt_8 = ""
                    };

                    response.ForEach(x =>
                    {
                        if (x.InsuranceCompany != null)
                        {
                            x.InsuranceCompany = x.InsuranceCompany;
                        }

                        if (x.PaymentType == "CHK")
                        {


                            claim.amount_paid = x.Paid.ToString();
                            charges.primary_paid_amount = x.Paid.ToString();
                            charges.primary_paid_date = x.PaidDate.ToString("yyyy-MM-dd");

                        }
                        else if (x.PaymentType == "ADJUSTMENT_MINUS")
                        {
                            // charges.remote_chgid = x.EDIReferenceNumber;
                            charges.primary_allowed_amount = x.Allowed.ToString();



                        }
                    });

                    for (int i = 0; i <= response.Count - 1; i++)
                    {
                        if (response[i].PaymentType == "ADJUSTMENT_MINUS")
                        {
                            string adj_code_key = $"adj_code_{i}";
                            string adj_amt_key = $"adj_amt_{i}";

                            // Example values (you can replace these with your logic to fetch or generate values)
                            string adj_code_value = response[i].ReasonCodes;
                            string adj_amt_value = (response[i].TotalAdjustments).ToString();

                            // Add to dictionary
                            adjustments.Add(adj_code_key, adj_code_value);
                            adjustments.Add(adj_amt_key, adj_amt_value);
                        }
                    }


                    foreach (var kvp in adjustments)
                    {

                        switch (kvp.Key)
                        {
                            case ("adj_code_1"): charges.adj_code_1 = kvp.Value; break;
                            case ("adj_code_2"): charges.adj_code_2 = kvp.Value; break;
                            case ("adj_code_3"): charges.adj_code_3 = kvp.Value; break;
                            case ("adj_code_4"): charges.adj_code_4 = kvp.Value; break;
                            case ("adj_code_5"): charges.adj_code_5 = kvp.Value; break;
                            case ("adj_code_6"): charges.adj_code_6 = kvp.Value; break;
                            case ("adj_code_7"): charges.adj_code_7 = kvp.Value; break;
                            case ("adj_code_8"): charges.adj_code_8 = kvp.Value; break;

                            case ("adj_amt_1"): charges.adj_amt_1 = kvp.Value; break;
                            case ("adj_amt_2"): charges.adj_amt_2 = kvp.Value; break;
                            case ("adj_amt_3"): charges.adj_amt_3 = kvp.Value; break;
                            case ("adj_amt_4"): charges.adj_amt_4 = kvp.Value; break;
                            case ("adj_amt_5"): charges.adj_amt_5 = kvp.Value; break;
                            case ("adj_amt_6"): charges.adj_amt_6 = kvp.Value; break;
                            case ("adj_amt_7"): charges.adj_amt_7 = kvp.Value; break;
                            case ("adj_amt_8"): charges.adj_amt_8 = kvp.Value; break;
                            default:
                                break;
                        }

                    };
                    // Example usage:


                    claimModel.SecCharge.Add(charges);
                    totalCharge += service.TotalAmount;
                }

                claim.total_charge = totalCharge.ToString();

                claimModel.claim = claim;


                var claimKeys = claimModel.claim.GetType().GetProperties();
                StringBuilder sb = new StringBuilder();

                #region Create XML file from code

                sb.Append("<claims fileid=\"" + claimModel.fileid + "\">");

                sb.Append("<claim");
                foreach (var claimKey in claimKeys)
                {
                    sb.Append(" " + claimKey.Name + "=\"" + claimKey.GetValue(claimModel.claim, null) + "\"");
                }
                sb.Append(">");

                //charges
                foreach (var chrg in claimModel.SecCharge)
                {
                    var chargeKeys = chrg.GetType().GetProperties();
                    sb.Append("<charge");
                    foreach (var chargeKey in chargeKeys)
                    {
                        sb.Append(" " + chargeKey.Name + "=\"" + chargeKey.GetValue(chrg, null) + "\"");
                    }
                    sb.Append("/>");
                }
                sb.Append("</claim>");

                sb.Append("</claims>");
                #endregion

                string fileName = claimModel.fileid + ".xml";
                string latestFilePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\ClaimMD\XmlFiles\" + fileName);
                StreamWriter sw = new StreamWriter(latestFilePath, true, Encoding.ASCII);
                var XMLData = sb.ToString();
                //Write out the numbers 1 to 10 on the same line.
                sw.Write(sb.ToString());

                //close the file
                sw.Close();

                DirectoryInfo d = new DirectoryInfo(Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\ClaimMD\XmlFiles"));
                FileInfo[] Files = d.GetFiles();

                using var c = _httpClientFactory.CreateClient();
                byte[] file_bytes = System.IO.File.ReadAllBytes(latestFilePath);


                var accountKeyContent = new StringContent(_claimMDOptions.AccountKey);
                //var uploadUrl = (_configuration["ClaimMD:Upload_URL"]);
                accountKeyContent.Headers.Remove("Content-Type");
                accountKeyContent.Headers.Add("Content-Disposition", "form-data; name=\"AccountKey\"");

                var fileContent = new ByteArrayContent(file_bytes);
                fileContent.Headers.Add("Content-Disposition", $"form-data; name=\"File\"; filename=\"{fileName}\"");
                fileContent.Headers.Add("Content-Type", "text/plain");

                MultipartFormDataContent content = new MultipartFormDataContent();
                content.Add(accountKeyContent);
                content.Add(fileContent);
                using (var response = await c.PostAsync("https://www.claim.md/services/upload/", content))
                {
                    //Console.WriteLine("waiting on response");
                    resultString = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Found Claim Result", resultString);
                    //Console.WriteLine(resultString);
                    App.Core.Models.Claims.Result result = new App.Core.Models.Claims.Result();
                    App.Core.Models.Claims.Claim curClaim = null;
                    using (StringReader sr = new StringReader(resultString))
                    {
                        XmlTextReader xmlReader = new XmlTextReader(sr);
                        while (xmlReader.Read())
                        {
                            if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "result")
                            {
                                if (xmlReader.HasAttributes)
                                {
                                    //Console.WriteLine(xmlReader.GetAttribute("messages"));
                                    //Console.WriteLine("found result");
                                    result.Messages = xmlReader.GetAttribute("messages");

                                }
                            }

                            if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "claim")
                            {
                                if (xmlReader.HasAttributes)
                                {
                                    curClaim = new Claim();
                                    result.Claims.Add(curClaim);
                                    curClaim.BatchId = xmlReader.GetAttribute("batchid");
                                    curClaim.ClaimId = xmlReader.GetAttribute("claimid");
                                    curClaim.ClaimMDId = xmlReader.GetAttribute("claimmd_id");
                                    curClaim.BillNpi = xmlReader.GetAttribute("bill_npi");
                                    curClaim.BillTaxId = xmlReader.GetAttribute("bill_taxid");
                                    curClaim.Fdos = xmlReader.GetAttribute("fdos");
                                    curClaim.Fileid = xmlReader.GetAttribute("fileid");
                                    curClaim.Filename = xmlReader.GetAttribute("filename");
                                    curClaim.InsNumber = xmlReader.GetAttribute("ins_number");
                                    curClaim.PayerId = xmlReader.GetAttribute("claimmd_id");
                                    curClaim.Pcn = xmlReader.GetAttribute("pcn");
                                    curClaim.SenderIcn = xmlReader.GetAttribute("sender_icn");
                                    curClaim.SenderName = xmlReader.GetAttribute("sender_name");
                                    curClaim.SenderId = xmlReader.GetAttribute("sender_id");
                                    curClaim.Status = xmlReader.GetAttribute("status");
                                    curClaim.TotalCharge = double.Parse(xmlReader.GetAttribute("total_charge"));

                                    if (curClaim.Status == "A")
                                    {
                                        await _context.Set<ClaimUploadResponse>().AddAsync(new ClaimUploadResponse()
                                        {
                                            BatchId = curClaim.BatchId,
                                            ClaimId = curClaim.ClaimId,
                                            ClaimMDId = curClaim.ClaimMDId,
                                            BillNpi = curClaim.BillNpi,
                                            BillTaxId = curClaim.BillTaxId,
                                            Fdos = curClaim.Fdos,
                                            Fileid = curClaim.Fileid,
                                            Filename = curClaim.Filename,
                                            InsNumber = curClaim.InsNumber,
                                            PayerId = curClaim.PayerId,
                                            Pcn = curClaim.Pcn,
                                            SenderIcn = curClaim.SenderIcn,
                                            SenderName = curClaim.SenderName,
                                            SenderId = curClaim.SenderId,
                                            Status = curClaim.Status,
                                            TotalCharge = curClaim.TotalCharge,
                                            PatientId = claimSecModel.PatientId,
                                            EncounterId = claimSecModel.AppointmentId > 0 ? claimSecModel.AppointmentId : null,
                                        });
                                        await _context.SaveChangesAsync();

                                        //Commented to uncomment later for submitted claims
                                        DynamicParameters dynamicParameter = new DynamicParameters();
                                        dynamicParameter.Add("@ClaimId", Convert.ToInt64(curClaim.Pcn));
                                        dynamicParameter.Add("@Status", "Submitted");
                                        //var NurseList = await _baseRepository.GetFirstOrDefaultAsync<MessageResponse>(DatabaseName.CatalystBehvOrganization,
                                        //    SQLObjects.usp_clmUpdateClaimStatus, dynamicParameter, commandType: CommandType.StoredProcedure);

                                        using var connec = _dapperContext.CreateOrganizationConnection();
                                        var dbParames = new
                                        {
                                            ClaimId = curClaim.ClaimId,
                                            Status = curClaim.Status,

                                        };
                                        var NurseList = await connec.QueryFirstOrDefaultAsync<MessageResponse>(
                                                   "usp_clmUpdateClaimStatus",
                                                   dbParames,
                                                   commandType: CommandType.StoredProcedure);

                                        responseData.Data = curClaim;
                                        responseData.Message = "Claim Uploaded successfully";
                                        responseData.StatusCode = (int)HttpStatusCodes.OK;
                                    }
                                    else
                                    {
                                        await _context.Set<ClaimUploadResponse>().AddAsync(new ClaimUploadResponse()
                                        {
                                            BatchId = curClaim.BatchId,
                                            ClaimId = curClaim.ClaimId,
                                            ClaimMDId = curClaim.ClaimMDId,
                                            BillNpi = curClaim.BillNpi,
                                            BillTaxId = curClaim.BillTaxId,
                                            Fdos = curClaim.Fdos,
                                            Fileid = curClaim.Fileid,
                                            Filename = curClaim.Filename,
                                            InsNumber = curClaim.InsNumber,
                                            PayerId = curClaim.PayerId,
                                            Pcn = submittedClaimIds.FirstOrDefault(x => x.ClaimId == claimSecModel.ClaimId).SubmittedClaimId.ToString(),
                                            SenderIcn = curClaim.SenderIcn,
                                            SenderName = curClaim.SenderName,
                                            SenderId = curClaim.SenderId,
                                            Status = curClaim.Status,
                                            TotalCharge = curClaim.TotalCharge,
                                            PatientId = claimSecModel.PatientId,
                                            EncounterId = claimSecModel.AppointmentId > 0 ? claimSecModel.AppointmentId : null,
                                        });
                                        await _context.SaveChangesAsync();

                                        DynamicParameters dynamicParameter = new DynamicParameters();
                                        dynamicParameter.Add("@ClaimId", Convert.ToInt64(curClaim.Pcn));
                                        dynamicParameter.Add("@Status", "Submitted");
                                        //var NurseList = await _baseRepository.GetFirstOrDefaultAsync<MessageResponse>(DatabaseName.CatalystBehvOrganization,
                                        //    SQLObjects.usp_clmUpdateClaimStatus, dynamicParameter, commandType: CommandType.StoredProcedure);
                                        using var connects = _dapperContext.CreateOrganizationConnection();
                                        var dbParames = new
                                        {
                                            ClaimId = curClaim.ClaimId,
                                            Status = curClaim.Status,

                                        };
                                        var NurseList = await connects.QueryFirstOrDefaultAsync<MessageResponse>(
                                                   "usp_clmUpdateClaimStatus",
                                                   dbParames,
                                                   commandType: CommandType.StoredProcedure);

                                        responseData.Data = curClaim;
                                        responseData.Message = "Claim Uploaded successfully";
                                        responseData.StatusCode = (int)HttpStatusCodes.OK;
                                    }
                                };
                            }

                            if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "messages")
                            {
                                if (xmlReader.HasAttributes)
                                {
                                    MessageType message = new MessageType();
                                    message.Fields = xmlReader.GetAttribute("fields");
                                    curClaim.Messages.Add(message);

                                    responseData.Data = curClaim;
                                    responseData.Message = message.Message;
                                    responseData.StatusCode = (int)HttpStatusCodes.OK;
                                }
                            }

                            if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "error")
                            {
                                if (xmlReader.HasAttributes)
                                {
                                    result.Error = new Error();
                                    result.Error.ErrorCode = xmlReader.GetAttribute("error_code");
                                    result.Error.Error_Mesg = xmlReader.GetAttribute("error_mesg");


                                    responseData.Data = null;
                                    responseData.Message = result.Error.Error_Mesg;
                                    responseData.StatusCode = (int)HttpStatusCodes.OK;
                                }
                            }
                        }
                    }

                    //string json = JsonConvert.SerializeObject(result, Newtonsoft.Json.Formatting.Indented);
                }

                return responseData;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error in UploadBatchFile", ex.Message);
                _logger.LogError(ex.StackTrace, ex);
                _logger.LogError(ex.Message, ex);
                throw ex;
            }
        }

        public async Task<AppResponse<App.Core.Models.Claims.Claim>> UploadTertiarySubmissionBatchFile(ClaimTertiaryUploadModel claimModelVM)
        {
            try
            {
                var OrgID = _currentUserService.OrganizationId;

                AppResponse<App.Core.Models.Claims.Claim> responseData = new AppResponse<App.Core.Models.Claims.Claim>();

                var insuranceInfo = await _context.Set<ClientInsuranceAndSubscriberInfo>().Where(x => x.ClientId == claimModelVM.PatientId && x.InsuranceTypeId == claimModelVM.InsuranceTypeId).FirstOrDefaultAsync();
                var claimInsuInfo = await _context.Set<ClaimInsuranceInfo>().FirstOrDefaultAsync(c => c.ClaimId == claimModelVM.ClaimId && c.InsuranceTypeId == claimModelVM.InsuranceTypeId);
                if (insuranceInfo != null && claimInsuInfo == null)
                {
                    ClaimInsuranceInfo claimInsuranceInfo = new ClaimInsuranceInfo();
                    insuranceInfo.InsuranceCompanyName = await _context.Set<InsuranceCompanies>().Where(x => x.InsuranceCompanyId == insuranceInfo.InsuranceCompanyId).Select(y => y.Name).FirstOrDefaultAsync();

                    claimInsuranceInfo.ClaimId = claimModelVM.ClaimId;
                    claimInsuranceInfo.InsurancePlanName = insuranceInfo.InsurancePlanName;
                    claimInsuranceInfo.InsuranceID = insuranceInfo.InsuranceID;
                    claimInsuranceInfo.InsuranceCompanyName = insuranceInfo.InsuranceCompanyName;
                    claimInsuranceInfo.InsuranceCompanyId = insuranceInfo.InsuranceCompanyId;
                    claimInsuranceInfo.InsuranceEndDate = insuranceInfo.InsuranceEndDate;
                    claimInsuranceInfo.InsuranceIssueDate = insuranceInfo.InsuranceIssueDate;
                    claimInsuranceInfo.IsAndInsuredPersonSame = insuranceInfo.IsClientAndInsuredPersonSame;
                    claimInsuranceInfo.Coinsurance = Convert.ToDecimal(insuranceInfo.Coinsurance != "" ? insuranceInfo.Coinsurance : 0);
                    claimInsuranceInfo.Copay = Convert.ToDecimal(insuranceInfo.Copay != "" ? insuranceInfo.Copay : 0);
                    claimInsuranceInfo.Deductible = insuranceInfo.Deductible;
                    claimInsuranceInfo.PrimaryInsuranceNotes = insuranceInfo.PrimaryInsuranceNotes;
                    claimInsuranceInfo.InsuranceIdNumber = insuranceInfo.InsuranceIdNumber;
                    claimInsuranceInfo.InsuranceCompanyAddress = insuranceInfo.InsuranceCompanyAddress;
                    claimInsuranceInfo.InsuranceGroupName = insuranceInfo.InsuranceGroupName;
                    claimInsuranceInfo.InsuranceTypeId = insuranceInfo.InsuranceTypeId;
                    claimInsuranceInfo.PatientInsuranceId = insuranceInfo.ClientInsuranceAndSubscriberInfoId;

                    await _context.Set<ClaimInsuranceInfo>().AddAsync(claimInsuranceInfo);
                    await _context.SaveChangesAsync();

                }
                var serviceLines = await _context.Set<ClaimServiceLine>().Where(x => x.ClaimServiceLineId == claimModelVM.ClaimServiceLineId).ToListAsync();

                string resultString = string.Empty;

                var claimModel = new TriClaimModel_MD();

                var claimData = await _context.Set<Domain.Entities.Claim.Claims>().Where(x => x.ClaimId == claimModelVM.ClaimId).FirstOrDefaultAsync();
                claimModelVM.DOS = claimData.DOS;

                claimModel.fileid = DateTime.Now.ToString("yyyyMMddmmss") + "0" + claimModelVM.AppointmentId.ToString();

                //GET Patients details
                //DynamicParameters dynamicParameters = new DynamicParameters();
                //dynamicParameters.Add("@PatientId", claimModelVM.PatientId.ToString());
                //dynamicParameters.Add("@AppointmentId", claimModelVM.AppointmentId);
                //dynamicParameters.Add("@ClaimId", claimModelVM.ClaimId);
                //dynamicParameters.Add("@InsuranceTypeId", ClaimInsuranceType.Tertiary);
                //var claim = await _baseRepository.GetFirstOrDefaultAsync<ClaimVM1>(DatabaseName.CatalystBehvOrganization,
                //    SQLObjects.usp_clmGetClaimDetailsSeconderyByPatientId, dynamicParameters, commandType: CommandType.StoredProcedure);

                using var connection = _dapperContext.CreateOrganizationConnection();
                var dbParam = new
                {
                    PatientId = claimModelVM.PatientId,
                    AppointmentId = claimModelVM.AppointmentId,
                    ClaimId = claimModelVM.ClaimId,
                    InsuranceTypeId = insuranceInfo.InsuranceTypeId
                };

                var claim = await connection.QueryFirstOrDefaultAsync<ClaimVM1>(
                           "usp_clmGetClaimDetailsSeconderyByPatientId",
                           dbParam,
                           commandType: CommandType.StoredProcedure);

                DynamicParameters secDynamicParameters = new DynamicParameters();
                secDynamicParameters.Add("@ClaimIds", claimModelVM.ClaimId);
                secDynamicParameters.Add("@UserId", _currentUserService.UserId);
                secDynamicParameters.Add("@PayerPreference", " ");
                secDynamicParameters.Add("@SubmissionType", "Batch");
                secDynamicParameters.Add("@TotalClaims", 1);
                secDynamicParameters.Add("@FileName", claimModel.fileid);
                secDynamicParameters.Add("@OrganizationId", OrgID);
                secDynamicParameters.Add("@IpAddress", _currentUserService.IpAddress);
                secDynamicParameters.Add("@InsuranceTypeId", claimModelVM.InsuranceTypeId);

                //var batchData = await _baseRepository.GetFirstOrDefaultAsync<BatchIdModel>(DatabaseName.CatalystBehvOrganization,
                // SQLObjects.usp_clmGenerateClaimBatchIdForBatchSubmit, secDynamicParameters, commandType: CommandType.StoredProcedure);

                using var connect = _dapperContext.CreateOrganizationConnection();
                var dbParame = new
                {
                    ClaimIds = claimModelVM.ClaimId,
                    UserId = _currentUserService.UserId,
                    PayerPreference = "",
                    SubmissionType = "Batch",
                    TotalClaims = 1,
                    FileName = claimModel.fileid,
                    OrganizationId = OrgID,
                    IPAddress = _currentUserService.IpAddress,
                    InsuranceTypeId = claimModelVM.InsuranceTypeId

                };
                var batchData = await connect.QueryFirstOrDefaultAsync<BatchIdModel>(
                           "usp_clmGenerateClaimBatchIdForBatchSubmit",
                           dbParame,
                           commandType: CommandType.StoredProcedure);

                List<SubClaimIds> submittedClaimIds = JsonConvert.DeserializeObject<List<SubClaimIds>>(batchData.SubmittedClaimIds);

                _logger.LogInformation("Batch claim submitted by OrgId :" + "" + OrgID);


                //Updating test data
                claim.pat_dob = Convert.ToDateTime(claim.pat_dob).ToString("yyyy-MM-dd");
                claim.payer_order = "Tertiary";

                //claim.bill_npi = claim.prov_npi;
                claim.bill_id = claimModel.fileid;
                claim.pat_sex = claim.pat_sex == "2" ? "F" : claim.pat_sex == "1" ? "M" : "U";
                // claim.bill_name = claim.prov_name_f + " " + claim.prov_name_m + " " + claim.prov_name_l;

                if (serviceLines.Count > 0)
                {
                    claim.diag_1 = serviceLines[0].DiagnosisCodePointer1 ?? "";
                    claim.diag_2 = serviceLines[0].DiagnosisCodePointer2 ?? "";
                    claim.diag_3 = serviceLines[0].DiagnosisCodePointer3 ?? "";
                    claim.diag_4 = serviceLines[0].DiagnosisCodePointer4 ?? "";
                }

                switch (claim.relation)
                {
                    case 7:
                        claim.pat_rel = "18";
                        // claim.other_pat_rel_2 = "18";
                        break;
                    case 1:
                        claim.pat_rel = "19";
                        //   claim.other_pat_rel_2 = "19";
                        break;
                    case 4:
                        claim.pat_rel = "01";
                        //   claim.other_pat_rel_2 = "01";
                        break;

                }

                //claim.bill_taxid = "873472020";
                claim.bill_taxid_type = "E";

                claim.accept_assign = "Y";
                claim.amount_paid = "0.00";
                claim.auto_accident = "N";
                claim.pcn = submittedClaimIds.FirstOrDefault(x => x.ClaimId == claimModelVM.ClaimId).SubmittedClaimId.ToString();
                claim.ins_number = claim.ins_number;
                // claim.other_ins_number = claim.ins_number;

                // claim.other_payer_name_2 = claim.payer_name;
                claim.ins_dob = Convert.ToDateTime(claim.ins_dob).ToString("yyyy-MM-dd");
                //claim.bill_npi = claim.prov_npi;;
                //  claim.other_ins_name_f = claim.ins_name_f;
                claim.ins_sex = claim.ins_sex == "2" ? "F" : claim.ins_sex == "1" ? "M" : "U";
                claim.remote_claimid = claimModelVM.ClaimId.ToString();
                claim.remote_fileid = claimModel.fileid;
                claim.remote_batchid = batchData.ClaimBatchId.ToString();
                claim.amount_paid = "";

                decimal totalCharge = 0;
                claimModel.TriCharge = new List<TriCharge>();
                //  var serviceLines = await _context.ClaimServiceLine.Where(x => x.ClaimId == claimModelVM.ClaimId).ToListAsync();

                foreach (var service in serviceLines)
                {
                    string diagRef = "";

                    if (!string.IsNullOrEmpty(service.DiagnosisCodePointer1))
                    {
                        diagRef += "A";
                    }
                    if (!string.IsNullOrEmpty(service.DiagnosisCodePointer2))
                    {
                        diagRef += "B";
                    }
                    if (!string.IsNullOrEmpty(service.DiagnosisCodePointer3))
                    {
                        diagRef += "C";
                    }
                    if (!string.IsNullOrEmpty(service.DiagnosisCodePointer4))
                    {
                        diagRef += "D";
                    }
                    int numAdjustments = 8;

                    // Added Secondery Claim Insurance Info 
                    //DynamicParameters InsParameters = new DynamicParameters();
                    //InsParameters.Add("@ClaimId", claimModelVM.ClaimId);
                    //InsParameters.Add("@InsuranceTypeId", ClaimInsuranceType.Primary);
                    //var claimInsurance = await _baseRepository.GetFirstOrDefaultAsync<ClaimInsuranceVM>(DatabaseName.CatalystBehvOrganization,
                    //    SQLObjects.usp_clmGetClaimInsInfoByClaimId, InsParameters, commandType: CommandType.StoredProcedure);

                    using var conne = _dapperContext.CreateOrganizationConnection();
                    var dbParams = new
                    {
                        ClaimId = claimModelVM.ClaimId,
                        InsuranceTypeId = insuranceInfo.InsuranceTypeId

                    };
                    var claimInsurance = await conne.QueryFirstOrDefaultAsync<ClaimInsuranceVM>(
                               "usp_clmGetClaimInsInfoByClaimId",
                               dbParams,
                               commandType: CommandType.StoredProcedure);

                    if (claimInsurance != null)
                    {
                        claim.other_ins_name_f = claimInsurance.ins_name_f;
                        claim.other_ins_name_l = claimInsurance.ins_name_l;
                        claim.other_ins_number = claimInsurance.ins_number;
                        claim.other_payer_name = claimInsurance.payer_name;

                        switch (claimInsurance.relation)
                        {
                            case 7:
                                claim.other_pat_rel = "18";
                                break;
                            case 1:
                                claim.other_pat_rel = "19";
                                break;
                            case 4:
                                claim.other_pat_rel = "01";
                                break;
                        }
                        claim.other_ins_dob = Convert.ToDateTime(claimInsurance.ins_dob).ToString("yyyy-MM-dd");
                        claim.other_ins_sex = claimInsurance.ins_sex == "2" ? "F" : claimInsurance.ins_sex == "1" ? "M" : "U";

                    }
                    // adding for  Tertiary Insurance
                    //DynamicParameters InsParameters1 = new DynamicParameters();
                    //InsParameters1.Add("@ClaimId", claimModelVM.ClaimId);
                    //InsParameters1.Add("@InsuranceTypeId", ClaimInsuranceType.Secondary);
                    //var claimInsuranceTertiary = await _baseRepository.GetFirstOrDefaultAsync<ClaimInsuranceVM>(DatabaseName.CatalystBehvOrganization,
                    //    SQLObjects.usp_clmGetClaimInsInfoByClaimId, InsParameters1, commandType: CommandType.StoredProcedure);

                    using var connec = _dapperContext.CreateOrganizationConnection();
                    var dbParamss = new
                    {
                        ClaimId = claimModelVM.ClaimId,
                        InsuranceTypeId = insuranceInfo.InsuranceTypeId

                    };
                    var claimInsuranceTertiary = await connec.QueryFirstOrDefaultAsync<ClaimInsuranceVM>(
                               "usp_clmGetClaimInsInfoByClaimId",
                               dbParamss,
                               commandType: CommandType.StoredProcedure);

                    if (claimInsuranceTertiary != null)
                    {
                        claim.other_ins_name_f_2 = claimInsuranceTertiary.ins_name_f;
                        claim.other_ins_name_l_2 = claimInsuranceTertiary.ins_name_l;
                        claim.other_ins_number_2 = claimInsuranceTertiary.ins_number;
                        claim.other_payer_name_2 = claimInsuranceTertiary.payer_name;

                        switch (claimInsuranceTertiary.relation)
                        {
                            case 7:
                                claim.other_pat_rel_2 = "18";
                                break;
                            case 1:
                                claim.other_pat_rel_2 = "19";
                                break;
                            case 4:
                                claim.other_pat_rel_2 = "01";
                                break;
                        }
                        claim.other_ins_dob_2 = Convert.ToDateTime(claimInsuranceTertiary.ins_dob).ToString("yyyy-MM-dd");
                        claim.other_ins_sex_2 = claimInsuranceTertiary.ins_sex == "2" ? "F" : claimInsuranceTertiary.ins_sex == "1" ? "M" : "U";

                    }




                    // Initialize the dictionary
                    Dictionary<string, string> adjustments = new Dictionary<string, string>();

                    List<GetServiceByclaimServiceLineIdDto> response = null;
                    DynamicParameters dynamicParameters1 = new DynamicParameters();
                    dynamicParameters1.Add("@ClaimServiceLineId", claimModelVM.ClaimServiceLineId);

                    //var res = await _baseRepository.GetListAsync<GetServiceByclaimServiceLineIdDto>(DatabaseName.CatalystBehvOrganization,
                    //   SQLObjects.usp_clmGetChargesPayDetailsByServiceId, dynamicParameters1, commandType: CommandType.StoredProcedure);

                    using var conn = _dapperContext.CreateOrganizationConnection();
                    var dbPar = new
                    {
                        ClaimServiceLineId = claimModelVM.ClaimServiceLineId

                    };
                    var res = await conn.QueryAsync<GetServiceByclaimServiceLineIdDto>(
                               "usp_clmGetChargesPayDetailsByServiceId",
                               dbPar,
                               commandType: CommandType.StoredProcedure);

                    response = res.ToList();

                    var charges = new TriCharge()
                    {
                        charge = service.TotalAmount.ToString(),
                        diag_ref = diagRef,
                        from_date = claimModelVM.DOS.ToString("yyyy-MM-dd"),
                        mod1 = service.Modifier1 != null ? service.Modifier1 : "",
                        mod2 = "",
                        mod3 = "",
                        mod4 = "",
                        narrative = "",
                        ndc_code = "",
                        ndc_dosage = "",
                        ndc_measure = "",
                        place_of_service = service.PlaceOfService ?? "",
                        proc_code = service.ServiceCode,
                        remote_chgid = service.ClaimServiceLineId.ToString(),
                        units = service.Quantity.ToString()

                    };

                    response.ForEach(x =>
                    {
                        if (x.InsuranceCompany != null)
                        {
                            x.InsuranceCompany = x.InsuranceCompany;
                        }

                        if (x.PaymentType == "CHK" && x.InsuranceTypeId == 1)
                        {
                            claim.amount_paid = x.Paid.ToString();

                            charges.primary_paid_amount = x.Paid.ToString();

                            charges.primary_paid_date = x.PaidDate.ToString("yyyy-MM-dd");

                            // claim.other_ins_payment_date = x.PaidDate.ToString("yyyy-MM-dd");
                        }
                        else if (x.PaymentType == "CHK" && x.InsuranceTypeId == 2)
                        {
                            claim.amount_paid_2 = x.Paid.ToString();
                            charges.primary_paid_amount_2 = x.Paid.ToString();
                            charges.primary_paid_date_2 = x.PaidDate.ToString("yyyy-MM-dd");
                        }
                        else if (x.PaymentType == "ADJUSTMENT_MINUS" && x.InsuranceTypeId == 1)
                        {

                            // charges.remote_chgid = x.EDIReferenceNumber;
                            charges.primary_allowed_amount = x.Allowed.ToString();
                        }
                    });
                    List<GetServiceByclaimServiceLineIdDto> responseADJUSTMENT1 = null;
                    List<GetServiceByclaimServiceLineIdDto> responseADJUSTMENT2 = null;
                    responseADJUSTMENT1 = response.Where(x => x.PaymentType == "ADJUSTMENT_MINUS" && x.InsuranceTypeId == 1).ToList();
                    responseADJUSTMENT2 = response.Where(x => x.PaymentType == "ADJUSTMENT_MINUS" && x.InsuranceTypeId == 2).ToList();

                    for (int i = 0; i <= responseADJUSTMENT1.Count - 1; i++)
                    {
                        if (responseADJUSTMENT1[i].PaymentType == "ADJUSTMENT_MINUS" && responseADJUSTMENT1[i].InsuranceTypeId == 1)
                        {
                            string adj_code_key = $"adj_code_{i + 1}";
                            string adj_amt_key = $"adj_amt_{i + 1}";

                            // Example values (you can replace these with your logic to fetch or generate values)
                            string adj_code_value = responseADJUSTMENT1[i].ReasonCodes;
                            string adj_amt_value = (responseADJUSTMENT1[i].TotalAdjustments).ToString();

                            // Add to dictionary
                            adjustments.Add(adj_code_key, adj_code_value);
                            adjustments.Add(adj_amt_key, adj_amt_value);
                        }

                    }
                    for (int i = 0; i <= responseADJUSTMENT2.Count - 1; i++)
                    {
                        if (responseADJUSTMENT2[i].PaymentType == "ADJUSTMENT_MINUS" && responseADJUSTMENT2[i].InsuranceTypeId == 2)
                        {
                            string adj_code_key = $"adj_code_{i + 1}_2";
                            string adj_amt_key = $"adj_amt_{i + 1}_2";

                            // Example values (you can replace these with your logic to fetch or generate values)
                            string adj_code_value = responseADJUSTMENT2[i].ReasonCodes;
                            string adj_amt_value = (responseADJUSTMENT2[i].TotalAdjustments).ToString();

                            // Add to dictionary
                            adjustments.Add(adj_code_key, adj_code_value);
                            adjustments.Add(adj_amt_key, adj_amt_value);
                        }
                    }
                    foreach (var kvp in adjustments)
                    {

                        switch (kvp.Key)
                        {
                            case ("adj_code_1"): charges.adj_code_1 = kvp.Value; break;
                            case ("adj_code_2"): charges.adj_code_2 = kvp.Value; break;
                            case ("adj_code_3"): charges.adj_code_3 = kvp.Value; break;
                            case ("adj_code_4"): charges.adj_code_4 = kvp.Value; break;
                            case ("adj_code_5"): charges.adj_code_5 = kvp.Value; break;
                            case ("adj_code_6"): charges.adj_code_6 = kvp.Value; break;
                            case ("adj_code_7"): charges.adj_code_7 = kvp.Value; break;
                            case ("adj_code_8"): charges.adj_code_8 = kvp.Value; break;

                            case ("adj_amt_1"): charges.adj_amt_1 = kvp.Value; break;
                            case ("adj_amt_2"): charges.adj_amt_2 = kvp.Value; break;
                            case ("adj_amt_3"): charges.adj_amt_3 = kvp.Value; break;
                            case ("adj_amt_4"): charges.adj_amt_4 = kvp.Value; break;
                            case ("adj_amt_5"): charges.adj_amt_5 = kvp.Value; break;
                            case ("adj_amt_6"): charges.adj_amt_6 = kvp.Value; break;
                            case ("adj_amt_7"): charges.adj_amt_7 = kvp.Value; break;
                            case ("adj_amt_8"): charges.adj_amt_8 = kvp.Value; break;

                            case ("adj_code_1_2"): charges.adj_code_1_2 = kvp.Value; break;
                            case ("adj_code_2_2"): charges.adj_code_2_2 = kvp.Value; break;
                            case ("adj_code_3_2"): charges.adj_code_3_2 = kvp.Value; break;
                            case ("adj_code_4_2"): charges.adj_code_4_2 = kvp.Value; break;
                            case ("adj_code_5_2"): charges.adj_code_5_2 = kvp.Value; break;
                            case ("adj_code_6_2"): charges.adj_code_6_2 = kvp.Value; break;
                            case ("adj_code_7_2"): charges.adj_code_7_2 = kvp.Value; break;
                            case ("adj_code_8_2"): charges.adj_code_8_2 = kvp.Value; break;

                            case ("adj_amt_1_2"): charges.adj_amt_1_2 = kvp.Value; break;
                            case ("adj_amt_2_2"): charges.adj_amt_2_2 = kvp.Value; break;
                            case ("adj_amt_3_2"): charges.adj_amt_3_2 = kvp.Value; break;
                            case ("adj_amt_4_2"): charges.adj_amt_4_2 = kvp.Value; break;
                            case ("adj_amt_5_2"): charges.adj_amt_5_2 = kvp.Value; break;
                            case ("adj_amt_6_2"): charges.adj_amt_6_2 = kvp.Value; break;
                            case ("adj_amt_7_2"): charges.adj_amt_7_2 = kvp.Value; break;
                            case ("adj_amt_8_2"): charges.adj_amt_8_2 = kvp.Value; break;
                            default:
                                break;
                        }

                    };
                    // Example usage:


                    claimModel.TriCharge.Add(charges);
                    totalCharge += service.TotalAmount;
                }

                claim.total_charge = totalCharge.ToString();

                claimModel.claim = claim;


                var claimKeys = claimModel.claim.GetType().GetProperties();
                StringBuilder sb = new StringBuilder();

                #region Create XML file from code

                sb.Append("<claims fileid=\"" + claimModel.fileid + "\">");

                sb.Append("<claim");
                foreach (var claimKey in claimKeys)
                {
                    sb.Append(" " + claimKey.Name + "=\"" + claimKey.GetValue(claimModel.claim, null) + "\"");
                }
                sb.Append(">");

                //charges
                foreach (var chrg in claimModel.TriCharge)
                {
                    var chargeKeys = chrg.GetType().GetProperties();
                    sb.Append("<charge");
                    foreach (var chargeKey in chargeKeys)
                    {
                        sb.Append(" " + chargeKey.Name + "=\"" + chargeKey.GetValue(chrg, null) + "\"");
                    }
                    sb.Append("/>");
                }
                sb.Append("</claim>");

                sb.Append("</claims>");
                #endregion


                #region Edit XML File code
                //string templateFilePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\ClaimMD\claimTemplate.xml");
                //Create an instance of the XmlTextReader
                //XmlTextReader reader = new XmlTextReader(templateFilePath);

                ////Read through the XML
                //while (reader.Read())
                //{
                //    switch (reader.NodeType)
                //    {
                //        case XmlNodeType.Element: // The node is an element.
                //            sb.Append("<" + reader.Name);

                //            while (reader.MoveToNextAttribute()) // Read the attributes.
                //            {
                //                switch (reader.Name)
                //                {
                //                    case "fileid":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.fileid + "'");
                //                        break;

                //                    //charge
                //                    case "charge":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].charge + "'");
                //                        break;

                //                    case "diag_ref":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].diag_ref + "'");
                //                        break;

                //                    case "from_date":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].from_date + "'");
                //                        break; ;

                //                    case "mod1":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].mod1 + "'");
                //                        break; ;

                //                    case "mod2":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].mod2 + "'");
                //                        break; ;

                //                    case "mod3":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].mod3 + "'");
                //                        break; ;

                //                    case "mod4":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].mod4 + "'");
                //                        break; ;

                //                    case "narrative":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].narrative + "'");
                //                        break; ;

                //                    case "ndc_code":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].ndc_code + "'");
                //                        break; ;

                //                    case "ndc_dosage":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].ndc_dosage + "'");
                //                        break; ;

                //                    case "ndc_measure":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].ndc_measure + "'");
                //                        break;
                //                    case "place_of_service":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].place_of_service + "'");
                //                        break;
                //                    case "proc_code":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].proc_code + "'");
                //                        break;
                //                    case "remote_chgid":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].remote_chgid + "'");
                //                        break;
                //                    case "units":
                //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].units + "'");
                //                        break;
                //                }
                //                foreach (var key in keys)
                //                {
                //                    if (key.Name == reader.Name)
                //                    {
                //                        sb.Append(" " + reader.Name + "='" + key.GetValue(claimModel.claim, null) + "'");
                //                    }
                //                }
                //            }

                //            #region cd
                //            //switch(reader.Name)
                //            //{
                //            //    case "fileid":
                //            //        sb.Append(" " + reader.Name + "='" + fileid + "'");
                //            //        break;

                //            //    case "accept_assign":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.accept_assign + "'");
                //            //        break;

                //            //    case "amount_paid":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.amount_paid + "'");
                //            //        break;

                //            //    case "auto_accident":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.auto_accident + "'");
                //            //        break;

                //            //    case "auto_accident_state":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.auto_accident_state + "'");
                //            //        break;

                //            //    case "bill_addr_1":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_addr_1 + "'");
                //            //        break;

                //            //    case "bill_addr_2":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_addr_2 + "'");
                //            //        break;

                //            //    case "bill_city":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_city + "'");
                //            //        break;

                //            //    case "bill_id":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_id + "'");
                //            //        break;

                //            //    case "bill_name":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_name + "'");
                //            //        break;

                //            //    case "bill_npi":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_npi + "'");
                //            //        break;

                //            //    case "bill_phone":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_phone + "'");
                //            //        break;

                //            //    case "bill_state":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_state + "'");
                //            //        break;

                //            //    case "bill_taxid":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_taxid + "'");
                //            //        break;

                //            //    case "bill_taxid_type":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_taxid_type + "'");
                //            //        break;

                //            //    case "bill_zip":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_zip + "'");
                //            //        break;

                //            //    case "diag_1":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.diag_1 + "'");
                //            //        break; 

                //            //    case "diag_2":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.diag_2 + "'");
                //            //        break; 

                //            //    case "ins_addr_1":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.ins_addr_1 + "'");
                //            //        break; 

                //            //    case "ins_addr_2":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.ins_addr_2 + "'");
                //            //        break; 

                //            //    case "ins_city":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.ins_city + "'");
                //            //        break;

                //            //    case "ins_country":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.ins_country + "'");
                //            //        break;
                //            //    case "ins_dob":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.ins_dob + "'");
                //            //        break;
                //            //    case "ins_employer":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.ins_employer + "'");
                //            //        break;
                //            //    case "ins_group":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail.ins_group + "'");
                //            //        break;
                //            //    case "ins_name_f":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "ins_name_l":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "ins_name_m":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "ins_number":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "ins_phone":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "ins_plan":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "ins_sex":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "ins_state":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "ins_zip":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pat_addr_1":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pat_addr_2":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pat_city":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pat_country":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pat_dob":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pat_name_f":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pat_name_l":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pat_name_m":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pat_phone":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pat_rel":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pat_sex":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pat_state":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pat_zip":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pay_addr_1":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pay_addr_2":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pay_city":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "payer_name":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "payerid":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "pcn":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "prov_name_f":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "prov_name_l":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "prov_npi":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "total_charge":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;

                //            //    //charge
                //            //    case "charge":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;

                //            //    case "diag_ref":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;

                //            //    case "from_date":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break; ;

                //            //    case "mod1":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break; ;

                //            //    case "mod2":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break; ;

                //            //    case "mod3":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break; ;

                //            //    case "mod4":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break; ;

                //            //    case "narrative":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break; ;

                //            //    case "ndc_code":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break; ;

                //            //    case "ndc_dosage":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break; ;

                //            //    case "ndc_measure":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "place_of_service":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "proc_code":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "remote_chgid":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //    case "units":
                //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                //            //        break;
                //            //}
                //            #endregion

                //            if (reader.Name != "units")
                //                sb.Append(">");
                //            else
                //                sb.Append("/>");
                //            break;
                //        case XmlNodeType.Text: //Display the text in each element.
                //            sb.Append(claimModel.claim);
                //            break;
                //        case XmlNodeType.EndElement: //Display the end of the element.
                //            sb.Append("</" + reader.Name);
                //            sb.Append(">");
                //            break;
                //    }
                //}
                #endregion

                string fileName = claimModel.fileid + ".xml";
                string latestFilePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\ClaimMD\XmlFiles\" + fileName);
                StreamWriter sw = new StreamWriter(latestFilePath, true, Encoding.ASCII);
                var XMLData = sb.ToString();
                //Write out the numbers 1 to 10 on the same line.
                sw.Write(sb.ToString());

                //close the file
                sw.Close();

                DirectoryInfo d = new DirectoryInfo(Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\ClaimMD\XmlFiles"));
                FileInfo[] Files = d.GetFiles();

                using var c = _httpClientFactory.CreateClient();
                byte[] file_bytes = System.IO.File.ReadAllBytes(latestFilePath);


                var accountKeyContent = new StringContent(_claimMDOptions.AccountKey);
                //var uploadUrl = (_configuration["ClaimMD:Upload_URL"]);
                accountKeyContent.Headers.Remove("Content-Type");
                accountKeyContent.Headers.Add("Content-Disposition", "form-data; name=\"AccountKey\"");

                var fileContent = new ByteArrayContent(file_bytes);
                fileContent.Headers.Add("Content-Disposition", $"form-data; name=\"File\"; filename=\"{fileName}\"");
                fileContent.Headers.Add("Content-Type", "text/plain");

                MultipartFormDataContent content = new MultipartFormDataContent();
                content.Add(accountKeyContent);
                content.Add(fileContent);
                using (var response = await c.PostAsync("https://www.claim.md/services/upload/", content))
                {
                    //Console.WriteLine("waiting on response");
                    resultString = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Found Claim Result", resultString);
                    //Console.WriteLine(resultString);
                    App.Core.Models.Claims.Result result = new App.Core.Models.Claims.Result();
                    App.Core.Models.Claims.Claim curClaim = null;
                    using (StringReader sr = new StringReader(resultString))
                    {
                        XmlTextReader xmlReader = new XmlTextReader(sr);
                        while (xmlReader.Read())
                        {
                            if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "result")
                            {
                                if (xmlReader.HasAttributes)
                                {
                                    //Console.WriteLine(xmlReader.GetAttribute("messages"));
                                    //Console.WriteLine("found result");
                                    result.Messages = xmlReader.GetAttribute("messages");

                                }
                            }

                            if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "claim")
                            {
                                if (xmlReader.HasAttributes)
                                {
                                    curClaim = new Claim();
                                    result.Claims.Add(curClaim);
                                    curClaim.BatchId = xmlReader.GetAttribute("batchid");
                                    curClaim.ClaimId = xmlReader.GetAttribute("claimid");
                                    curClaim.ClaimMDId = xmlReader.GetAttribute("claimmd_id");
                                    curClaim.BillNpi = xmlReader.GetAttribute("bill_npi");
                                    curClaim.BillTaxId = xmlReader.GetAttribute("bill_taxid");
                                    curClaim.Fdos = xmlReader.GetAttribute("fdos");
                                    curClaim.Fileid = xmlReader.GetAttribute("fileid");
                                    curClaim.Filename = xmlReader.GetAttribute("filename");
                                    curClaim.InsNumber = xmlReader.GetAttribute("ins_number");
                                    curClaim.PayerId = xmlReader.GetAttribute("claimmd_id");
                                    curClaim.Pcn = xmlReader.GetAttribute("pcn");
                                    curClaim.SenderIcn = xmlReader.GetAttribute("sender_icn");
                                    curClaim.SenderName = xmlReader.GetAttribute("sender_name");
                                    curClaim.SenderId = xmlReader.GetAttribute("sender_id");
                                    curClaim.Status = xmlReader.GetAttribute("status");
                                    curClaim.TotalCharge = double.Parse(xmlReader.GetAttribute("total_charge"));

                                    if (curClaim.Status == "A")
                                    {
                                        await _context.Set<ClaimUploadResponse>().AddAsync(new ClaimUploadResponse()
                                        {
                                            BatchId = curClaim.BatchId,
                                            ClaimId = curClaim.ClaimId,
                                            ClaimMDId = curClaim.ClaimMDId,
                                            BillNpi = curClaim.BillNpi,
                                            BillTaxId = curClaim.BillTaxId,
                                            Fdos = curClaim.Fdos,
                                            Fileid = curClaim.Fileid,
                                            Filename = curClaim.Filename,
                                            InsNumber = curClaim.InsNumber,
                                            PayerId = curClaim.PayerId,
                                            Pcn = curClaim.Pcn,
                                            SenderIcn = curClaim.SenderIcn,
                                            SenderName = curClaim.SenderName,
                                            SenderId = curClaim.SenderId,
                                            Status = curClaim.Status,
                                            TotalCharge = curClaim.TotalCharge,
                                            PatientId = claimModelVM.PatientId,
                                            EncounterId = claimModelVM.AppointmentId > 0 ? claimModelVM.AppointmentId : null,
                                        });
                                        await _context.SaveChangesAsync();

                                        //Commented to uncomment later for submitted claims
                                        DynamicParameters dynamicParameter = new DynamicParameters();
                                        dynamicParameter.Add("@ClaimId", Convert.ToInt64(curClaim.Pcn));
                                        dynamicParameter.Add("@Status", "Submitted");
                                        //var NurseList = await _baseRepository.GetFirstOrDefaultAsync<MessageResponse>(DatabaseName.CatalystBehvOrganization,
                                        //    SQLObjects.usp_clmUpdateClaimStatus, dynamicParameter, commandType: CommandType.StoredProcedure);

                                        using var conne = _dapperContext.CreateOrganizationConnection();
                                        var dbPara = new
                                        {

                                            ClaimId = curClaim.ClaimId,
                                            Status = curClaim.Status


                                        };
                                        var NurseList = await conne.QueryFirstOrDefaultAsync<MessageResponse>(
                                                   "usp_clmUpdateClaimStatus",
                                                   dbPara,
                                                   commandType: CommandType.StoredProcedure);

                                        responseData.Data = curClaim;
                                        responseData.Message = "Claim Uploaded successfully";
                                        responseData.StatusCode = (int)HttpStatusCodes.OK;
                                    }
                                    else
                                    {
                                        await _context.Set<ClaimUploadResponse>().AddAsync(new ClaimUploadResponse()
                                        {
                                            BatchId = curClaim.BatchId,
                                            ClaimId = curClaim.ClaimId,
                                            ClaimMDId = curClaim.ClaimMDId,
                                            BillNpi = curClaim.BillNpi,
                                            BillTaxId = curClaim.BillTaxId,
                                            Fdos = curClaim.Fdos,
                                            Fileid = curClaim.Fileid,
                                            Filename = curClaim.Filename,
                                            InsNumber = curClaim.InsNumber,
                                            PayerId = curClaim.PayerId,
                                            Pcn = submittedClaimIds.FirstOrDefault(x => x.ClaimId == claimModelVM.ClaimId).SubmittedClaimId.ToString(),
                                            SenderIcn = curClaim.SenderIcn,
                                            SenderName = curClaim.SenderName,
                                            SenderId = curClaim.SenderId,
                                            Status = curClaim.Status,
                                            TotalCharge = curClaim.TotalCharge,
                                            PatientId = claimModelVM.PatientId,
                                            EncounterId = claimModelVM.AppointmentId > 0 ? claimModelVM.AppointmentId : null,
                                        });
                                        await _context.SaveChangesAsync();

                                        DynamicParameters dynamicParameter = new DynamicParameters();
                                        dynamicParameter.Add("@ClaimId", Convert.ToInt64(curClaim.Pcn));
                                        dynamicParameter.Add("@Status", "Submitted");
                                        //var NurseList = await _baseRepository.GetFirstOrDefaultAsync<MessageResponse>(DatabaseName.TriSpireBehvOrganization,
                                        //    SQLObjects.usp_clmUpdateClaimStatus, dynamicParameter, commandType: CommandType.StoredProcedure);

                                        using var connects = _dapperContext.CreateOrganizationConnection();
                                        var dbParams = new
                                        {
                                            ClaimId = curClaim.ClaimId,
                                            Status = curClaim.Status,

                                        };
                                        var NurseList = await connects.QueryFirstOrDefaultAsync<MessageResponse>(
                                                   "usp_clmUpdateClaimStatus",
                                                   dbParams,
                                                   commandType: CommandType.StoredProcedure);

                                        responseData.Data = curClaim;
                                        responseData.Message = "Claim Uploaded successfully";
                                        responseData.StatusCode = (int)HttpStatusCodes.OK;
                                    }
                                };
                            }

                            if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "messages")
                            {
                                if (xmlReader.HasAttributes)
                                {
                                    MessageType message = new MessageType();
                                    message.Fields = xmlReader.GetAttribute("fields");
                                    curClaim.Messages.Add(message);

                                    responseData.Data = curClaim;
                                    responseData.Message = message.Message;
                                    responseData.StatusCode = (int)HttpStatusCodes.OK;
                                }
                            }

                            if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "error")
                            {
                                if (xmlReader.HasAttributes)
                                {
                                    result.Error = new Error();
                                    result.Error.ErrorCode = xmlReader.GetAttribute("error_code");
                                    result.Error.Error_Mesg = xmlReader.GetAttribute("error_mesg");


                                    responseData.Data = null;
                                    responseData.Message = result.Error.Error_Mesg;
                                    responseData.StatusCode = (int)HttpStatusCodes.OK;
                                }
                            }
                        }
                    }

                    //string json = JsonConvert.SerializeObject(result, Newtonsoft.Json.Formatting.Indented);
                }

                return responseData;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error in UploadBatchFile", ex.Message);
                _logger.LogError(ex.StackTrace, ex);
                _logger.LogError(ex.Message, ex);
                throw ex;
            }
        }

        public async Task<AppResponse<App.Core.Models.Claims.Claim>> UploadMultipleBatchFile(MultipleClaimsUploadModel claimModelVM)
        {
            try
            {
                var OrgID = _currentUserService.OrganizationId;

                //GET Patients details
                //DynamicParameters dynamicParameters = new DynamicParameters();
                //dynamicParameters.Add("@ClaimIds", claimModelVM.ClaimIds);
                List<MultipleClaimModel_MD> claimsModel = new List<MultipleClaimModel_MD>();

                //var claim = await _baseRepository.GetListAsync<MultipleClaimVM>(DatabaseName.CatalystBehvOrganization,
                //    SQLObjects.usp_clmGetClaimDetailsByClaimIds, dynamicParameters, commandType: CommandType.StoredProcedure);

                using var connect = _dapperContext.CreateOrganizationConnection();
                var dbParam = new
                {
                    ClaimId = claimModelVM.ClaimIds

                };
                var claim = await connect.QueryAsync<MultipleClaimVM>(
                           "usp_clmGetClaimDetailsByClaimIds",
                           dbParam,
                           commandType: CommandType.StoredProcedure);

                var claimIdsList = new List<int>();
                string fileid = Guid.NewGuid().ToString();

                string batchId = Guid.NewGuid().ToString();
                claimIdsList = claimModelVM.ClaimIds.Split(',').Select(Int32.Parse).ToList();

                AppResponse<App.Core.Models.Claims.Claim> responseData = new AppResponse<App.Core.Models.Claims.Claim>();

                List<ClaimServiceLine> claimServiceLines = new List<ClaimServiceLine>();

                foreach (var item in claimIdsList)
                {
                    claimServiceLines.AddRange(await _context.Set<ClaimServiceLine>().Where(x => x.ClaimId == item).ToListAsync());
                }

                string resultString = string.Empty;
                decimal totalCharge = 0;
                List<MultipleCharge> claimCharges = new List<MultipleCharge>();
                //  var serviceLines = await _context.ClaimServiceLine.Where(x => x.ClaimId == claimModelVM.ClaimId).ToListAsync();


                foreach (var service in claimServiceLines)
                {
                    string diagRef = "";

                    if (!string.IsNullOrEmpty(service.DiagnosisCodePointer1))
                    {
                        diagRef += "A";
                    }
                    if (!string.IsNullOrEmpty(service.DiagnosisCodePointer2))
                    {
                        diagRef += "B";
                    }
                    if (!string.IsNullOrEmpty(service.DiagnosisCodePointer3))
                    {
                        diagRef += "C";
                    }
                    if (!string.IsNullOrEmpty(service.DiagnosisCodePointer4))
                    {
                        diagRef += "D";
                    }

                    claimCharges.Add(
                     new MultipleCharge()
                     {
                         charge = service.TotalAmount.ToString(),
                         diag_ref = diagRef,
                         from_date = _context.Set<Domain.Entities.Claim.Claims>().Where(x => x.ClaimId == service.ClaimId).Select(y => y.DOS.ToString("yyyy-MM-dd")).FirstOrDefault(),
                         mod1 = service.Modifier1 != null ? service.Modifier1 : "",
                         mod2 = "",
                         mod3 = "",
                         mod4 = "",
                         narrative = "",
                         ndc_code = "",
                         ndc_dosage = "",
                         ndc_measure = "",
                         place_of_service = service.PlaceOfService ?? "",
                         proc_code = service.ServiceCode,
                         remote_chgid = service.ClaimServiceLineId.ToString(),
                         units = service.Quantity.ToString(),
                         CliamId = service.ClaimId,
                     });

                    totalCharge += service.TotalAmount;
                }


                //DynamicParameters secDynamicParameters = new DynamicParameters();
                //secDynamicParameters.Add("@ClaimIds", claimModelVM.ClaimIds);
                //secDynamicParameters.Add("@UserId", _currentUserService.UserId);
                //secDynamicParameters.Add("@PayerPreference", " ");
                //secDynamicParameters.Add("@SubmissionType", "Batch");
                //secDynamicParameters.Add("@TotalClaims", claimIdsList.Count);
                //secDynamicParameters.Add("@FileName", fileid);
                //secDynamicParameters.Add("@OrganizationId", OrgID);
                //secDynamicParameters.Add("@IpAddress", _currentUserService.IpAddress);
                //secDynamicParameters.Add("@InsuranceTypeId", 1);


                //var batchData = await _baseRepository.GetFirstOrDefaultAsync<BatchIdModel>(DatabaseName.CatalystBehvOrganization,
                // SQLObjects.usp_clmGenerateClaimBatchIdForBatchSubmit, secDynamicParameters, commandType: CommandType.StoredProcedure);

                using var connections = _dapperContext.CreateOrganizationConnection();
                var dbParams = new
                {
                    ClaimId = claimModelVM.ClaimIds,
                    UserId = _currentUserService.UserId,
                    PayerPreference = "",
                    SubmissionType = "Batch",
                    TotalClaims = 1,
                    FileName = fileid,
                    OrganizationId = OrgID,
                    IPAddress = _currentUserService.IpAddress,
                    InsuranceTypeId = 1

                };
                var batchData = await connections.QueryFirstOrDefaultAsync<BatchIdModel>(
                           "usp_clmGenerateClaimBatchIdForBatchSubmit",
                           dbParams,
                           commandType: CommandType.StoredProcedure);

                List<SubClaimIds> submittedClaimIds = JsonConvert.DeserializeObject<List<SubClaimIds>>(batchData.SubmittedClaimIds);

                foreach (var item in claim)
                {
                    switch (item.relation)
                    {
                        case 7:
                            item.pat_rel = "18";
                            break;
                        case 1:
                            item.pat_rel = "19";
                            break;
                        case 4:
                            item.pat_rel = "01";
                            break;

                    }
                    claimsModel.Add(new MultipleClaimModel_MD()
                    {
                        claim = new ClaimVM()
                        {
                            relation = item.relation,
                            pat_name_f = item.pat_name_f,
                            pat_name_l = item.pat_name_l,
                            pat_addr_1 = item.pat_addr_1,
                            pat_city = item.pat_city,
                            pat_state = item.pat_state,
                            pat_dob = Convert.ToDateTime(item.pat_dob).ToString("yyyy-MM-dd"),
                            pat_zip = item.pat_zip,
                            bill_npi = item.bill_npi,
                            bill_city = item.bill_city,
                            bill_addr_1 = item.bill_addr_1,
                            bill_id = fileid,
                            bill_zip = item.bill_zip,
                            pat_sex = item.pat_sex == "2" ? "F" : item.pat_sex == "1" ? "M" : "U",
                            bill_name = item.bill_name,
                            diag_1 = claimServiceLines.Where(x => x.ClaimId == item.CliamId).Select(y => y.DiagnosisCodePointer1).FirstOrDefault() != null ? claimServiceLines.Where(x => x.ClaimId == item.CliamId).Select(y => y.DiagnosisCodePointer1).FirstOrDefault() : "",
                            diag_2 = claimServiceLines.Where(x => x.ClaimId == item.CliamId).Select(y => y.DiagnosisCodePointer2).FirstOrDefault() != null ? claimServiceLines.Where(x => x.ClaimId == item.CliamId).Select(y => y.DiagnosisCodePointer2).FirstOrDefault() : "",
                            diag_3 = claimServiceLines.Where(x => x.ClaimId == item.CliamId).Select(y => y.DiagnosisCodePointer3).FirstOrDefault() != null ? claimServiceLines.Where(x => x.ClaimId == item.CliamId).Select(y => y.DiagnosisCodePointer3).FirstOrDefault() : "",
                            diag_4 = claimServiceLines.Where(x => x.ClaimId == item.CliamId).Select(y => y.DiagnosisCodePointer4).FirstOrDefault() != null ? claimServiceLines.Where(x => x.ClaimId == item.CliamId).Select(y => y.DiagnosisCodePointer4).FirstOrDefault() : "",
                            pat_rel = item.pat_rel,
                            bill_taxid = item.bill_taxid,
                            ins_plan = item.ins_plan,
                            ins_name_l = item.ins_name_l,
                            ins_name_f = item.ins_name_f,
                            ins_group = item.ins_group,
                            ins_city = item.ins_city,
                            ins_addr_2 = item.ins_addr_2,
                            ins_zip = item.ins_zip,
                            ins_addr_1 = item.ins_addr_1,
                            ins_number = item.ins_number,
                            ins_sex = item.ins_sex == "2" ? "F" : item.ins_sex == "1" ? "M" : "U",
                            ins_state = item.ins_state,
                            ins_dob = Convert.ToDateTime(item.ins_dob).ToString("yyyy-MM-dd"),
                            bill_taxid_type = "E",
                            bill_state = item.bill_state,
                            payerid = item.payerid,
                            payer_name = item.payer_name,
                            accept_assign = "Y",
                            amount_paid = "0.00",
                            auto_accident = "N",
                            pcn = submittedClaimIds.FirstOrDefault(x => x.ClaimId == item.CliamId).SubmittedClaimId.ToString(),
                            remote_batchid = batchData.ClaimBatchId.ToString(),
                            remote_claimid = item.CliamId.ToString(),
                            remote_fileid = fileid,
                            total_charge = claimServiceLines.Where(x => x.ClaimId == item.CliamId).Sum(y => y.TotalAmount).ToString()
                        },

                        Charge = (claimCharges.Where(x => Convert.ToInt32(x.CliamId) == item.CliamId).ToList())
                    });
                }




                //DynamicParameters secDynamicParameters = new DynamicParameters();
                //secDynamicParameters.Add("@ClaimIds", claimModelVM.ClaimIds);
                //secDynamicParameters.Add("@UserId", 0);
                //secDynamicParameters.Add("@PayerPreference"," ");
                //secDynamicParameters.Add("@SubmissionType","Batch" );
                //secDynamicParameters.Add("@TotalClaims", claimIdsList.Count);
                //var batchData = await _baseRepository.GetAsync<MultipleClaimVM>(DatabaseName.CatalystBehvOrganization,
                // SQLObjects.usp_clmGenerateClaimBatchIdForBatchSubmit, secDynamicParameters, commandType: CommandType.StoredProcedure);

                //add code
                #region inprogres
                //Updating test data

                StringBuilder sb = new StringBuilder();

                #region Create XML file from code


                sb.Append("<claims fileid=\"" + fileid + "\">");
                foreach (var item in claimsModel)
                {

                    var claimKeys = item.claim.GetType().GetProperties();

                    sb.Append("<claim");
                    foreach (var claimKey in claimKeys)
                    {
                        sb.Append(" " + claimKey.Name + "=\"" + claimKey.GetValue(item.claim, null) + "\"");
                    }
                    sb.Append(">");

                    //charges
                    foreach (var chrg in item.Charge)
                    {
                        var chargeKeys = chrg.GetType().GetProperties();
                        sb.Append("<charge");
                        foreach (var chargeKey in chargeKeys)
                        {
                            sb.Append(" " + chargeKey.Name + "=\"" + chargeKey.GetValue(chrg, null) + "\"");
                        }
                        sb.Append("/>");
                    }
                    sb.Append("</claim>");
                }

                sb.Append("</claims>");

                #endregion

                string fileName = fileid + ".xml";
                string latestFilePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\ClaimMD\XmlFiles\" + fileName);
                StreamWriter sw = new StreamWriter(latestFilePath, true, Encoding.ASCII);
                var viewFile = sb.ToString();
                //Write out the numbers 1 to 10 on the same line.
                sw.Write(sb.ToString());

                //close the file
                sw.Close();


                DirectoryInfo d = new DirectoryInfo(Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\ClaimMD\XmlFiles"));
                FileInfo[] Files = d.GetFiles();
                using var c = _httpClientFactory.CreateClient();
                byte[] file_bytes = System.IO.File.ReadAllBytes(latestFilePath);

                var accountKeyContent = new StringContent(_claimMDOptions.AccountKey);
                accountKeyContent.Headers.Remove("Content-Type");
                accountKeyContent.Headers.Add("Content-Disposition", "form-data; name=\"AccountKey\"");

                var fileContent = new ByteArrayContent(file_bytes);
                fileContent.Headers.Add("Content-Disposition", $"form-data; name=\"File\"; filename=\"{fileName}\"");
                fileContent.Headers.Add("Content-Type", "text/plain");

                MultipartFormDataContent content = new MultipartFormDataContent();
                content.Add(accountKeyContent);
                content.Add(fileContent);

                using (var response = await c.PostAsync("https://www.claim.md/services/upload/", content))
                {
                    //Console.WriteLine("waiting on response");
                    resultString = await response.Content.ReadAsStringAsync();
                    //Console.WriteLine(resultString);
                    App.Core.Models.Claims.Result result = new App.Core.Models.Claims.Result();
                    App.Core.Models.Claims.Claim curClaim = null;
                    using (StringReader sr = new StringReader(resultString))
                    {
                        XmlTextReader xmlReader = new XmlTextReader(sr);
                        while (xmlReader.Read())
                        {
                            if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "result")
                            {
                                if (xmlReader.HasAttributes)
                                {
                                    //Console.WriteLine(xmlReader.GetAttribute("messages"));
                                    //Console.WriteLine("found result");
                                    result.Messages = xmlReader.GetAttribute("messages");
                                }
                            }

                            if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "claim")
                            {
                                if (xmlReader.HasAttributes)
                                {
                                    curClaim = new Claim();
                                    result.Claims.Add(curClaim);
                                    curClaim.BatchId = xmlReader.GetAttribute("batchid");
                                    curClaim.ClaimId = xmlReader.GetAttribute("claimid");
                                    curClaim.ClaimMDId = xmlReader.GetAttribute("claimmd_id");
                                    curClaim.BillNpi = xmlReader.GetAttribute("bill_npi");
                                    curClaim.BillTaxId = xmlReader.GetAttribute("bill_taxid");
                                    curClaim.Fdos = xmlReader.GetAttribute("fdos");
                                    curClaim.Fileid = xmlReader.GetAttribute("fileid");
                                    curClaim.Filename = xmlReader.GetAttribute("filename");
                                    curClaim.InsNumber = xmlReader.GetAttribute("ins_number");
                                    curClaim.PayerId = xmlReader.GetAttribute("claimmd_id");
                                    curClaim.Pcn = xmlReader.GetAttribute("pcn");
                                    curClaim.SenderIcn = xmlReader.GetAttribute("sender_icn");
                                    curClaim.SenderName = xmlReader.GetAttribute("sender_name");
                                    curClaim.SenderId = xmlReader.GetAttribute("sender_id");
                                    curClaim.Status = xmlReader.GetAttribute("status");
                                    curClaim.TotalCharge = double.Parse(xmlReader.GetAttribute("total_charge"));


                                    int app_id = claim.Where(x => x.CliamId == Convert.ToInt32(curClaim.Pcn)).Select(y => y.AppointmentId).FirstOrDefault();
                                    //**code error**//
                                    if (curClaim.Status == "A")
                                    {
                                        await _context.Set<ClaimUploadResponse>().AddAsync(new ClaimUploadResponse()
                                        {
                                            BatchId = curClaim.BatchId,
                                            ClaimId = curClaim.ClaimId,
                                            ClaimMDId = curClaim.ClaimMDId,
                                            BillNpi = curClaim.BillNpi,
                                            BillTaxId = curClaim.BillTaxId,
                                            Fdos = curClaim.Fdos,
                                            Fileid = curClaim.Fileid,
                                            Filename = curClaim.Filename,
                                            InsNumber = curClaim.InsNumber,
                                            PayerId = curClaim.PayerId,
                                            Pcn = curClaim.Pcn,
                                            SenderIcn = curClaim.SenderIcn,
                                            SenderName = curClaim.SenderName,
                                            SenderId = curClaim.SenderId,
                                            Status = curClaim.Status,
                                            TotalCharge = curClaim.TotalCharge,
                                            PatientId = claim.Where(x => x.CliamId == submittedClaimIds.FirstOrDefault(x => x.SubmittedClaimId.ToString() == curClaim.Pcn).ClaimId).Select(y => y.PatientId).FirstOrDefault(),
                                            EncounterId = claim.Where(x => x.CliamId == Convert.ToInt32(curClaim.Pcn)).Select(y => y.AppointmentId).FirstOrDefault() > 0 ? claim.Where(x => x.CliamId == Convert.ToInt32(curClaim.Pcn)).Select(y => y.AppointmentId).FirstOrDefault() : null,
                                        });
                                        await _context.SaveChangesAsync();

                                        //Commented to uncomment later for submitted claims
                                        DynamicParameters dynamicParameter = new DynamicParameters();
                                        dynamicParameter.Add("@ClaimId", Convert.ToInt32(curClaim.Pcn));
                                        dynamicParameter.Add("@Status", "Submitted");
                                        //var NurseList = await _baseRepository.GetFirstOrDefaultAsync<MessageResponse>(DatabaseName.CatalystBehvOrganization,
                                        //    SQLObjects.usp_clmUpdateClaimStatus, dynamicParameter, commandType: CommandType.StoredProcedure);

                                        using var conne = _dapperContext.CreateOrganizationConnection();
                                        var dbPara = new
                                        {

                                            ClaimId = curClaim.ClaimId,
                                            Status = curClaim.Status


                                        };
                                        var NurseList = await conne.QueryFirstOrDefaultAsync<MessageResponse>(
                                                   "usp_clmUpdateClaimStatus",
                                                   dbPara,
                                                   commandType: CommandType.StoredProcedure);

                                        responseData.Data = curClaim;
                                        responseData.Message = "Claim Uploaded successfully";
                                        responseData.StatusCode = (int)HttpStatusCodes.OK;
                                    }
                                    else
                                    {
                                        await _context.Set<ClaimUploadResponse>().AddAsync(new ClaimUploadResponse()
                                        {
                                            BatchId = curClaim.BatchId,
                                            ClaimId = curClaim.ClaimId,
                                            ClaimMDId = curClaim.ClaimMDId,
                                            BillNpi = curClaim.BillNpi,
                                            BillTaxId = curClaim.BillTaxId,
                                            Fdos = curClaim.Fdos,
                                            Fileid = curClaim.Fileid,
                                            Filename = curClaim.Filename,
                                            InsNumber = curClaim.InsNumber,
                                            PayerId = curClaim.PayerId,
                                            Pcn = curClaim.Pcn,
                                            SenderIcn = curClaim.SenderIcn,
                                            SenderName = curClaim.SenderName,
                                            SenderId = curClaim.SenderId,
                                            Status = curClaim.Status,
                                            TotalCharge = curClaim.TotalCharge,
                                            PatientId = claim.Where(x => x.CliamId == submittedClaimIds.FirstOrDefault(x => x.SubmittedClaimId.ToString() == curClaim.Pcn).ClaimId).Select(y => y.PatientId).FirstOrDefault(),
                                            EncounterId = _context.Set<ClientAppointments>().Where(x => x.AppointmentId == app_id).FirstOrDefault() != null ? claim.Where(x => x.CliamId == Convert.ToInt32(curClaim.Pcn)).Select(y => y.AppointmentId).FirstOrDefault() : null,

                                        });
                                        await _context.SaveChangesAsync();

                                        DynamicParameters dynamicParameter = new DynamicParameters();
                                        dynamicParameter.Add("@ClaimId", Convert.ToInt32(curClaim.Pcn));
                                        dynamicParameter.Add("@Status", "Submitted");
                                        //var NurseList = await _baseRepository.GetFirstOrDefaultAsync<MessageResponse>(DatabaseName.CatalystBehvOrganization,
                                        //    SQLObjects.usp_clmUpdateClaimStatus, dynamicParameter, commandType: CommandType.StoredProcedure);

                                        using var conne = _dapperContext.CreateOrganizationConnection();
                                        var dbPara = new
                                        {

                                            ClaimId = curClaim.ClaimId,
                                            Status = curClaim.Status


                                        };
                                        var NurseList = await conne.QueryFirstOrDefaultAsync<MessageResponse>(
                                                   "usp_clmUpdateClaimStatus",
                                                   dbPara,
                                                   commandType: CommandType.StoredProcedure);


                                        responseData.Data = curClaim;
                                        responseData.Message = "Claim Uploaded successfully";
                                        responseData.StatusCode = (int)HttpStatusCodes.OK;
                                    }
                                };
                            }

                            if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "messages")
                            {
                                if (xmlReader.HasAttributes)
                                {
                                    MessageType message = new MessageType();
                                    message.Fields = xmlReader.GetAttribute("fields");
                                    curClaim.Messages.Add(message);

                                    responseData.Data = curClaim;
                                    responseData.Message = message.Message;
                                    responseData.StatusCode = (int)HttpStatusCodes.OK;
                                }
                            }

                            if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "error")
                            {
                                if (xmlReader.HasAttributes)
                                {
                                    result.Error = new Error();
                                    result.Error.ErrorCode = xmlReader.GetAttribute("error_code");
                                    result.Error.Error_Mesg = xmlReader.GetAttribute("error_mesg");


                                    responseData.Data = null;
                                    responseData.Message = result.Error.Error_Mesg;
                                    responseData.StatusCode = (int)HttpStatusCodes.OK;
                                }
                            }
                        }
                    }

                    //string json = JsonConvert.SerializeObject(result, Newtonsoft.Json.Formatting.Indented);
                }

                //code inprogress
                #endregion
                return responseData;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error in UploadMultipleBatchFile", ex.Message);
                throw ex;
            }
        }

        public async Task<AppResponse<object>> ClaimMDResponse()
        {
            //Get LastResponseId from ClaimResponses
            var clm = await _context.Set<ClaimResponse>()
                .OrderByDescending(x => x.ClaimResponseId)
                .FirstOrDefaultAsync();

            var LastResponseId = "0";

            if (clm != null)
            {
                LastResponseId = clm.last_responseid.ToString();
            }

            AppResponse<object> sQLResponse = new AppResponse<object>();
            using var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Add("Accept", "application/json");

            List<KeyValuePair<string, string>> postData = new List<KeyValuePair<string, string>>();
            postData.Add(new KeyValuePair<string, string>("AccountKey", _claimMDOptions.AccountKey));
            postData.Add(new KeyValuePair<string, string>("ResponseID", LastResponseId));

            var result = await client.PostAsync("https://www.claim.md/services/response/", new FormUrlEncodedContent(postData));
            var claimResponses = await result.Content.ReadFromJsonAsync<ClaimResponseRoot>();

            if (claimResponses.claim != null)
            {
                foreach (var claimResponse in claimResponses.claim)
                {
                    try
                    {
                        var oldentity = (from cR in _context.Set<ClaimResponse>()
                                         where cR.claimmd_id == claimResponse.claimmd_id
                                                  && cR.filename == claimResponse.filename
                                         select cR).FirstOrDefault();

                        var entity = new ClaimResponse();

                        if (oldentity != null)
                        {
                            entity = await _context.Set<ClaimResponse>().FirstOrDefaultAsync(x => x.ClaimResponseId == oldentity.ClaimResponseId);

                            entity.pcn = claimResponse.pcn;
                            entity.status = claimResponse.status;
                            entity.filename = claimResponse.filename;
                            entity.senderid = claimResponse.senderid;
                            entity.sender_name = claimResponse.sender_name;
                            entity.batchid = claimResponse.batchid;
                            entity.bill_npi = claimResponse.bill_npi;
                            entity.bill_taxid = claimResponse.bill_taxid;
                            entity.claimid = claimResponse.claimid;
                            entity.claimmd_id = claimResponse.claimmd_id;
                            entity.fdos = claimResponse.fdos;
                            entity.fileid = claimResponse.fileid;
                            entity.ins_number = claimResponse.ins_number;
                            entity.payerid = claimResponse.payerid;
                            entity.remote_claimid = claimResponse.remote_claimid;
                            entity.sender_icn = claimResponse.sender_icn;
                            entity.total_charge = claimResponse.total_charge;
                            entity.response_time = Convert.ToDateTime(claimResponse.response_time);
                            entity.last_responseid = claimResponses.last_responseid;
                            entity.CreatedOn = DateTime.Now;
                            entity.IsDeleted = false;
                            //entity.UpdatedBy = null;
                            //entity.UpdatedDate = null;
                            entity.IsActive = true;
                            _context.Set<ClaimResponse>().Update(entity);

                            var allClaimResponse = await _context.Set<ClaimResponse>().ToListAsync();
                            allClaimResponse.ForEach(c => c.last_responseid = claimResponses.last_responseid);
                            await _context.SaveChangesAsync();
                        }
                        else
                        {
                            entity = _mapper.Map<ClaimResponse>(claimResponse);
                            entity.response_time = Convert.ToDateTime(claimResponse.response_time);
                            entity.last_responseid = claimResponses.last_responseid;
                            entity.CreatedOn = DateTime.Now;
                            entity.IsDeleted = false;
                            //entity.UpdatedBy = null;
                            //entity.UpdatedDate = null;
                            entity.IsActive = true;
                            await _context.Set<ClaimResponse>().AddAsync(entity);

                            var allClaimResponse = await _context.Set<ClaimResponse>().ToListAsync();
                            allClaimResponse.ForEach(c => c.last_responseid = claimResponses.last_responseid);
                            await _context.SaveChangesAsync();
                        }

                        int claimResponseId = entity.ClaimResponseId;

                        foreach (var message in claimResponse.messages)
                        {
                            var mesg = await _context.Set<ClaimResponseMessage>()
                                .FirstOrDefaultAsync(x => x.response_time == entity.response_time
                                    && x.claimmd_id == entity.claimmd_id
                                    && x.mesgid == message.mesgid);

                            if (mesg == null)
                            {
                                var entityM = _mapper.Map<ClaimResponseMessage>(message);
                                entityM.claimmd_id = entity.claimmd_id;
                                entityM.response_time = entity.response_time;
                                await _context.Set<ClaimResponseMessage>().AddAsync(entityM);
                                await _context.SaveChangesAsync();
                            }
                            else
                            {
                                //mesg = _mapper.Map<ClaimResponseMessage>(message);

                                mesg.fields = message.fields;
                                mesg.mesgid = message.mesgid;
                                mesg.message = message.message;
                                mesg.responseid = message.responseid.ToString();
                                mesg.status = message.status;
                                mesg.claimmd_id = entity.claimmd_id;
                                mesg.response_time = entity.response_time;

                                _context.Set<ClaimResponseMessage>().Update(mesg);

                                await _context.SaveChangesAsync();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }

                sQLResponse.Data = claimResponses;
                sQLResponse.Message = "Saved Successfully";
                return sQLResponse;
            }
            else
            {
                sQLResponse.Data = null;
                sQLResponse.Message = "No new response received";
                return sQLResponse;
            }
        }

        public async Task<AppResponse<GetAdjustmentCodeVm>> GetAdjustmentCodeList()
        {
            try
            {

                GetAdjustmentCodeVm codeVm = new GetAdjustmentCodeVm();
                // var codeData = await _baseRepository.GetMultipleQueryAsync(DatabaseName.CatalystBehvOrganization,
                //SQLObjects.usp_clmGetAdjustmentGroupCode, commandType: CommandType.StoredProcedure);

                using var connect = _dapperContext.CreateOrganizationConnection();

                var codeData = await connect.QueryMultipleAsync(
                           "usp_clmGetAdjustmentGroupCode",
                           commandType: CommandType.StoredProcedure);

                codeVm.GroupCodeRes = codeData.Read<GetAdjustmentGroupCodeVm>().AsList();
                codeVm.ReasonCodeRes = codeData.Read<GetAdjustmentReasonCodeVm>().AsList();

                // var data =  await _context.MasterAdjustmentGroupCode.Where(x => x.IsActive && x.IsDeleted == false).ToListAsync();
                //foreach (var item in data)
                //{
                //    res.Add(new GetAdjustmentCodeVm()
                //    {
                //        MasterAdjustmentGroupCodeId = item.MasterAdjustmentGroupCodeId,
                //        ReasonCode = item.ReasonCode,
                //        GroupCode = item.GroupCode,
                //        CodeDescription = item.CodeDescription


                //    });
                //}

                return new AppResponse<GetAdjustmentCodeVm> { Data = codeVm, IsSuccess = true };

            }
            catch (Exception ex)
            {
                return new AppResponse<GetAdjustmentCodeVm> { Message = $"Error occurred: {ex.Message}", IsSuccess = false, StatusCode = 500 };
            }
        }

        public async Task<AppResponse<List<Payer>>> PayerList()
        {
            try
            {


                var requestBody = new FormUrlEncodedContent(new[]
                {
                new KeyValuePair<string, string>("AccountKey",  _claimMDOptions.AccountKey)
            });

                using var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Add("Accept", "application/json");

                var response = await client.PostAsync("https://www.claim.md/services/payerlist/", requestBody);



                if (response.IsSuccessStatusCode)
                {
                    var responseData = await response.Content.ReadAsStringAsync();
                    RootObject rootObject = JsonConvert.DeserializeObject<RootObject>(responseData);

                    List<Payer> first20Payers = rootObject.Payers.Take(20).ToList();
                    List<(string PayerName, string PayerId)> payerList = rootObject.Payers
           .Take(20)
           .Select(payer => (payer.Payer_Name, payer.PayerId))
           .ToList();


                    return new AppResponse<List<Payer>> { Data = first20Payers, IsSuccess = true };
                }
                else
                {
                    return new AppResponse<List<Payer>> { Message = $"API request failed with status code: {response.StatusCode}", IsSuccess = false, StatusCode = (int)response.StatusCode };
                }
            }
            catch (Exception ex)
            {
                return new AppResponse<List<Payer>> { Message = $"Error occurred: {ex.Message}", IsSuccess = false, StatusCode = 500 };
            }


        }

        public async Task<AppResponse<string>> CreateClaim(int AppointmentId)
        {

            AppResponse<string> result = new AppResponse<string>();
            try
            {
                var appData = await _context.Set<ClientAppointments>().Where(x => x.AppointmentId == AppointmentId).FirstOrDefaultAsync();
                if (appData != null)
                {
                    var clientInfo = await _context.Set<ClientAddressContactInfo>().Where(x => x.ClientId == appData.ClientId).FirstOrDefaultAsync();
                    var client = await _context.Set<ClientInfo>().Where(x => x.ClientId == appData.ClientId && x.IsActive && x.IsDeleted == false).FirstOrDefaultAsync();
                    var insCom = await _context.Set<ClientInsuranceAndSubscriberInfo>().Where(x => x.ClientId == appData.ClientId && x.InsuranceTypeId == 1 && x.IsActive && x.IsDeleted == false).FirstOrDefaultAsync();

                    Domain.Entities.Claim.Claims claim = new Domain.Entities.Claim.Claims();
                    //claim.SubmittedDate = DateTime.Now;
                    claim.DOS = (DateTime)appData.StartDate;
                    claim.PatientId = (int)appData.ClientId;
                    claim.ProviderId = (int)appData.OrgMemberId;
                    claim.RenderingProviderId = (int)appData.OrgMemberId;
                    claim.PatientInsuranceId = insCom != null ? insCom.ClientInsuranceAndSubscriberInfoId : null;
                    claim.OrganizationId = _currentUserService.OrganizationId;
                    claim.PatientAddressID = clientInfo.ClientAddressContactInfoId;
                    claim.AppointmentId = AppointmentId;
                    claim.PatNameForIns = client.FirstName;
                    claim.IsPatientResponsible = insCom == null ? true : false;
                    var masterClaimStatus = await _context.Set<MasterClaimStatus>()
                        .FirstOrDefaultAsync(x => x.StatusName == "Ready To Bill");

                    if (masterClaimStatus != null)
                    {
                        claim.ClaimStatus = masterClaimStatus.MasterClaimStatusId;
                    }
                    claim.SubmissionType = 1;
                    claim.CreatedBy = _currentUserService.UserId;
                    claim.CreatedOn = DateTime.Now;
                    claim.CreatedIpAddress = _currentUserService.IpAddress;

                    claim.IsActive = true;
                    claim.IsDeleted = false;

                    await _context.Set<Domain.Entities.Claim.Claims>().AddAsync(claim);
                    await _context.SaveChangesAsync();

                    var appointmentType = await _context.Set<AppointmentTypeInfo>().Where(x => x.AppointmentId == AppointmentId).ToListAsync();

                    List<ClaimServiceLine> claims = new List<ClaimServiceLine>();
                    var diagList = await _context.Set<ProgressNoteDiagnosis>()
                    .Where(d => _context.Set<Assessment>().Any(a => a.AssessmentId == d.AssessmentId && a.ClientId == (int)appData.ClientId))
                    .ToListAsync();

                    List<GetPlaceOfService> response = new List<GetPlaceOfService>();

                    response = await _context.Set<MasterPlaceOfService>().Select(data => new GetPlaceOfService()
                    {
                        PlaceOfServiceId = data.PlaceOfServiceId,
                        PlaceOfServiceName = data.PlaceCode,
                    }).ToListAsync();

                    var proc = await _context.Set<Procedure>().Where(x => x.ProcedureAppointmentId == appData.AppointmentTypeId).FirstOrDefaultAsync();



                    //int placeOfServiceIdCheck = 0;
                    //int placeOfServiceId = 1;
                    //string placeOfServiceName = response.FirstOrDefault(x => x.PlaceOfServiceId == proc.PlaceOfServiceId)?.PlaceOfServiceName;
                    //if (response.FirstOrDefault(x => x.PlaceOfServiceId == proc.PlaceOfServiceId).PlaceOfServiceName == "11 Office")
                    //{
                    //    if (placeOfServiceName.Length >= 0)
                    //    {

                    //    }
                    //}
                    //else
                    //{
                    //    placeOfServiceId = 0;
                    //    if (placeOfServiceName.Length >= 2 && int.TryParse(placeOfServiceName.Substring(0, 2), out placeOfServiceIdCheck))
                    //    {

                    //    }


                    //}

                    if (proc != null)
                    {
                        ClaimServiceLine claimServiceLine = new ClaimServiceLine
                        {
                            ClaimId = claim.ClaimId,
                            ServiceCode = proc.CPTCode,
                            Modifier1 = appData.ModifierId,
                            Rate = (decimal)appData.Fees,
                            Quantity = appData.ServiceUnit != null ? int.Parse(proc.ServiceUnit) : 1,
                            TotalAmount = appData.ServiceUnit != null ? (decimal)(int.Parse(appData.ServiceUnit) * appData.Fees) : (decimal)appData.Fees,
                            IsBillable = null,
                            IsPatientResponsible = !proc.BillInsurance,
                            OfficeAddressID = null,
                            CustomAddressID = null,
                            ClinicianId = (int)appData.OrgMemberId,
                            RenderingProviderId = (int)appData.OrgMemberId,
                            AppointmentTypeId = proc.ProcedureAppointmentId,
                            PlaceOfService = response.FirstOrDefault(x => x.PlaceOfServiceId == proc.PlaceOfServiceId)?.PlaceOfServiceName,
                            IsPrimary = true,
                            DiagnosisCodePointer1 = diagList?.FirstOrDefault(d => d.BillingOrder == 1)?.DiagnosisCode,
                            DiagnosisCodePointer2 = diagList?.FirstOrDefault(d => d.BillingOrder == 2)?.DiagnosisCode,
                            DiagnosisCodePointer3 = diagList?.FirstOrDefault(d => d.BillingOrder == 3)?.DiagnosisCode,
                            DiagnosisCodePointer4 = diagList?.FirstOrDefault(d => d.BillingOrder == 4)?.DiagnosisCode,
                            IsActive = true,
                            IsDeleted = false
                        };


                        claims.Add(claimServiceLine);
                    }

                    if (appointmentType != null)
                    {

                        foreach (var items in appointmentType)
                        {
                            var proc1 = await _context.Set<Procedure>().Where(x => x.ProcedureAppointmentId == items.AppointmentTypeId).FirstOrDefaultAsync();
                            int placeOfService = 0;
                            int.TryParse(response.Where(x => x.PlaceOfServiceId == proc1.PlaceOfServiceId).Select(s => s.PlaceOfServiceName).FirstOrDefault().Substring(0, 2), out placeOfService);

                            ClaimServiceLine claimServiceLine = new ClaimServiceLine
                            {
                                ClaimId = claim.ClaimId,
                                ServiceCode = proc1.CPTCode,
                                Modifier1 = items.ModifierId,
                                Rate = (decimal)items.Fees,
                                Quantity = proc1.ServiceUnit != null ? int.Parse(proc1.ServiceUnit) : 1,
                                TotalAmount = proc1.ServiceUnit != null ? (decimal)(int.Parse(proc1.ServiceUnit) * items.Fees) : (decimal)items.Fees,
                                IsBillable = null,
                                IsPatientResponsible = !proc1.BillInsurance,
                                OfficeAddressID = null,
                                CustomAddressID = null,
                                ClinicianId = (int)appData.OrgMemberId,
                                PlaceOfService = response.Where(x => x.PlaceOfServiceId == proc1.PlaceOfServiceId).Select(s => s.PlaceOfServiceName).FirstOrDefault(),
                                RenderingProviderId = (int)appData.OrgMemberId,
                                AppointmentTypeId = proc1.ProcedureAppointmentId,
                                IsPrimary = false,
                                DiagnosisCodePointer1 = diagList?.FirstOrDefault(d => d.BillingOrder == 1)?.DiagnosisCode,
                                DiagnosisCodePointer2 = diagList?.FirstOrDefault(d => d.BillingOrder == 2)?.DiagnosisCode,
                                DiagnosisCodePointer3 = diagList?.FirstOrDefault(d => d.BillingOrder == 3)?.DiagnosisCode,
                                DiagnosisCodePointer4 = diagList?.FirstOrDefault(d => d.BillingOrder == 4)?.DiagnosisCode,
                                IsActive = true,
                                IsDeleted = false
                            };


                            claims.Add(claimServiceLine);
                        }
                    }


                    var insuranceInfo = await _context.Set<ClientInsuranceAndSubscriberInfo>().Where(x => x.ClientId == appData.ClientId && x.InsuranceTypeId == 1).FirstOrDefaultAsync();
                    if (insuranceInfo != null)
                    {
                        insuranceInfo.InsuranceCompanyName = await _context.Set<InsuranceCompanies>().Where(x => x.InsuranceCompanyId == insuranceInfo.InsuranceCompanyId).Select(y => y.Name).FirstOrDefaultAsync();

                        ClaimInsuranceInfo claimInsuranceInfo = new ClaimInsuranceInfo();
                        claimInsuranceInfo.ClaimId = claim.ClaimId;
                        claimInsuranceInfo.InsurancePlanName = insuranceInfo.InsurancePlanName;
                        claimInsuranceInfo.InsuranceID = insuranceInfo.InsuranceID;
                        claimInsuranceInfo.InsuranceCompanyName = insuranceInfo.InsuranceCompanyName;
                        claimInsuranceInfo.InsuranceCompanyId = insuranceInfo.InsuranceCompanyId;
                        claimInsuranceInfo.InsuranceEndDate = insuranceInfo.InsuranceEndDate;
                        claimInsuranceInfo.InsuranceIssueDate = insuranceInfo.InsuranceIssueDate;
                        claimInsuranceInfo.IsAndInsuredPersonSame = insuranceInfo.IsClientAndInsuredPersonSame;
                        claimInsuranceInfo.Coinsurance = Convert.ToDecimal(insuranceInfo.Coinsurance != "" ? insuranceInfo.Coinsurance.Replace("%", "").Trim() : 0);
                        claimInsuranceInfo.Copay = Convert.ToDecimal(insuranceInfo.Copay != "" ? insuranceInfo.Copay.Replace("$", "").Trim() : 0);
                        claimInsuranceInfo.Deductible = insuranceInfo.Deductible;
                        claimInsuranceInfo.PrimaryInsuranceNotes = insuranceInfo.PrimaryInsuranceNotes;
                        claimInsuranceInfo.InsuranceIdNumber = insuranceInfo.InsuranceIdNumber;
                        claimInsuranceInfo.InsuranceCompanyAddress = insuranceInfo.InsuranceCompanyAddress;
                        claimInsuranceInfo.InsuranceGroupName = insuranceInfo.InsuranceGroupName;
                        claimInsuranceInfo.InsuranceTypeId = insuranceInfo.InsuranceTypeId;
                        claimInsuranceInfo.PatientInsuranceId = insuranceInfo.ClientInsuranceAndSubscriberInfoId;

                        await _context.Set<ClaimInsuranceInfo>().AddAsync(claimInsuranceInfo);
                    }
                    await _context.Set<ClaimServiceLine>().AddRangeAsync(claims);
                    await _context.SaveChangesAsync();





                }
                return new AppResponse<string> { Message = "Claim has been created successfully!" };


            }
            catch (Exception ex)
            {
                return new AppResponse<string> { Message = "An error occurred while Claim has been created!", StatusCode = 500, IsSuccess = false };

                throw ex;



            }
        }

        public async Task<PagedResultDto<ClaimResponseVm>> GetClaims(GetClaimsDto request)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var dbParams = new
            {
                OrganizationId = _currentUserService.OrganizationId,
                PageSize = request.PageSize,
                PageNumber = request.PageNumber,
                InsuranceCompanyId = request.RequestFilterClientInfo.InsuranceProvider,
                PatientId = request.RequestFilterClientInfo.Client,
                ProviderId = request.RequestFilterClientInfo.Clinician,
                StartDate = request.RequestFilterClientInfo.StartDate,
                SortColumn = request.SortField,
                SortDirection = request.SortDirection,
                IsPaid = request.hasSubmit
            };

            var claims =
            (
                await connection.QueryAsync<ClaimResponseVm>
                (
                    "usp_clmGetClaimDetails",
                    dbParams,
                    commandType: CommandType.StoredProcedure
                )
            ).AsList();

            claims = claims
                .OrderByDescending(s => s.ClaimId)
                .ToList();

            var result = claims
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            return new PagedResultDto<ClaimResponseVm>
            {
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                Records = result,
                TotalRecords = claims.Count
            };
        }

        public async Task<PagedResultDto<ClaimResponseVm>> GetSubmittedClaims(GetClaimsDto request)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var dbParams = new
            {
                OrganizationId = _currentUserService.OrganizationId,
                PageSize = request.PageSize,
                PageNumber = request.PageNumber,
                InsuranceCompanyId = request.RequestFilterClientInfo.InsuranceProvider,
                PatientId = request.RequestFilterClientInfo.Client,
                ProviderId = request.RequestFilterClientInfo.Clinician,
                SortColumn = request.SortField,
                SortDirection = request.SortDirection,
                StartDate = request.RequestFilterClientInfo.StartDate,
                Status = request.RequestFilterClientInfo.Status,
            };

            var claims =
            (
                await connection.QueryAsync<ClaimResponseVm>
                (
                    "usp_clmGetSubmittedClaims",
                    dbParams,
                    commandType: CommandType.StoredProcedure
                )
            ).AsList();

            claims = claims
                .OrderByDescending(x => x.SubmittedDate)
                .ToList();

            var result = claims
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            return new PagedResultDto<ClaimResponseVm>
            {
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                Records = result,
                TotalRecords = claims.Count
            };
        }

        public async Task<AppResponse<ClaimResponsesAndMessagesDto>> GetClaimResponseMessage(int claimMDId)
        {
            using var connect = _dapperContext.CreateOrganizationConnection();

            var dbParams = new
            {
                ClaimMDId = claimMDId,
            };

            var res = await connect.QueryMultipleAsync
            (
                "[dbo].[usp_clmGetClaimResponseMessages]",
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            var claimResponses = (await res.ReadAsync<ClaimResponseRecordDto>()).AsList();
            var claimResponseMessages = (await res.ReadAsync<ClaimResponseMessageRecordDto>()).AsList();

            var result = new ClaimResponsesAndMessagesDto
            {
                ClaimResponses = claimResponses,
                ClaimResponseMessages = claimResponseMessages
            };

            return AppResponse.Success(result);
        }

        public async Task<AppResponse<GetClaimDataVm>> GetAllClaimServiceLines(int claimId)
        {
            using var connect = _dapperContext.CreateOrganizationConnection();

            var dbParams = new
            {
                ClaimId = claimId,
            };

            var reader = await connect.QueryMultipleAsync
            (
                "[dbo].[usp_clmGetAllClaimServiceLines]",
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            var claim = await reader.ReadFirstOrDefaultAsync<ClaimVM>();
            var serviceLines = (await reader.ReadAsync<ClaimServiceLine>()).AsList();

            if (claim == null)
                return AppResponse.Fail(default(GetClaimDataVm), "Claim records not found.", HttpStatusCodes.NotFound);

            var serviceLinesVmList = serviceLines.Select(x => new ServiceLines
            {
                ServiceCode = x.ServiceCode,
                Rate = x.Rate,
                Modifier1 = x.Modifier1,
                Unit = x.Quantity,
                ClaimServiceLineId = x.ClaimServiceLineId,
                AppointmentTypeId = x.AppointmentTypeId,
                PlaceOfService = x.PlaceOfService
            }).ToList();

            var claimData = new GetClaimDataVm
            {
                diag_1 = serviceLines.FirstOrDefault()?.DiagnosisCodePointer1,
                diag_2 = serviceLines.FirstOrDefault()?.DiagnosisCodePointer2,
                diag_3 = serviceLines.FirstOrDefault()?.DiagnosisCodePointer3,
                diag_4 = serviceLines.FirstOrDefault()?.DiagnosisCodePointer4,
                ClaimId = claimId,
                DOS = claim.DOS,
                InsuranceCompanyId = claim.InsuranceCompanyId,
                ServiceLines = serviceLinesVmList,
                pat_name_f = claim.pat_name_f,
                pat_name_l = claim.pat_name_l,
                pat_name_m = claim.pat_name_m,
                pat_dob = claim.pat_dob,
                pat_addr_1 = claim.pat_addr_1,
                pat_city = claim.pat_city,
                pat_zip = claim.pat_zip,
                pat_state = claim.pat_state,
                StateId = claim.StateId,
                TaxIdOrSSN = claim.TaxIdOrSSN,
                pat_sex = claim.pat_sex,
                ins_name_l = claim.ins_name_l,
                ins_name_f = claim.ins_name_f,
                ins_name_m = claim.ins_name_m,
                ins_addr_1 = claim.ins_addr_1,
                ins_zip = claim.ins_zip,
                ins_city = claim.ins_city,
                ins_state = claim.ins_state,
                ins_stateId = claim.ins_stateId,
                ins_dob = claim.ins_dob,
                ins_number = claim.ins_number,
                ins_sex = claim.ins_sex,
                relation = claim.relation,
                bill_taxid_type = claim.bill_taxid,
                bill_state = claim.bill_state,
                bill_stateId = claim.bill_stateId,
                bill_zip = claim.bill_zip,
                bill_addr_1 = claim.bill_addr_1,
                bill_city = claim.bill_city,
                bill_npi = claim.bill_npi,
                bill_name = claim.bill_name,
                prov_name_f = claim.prov_name_f,
                prov_name_l = claim.prov_name_l,
                prov_name_m = claim.prov_name_m,
                prov_npi = claim.prov_npi,
                pat_rel = claim.pat_rel,
            };

            return AppResponse.Success(claimData, "Service lines retrieved successfully.");
        }

        public async Task<AppResponse<string>> UpdateClaimDetails(UpdateClaimDetailsDto claimDetails)
        {
            AppResponse<string> result = new AppResponse<string>();

            try
            {
                string patientname = claimDetails.PatNameForIns;
                string dob = claimDetails.DOB;
                List<ClaimServiceLine> claims = new List<ClaimServiceLine>();

                var appoint = await _context.Set<ClientAppointments>().Where(x => x.AppointmentId == claimDetails.AppointmentId).FirstOrDefaultAsync();



                var diagnoses = await _context.Set<ProgressNoteDiagnosis>()
                    .Join(_context.Set<Assessment>(),
                    diagnosis => diagnosis.AssessmentId,
                    assessment => assessment.AssessmentId,
                    (diagnosis, assessment) => new { Diagnosis = diagnosis, Assessment = assessment })
                    .Where(joined => joined.Assessment.ClientId == appoint.ClientId)
                    .Select(joined => joined.Diagnosis)
                    .ToListAsync();
                var serviceLinesForClaim = _context.Set<ClaimServiceLine>()
                   .FirstOrDefault(x => x.ClaimId == claimDetails.ClaimId && x.IsPrimary == true);

                //var res = await _baseRepository.GetMultipleQueryAsync(DatabaseName.CatalystBehvOrganization,
                //     SQLObjects.usp_clmDeleteClaimServiceLinesByClaimId, dynamicParameters, commandType: CommandType.StoredProcedure);

                using var connect = _dapperContext.CreateOrganizationConnection();
                var dbParam = new
                {
                    ClaimId = claimDetails.ClaimId,
                    InsuranceCompanyId = claimDetails.InsuranceCompanyId,
                    TaxId = claimDetails.TaxId,
                    StreetAddress = claimDetails.ProviderAddress,
                    City = claimDetails.ProviderCity,
                    ZipCode = claimDetails.ProviderZiCode,
                    NPI = claimDetails.NPI,
                    PatientInsuranceId = claimDetails.PatientInsuranceId,
                    PatientName = patientname,
                    IsChangeName = claimDetails.IsChangeName,
                    DOS = claimDetails.DOS,
                    DOB = dob,

                };
                var res = await connect.QueryMultipleAsync(
                           "usp_clmDeleteClaimServiceLinesByClaimId",
                           dbParam,
                           commandType: CommandType.StoredProcedure);

                var response = await _context.Set<MasterPlaceOfService>().Select(data => new GetPlaceOfService()
                {
                    PlaceOfServiceId = data.PlaceOfServiceId,
                    PlaceOfServiceName = data.PlaceCode,
                }).ToListAsync();
                var appointmentType = await _context.Set<AppointmentTypeInfo>().Where(x => x.AppointmentId == claimDetails.AppointmentId && x.IsDeleted == false && x.IsActive == true).ToListAsync();
                if (appointmentType != null)
                {

                    foreach (var items in appointmentType)
                    {
                        var proc1 = await _context.Set<Procedure>().Where(x => x.ProcedureAppointmentId == items.AppointmentTypeId).FirstOrDefaultAsync();
                        int placeOfService = 0;
                        int.TryParse(response.Where(x => x.PlaceOfServiceId == proc1.PlaceOfServiceId).Select(s => s.PlaceOfServiceName).FirstOrDefault().Substring(0, 2), out placeOfService);

                        ClaimServiceLine claimServiceLine = new ClaimServiceLine
                        {
                            ClaimId = claimDetails.ClaimId,
                            ServiceCode = proc1.CPTCode,
                            Modifier1 = items.ModifierId,
                            Rate = (decimal)items.Fees,
                            Quantity = int.Parse(proc1.ServiceUnit),
                            TotalAmount = (decimal)(int.Parse(proc1.ServiceUnit) * items.Fees),
                            IsBillable = proc1.BillInsurance,
                            IsPatientResponsible = proc1.PatientReminder,
                            OfficeAddressID = null,
                            CustomAddressID = null,
                            ClinicianId = (int)appoint.OrgMemberId,
                            PlaceOfService = response.Where(x => x.PlaceOfServiceId == proc1.PlaceOfServiceId).Select(s => s.PlaceOfServiceName).FirstOrDefault(),
                            RenderingProviderId = (int)appoint.OrgMemberId,
                            AppointmentTypeId = proc1.ProcedureAppointmentId,
                            IsPrimary = false,
                            DiagnosisCodePointer1 = claimDetails.DiagnosisCodePointer1,
                            DiagnosisCodePointer2 = claimDetails.DiagnosisCodePointer2,
                            DiagnosisCodePointer3 = claimDetails.DiagnosisCodePointer3,
                            DiagnosisCodePointer4 = claimDetails.DiagnosisCodePointer4,
                            IsActive = true,
                            IsDeleted = false
                        };


                        claims.Add(claimServiceLine);
                    }


                    foreach (var serviceLines in claimDetails.ClaimServiceLines)
                    {
                        // var serviceLineRecord = serviceLinesForClaim.FirstOrDefault(x => x.ClaimServiceLineId == serviceLines.ClaimServiceLineId);

                        if (serviceLines.IsPrimary == true)
                        {

                            ClaimServiceLine serviceLineRecord = new ClaimServiceLine();
                            serviceLineRecord.ClaimId = serviceLines.ClaimId;
                            serviceLineRecord.ServiceCode = serviceLines.ServiceCode;
                            serviceLineRecord.Modifier1 = serviceLines.Modifier1;
                            serviceLineRecord.Rate = serviceLines.Rate;
                            serviceLineRecord.Quantity = serviceLines.Unit;
                            serviceLineRecord.TotalAmount = (decimal)((serviceLines.Unit) * serviceLineRecord.Rate);
                            serviceLineRecord.IsBillable = serviceLinesForClaim.IsBillable;
                            serviceLineRecord.IsPatientResponsible = serviceLinesForClaim.IsPatientResponsible;
                            serviceLineRecord.OfficeAddressID = serviceLinesForClaim.OfficeAddressID;
                            serviceLineRecord.CustomAddressID = serviceLinesForClaim.CustomAddressID;
                            serviceLineRecord.DiagnosisCodePointer1 = claimDetails.DiagnosisCodePointer1;
                            serviceLineRecord.DiagnosisCodePointer2 = claimDetails.DiagnosisCodePointer2;
                            serviceLineRecord.DiagnosisCodePointer3 = claimDetails.DiagnosisCodePointer3;
                            serviceLineRecord.DiagnosisCodePointer4 = claimDetails.DiagnosisCodePointer4;
                            serviceLineRecord.ClinicianId = (int)serviceLinesForClaim.ClinicianId;
                            serviceLineRecord.RenderingProviderId = serviceLinesForClaim.RenderingProviderId;
                            serviceLineRecord.IsPrimary = serviceLines.IsPrimary;
                            serviceLineRecord.AppointmentTypeId = serviceLines.AppointmentTypeId;
                            serviceLineRecord.ClaimId = claimDetails.ClaimId;
                            serviceLineRecord.PlaceOfService = serviceLines.PlaceOfService;
                            serviceLineRecord.IsActive = true;
                            serviceLineRecord.IsDeleted = false;

                            appoint.AppointmentTypeId = serviceLines.AppointmentTypeId;
                            appoint.ModifierId = serviceLines.Modifier1;
                            appoint.Fees = serviceLines.Rate;
                            _context.Set<ClientAppointments>().Update(appoint);
                            claims.Add(serviceLineRecord);
                        }

                        // await _context.SaveChangesAsync();


                    }

                    await _context.Set<ClaimServiceLine>().AddRangeAsync(claims);
                    await _context.SaveChangesAsync();


                    result.IsSuccess = true;
                    result.Message = "Claim details updated successfully.";
                }
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.Message = $"Error: {ex.Message}";
            }

            return result;
        }

        public async Task<AppResponse<ERADetailPdfModel>> GetEraDetailPdf(int eraid)
        {
            try
            {
                var requestBody = new FormUrlEncodedContent(new[]
                {

                new KeyValuePair<string, string>("AccountKey", _claimMDOptions.AccountKey),

                new KeyValuePair<string, string>("eraid",  eraid.ToString())
                });

                using var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Add("Accept", "application/json");

                var response = await client.PostAsync("https://www.claim.md/services/erapdf/", requestBody);



                if (response.IsSuccessStatusCode)
                {

                    var responseData = await response.Content.ReadAsStringAsync();
                    ERADetailPdfModel rootObject = JsonConvert.DeserializeObject<ERADetailPdfModel>(responseData);

                    ERADetailPdfModel EResponse = rootObject;

                    Console.WriteLine("File downloaded successfully.");

                    return new AppResponse<ERADetailPdfModel> { Data = EResponse, Message = $"successfully Return: {response.StatusCode}", IsSuccess = true, StatusCode = (int)response.StatusCode };
                }
                else
                {
                    return new AppResponse<ERADetailPdfModel> { Message = $"API request failed with status code: {response.StatusCode}", IsSuccess = false, StatusCode = (int)response.StatusCode };
                }
            }
            catch (Exception ex)
            {
                return new AppResponse<ERADetailPdfModel> { Message = $"Error occurred: {ex.Message}", IsSuccess = false, StatusCode = 500 };
            }
        }

        public async Task<PagedResultDto<ERAResponseData>> GetClaimERAResponse(PageFilterDto pageFilter)
        {
            var searchText = (pageFilter.SearchText ?? string.Empty).Trim();
            var isSkipFilter = string.IsNullOrEmpty(searchText);

            var list = (from era in _context.Set<ERAResponse>()
                        join subClaim in _context.Set<SubmittedClaims>()
                        on Convert.ToInt32(era.pcn) equals subClaim.SubmittedClaimId // Adjust this join condition as per your schema
                        join claim in _context.Set<Domain.Entities.Claim.Claims>()
                        on subClaim.ClaimId equals claim.ClaimId
                        where claim.OrganizationId == _currentUserService.OrganizationId
                        && (isSkipFilter
                            || era.payer_name.Contains(searchText)
                            || era.check_number.Contains(searchText))
                        orderby era.eraid // Default sorting by eraid
                        select new ERAResponseData
                        {
                            ClaimId = claim.ClaimId,
                            ERAResponseId = era.ERAResponseId,
                            last_eraid = era.last_eraid,
                            check_number = era.check_number,
                            payer_companyid = era.payer_companyid,
                            paid_amount = era.paid_amount,
                            payment_format = era.payment_format,
                            payerid = era.payerid,
                            prov_name = era.prov_name,
                            eraid = era.eraid,
                            prov_account = era.prov_account,
                            payment_method = era.payment_method,
                            paid_date = era.paid_date,
                            payer_name = era.payer_name,
                            pcn = era.pcn,
                            claim_received_date = era.claim_received_date,
                            total_paid = era.total_paid,
                            TotalCharge = era.TotalCharge,
                        }).ToList();

            list = list
                .OrderByDescending(x => x.ClaimId)
                .ToList();

            var result = list
                .Skip((pageFilter.PageNumber - 1) * pageFilter.PageSize)
                .Take(pageFilter.PageSize)
                .ToList();

            var pagedResultDto = new PagedResultDto<ERAResponseData>
            {
                Records = result,
                PageNumber = pageFilter.PageNumber,
                PageSize = pageFilter.PageSize,
                TotalRecords = list.Count,
            };

            return await Task.FromResult(pagedResultDto);
        }

        public async Task<AppResponse<GetAcknowledgedClaimVM>> GetAcknowledgedClaims(GetAcknowledgedClaimsDto req)
        {
            AppResponse<GetAcknowledgedClaimVM> result = new AppResponse<GetAcknowledgedClaimVM>();

            try
            {

                var query = _context.Set<ClaimResponse>().Where(x => !x.IsDeleted);


                if (!string.IsNullOrEmpty(req.SearchText))
                {
                    query = query.Where(x => x.ins_number.Contains(req.SearchText));
                }


                int totalCount = await query.CountAsync();


                int skip = (req.PageIndex - 1) * req.PageSize;
                var claimResponses = await query
                    .OrderByDescending(x => x.claimmd_id)
                    .Skip(skip)
                    .Take(req.PageSize)
                    .ToListAsync();

                var acknowledgedClaims = claimResponses.Select(response => new GetAcknowledgedClaimVM
                {

                }).ToList();

            }
            catch (Exception ex)
            {

                result.Message = "Internal Server Error";
                result.Data = null;
            }

            return result;
        }

        public async Task<AppResponse<string>> DeleteClaim(int claimId)
        {
            try
            {
                var claim = await _context.Set<Domain.Entities.Claim.Claims>().Where(x => x.ClaimId == claimId && x.IsDeleted == false && x.IsActive).FirstOrDefaultAsync();
                if (claim != null)
                {
                    claim.IsDeleted = true;
                    claim.IsActive = false;

                    _context.Set<Domain.Entities.Claim.Claims>().Remove(claim);
                    await _context.SaveChangesAsync();

                    return new AppResponse<string> { Data = null, Message = "Claim Deleted Successfully!", StatusCode = 200 };
                }
                else
                {
                    return new AppResponse<string> { Data = null, Message = "Internal Server Error", StatusCode = 500 };
                }

            }
            catch (Exception ex)
            {
                return new AppResponse<string> { Data = null, Message = "Internal Server Error", StatusCode = 500 };
            }

        }

        public async Task<AppResponse<string>> DownloadXmlFile(ClaimUploadModel request)
        {
            var response = new AppResponse<string>();

            try
            {

                Domain.Entities.Claim.Claims check = await _context.Set<Domain.Entities.Claim.Claims>().Where(x => x.ClaimId == request.ClaimId && !x.IsDeleted && x.IsActive).FirstOrDefaultAsync();
                if (check.Filename != null)
                {



                    var serviceLines = await _context.Set<ClaimServiceLine>().Where(x => x.ClaimId == request.ClaimId).ToListAsync();

                    string resultString = string.Empty;

                    var claimModel = new ClaimModel_MD();

                    claimModel.fileid = DateTime.Now.ToString("yyyyMMddmmss") + "0" + request.AppointmentId.ToString();

                    //GET Patients details
                    //DynamicParameters dynamicParameters = new DynamicParameters();
                    //dynamicParameters.Add("@PatientId", request.PatientId.ToString());
                    //dynamicParameters.Add("@AppointmentId", request.AppointmentId);
                    //dynamicParameters.Add("@ClaimId", request.ClaimId);
                    //dynamicParameters.Add("@InsuranceTypeId", 1);

                    //var claim = await _baseRepository.GetFirstOrDefaultAsync<ClaimVM>(DatabaseName.CatalystBehvOrganization,
                    //    SQLObjects.usp_clmGetClaimDetailsByPatientId, dynamicParameters, commandType: CommandType.StoredProcedure);

                    using var connect = _dapperContext.CreateOrganizationConnection();
                    var dbParam = new
                    {
                        PatientId = request.PatientId,
                        AppointmentId = request.AppointmentId,
                        ClaimId = request.ClaimId,
                        InsuranceTypeId = 1,

                    };
                    var claim = await connect.QueryFirstOrDefaultAsync<ClaimVM>(
                               "usp_clmGetClaimDetailsByPatientId",
                               dbParam,
                               commandType: CommandType.StoredProcedure);

                    //Updating test data
                    claim.pat_dob = Convert.ToDateTime(claim.pat_dob).ToString("MM-dd-yyyy");
                    //  claim.bill_npi = claim.prov_npi;
                    claim.bill_id = claimModel.fileid;
                    //claim.pat_sex = claim.pat_sex == "2" ? "F" : claim.pat_sex == "1" ? "M": "U";
                    claim.pat_sex = (claim.pat_sex == "2") ? "F" : (claim.pat_sex == "1") ? "M" : "U";
                    //claim.bill_name = claim.prov_name_f + " " + claim.prov_name_m + " " + claim.prov_name_l;

                    if (serviceLines.Count > 0)
                    {
                        claim.diag_1 = serviceLines[0].DiagnosisCodePointer1 ?? "";
                        claim.diag_2 = serviceLines[0].DiagnosisCodePointer2 ?? "";
                        claim.diag_3 = serviceLines[0].DiagnosisCodePointer3 ?? "";
                        claim.diag_4 = serviceLines[0].DiagnosisCodePointer4 ?? "";
                    }

                    switch (claim.relation)
                    {
                        case 7:
                            claim.pat_rel = "18";
                            break;
                        case 1:
                            claim.pat_rel = "19";
                            break;
                        case 4:
                            claim.pat_rel = "01";
                            break;

                    }
                    DateTime dob = DateTime.Parse(claim.ins_dob);

                    // Format the DateTime into a string with "MM-dd-yyyy" format
                    string formattedDate = dob.ToString("MM-dd-yyyy");

                    // Assign the formatted string back to claim.ins_dob if needed
                    claim.ins_dob = formattedDate;

                    //claim.bill_taxid = "873472020";
                    claim.bill_taxid_type = "E";
                    claim.accept_assign = "Y";
                    claim.amount_paid = "0.00";
                    claim.auto_accident = "N";
                    claim.pcn = request.ClaimId.ToString();//submittedClaimIds.FirstOrDefault(x => x.ClaimId == request.ClaimId).SubmittedClaimId.ToString();
                    claim.ins_number = claim.ins_number;
                    claim.ins_dob = claim.ins_dob;
                    claim.ins_sex = claim.ins_sex == "2" ? "F" : claim.ins_sex == "1" ? "M" : "U";
                    claim.remote_claimid = request.ClaimId.ToString();
                    claim.remote_fileid = claimModel.fileid;
                    claim.remote_batchid = "";


                    decimal totalCharge = 0;
                    claimModel.Charge = new List<Charge>();
                    //  var serviceLines = await _context.ClaimServiceLine.Where(x => x.ClaimId == claimModelVM.ClaimId).ToListAsync();
                    foreach (var service in serviceLines)
                    {
                        string diagRef = "";

                        if (!string.IsNullOrEmpty(service.DiagnosisCodePointer1))
                        {
                            diagRef += "A";
                        }
                        if (!string.IsNullOrEmpty(service.DiagnosisCodePointer2))
                        {
                            diagRef += "B";
                        }
                        if (!string.IsNullOrEmpty(service.DiagnosisCodePointer3))
                        {
                            diagRef += "C";
                        }
                        if (!string.IsNullOrEmpty(service.DiagnosisCodePointer4))
                        {
                            diagRef += "D";
                        }

                        var charge = new Charge()
                        {
                            charge = service.TotalAmount.ToString(),
                            diag_ref = diagRef,
                            from_date = request.DOS.ToString("yyyy-MM-dd"),
                            mod1 = service.Modifier1 != null ? service.Modifier1 : "",
                            mod2 = "",
                            mod3 = "",
                            mod4 = "",
                            narrative = "",
                            ndc_code = "",
                            ndc_dosage = "",
                            ndc_measure = "",
                            place_of_service = service.PlaceOfService ?? "",
                            proc_code = service.ServiceCode,
                            remote_chgid = service.ClaimServiceLineId.ToString(),
                            units = service.Quantity.ToString()
                        };
                        claimModel.Charge.Add(charge);
                        totalCharge += service.TotalAmount;
                    }

                    claim.total_charge = totalCharge.ToString();
                    claimModel.claim = claim;


                    var claimKeys = claimModel.claim.GetType().GetProperties();
                    StringBuilder sb = new StringBuilder();

                    #region Create XML file from code

                    sb.Append("<claims fileid=\"" + claimModel.fileid + "\">");

                    sb.Append("<claim");
                    foreach (var claimKey in claimKeys)
                    {
                        sb.Append(" " + claimKey.Name + "=\"" + claimKey.GetValue(claimModel.claim, null) + "\"");
                    }
                    sb.Append(">");

                    //charges
                    foreach (var chrg in claimModel.Charge)
                    {
                        var chargeKeys = chrg.GetType().GetProperties();
                        sb.Append("<charge");
                        foreach (var chargeKey in chargeKeys)
                        {
                            sb.Append(" " + chargeKey.Name + "=\"" + chargeKey.GetValue(chrg, null) + "\"");
                        }
                        sb.Append("/>");
                    }
                    sb.Append("</claim>");


                    sb.Append("</claims>");
                    #endregion


                    #region Edit XML File code
                    //string templateFilePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\ClaimMD\claimTemplate.xml");
                    //Create an instance of the XmlTextReader
                    //XmlTextReader reader = new XmlTextReader(templateFilePath);

                    ////Read through the XML
                    //while (reader.Read())
                    //{
                    //    switch (reader.NodeType)
                    //    {
                    //        case XmlNodeType.Element: // The node is an element.
                    //            sb.Append("<" + reader.Name);

                    //            while (reader.MoveToNextAttribute()) // Read the attributes.
                    //            {
                    //                switch (reader.Name)
                    //                {
                    //                    case "fileid":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.fileid + "'");
                    //                        break;

                    //                    //charge
                    //                    case "charge":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].charge + "'");
                    //                        break;

                    //                    case "diag_ref":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].diag_ref + "'");
                    //                        break;

                    //                    case "from_date":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].from_date + "'");
                    //                        break; ;

                    //                    case "mod1":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].mod1 + "'");
                    //                        break; ;

                    //                    case "mod2":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].mod2 + "'");
                    //                        break; ;

                    //                    case "mod3":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].mod3 + "'");
                    //                        break; ;

                    //                    case "mod4":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].mod4 + "'");
                    //                        break; ;

                    //                    case "narrative":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].narrative + "'");
                    //                        break; ;

                    //                    case "ndc_code":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].ndc_code + "'");
                    //                        break; ;

                    //                    case "ndc_dosage":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].ndc_dosage + "'");
                    //                        break; ;

                    //                    case "ndc_measure":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].ndc_measure + "'");
                    //                        break;
                    //                    case "place_of_service":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].place_of_service + "'");
                    //                        break;
                    //                    case "proc_code":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].proc_code + "'");
                    //                        break;
                    //                    case "remote_chgid":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].remote_chgid + "'");
                    //                        break;
                    //                    case "units":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].units + "'");
                    //                        break;
                    //                }
                    //                foreach (var key in keys)
                    //                {
                    //                    if (key.Name == reader.Name)
                    //                    {
                    //                        sb.Append(" " + reader.Name + "='" + key.GetValue(claimModel.claim, null) + "'");
                    //                    }
                    //                }
                    //            }

                    //            #region cd
                    //            //switch(reader.Name)
                    //            //{
                    //            //    case "fileid":
                    //            //        sb.Append(" " + reader.Name + "='" + fileid + "'");
                    //            //        break;

                    //            //    case "accept_assign":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.accept_assign + "'");
                    //            //        break;

                    //            //    case "amount_paid":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.amount_paid + "'");
                    //            //        break;

                    //            //    case "auto_accident":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.auto_accident + "'");
                    //            //        break;

                    //            //    case "auto_accident_state":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.auto_accident_state + "'");
                    //            //        break;

                    //            //    case "bill_addr_1":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_addr_1 + "'");
                    //            //        break;

                    //            //    case "bill_addr_2":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_addr_2 + "'");
                    //            //        break;

                    //            //    case "bill_city":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_city + "'");
                    //            //        break;

                    //            //    case "bill_id":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_id + "'");
                    //            //        break;

                    //            //    case "bill_name":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_name + "'");
                    //            //        break;

                    //            //    case "bill_npi":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_npi + "'");
                    //            //        break;

                    //            //    case "bill_phone":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_phone + "'");
                    //            //        break;

                    //            //    case "bill_state":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_state + "'");
                    //            //        break;

                    //            //    case "bill_taxid":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_taxid + "'");
                    //            //        break;

                    //            //    case "bill_taxid_type":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_taxid_type + "'");
                    //            //        break;

                    //            //    case "bill_zip":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_zip + "'");
                    //            //        break;

                    //            //    case "diag_1":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.diag_1 + "'");
                    //            //        break; 

                    //            //    case "diag_2":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.diag_2 + "'");
                    //            //        break; 

                    //            //    case "ins_addr_1":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.ins_addr_1 + "'");
                    //            //        break; 

                    //            //    case "ins_addr_2":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.ins_addr_2 + "'");
                    //            //        break; 

                    //            //    case "ins_city":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.ins_city + "'");
                    //            //        break;

                    //            //    case "ins_country":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.ins_country + "'");
                    //            //        break;
                    //            //    case "ins_dob":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.ins_dob + "'");
                    //            //        break;
                    //            //    case "ins_employer":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.ins_employer + "'");
                    //            //        break;
                    //            //    case "ins_group":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.ins_group + "'");
                    //            //        break;
                    //            //    case "ins_name_f":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "ins_name_l":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "ins_name_m":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "ins_number":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "ins_phone":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "ins_plan":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "ins_sex":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "ins_state":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "ins_zip":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pat_addr_1":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pat_addr_2":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pat_city":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pat_country":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pat_dob":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pat_name_f":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pat_name_l":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pat_name_m":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pat_phone":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pat_rel":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pat_sex":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pat_state":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pat_zip":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pay_addr_1":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pay_addr_2":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pay_city":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "payer_name":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "payerid":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pcn":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "prov_name_f":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "prov_name_l":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "prov_npi":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "total_charge":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;

                    //            //    //charge
                    //            //    case "charge":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;

                    //            //    case "diag_ref":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;

                    //            //    case "from_date":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break; ;

                    //            //    case "mod1":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break; ;

                    //            //    case "mod2":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break; ;

                    //            //    case "mod3":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break; ;

                    //            //    case "mod4":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break; ;

                    //            //    case "narrative":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break; ;

                    //            //    case "ndc_code":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break; ;

                    //            //    case "ndc_dosage":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break; ;

                    //            //    case "ndc_measure":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "place_of_service":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "proc_code":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "remote_chgid":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "units":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //}
                    //            #endregion

                    //            if (reader.Name != "units")
                    //                sb.Append(">");
                    //            else
                    //                sb.Append("/>");
                    //            break;
                    //        case XmlNodeType.Text: //Display the text in each element.
                    //            sb.Append(claimModel.claim);
                    //            break;
                    //        case XmlNodeType.EndElement: //Display the end of the element.
                    //            sb.Append("</" + reader.Name);
                    //            sb.Append(">");
                    //            break;
                    //    }
                    //}
                    #endregion

                    string fileName = check.Filename;
                    string latestFilePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\ClaimMD\XmlFiles\" + fileName);
                    using (StreamWriter sw = new StreamWriter(latestFilePath, false, Encoding.ASCII))
                    {
                        // Write out the content
                        sw.Write(sb.ToString());
                        sw.Close();
                    }



                    byte[] file_bytes = System.IO.File.ReadAllBytes(latestFilePath);
                    string xmlContent = Encoding.UTF8.GetString(file_bytes);
                    response.Data = xmlContent;
                    response.Message = "File downloaded successfully.";
                    response.StatusCode = 200;




                }
                else
                {
                    var serviceLines = await _context.Set<ClaimServiceLine>().Where(x => x.ClaimId == request.ClaimId).ToListAsync();

                    string resultString = string.Empty;

                    var claimModel = new ClaimModel_MD();

                    claimModel.fileid = DateTime.Now.ToString("yyyyMMddmmss") + "0" + request.AppointmentId.ToString();

                    //GET Patients details

                    using var connect = _dapperContext.CreateOrganizationConnection();
                    var dbParam = new
                    {
                        PatientId = request.PatientId,
                        AppointmentId = request.AppointmentId,
                        ClaimId = request.ClaimId,
                        InsuranceTypeId = 1,

                    };
                    var claim = await connect.QueryFirstOrDefaultAsync<ClaimVM>(
                               "usp_clmGetClaimDetailsByPatientId",
                               dbParam,
                               commandType: CommandType.StoredProcedure);

                    claim.pat_dob = Convert.ToDateTime(claim.pat_dob).ToString("MM-dd-yyyy");
                    // claim.bill_npi = claim.prov_npi;
                    claim.bill_id = claimModel.fileid;
                    claim.pat_sex = claim.pat_sex == "Female" ? "F" : "M";
                    claim.bill_name = claim.prov_name_f + " " + claim.prov_name_m + " " + claim.prov_name_l;

                    if (serviceLines.Count > 0)
                    {
                        claim.diag_1 = serviceLines[0].DiagnosisCodePointer1 ?? "";
                        claim.diag_2 = serviceLines[0].DiagnosisCodePointer2 ?? "";
                        claim.diag_3 = serviceLines[0].DiagnosisCodePointer3 ?? "";
                        claim.diag_4 = serviceLines[0].DiagnosisCodePointer4 ?? "";
                    }

                    switch (claim.relation)
                    {
                        case 7:
                            claim.pat_rel = "18";
                            break;
                        case 1:
                            claim.pat_rel = "19";
                            break;
                        case 4:
                            claim.pat_rel = "01";
                            break;

                    }

                    //claim.bill_taxid = "873472020";
                    DateTime dob = DateTime.Parse(claim.ins_dob);

                    // Format the DateTime into a string with "MM-dd-yyyy" format
                    string formattedDate = dob.ToString("MM-dd-yyyy");

                    // Assign the formatted string back to claim.ins_dob if needed
                    claim.ins_dob = formattedDate;
                    claim.bill_taxid_type = "E";

                    claim.accept_assign = "Y";
                    claim.amount_paid = "0.00";
                    claim.auto_accident = "N";
                    claim.pcn = request.ClaimId.ToString();//submittedClaimIds.FirstOrDefault(x => x.ClaimId == request.ClaimId).SubmittedClaimId.ToString();
                    claim.ins_number = claim.ins_number;
                    claim.ins_dob = claim.ins_dob;
                    claim.ins_sex = claim.ins_sex == "2" ? "F" : claim.ins_sex == "1" ? "M" : "U";
                    claim.remote_claimid = request.ClaimId.ToString();
                    claim.remote_fileid = claimModel.fileid;
                    claim.remote_batchid = "";



                    decimal totalCharge = 0;
                    claimModel.Charge = new List<Charge>();
                    //  var serviceLines = await _context.ClaimServiceLine.Where(x => x.ClaimId == claimModelVM.ClaimId).ToListAsync();
                    foreach (var service in serviceLines)
                    {

                        string diagRef = "";

                        if (!string.IsNullOrEmpty(service.DiagnosisCodePointer1))
                        {
                            diagRef += "A";
                        }
                        if (!string.IsNullOrEmpty(service.DiagnosisCodePointer2))
                        {
                            diagRef += "B";
                        }
                        if (!string.IsNullOrEmpty(service.DiagnosisCodePointer3))
                        {
                            diagRef += "C";
                        }
                        if (!string.IsNullOrEmpty(service.DiagnosisCodePointer4))
                        {
                            diagRef += "D";
                        }

                        var charge = new Charge()
                        {
                            charge = service.TotalAmount.ToString(),
                            diag_ref = diagRef,
                            from_date = request.DOS.ToString("yyyy-MM-dd"),
                            mod1 = service.Modifier1 != null ? service.Modifier1 : "",
                            mod2 = "",
                            mod3 = "",
                            mod4 = "",
                            narrative = "",
                            ndc_code = "",
                            ndc_dosage = "",
                            ndc_measure = "",
                            place_of_service = service.PlaceOfService ?? "",
                            proc_code = service.ServiceCode,
                            remote_chgid = service.ClaimServiceLineId.ToString(),
                            units = service.Quantity.ToString()
                        };
                        claimModel.Charge.Add(charge);
                        totalCharge += service.TotalAmount;
                    }

                    claim.total_charge = totalCharge.ToString();
                    claimModel.claim = claim;


                    var claimKeys = claimModel.claim.GetType().GetProperties();
                    StringBuilder sb = new StringBuilder();

                    #region Create XML file from code

                    sb.Append("<claims fileid=\"" + claimModel.fileid + "\">");

                    sb.Append("<claim");
                    foreach (var claimKey in claimKeys)
                    {
                        sb.Append(" " + claimKey.Name + "=\"" + claimKey.GetValue(claimModel.claim, null) + "\"");
                    }
                    sb.Append(">");

                    //charges
                    foreach (var chrg in claimModel.Charge)
                    {
                        var chargeKeys = chrg.GetType().GetProperties();
                        sb.Append("<charge");
                        foreach (var chargeKey in chargeKeys)
                        {
                            sb.Append(" " + chargeKey.Name + "=\"" + chargeKey.GetValue(chrg, null) + "\"");
                        }
                        sb.Append("/>");
                    }
                    sb.Append("</claim>");


                    sb.Append("</claims>");
                    #endregion


                    #region Edit XML File code
                    //string templateFilePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\ClaimMD\claimTemplate.xml");
                    //Create an instance of the XmlTextReader
                    //XmlTextReader reader = new XmlTextReader(templateFilePath);

                    ////Read through the XML
                    //while (reader.Read())
                    //{
                    //    switch (reader.NodeType)
                    //    {
                    //        case XmlNodeType.Element: // The node is an element.
                    //            sb.Append("<" + reader.Name);

                    //            while (reader.MoveToNextAttribute()) // Read the attributes.
                    //            {
                    //                switch (reader.Name)
                    //                {
                    //                    case "fileid":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.fileid + "'");
                    //                        break;

                    //                    //charge
                    //                    case "charge":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].charge + "'");
                    //                        break;

                    //                    case "diag_ref":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].diag_ref + "'");
                    //                        break;

                    //                    case "from_date":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].from_date + "'");
                    //                        break; ;

                    //                    case "mod1":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].mod1 + "'");
                    //                        break; ;

                    //                    case "mod2":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].mod2 + "'");
                    //                        break; ;

                    //                    case "mod3":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].mod3 + "'");
                    //                        break; ;

                    //                    case "mod4":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].mod4 + "'");
                    //                        break; ;

                    //                    case "narrative":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].narrative + "'");
                    //                        break; ;

                    //                    case "ndc_code":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].ndc_code + "'");
                    //                        break; ;

                    //                    case "ndc_dosage":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].ndc_dosage + "'");
                    //                        break; ;

                    //                    case "ndc_measure":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].ndc_measure + "'");
                    //                        break;
                    //                    case "place_of_service":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].place_of_service + "'");
                    //                        break;
                    //                    case "proc_code":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].proc_code + "'");
                    //                        break;
                    //                    case "remote_chgid":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].remote_chgid + "'");
                    //                        break;
                    //                    case "units":
                    //                        sb.Append(" " + reader.Name + "='" + claimModel.Charge[0].units + "'");
                    //                        break;
                    //                }
                    //                foreach (var key in keys)
                    //                {
                    //                    if (key.Name == reader.Name)
                    //                    {
                    //                        sb.Append(" " + reader.Name + "='" + key.GetValue(claimModel.claim, null) + "'");
                    //                    }
                    //                }
                    //            }

                    //            #region cd
                    //            //switch(reader.Name)
                    //            //{
                    //            //    case "fileid":
                    //            //        sb.Append(" " + reader.Name + "='" + fileid + "'");
                    //            //        break;

                    //            //    case "accept_assign":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.accept_assign + "'");
                    //            //        break;

                    //            //    case "amount_paid":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.amount_paid + "'");
                    //            //        break;

                    //            //    case "auto_accident":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.auto_accident + "'");
                    //            //        break;

                    //            //    case "auto_accident_state":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.auto_accident_state + "'");
                    //            //        break;

                    //            //    case "bill_addr_1":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_addr_1 + "'");
                    //            //        break;

                    //            //    case "bill_addr_2":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_addr_2 + "'");
                    //            //        break;

                    //            //    case "bill_city":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_city + "'");
                    //            //        break;

                    //            //    case "bill_id":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_id + "'");
                    //            //        break;

                    //            //    case "bill_name":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_name + "'");
                    //            //        break;

                    //            //    case "bill_npi":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_npi + "'");
                    //            //        break;

                    //            //    case "bill_phone":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_phone + "'");
                    //            //        break;

                    //            //    case "bill_state":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_state + "'");
                    //            //        break;

                    //            //    case "bill_taxid":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_taxid + "'");
                    //            //        break;

                    //            //    case "bill_taxid_type":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_taxid_type + "'");
                    //            //        break;

                    //            //    case "bill_zip":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.bill_zip + "'");
                    //            //        break;

                    //            //    case "diag_1":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.diag_1 + "'");
                    //            //        break; 

                    //            //    case "diag_2":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.diag_2 + "'");
                    //            //        break; 

                    //            //    case "ins_addr_1":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.ins_addr_1 + "'");
                    //            //        break; 

                    //            //    case "ins_addr_2":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.ins_addr_2 + "'");
                    //            //        break; 

                    //            //    case "ins_city":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.ins_city + "'");
                    //            //        break;

                    //            //    case "ins_country":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.ins_country + "'");
                    //            //        break;
                    //            //    case "ins_dob":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.ins_dob + "'");
                    //            //        break;
                    //            //    case "ins_employer":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.ins_employer + "'");
                    //            //        break;
                    //            //    case "ins_group":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail.ins_group + "'");
                    //            //        break;
                    //            //    case "ins_name_f":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "ins_name_l":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "ins_name_m":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "ins_number":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "ins_phone":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "ins_plan":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "ins_sex":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "ins_state":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "ins_zip":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pat_addr_1":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pat_addr_2":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pat_city":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pat_country":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pat_dob":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pat_name_f":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pat_name_l":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pat_name_m":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pat_phone":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pat_rel":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pat_sex":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pat_state":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pat_zip":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pay_addr_1":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pay_addr_2":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pay_city":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "payer_name":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "payerid":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "pcn":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "prov_name_f":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "prov_name_l":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "prov_npi":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "total_charge":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;

                    //            //    //charge
                    //            //    case "charge":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;

                    //            //    case "diag_ref":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;

                    //            //    case "from_date":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break; ;

                    //            //    case "mod1":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break; ;

                    //            //    case "mod2":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break; ;

                    //            //    case "mod3":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break; ;

                    //            //    case "mod4":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break; ;

                    //            //    case "narrative":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break; ;

                    //            //    case "ndc_code":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break; ;

                    //            //    case "ndc_dosage":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break; ;

                    //            //    case "ndc_measure":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "place_of_service":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "proc_code":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "remote_chgid":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //    case "units":
                    //            //        sb.Append(" " + reader.Name + "='" + claimDetail + "'");
                    //            //        break;
                    //            //}
                    //            #endregion

                    //            if (reader.Name != "units")
                    //                sb.Append(">");
                    //            else
                    //                sb.Append("/>");
                    //            break;
                    //        case XmlNodeType.Text: //Display the text in each element.
                    //            sb.Append(claimModel.claim);
                    //            break;
                    //        case XmlNodeType.EndElement: //Display the end of the element.
                    //            sb.Append("</" + reader.Name);
                    //            sb.Append(">");
                    //            break;
                    //    }
                    //}
                    #endregion

                    string fileName = claimModel.fileid + ".xml";
                    string latestFilePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\ClaimMD\XmlFiles\" + fileName);
                    using (StreamWriter sw = new StreamWriter(latestFilePath, false, Encoding.ASCII))
                    {
                        // Write out the content
                        sw.Write(sb.ToString());
                        sw.Close();
                    }



                    byte[] file_bytes = System.IO.File.ReadAllBytes(latestFilePath);
                    string xmlContent = Encoding.UTF8.GetString(file_bytes);
                    response.Data = xmlContent;
                    response.Message = "File downloaded successfully.";
                    response.StatusCode = 200;

                    check.Filename = fileName;
                    _context.Set<Domain.Entities.Claim.Claims>().Update(check);
                    await _context.SaveChangesAsync();

                }

            }

            catch (Exception ex)
            {
                _logger.LogError("Error in DownloadclaimXmlFile", ex.Message);
                throw ex;
            }

            return response;
        }

        public async Task<AppResponse<string>> DownloadMultipleXmlFile(MultipleClaimsUploadModel request)
        {
            var response = new AppResponse<string>();

            try
            {
                //DynamicParameters dynamicParameters = new DynamicParameters();
                //dynamicParameters.Add("@ClaimIds", request.ClaimIds);
                List<MultipleClaimModel_MD> claimsModel = new List<MultipleClaimModel_MD>();

                //var claim = await _baseRepository.GetListAsync<MultipleClaimVM>(DatabaseName.CatalystBehvOrganization,
                //    SQLObjects.usp_clmGetClaimDetailsByClaimIds, dynamicParameters, commandType: CommandType.StoredProcedure);

                using var connect = _dapperContext.CreateOrganizationConnection();
                var dbParam = new
                {
                    ClaimId = request.ClaimIds,

                };
                var claim = await connect.QueryAsync<MultipleClaimVM>(
                           "usp_clmGetClaimDetailsByClaimIds",
                           dbParam,
                           commandType: CommandType.StoredProcedure);

                var claimIdsList = new List<int>();
                string fileid = Guid.NewGuid().ToString();
                claimIdsList = request.ClaimIds.Split(',').Select(Int32.Parse).ToList();

                AppResponse<App.Core.Models.Claims.Claim> responseData = new AppResponse<App.Core.Models.Claims.Claim>();

                List<ClaimServiceLine> claimServiceLines = new List<ClaimServiceLine>();

                foreach (var item in claimIdsList)
                {
                    claimServiceLines.AddRange(await _context.Set<ClaimServiceLine>().Where(x => x.ClaimId == item).ToListAsync());
                }

                string resultString = string.Empty;

                List<MultipleCharge> claimCharges = new List<MultipleCharge>();
                decimal totalCharge = 0;
                //  var serviceLines = await _context.ClaimServiceLine.Where(x => x.ClaimId == claimModelVM.ClaimId).ToListAsync();
                foreach (var service in claimServiceLines)
                {
                    string diagRef = "";

                    if (!string.IsNullOrEmpty(service.DiagnosisCodePointer1))
                    {
                        diagRef += "A";
                    }
                    if (!string.IsNullOrEmpty(service.DiagnosisCodePointer2))
                    {
                        diagRef += "B";
                    }
                    if (!string.IsNullOrEmpty(service.DiagnosisCodePointer3))
                    {
                        diagRef += "C";
                    }
                    if (!string.IsNullOrEmpty(service.DiagnosisCodePointer4))
                    {
                        diagRef += "D";
                    }

                    claimCharges.Add(
                     new MultipleCharge()
                     {
                         charge = service.TotalAmount.ToString(),
                         diag_ref = diagRef,
                         from_date = _context.Set<Domain.Entities.Claim.Claims>().Where(x => x.ClaimId == service.ClaimId).Select(y => y.DOS.ToString("yyyy-MM-dd")).FirstOrDefault(),
                         mod1 = service.Modifier1 != null ? service.Modifier1 : "",
                         mod2 = "",
                         mod3 = "",
                         mod4 = "",
                         narrative = "",
                         ndc_code = "",
                         ndc_dosage = "",
                         ndc_measure = "",
                         place_of_service = service.PlaceOfService ?? "",
                         proc_code = service.ServiceCode,
                         remote_chgid = service.ClaimServiceLineId.ToString(),
                         units = service.Quantity.ToString(),
                         CliamId = service.ClaimId,
                     });

                    totalCharge += service.TotalAmount;
                }


                foreach (var item in claim)
                {
                    switch (item.relation)
                    {
                        case 7:
                            item.pat_rel = "18";
                            break;
                        case 1:
                            item.pat_rel = "19";
                            break;
                        case 4:
                            item.pat_rel = "01";
                            break;

                    }
                    claimsModel.Add(new MultipleClaimModel_MD()
                    {

                        claim = new ClaimVM()
                        {
                            relation = item.relation,
                            pat_name_f = item.pat_name_f,
                            pat_name_l = item.pat_name_l,
                            pat_addr_1 = item.pat_addr_1,
                            pat_city = item.pat_city,
                            pat_state = item.pat_state,
                            pat_dob = Convert.ToDateTime(item.pat_dob).ToString("MM-dd-yyyy"),
                            pat_zip = item.pat_zip,
                            prov_name_f = item.prov_name_f,
                            prov_npi = item.prov_npi,
                            prov_name_l = item.prov_name_l,
                            bill_npi = item.bill_npi,
                            bill_city = item.bill_city,
                            bill_addr_1 = item.bill_addr_1,
                            bill_id = fileid,
                            bill_zip = item.bill_zip,
                            pat_sex = item.pat_sex == "2" ? "F" : item.pat_sex == "1" ? "M" : "U",
                            bill_name = item.bill_name,
                            diag_1 = claimServiceLines.Where(x => x.ClaimId == item.CliamId).Select(y => y.DiagnosisCodePointer1).FirstOrDefault() != null ? claimServiceLines.Where(x => x.ClaimId == item.CliamId).Select(y => y.DiagnosisCodePointer1).FirstOrDefault() : "",
                            diag_2 = claimServiceLines.Where(x => x.ClaimId == item.CliamId).Select(y => y.DiagnosisCodePointer2).FirstOrDefault() != null ? claimServiceLines.Where(x => x.ClaimId == item.CliamId).Select(y => y.DiagnosisCodePointer2).FirstOrDefault() : "",
                            diag_3 = claimServiceLines.Where(x => x.ClaimId == item.CliamId).Select(y => y.DiagnosisCodePointer3).FirstOrDefault() != null ? claimServiceLines.Where(x => x.ClaimId == item.CliamId).Select(y => y.DiagnosisCodePointer3).FirstOrDefault() : "",
                            diag_4 = claimServiceLines.Where(x => x.ClaimId == item.CliamId).Select(y => y.DiagnosisCodePointer4).FirstOrDefault() != null ? claimServiceLines.Where(x => x.ClaimId == item.CliamId).Select(y => y.DiagnosisCodePointer4).FirstOrDefault() : "",
                            pat_rel = item.pat_rel,
                            bill_taxid = item.bill_taxid,
                            ins_plan = item.ins_plan,
                            ins_name_l = item.ins_name_l,
                            ins_name_f = item.ins_name_f,
                            ins_group = item.ins_group,
                            ins_city = item.ins_city,
                            ins_addr_2 = item.ins_addr_2,
                            ins_zip = item.ins_zip,
                            ins_addr_1 = item.ins_addr_1,
                            ins_number = item.ins_number,
                            ins_dob = Convert.ToDateTime(item.ins_dob).ToString("MM-dd-yyyy"),
                            ins_sex = item.ins_sex == "2" ? "F" : item.ins_sex == "1" ? "M" : "U",
                            ins_state = item.ins_state,
                            bill_taxid_type = "E",
                            bill_state = item.bill_state,
                            payerid = item.payerid,
                            payer_name = item.payer_name,
                            accept_assign = "Y",
                            amount_paid = "0.00",
                            auto_accident = "N",
                            pcn = item.CliamId.ToString(),
                            remote_batchid = Guid.NewGuid().ToString(),
                            remote_claimid = item.CliamId.ToString(),
                            remote_fileid = fileid,
                            total_charge = claimServiceLines.Where(x => x.ClaimId == item.CliamId).Sum(y => y.TotalAmount).ToString()
                        },

                        Charge = (claimCharges.Where(x => x.CliamId == item.CliamId).ToList())
                    });
                }

                //add code

                //Updating test data

                StringBuilder sb = new StringBuilder();

                #region Create XML file from code


                sb.Append("<claims fileid=\"" + fileid + "\">");
                foreach (var item in claimsModel)
                {

                    var claimKeys = item.claim.GetType().GetProperties();

                    sb.Append("<claim");
                    foreach (var claimKey in claimKeys)
                    {
                        sb.Append(" " + claimKey.Name + "=\"" + claimKey.GetValue(item.claim, null) + "\"");
                    }
                    sb.Append(">");

                    //charges
                    foreach (var chrg in item.Charge)
                    {
                        var chargeKeys = chrg.GetType().GetProperties();
                        sb.Append("<charge");
                        foreach (var chargeKey in chargeKeys)
                        {
                            sb.Append(" " + chargeKey.Name + "=\"" + chargeKey.GetValue(chrg, null) + "\"");
                        }
                        sb.Append("/>");
                    }
                    sb.Append("</claim>");
                }

                sb.Append("</claims>");

                #endregion

                string fileName = fileid + ".xml";
                string latestFilePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\ClaimMD\XmlFiles\" + fileName);
                //StreamWriter sw = new StreamWriter(latestFilePath, true, Encoding.ASCII);
                var viewFile = sb.ToString();
                //Write out the numbers 1 to 10 on the same line.
                using (StreamWriter sw = new StreamWriter(latestFilePath, false, Encoding.ASCII))
                {
                    // Write out the content
                    sw.Write(sb.ToString());
                    sw.Close();
                }



                byte[] file_bytes = System.IO.File.ReadAllBytes(latestFilePath);


                string xmlContent = Encoding.UTF8.GetString(file_bytes);
                response.Data = xmlContent;
                response.Message = "File downloaded successfully.";
                response.StatusCode = 200;


            }

            catch (Exception ex)
            {
                _logger.LogError("Error in DownloadMultipleclaimXmlFile", ex.Message);
                throw ex;
            }

            return response;
        }

        public async Task<AppResponse<ERAResponseModel>> ERAResponseList()
        {
            try
            {
                var clinicNote = await _context.Set<ERAResponse>().Where(x => x.IsActive == true && x.IsDeleted == false).FirstOrDefaultAsync();
                int lasteraid = 0;
                if (clinicNote != null)
                {
                    if (clinicNote.last_eraid != null)
                    {
                        lasteraid = (int)clinicNote.last_eraid;
                    }
                }
                var requestBody = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("AccountKey", _claimMDOptions.AccountKey),
                    new KeyValuePair<string, string>("ERAID", lasteraid.ToString()),
                    //new KeyValuePair<string, string>("NewOnly", "1")
                });

                using var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Add("Accept", "application/json");

                var response = await client.PostAsync("https://www.claim.md/services/eralist/0/", requestBody);



                if (response.IsSuccessStatusCode)
                {

                    var responseData = await response.Content.ReadAsStringAsync();
                    ERAResponseModel rootObject = JsonConvert.DeserializeObject<ERAResponseModel>(responseData);

                    ERAResponseModel ERAResponse = rootObject;

                    foreach (var item in ERAResponse.era)
                    {
                        var resBody = new FormUrlEncodedContent(new[]
                        {
                            new KeyValuePair<string, string>("AccountKey", _claimMDOptions.AccountKey),
                            new KeyValuePair<string, string>("eraid", item.eraid )
                        });


                        using var eraClient = _httpClientFactory.CreateClient();
                        eraClient.DefaultRequestHeaders.Add("Accept", "application/json");

                        var res = await eraClient.PostAsync("https://www.claim.md/services/eradata/", resBody);
                        PaymentDetailsModel EraData = new PaymentDetailsModel();
                        if (res.IsSuccessStatusCode)
                        {
                            var resData = await res.Content.ReadAsStringAsync();
                            PaymentDetailsModel Object = JsonConvert.DeserializeObject<PaymentDetailsModel>(resData);

                            EraData = Object;

                        }
                        EraData.last_eraid = ERAResponse.last_eraid;

                        bool result = await Eradata(EraData);


                    }
                    return new AppResponse<ERAResponseModel> { Data = ERAResponse, IsSuccess = true };


                }
                else
                {
                    return new AppResponse<ERAResponseModel> { Message = $"API request failed with status code: {response.StatusCode}", IsSuccess = false, StatusCode = (int)response.StatusCode };
                }
            }
            catch (Exception ex)
            {
                return new AppResponse<ERAResponseModel> { Message = $"Error occurred: {ex.Message}", IsSuccess = false, StatusCode = 500 };
            }


        }

        public async Task<bool> Eradata(PaymentDetailsModel Eradata)
        {
            try
            {
                //DynamicParameters dynamicParameters = new DynamicParameters();
                //dynamicParameters.Add("@jsonData", JsonConvert.SerializeObject(Eradata));
                var data1 = JsonConvert.SerializeObject(Eradata).ToString();

                //var data = await _baseRepository.GetFirstOrDefaultAsync<ClaimVM>(DatabaseName.TriSpireBehvOrganization,
                //    SQLObjects.CLM_InsertERADetails, dynamicParameters, commandType: CommandType.StoredProcedure);

                using var connect = _dapperContext.CreateOrganizationConnection();
                var dbParam = new
                {
                    jsonData = JsonConvert.SerializeObject(Eradata)

                };
                var data = await connect.QueryFirstOrDefaultAsync<ClaimVM>(
                           "usp_clmInsertERADetails",
                           dbParam,
                           commandType: CommandType.StoredProcedure);

                var clinicNote = await _context.Set<ERAResponse>().Where(x => x.eraid == Convert.ToInt32(Eradata.eraid)).FirstOrDefaultAsync();
                if (clinicNote == null)
                {
                    ERAResponse res = new ERAResponse(); //clinicNotes.Adapt<ClinicNotes>();
                    res.CreatedOn = DateTime.Now;
                    res.last_eraid = Convert.ToInt32(Eradata.last_eraid);
                    res.check_number = Eradata.check_number;
                    res.payer_companyid = Eradata.payer_companyid;
                    res.paid_amount = Eradata.paid_amount;
                    res.payment_format = Eradata.payment_format;
                    res.payerid = Eradata.payerid;
                    res.prov_name = Eradata.prov_name;
                    res.eraid = Convert.ToInt32(Eradata.eraid);
                    res.prov_account = Eradata.prov_account;
                    res.payment_method = Eradata.payment_method;
                    res.paid_date = Eradata.paid_date;
                    res.payer_name = Eradata.payer_name;
                    foreach (var item in Eradata.claim)
                    {
                        res.pcn = item.pcn;
                        res.claim_received_date = item.from_dos;
                        res.total_paid = item.total_paid;
                        res.TotalCharge = item.total_charge;

                        //foreach (var data in item.charge)
                        //{
                        //    res.chgid = data.chgid;                            
                        //    res.paid = data.paid;
                        //    res.from_dos = data.from_dos;
                        //}
                    }

                    _context.Set<ERAResponse>().Add(res);
                    await _context.SaveChangesAsync();
                    //return ResponseHelper.ServiceResponse(res, true, "Clinic note added", 200);
                    return true;
                }
                else
                {
                    ERAResponse res = await _context.Set<ERAResponse>().FindAsync(Eradata.eraid);

                    //ERAResponse res = new ERAResponse(); 
                    res.CreatedOn = DateTime.Now;
                    res.last_eraid = Convert.ToInt32(Eradata.last_eraid);
                    res.check_number = Eradata.check_number;
                    res.payer_companyid = Eradata.payer_companyid;
                    res.paid_amount = Eradata.paid_amount;
                    res.payment_format = Eradata.payment_format;
                    res.payerid = Eradata.payerid;
                    res.prov_name = Eradata.prov_name;
                    res.eraid = Convert.ToInt32(Eradata.eraid);
                    res.prov_account = Eradata.prov_account;
                    res.payment_method = Eradata.payment_method;
                    res.paid_date = Eradata.paid_date;
                    res.payer_name = Eradata.payer_name;
                    foreach (var item in Eradata.claim)
                    {

                        var claim = await _context.Set<Domain.Entities.Claim.Claims>().Where(x => x.ClaimId == Convert.ToInt32(item.pcn)).FirstOrDefaultAsync();

                        if (claim != null)
                        {
                            if (item.total_charge == item.total_paid)
                            {
                                claim.ClaimPaymentStatus = 1;
                                claim.ClaimSettledDate = Convert.ToDateTime(Eradata.paid_date);
                                _context.Set<Domain.Entities.Claim.Claims>().Update(claim);
                            }
                        }
                        res.pcn = item.pcn;
                        res.claim_received_date = item.from_dos;
                        res.total_paid = item.total_paid;
                        res.TotalCharge = item.total_charge;
                    }

                    _context.Set<ERAResponse>().Add(res);
                    await _context.SaveChangesAsync();
                    //return ResponseHelper.ServiceResponse(res, true, "Clinic note added", 200);
                    return true;


                }
            }
            catch (Exception ex)
            {

                return false;
            }

        }

        public async Task<MemoryStream> GeneratePaperClaim(PaperClaimRequestDto model)
        {
            int x = 0;
            int y = 0;

            var templatePath = Path.Combine(_webRootPathProvider.GetWebRootPath(), "ClaimMD", "SEFFiles", "HCFA_1500.pdf");

            MemoryStream tempStream = null;
            PdfDocument pdfDoc = PdfReader.Open(templatePath, PdfDocumentOpenMode.Import);

            var OrgID = _currentUserService.OrganizationId;
            var serviceLines = await _context.Set<ClaimServiceLine>()
                .Where(x => x.ClaimId == model.ClaimId)
                .ToListAsync();

            string resultString = string.Empty;

            var claimModel = new ClaimModel_MD();

            claimModel.fileid = DateTime.Now.ToString("yyyyMMddmmss") + "0" + model.AppointmentId.ToString();

            //GET Patients details
            var dbParams = new
            {
                PatientId = model.PatientId,
                AppointmentId = model.AppointmentId,
                ClaimId = model.ClaimId,
                InsuranceTypeId = 1,
            };

            using var connection = _dapperContext.CreateOrganizationConnection();

            var claim = await connection.QueryFirstOrDefaultAsync<ClaimVM>
            (
                DapperConstants.usp_clmGetClaimDetailsByPatientId,
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            MakeEmptyStringIfNullProperties(claim);

            //Updating test data
            claim.pat_dob = Convert.ToDateTime(claim.pat_dob).ToString("yyyy-MM-dd");
            //claim.bill_npi = claim.prov_npi;
            claim.bill_id = claimModel.fileid;
            claim.pat_sex = claim.pat_sex == "2" ? "F" : claim.pat_sex == "1" ? "M" : "U";
            // claim.bill_name = claim.prov_name_f + " " + claim.prov_name_m + " " + claim.prov_name_l;

            if (serviceLines.Count > 0)
            {
                claim.diag_1 = serviceLines[0].DiagnosisCodePointer1 ?? "";
                claim.diag_2 = serviceLines[0].DiagnosisCodePointer2 ?? "";
                claim.diag_3 = serviceLines[0].DiagnosisCodePointer3 ?? "";
                claim.diag_4 = serviceLines[0].DiagnosisCodePointer4 ?? "";
            }

            switch (claim.relation)
            {
                case 7:
                    claim.pat_rel = "18";
                    break;
                case 1:
                    claim.pat_rel = "19";
                    break;
                case 4:
                    claim.pat_rel = "01";
                    break;
            }

            //claim.bill_taxid = "873472020";
            claim.bill_taxid_type = "E";

            claim.accept_assign = "Y";
            claim.amount_paid = "0.00";
            claim.auto_accident = "N";
            claim.pcn = model.ClaimId.ToString();
            claim.ins_number = claim.ins_number;
            claim.ins_dob = Convert.ToDateTime(claim.ins_dob).ToString("yyyy-MM-dd");
            //claim.bill_npi = claim.prov_npi;;
            claim.ins_sex = claim.ins_sex == "2" ? "F" : claim.ins_sex == "1" ? "M" : "U";
            claim.remote_claimid = model.ClaimId.ToString();
            claim.remote_fileid = claimModel.fileid;
            claim.remote_batchid = model.ClaimId.ToString();

            decimal totalCharge = 0;
            claimModel.Charge = new List<Charge>();

            foreach (var service in serviceLines)
            {
                string diagRef = "";

                if (!string.IsNullOrEmpty(service.DiagnosisCodePointer1))
                {
                    diagRef += "A";
                }
                if (!string.IsNullOrEmpty(service.DiagnosisCodePointer2))
                {
                    diagRef += "B";
                }
                if (!string.IsNullOrEmpty(service.DiagnosisCodePointer3))
                {
                    diagRef += "C";
                }
                if (!string.IsNullOrEmpty(service.DiagnosisCodePointer4))
                {
                    diagRef += "D";
                }

                var charge = new Charge()
                {
                    charge = service.TotalAmount.ToString(),
                    diag_ref = diagRef,
                    from_date = model.DOS.ToString("yyyy-MM-dd"),
                    mod1 = service.Modifier1 != null ? service.Modifier1 : "",
                    mod2 = "",
                    mod3 = "",
                    mod4 = "",
                    narrative = "",
                    ndc_code = "",
                    ndc_dosage = "",
                    ndc_measure = "",
                    place_of_service = service.PlaceOfService ?? "",
                    proc_code = service.ServiceCode,
                    remote_chgid = service.ClaimServiceLineId.ToString(),
                    units = service.Quantity.ToString()
                };

                claimModel.Charge.Add(charge);
                totalCharge += service.TotalAmount;
            }

            claim.total_charge = totalCharge.ToString();
            claimModel.claim = claim;

            PdfDocument pdfNewDoc = new PdfDocument();

            int pages = 0;
            int noOfPages = (int)Math.Ceiling((decimal)claimModel.Charge.Count / (decimal)6);
            int count = 0;

            for (int Pg = 0; Pg < (noOfPages == 0 ? 1 : noOfPages); Pg++)
            {
                if (count > 0)
                    claimModel.Charge.RemoveRange(0, 6);

                count = count + 1;

                //If you want to create multiple forms with more than 6 cptcodes
                pdfNewDoc.AddPage(pdfDoc.Pages[0]);
                PdfPage page = pdfNewDoc.Pages[pages];
                pages = pages + 1;

                //PdfPage page = pdfDoc.Pages[0];
                XGraphics gfx = XGraphics.FromPdfPage(page);
                XFont font = new XFont("Courier New", 9, XFontStyle.Regular);
                XFont fontForCross = new XFont("Courier New", 11, XFontStyle.Regular);

                //details to be inserted only one time
                if (claim != null)
                {

                    #region Insurance Address
                    gfx.DrawString(String.Format("{0}", claim.payer_name.Trim()).ToUpper(), font, XBrushes.Black, 380, 50, XStringFormats.TopLeft);
                    gfx.DrawString(String.Format("{0}", claim.pat_addr_1.Trim() + (!string.IsNullOrEmpty(claim.pat_addr_2) ? " " + claim.pat_addr_2 : "")).ToUpper(), font, XBrushes.Black, 380, 60, XStringFormats.TopLeft);
                    gfx.DrawString(String.Format("{0}, {1} {2}", claim.pat_city.Trim(), claim.pat_state, claim.pat_zip).ToUpper(), font, XBrushes.Black, 380, 70, XStringFormats.TopLeft);
                    //1.a
                    gfx.DrawString(Convert.ToString(claim.ins_number == null ? "" : claim.ins_number), font, XBrushes.Black, 415 - x, 144 - y, XStringFormats.TopLeft);//
                    #endregion

                    //first row
                    switch ("other")
                    {
                        case "MEDICARE":
                            gfx.DrawString("X", fontForCross, XBrushes.Black, 63 - x, 144 - y, XStringFormats.TopLeft);

                            break;
                        case "MEDICAID":
                            gfx.DrawString("X", fontForCross, XBrushes.Black, 112 - x, 144 - y, XStringFormats.TopLeft);

                            break;
                        case "TRICARE":
                            gfx.DrawString("X", fontForCross, XBrushes.Black, 165 - x, 144 - y, XStringFormats.TopLeft);

                            break;
                        case "CHAMPVA":
                            gfx.DrawString("X", fontForCross, XBrushes.Black, 226 - x, 144 - y, XStringFormats.TopLeft);

                            break;
                        case "GROUP HEALTH PLAN":
                            gfx.DrawString("X", fontForCross, XBrushes.Black, 278 - x, 144 - y, XStringFormats.TopLeft);

                            break;
                        case "FECA":
                            gfx.DrawString("X", fontForCross, XBrushes.Black, 335 - x, 144 - y, XStringFormats.TopLeft);

                            break;
                        default:
                            gfx.DrawString("X", fontForCross, XBrushes.Black, 378 - x, 144 - y, XStringFormats.TopLeft);

                            break;
                    }

                    ////Second Row
                    //patient information
                    gfx.DrawString(string.Format("{0}, {1} {2}", claim.pat_name_l.Trim(), claim.pat_name_f.Trim(), claim.pat_name_m).ToUpper(), font, XBrushes.Black, 63 - x, 166 - y, XStringFormats.TopLeft);
                    //third row
                    gfx.DrawString(String.Format("{0}", claim.pat_addr_1.Trim() + (!string.IsNullOrEmpty(claim.pat_addr_2) ? " " + claim.pat_addr_2 : "")).ToUpper(), font, XBrushes.Black, 63 - x, 190 - y, XStringFormats.TopLeft);

                    gfx.DrawString(String.Format("{0}", claim.pat_city.Trim()).ToUpper(), font, XBrushes.Black, 63 - x, 215 - y, XStringFormats.TopLeft);
                    gfx.DrawString(String.Format("{0}", claim.pat_state).ToUpper(), font, XBrushes.Black, 245 - x, 215 - y, XStringFormats.TopLeft);

                    gfx.DrawString(String.Format("{0:00}", Convert.ToDateTime(claim.pat_dob).Month), font, XBrushes.Black, 279 - x, 169 - y, XStringFormats.TopLeft);
                    gfx.DrawString(String.Format("{0:00}", Convert.ToDateTime(claim.pat_dob).Day), font, XBrushes.Black, 303 - x, 169 - y, XStringFormats.TopLeft);
                    gfx.DrawString(String.Format("{0:00}", Convert.ToDateTime(claim.pat_dob).Year.ToString().Substring(2, 2)), font, XBrushes.Black, 329 - x, 169 - y, XStringFormats.TopLeft);

                    if (claim.pat_sex.ToUpper() == "M")
                        gfx.DrawString("X", fontForCross, XBrushes.Black, 357.5 - x, 168 - y, XStringFormats.TopLeft);
                    else if (claim.pat_sex.ToUpper() == "F")
                        gfx.DrawString("X", fontForCross, XBrushes.Black, 393.5 - x, 168 - y, XStringFormats.TopLeft);

                    //insured information
                    if (claim != null)
                    {
                        ////Seventh Row
                        //chkBoxTop += 24.3;              
                        gfx.DrawString(String.Format("{0}", claim.ins_city.Trim()).ToUpper(), font, XBrushes.Black, 415 - x, 215 - y, XStringFormats.TopLeft);
                        gfx.DrawString(String.Format("{0}", claim.ins_state).ToUpper(), font, XBrushes.Black, 585 - x, 215 - y, XStringFormats.TopLeft);
                        gfx.DrawString(String.Format("{0}, {1} {2}", claim.ins_name_l.Trim(), claim.ins_name_f.Trim(), claim.ins_name_m).ToUpper(), font, XBrushes.Black, 420 - x, 168 - y, XStringFormats.TopLeft);
                        gfx.DrawString(String.Format("{0}", claim.ins_zip).ToUpper(), font, XBrushes.Black, 415 - x, 240 - y, XStringFormats.TopLeft);

                        if (claim.ins_phone != null)
                        {
                            string strInsuredAreaCode = string.Empty;
                            string strInsuredRestPhoneNo = string.Empty;

                            if (!claim.ins_phone.Contains(")"))
                            {
                                string[] arrInsuredPhoneNo = claim.ins_phone.Split('-');
                                if (arrInsuredPhoneNo.Length > 0)
                                {
                                    if (arrInsuredPhoneNo.Length == 3)
                                    {
                                        strInsuredAreaCode = arrInsuredPhoneNo[0];
                                        strInsuredRestPhoneNo = arrInsuredPhoneNo[1] + "-" + arrInsuredPhoneNo[2];
                                    }
                                    else
                                    {
                                        strInsuredRestPhoneNo = claim.ins_phone;
                                    }
                                }
                            }
                            else
                            {
                                string[] arrInsuredPhoneNo = claim.ins_phone.Split(')');
                                strInsuredAreaCode = Regex.Match(arrInsuredPhoneNo[0], @"\d+").Value;
                                strInsuredRestPhoneNo = string.Empty;
                                strInsuredRestPhoneNo = arrInsuredPhoneNo[1];
                            }

                            gfx.DrawString(strInsuredAreaCode, font, XBrushes.Black, 525 - x, 240 - y, XStringFormats.TopLeft);
                            gfx.DrawString(strInsuredRestPhoneNo, font, XBrushes.Black, 555 - x, 240 - y, XStringFormats.TopLeft);
                        }

                        gfx.DrawString(String.Format("{0}", claim.ins_addr_1 + (!string.IsNullOrEmpty(claim.ins_addr_2) ? " " + claim.ins_addr_2 : "")).ToUpper(), font, XBrushes.Black, 418 - x, 190 - y, XStringFormats.TopLeft);

                        if (Convert.ToDateTime(claim.ins_dob) != DateTime.MinValue)
                        {
                            gfx.DrawString(String.Format("{0:00}", Convert.ToDateTime(claim.ins_dob).Month), font, XBrushes.Black, 439 - x, 289 - y, XStringFormats.TopLeft);
                            gfx.DrawString(String.Format("{0:00}", Convert.ToDateTime(claim.ins_dob).Day), font, XBrushes.Black, 461 - x, 289 - y, XStringFormats.TopLeft);
                            gfx.DrawString(String.Format("{0:00}", Convert.ToDateTime(claim.ins_dob).Year.ToString().Substring(2, 2)), font, XBrushes.Black, 488 - x, 289 - y, XStringFormats.TopLeft);
                        }
                        if (claim.ins_sex.ToUpper() == "M")
                            gfx.DrawString("X", fontForCross, XBrushes.Black, 544 - x, 288 - y, XStringFormats.TopLeft);
                        else if (claim.ins_sex.ToUpper() == "F")
                            gfx.DrawString("X", fontForCross, XBrushes.Black, 595 - x, 288 - y, XStringFormats.TopLeft);

                        //relationship
                        if (claim.relation != null)
                        {
                            if (claim.relation == 7) //insuredDetails.InsuredRelation.Contains("SELF")
                            {
                                gfx.DrawString("X", fontForCross, XBrushes.Black, 292 - x, 192 - y, XStringFormats.TopLeft);
                            }
                            else if (claim.relation == 4) //insuredDetails.InsuredRelation.Contains("SPOUSE")
                            {
                                gfx.DrawString("X", fontForCross, XBrushes.Black, 328.5 - x, 192 - y, XStringFormats.TopLeft);
                            }
                            else if (claim.relation == 3) //insuredDetails.InsuredRelation.Contains("CHILD")
                            {
                                gfx.DrawString("X", fontForCross, XBrushes.Black, 357.5 - x, 192 - y, XStringFormats.TopLeft);
                            }
                            else
                            {
                                gfx.DrawString("X", fontForCross, XBrushes.Black, 393.5 - x, 192 - y, XStringFormats.TopLeft);
                            }

                            //eleventh
                            gfx.DrawString(claim.ins_group == null ? "" : claim.ins_group, font, XBrushes.Black, 415 - x, 263 - y, XStringFormats.TopLeft);
                            gfx.DrawString(String.Format("{0}", claim.ins_plan).ToUpper(), font, XBrushes.Black, 415 - x, 335 - y, XStringFormats.TopLeft);
                            //   gfx.DrawString(claim.ins_number == null ? string.Empty : claim.ins_number, font, XBrushes.Black, 420 - x, 525 - y, XStringFormats.TopLeft);
                        }
                    }

                    if (claim.other_ins_name_l != null)
                    {
                        gfx.DrawString(String.Format("{0}, {1} {2}", claim.ins_name_l.Trim(), claim.ins_name_f.Trim(), claim.ins_name_m.Trim()).ToUpper(), font, XBrushes.Black, 63 - x, 263 - y, XStringFormats.TopLeft);
                        gfx.DrawString(String.Format("{0}", claim.ins_group).ToUpper(), font, XBrushes.Black, 63 - x, 285 - y, XStringFormats.TopLeft);
                        gfx.DrawString(String.Format("{0}", claim.ins_plan).ToUpper(), font, XBrushes.Black, 63 - x, 355 - y, XStringFormats.TopLeft);
                        gfx.DrawString("X", fontForCross, XBrushes.Black, 429 - x, 359 - y, XStringFormats.TopLeft);
                    }
                    else
                    {
                        gfx.DrawString("X", fontForCross, XBrushes.Black, 465 - x, 359 - y, XStringFormats.TopLeft);
                    }

                    //insured information
                    //third row
                    //   gfx.DrawString(String.Format("{0}", claim.SubsEmail).ToUpper(), font, XBrushes.Black, 63 - x, 190 - y, XStringFormats.TopLeft);

                    //fifth row
                    //chkBoxTop += 24.1;
                    gfx.DrawString(String.Format("{0}", claim.pat_zip).ToUpper(), font, XBrushes.Black, 63 - x, 240 - y, XStringFormats.TopLeft);

                    string strPhone = !String.IsNullOrEmpty(claim.pat_phone) ? claim.pat_phone.Trim() : string.Empty;
                    string strRestPhoneNo = string.Empty;
                    string strAreaCode = string.Empty;

                    if (strPhone.Contains("("))
                    {
                        string[] arrPhoneNo = strPhone.Split(')');

                        if (arrPhoneNo[0] != null)
                            strAreaCode = Regex.Match(arrPhoneNo[0], @"\d+").Value;

                        if (arrPhoneNo[1] != null)
                            strRestPhoneNo = arrPhoneNo[1];
                    }
                    else
                    {
                        string[] arrPhoneNo = strPhone.Split('-');

                        if (arrPhoneNo.Length > 0)
                        {
                            if (arrPhoneNo.Length == 3)
                            {
                                strAreaCode = arrPhoneNo[0];
                                strRestPhoneNo = arrPhoneNo[1] + "-" + arrPhoneNo[2];
                            }
                            else
                            {
                                strRestPhoneNo = strPhone;
                            }
                        }
                    }

                    gfx.DrawString(strAreaCode, font, XBrushes.Black, 167 - x, 240 - y, XStringFormats.TopLeft);
                    gfx.DrawString(strRestPhoneNo, font, XBrushes.Black, 197 - x, 240 - y, XStringFormats.TopLeft);

                    gfx.DrawString("X", fontForCross, XBrushes.Black, 350 - x, 312 - y, XStringFormats.TopLeft);
                    gfx.DrawString("X", fontForCross, XBrushes.Black, 350 - x, 287 - y, XStringFormats.TopLeft);
                    gfx.DrawString("X", fontForCross, XBrushes.Black, 350 - x, 335 - y, XStringFormats.TopLeft);

                    gfx.DrawString("SIGNATURE ON FILE", font, XBrushes.Black, 120 - x, 406 - y, XStringFormats.TopLeft);
                    gfx.DrawString(String.Format("{0:MM/dd/yyyy}", model.DOS.ToString() != "1/1/0001 12:00:00 AM" ? model.DOS : ""), font, XBrushes.Black, 320 - x, 406 - y, XStringFormats.TopLeft);
                    gfx.DrawString("SIGNATURE ON FILE", font, XBrushes.Black, 460 - x, 406 - y, XStringFormats.TopLeft);

                    //Box 21
                    gfx.DrawString("0", font, XBrushes.Black, 358 - x, 495 - y, XStringFormats.TopLeft);
                    //chkBoxTop += 24;

                    if (claim.diag_1 != "")
                    {
                        int marginleft = 79;
                        int margintop = 505;

                        gfx.DrawString(claim.diag_1.ToUpper(), font, XBrushes.Black, marginleft - x, margintop - y, XStringFormats.TopLeft);// diagnosis 1 a
                    }
                    else if (claim.diag_2 != "")
                    {
                        int marginleft = 79;
                        int margintop = 505;

                        marginleft = 170;
                        gfx.DrawString(claim.diag_2.ToUpper(), font, XBrushes.Black, marginleft - x, margintop - y, XStringFormats.TopLeft);// diagnosis 1 a
                    }
                    else if (claim.diag_3 != "")
                    {
                        int marginleft = 79;
                        int margintop = 505;

                        marginleft = 265;
                        gfx.DrawString(claim.diag_3.ToUpper(), font, XBrushes.Black, marginleft - x, margintop - y, XStringFormats.TopLeft);// diagnosis 1 a
                    }
                    else if (claim.diag_4 != "")
                    {
                        int marginleft = 79;
                        int margintop = 505;
                        marginleft = 358;
                        gfx.DrawString(claim.diag_4.ToUpper(), font, XBrushes.Black, marginleft - x, margintop - y, XStringFormats.TopLeft);// diagnosis 1 a
                    }

                    //cptcodes
                    double lineItemHeight = 577;
                    decimal TotalCharges = 0;
                    decimal AmountPaid = 0;

                    XFont lineItemFont = new XFont("Courier New", 8, XFontStyle.Regular);

                    for (int j = 0; j < claimModel.Charge.Count && j < 6; j++)
                    {
                        TotalCharges += Convert.ToDecimal(claimModel.Charge[j].charge);
                        AmountPaid += Convert.ToDecimal(claimModel.Charge[j].charge);

                        if (Convert.ToDateTime(model.DOS) != null)
                        {
                            if (model.DOS != null)
                                //  gfx.DrawString(Convert.ToDateTime(model.DOS).ToString("hhmm tt") + " - " + Convert.ToDateTime(model.DOS).ToString("hhmm tt"), lineItemFont, XBrushes.Black, 65 - x, (lineItemHeight - 11) - y, XStringFormats.TopLeft);
                                if (DateTime.MinValue != Convert.ToDateTime(model.DOS))
                                {
                                    gfx.DrawString(String.Format("{0:00}", Convert.ToDateTime(model.DOS).Month), lineItemFont, XBrushes.Black, 65 - x, lineItemHeight - y, XStringFormats.TopLeft);
                                    gfx.DrawString(String.Format("{0:00}", Convert.ToDateTime(model.DOS).Day), lineItemFont, XBrushes.Black, 85 - x, lineItemHeight - y, XStringFormats.TopLeft);
                                    gfx.DrawString(String.Format("{0:0000}", Convert.ToDateTime(model.DOS).Year), lineItemFont, XBrushes.Black, 103 - x, lineItemHeight - y, XStringFormats.TopLeft);
                                }

                            if (DateTime.MinValue != Convert.ToDateTime(model.DOS))
                            {
                                gfx.DrawString(String.Format("{0:00}", Convert.ToDateTime(model.DOS).Month), lineItemFont, XBrushes.Black, 126 - x, lineItemHeight - y, XStringFormats.TopLeft);
                                gfx.DrawString(String.Format("{0:00}", Convert.ToDateTime(model.DOS).Day), lineItemFont, XBrushes.Black, 147.5 - x, lineItemHeight - y, XStringFormats.TopLeft);
                                gfx.DrawString(String.Format("{0:0000}", Convert.ToDateTime(model.DOS).Year), lineItemFont, XBrushes.Black, 166 - x, lineItemHeight - y, XStringFormats.TopLeft);
                            }
                        }

                        gfx.DrawString("2", lineItemFont, XBrushes.Black, 189.5 - x, lineItemHeight - y, XStringFormats.TopLeft);

                        if (claimModel.Charge[j].proc_code != "")
                        {
                            //gfx.DrawString(String.Format("{0:0.##}", tempItem.CPTCode), lineItemFont, XBrushes.Black, 235.5, lineItemHeight, XStringFormats.TopLeft);
                            gfx.DrawString(String.Format("{0:0.##}", claimModel.Charge[j].proc_code), lineItemFont, XBrushes.Black, 240.5 - x, lineItemHeight - y, XStringFormats.TopLeft);

                            gfx.DrawString(String.Format("{0:0}", Convert.ToDecimal(claimModel.Charge[j].charge)), lineItemFont, XBrushes.Black, 420 - x, lineItemHeight - y, XStringFormats.TopLeft);

                            int altChargeDecimal = (int)((Convert.ToDecimal(claimModel.Charge[j].charge) - Convert.ToDecimal(claimModel.Charge[j].charge)) * 100);

                            gfx.DrawString(String.Format("{0:00}", altChargeDecimal), lineItemFont, XBrushes.Black, 460 - x, lineItemHeight - y, XStringFormats.TopLeft);
                            gfx.DrawString(String.Format("{0}", claimModel.Charge[j].units), lineItemFont, XBrushes.Black, 480 - x, lineItemHeight - y, XStringFormats.TopLeft);

                            #region Modifiers
                            gfx.DrawString(!string.IsNullOrEmpty(claimModel.Charge[j].mod1) ? claimModel.Charge[j].mod1 : string.Empty, lineItemFont, XBrushes.Black, 290.5 - x, lineItemHeight - y, XStringFormats.TopLeft);
                            gfx.DrawString(!string.IsNullOrEmpty(claimModel.Charge[j].mod2) ? claimModel.Charge[j].mod2 : string.Empty, lineItemFont, XBrushes.Black, 310.5 - x, lineItemHeight - y, XStringFormats.TopLeft);
                            gfx.DrawString(!string.IsNullOrEmpty(claimModel.Charge[j].mod3) ? claimModel.Charge[j].mod3 : string.Empty, lineItemFont, XBrushes.Black, 330.5 - x, lineItemHeight - y, XStringFormats.TopLeft);
                            gfx.DrawString(!string.IsNullOrEmpty(claimModel.Charge[j].mod4) ? claimModel.Charge[j].mod4 : string.Empty, lineItemFont, XBrushes.Black, 350.5 - x, lineItemHeight - y, XStringFormats.TopLeft);
                            #endregion

                            #region Pointers 24E
                            string allPointers = "A";
                            gfx.DrawString(allPointers, lineItemFont, XBrushes.Black, 375 - x, lineItemHeight - y, XStringFormats.TopLeft);
                            #endregion

                            #region 24i and 24j shaded area commented instructed by scott
                            gfx.DrawString(String.Format("{0}", claim?.prov_npi).ToUpper(), lineItemFont, XBrushes.Black, 550 - x, lineItemHeight - y, XStringFormats.TopLeft);
                            #endregion
                        }

                        lineItemHeight += 24.2;
                    }

                    // IsSSn or EIN Checkboxes
                    if (claim.bill_name != null)
                        gfx.DrawString(String.Format("{0}", claim.bill_taxid).ToUpper(), font, XBrushes.Black, 69 - x, 720 - y, XStringFormats.TopLeft);
                    gfx.DrawString("X", fontForCross, XBrushes.Black, 193 - x, 718 - y, XStringFormats.TopLeft);

                    //sec 26 and 27
                    //  gfx.DrawString(claim.SubsAccountNumber, font, XBrushes.Black, 230 - x, 718 - y, XStringFormats.TopLeft);
                    //if (Claim.AcceptAssignment)
                    gfx.DrawString("X", fontForCross, XBrushes.Black, 330 - x, 718 - y, XStringFormats.TopLeft);

                    //sec 26 and 27
                    #region service location information
                    //chkBoxTop += 9;
                    #endregion
                    #region billing address  33

                    if (claim.bill_addr_1 != null)
                    {
                        string areaCode = "";
                        string restPhoneNo = "";

                        if (!String.IsNullOrEmpty(claim.bill_phone))
                        {
                            string[] arrClinicPhone = claim.bill_phone.Split(')');
                            areaCode = Regex.Match(arrClinicPhone[0], @"\d+").Value;
                            restPhoneNo = arrClinicPhone[1];
                        }

                        gfx.DrawString(areaCode, font, XBrushes.Black, 533 - x, 733 - y, XStringFormats.TopLeft);
                        gfx.DrawString(restPhoneNo, font, XBrushes.Black, 558 - x, 733 - y, XStringFormats.TopLeft);

                        // gfx.DrawString(billingAddress.BillingProviderInfomation.ToUpper(), lineItemFont, XBrushes.Black, 420 - x, 743 - y, XStringFormats.TopLeft);
                        gfx.DrawString("", lineItemFont, XBrushes.Black, 420 - x, 743 - y, XStringFormats.TopLeft);
                        if (claim.bill_addr_1 != null)
                        {
                            string street = string.Empty;
                            street = claim.bill_addr_1.ToUpper();

                            if (!String.IsNullOrEmpty(claim.bill_addr_2))
                            {
                                street = street + " " + claim.bill_addr_2.ToUpper();
                            }
                            // street += (!string.IsNullOrEmpty(billingAddress.ApartmentNumber) ? " " + billingAddress.ApartmentNumber : "");

                            gfx.DrawString(street, lineItemFont, XBrushes.Black, 420 - x, 751 - y, XStringFormats.TopLeft);//752
                            gfx.DrawString(String.Format("{0} {1} {2}", claim.bill_city, claim.bill_state, claim.bill_zip).ToUpper(), lineItemFont, XBrushes.Black, 420 - x, 766 - y, XStringFormats.TopLeft);//764
                        }

                    }

                    #endregion
                    #region Signature and billing provider(sec 31 and 33a,b)
                    XTextFormatter tf = new XTextFormatter(gfx);
                    XRect rect = new XRect(63 - x, 759 - y, 106, 30);

                    gfx.DrawRectangle(XBrushes.Transparent, rect);
                    //signature sec 31

                    tf.DrawString((claim.prov_name_f ?? string.Empty).ToUpper() + " " + (claim.prov_name_l ?? string.Empty).ToUpper(), lineItemFont, XBrushes.Black, rect, XStringFormats.TopLeft);
                    //gfx.DrawString(tempBilling.InvoiceDate != DateTime.MinValue ? String.Format("{0:MM/dd/yyyy}", tempBilling.InvoiceDate) : "", lineItemFont, XBrushes.Black, 168, 759, XStringFormats.TopLeft);
                    gfx.DrawString(DateTime.Today != DateTime.MinValue ? String.Format("{0:MM/dd/yyyy}", DateTime.Today) : "", lineItemFont, XBrushes.Black, 168 - x, 759 - x, XStringFormats.TopLeft);

                    //signature sec 33a and 33b
                    if (claim.prov_npi != null)
                        gfx.DrawString(claim.bill_npi, lineItemFont, XBrushes.Black, 430 - x, 781 - y, XStringFormats.TopLeft);

                    gfx.DrawString(claim.remote_fileid, lineItemFont, XBrushes.Black, 510 - x, 781 - y, XStringFormats.TopLeft);

                    //32 a, b              
                    if (claim.bill_addr_1 != null)
                        gfx.DrawString(claim.prov_npi, lineItemFont, XBrushes.Black, 230 - x, 781 - y, XStringFormats.TopLeft);

                    gfx.DrawString("", lineItemFont, XBrushes.Black, 310 - x, 781 - y, XStringFormats.TopLeft);

                    #endregion

                    if (TotalCharges != 0)
                    {
                        gfx.DrawString(String.Format("{0:0}", Math.Floor(TotalCharges)), font, XBrushes.Black, 425 - x, 718 - y, XStringFormats.TopLeft);

                        int tempChargeDecimal = (int)((TotalCharges - (int)TotalCharges) * 100);
                        gfx.DrawString(String.Format("{0:00}", tempChargeDecimal), font, XBrushes.Black, 475 - x, 718 - y, XStringFormats.TopLeft);
                    }
                    else
                    {
                        gfx.DrawString(String.Format("{0:0}", Math.Floor(TotalCharges)), font, XBrushes.Black, 425 - x, 718 - y, XStringFormats.TopLeft);
                        gfx.DrawString(String.Format("{0:00}", TotalCharges), font, XBrushes.Black, 475 - x, 718 - y, XStringFormats.TopLeft);
                    }
                }
            }

            tempStream = new MemoryStream();

            //If you want to 
            pdfNewDoc.Save(tempStream, false);

            return tempStream;
        }

        public async Task<AppResponse> DeleteClaims(MultipleClaimsUploadModel model)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var dbParams = new
            {
                ClaimIds = model.ClaimIds,
                UserId = _currentUserService.UserId,
                IpAddress = _currentUserService.IpAddress,
            };

            _ = await connection.ExecuteAsync
            (
                "[dbo].[usp_clmDeleteClaims]",
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            return AppResponse.Response(true, "Claims deleted successfully.");
        }

        public async Task<PagedResultDto<GetClaimsForLedgerDto>> GetClaimsForledgerDetail(GetClaimsForLedgerRequest request)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var dbParams = new
            {
                OrganizationId = _currentUserService.OrganizationId,
                PatientId = request.PatientId,
                ClaimBalanceStatus = string.Empty,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                SortColumn = request.SortColumn,
                SortOrder = request.SortOrder,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                ClaimStatus = request.StatusId
            };

            var list =
            (
                await connection.QueryAsync<GetClaimsForLedgerDto>
                (
                    "[dbo].[usp_clmGetClaimDetailsForLedger]",
                    dbParams,
                    commandType: CommandType.StoredProcedure
                )
            ).AsList();

            var result = list
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            return new PagedResultDto<GetClaimsForLedgerDto>
            {
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                Records = result,
                TotalRecords = list.Count
            };
        }

        private static void MakeEmptyStringIfNullProperties<TType>(TType obj)
            where TType : class
        {
            var props = typeof(TType).GetProperties();

            foreach (var prop in props)
            {
                if (prop.PropertyType != typeof(string))
                    continue;

                var value = (string)prop.GetValue(obj);

                if (value == null)
                    prop.SetValue(obj, string.Empty);
            }
        }

        public class PayerAltNames
        {
            [JsonProperty("alt_payer_name")]
            public string AltPayerName { get; set; }
        }

        public class RootObject
        {
            [JsonProperty("payer")]
            public List<Payer> Payers { get; set; }
        }
    }
}
