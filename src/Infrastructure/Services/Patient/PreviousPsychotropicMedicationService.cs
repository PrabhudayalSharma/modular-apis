using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Interfaces.Patient;
using App.Core.Models.Patient.PreviousPsychotropicMedication;
using Domain.Entities.Patient;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.Patient
{
    [TransientService]
    public class PreviousPsychotropicMedicationService : IPreviousPsychotropicMedicationService
    {
        private readonly ICryptoManager _cryptoManager;
        private readonly IDapperContext _dapperContext;
        private readonly IAppOrganizationDbContext _dbContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<PreviousPsychotropicMedicationService> _logger;

        public PreviousPsychotropicMedicationService(ICryptoManager cryptoManager, IDapperContext dapperContext, IAppOrganizationDbContext dbContext,
            ICurrentUserService currentUserService, ILogger<PreviousPsychotropicMedicationService> logger)
        {
            _cryptoManager = cryptoManager;
            _dapperContext = dapperContext;
            _dbContext = dbContext;
            _currentUserService = currentUserService;
            _logger = logger;

        }
        public async Task<AppResponse<string>> AddUpdatePreviousPsychotropicMedication(PreviousPsychotropicMedicationDto request)
        {
            if (request.PreviousPsychotropicMedicationMasterId == 0)
            {
                PreviousPsychotropicMedicationMaster previousPsychotropicMedicationMaster = new PreviousPsychotropicMedicationMaster()
                {
                    ClientId = request.ClientId,
                    DeniesPsychotropicMedication = request.DeniesPsychotropicMedication,
                    CreatedOn = DateTime.Now
                };

                await _dbContext.Set<PreviousPsychotropicMedicationMaster>().AddAsync(previousPsychotropicMedicationMaster);
                await _dbContext.SaveChangesAsync();

                CommonAntidepressants commonAntidepressants = request.CommonAntidepressantsDto.Adapt<CommonAntidepressants>();
                commonAntidepressants.PreviousPsychotropicMedicationMasterId = previousPsychotropicMedicationMaster.PreviousPsychotropicMedicationMasterId;
                await _dbContext.Set<CommonAntidepressants>().AddAsync(commonAntidepressants);
                await _dbContext.SaveChangesAsync();

                LessCommonAntidepressants lessCommonAntidepressants = request.LessCommonAntidepressantsDto.Adapt<LessCommonAntidepressants>();
                lessCommonAntidepressants.PreviousPsychotropicMedicationMasterId = previousPsychotropicMedicationMaster.PreviousPsychotropicMedicationMasterId;
                await _dbContext.Set<LessCommonAntidepressants>().AddAsync(lessCommonAntidepressants);
                await _dbContext.SaveChangesAsync();

                MoodStabilizersOrAnticonvulsants moodStabilizersOrAnticonvulsants = request.MoodStabilizersOrAnticonvulsantsDto.Adapt<MoodStabilizersOrAnticonvulsants>();
                moodStabilizersOrAnticonvulsants.PreviousPsychotropicMedicationMasterId = previousPsychotropicMedicationMaster.PreviousPsychotropicMedicationMasterId;
                await _dbContext.Set<MoodStabilizersOrAnticonvulsants>().AddAsync(moodStabilizersOrAnticonvulsants);
                await _dbContext.SaveChangesAsync();

                MoodStabilizersAntipsychotics moodStabilizersAntipsychotics = request.MoodStabilizersAntipsychoticsDto.Adapt<MoodStabilizersAntipsychotics>();
                moodStabilizersAntipsychotics.PreviousPsychotropicMedicationMasterId = previousPsychotropicMedicationMaster.PreviousPsychotropicMedicationMasterId;
                await _dbContext.Set<MoodStabilizersAntipsychotics>().AddAsync(moodStabilizersAntipsychotics);
                await _dbContext.SaveChangesAsync();

                ADHDOrPsychostimulants aDHDOrPsychostimulants = request.ADHDOrPsychostimulantsDto.Adapt<ADHDOrPsychostimulants>();
                aDHDOrPsychostimulants.PreviousPsychotropicMedicationMasterId = previousPsychotropicMedicationMaster.PreviousPsychotropicMedicationMasterId;
                await _dbContext.Set<ADHDOrPsychostimulants>().AddAsync(aDHDOrPsychostimulants);
                await _dbContext.SaveChangesAsync();

                TranquilizersOrAntiAnxietyAgents tranquilizersOrAntiAnxietyAgents = request.TranquilizersOrAntiAnxietyAgentsDto.Adapt<TranquilizersOrAntiAnxietyAgents>();
                tranquilizersOrAntiAnxietyAgents.PreviousPsychotropicMedicationMasterId = previousPsychotropicMedicationMaster.PreviousPsychotropicMedicationMasterId;
                await _dbContext.Set<TranquilizersOrAntiAnxietyAgents>().AddAsync(tranquilizersOrAntiAnxietyAgents);
                await _dbContext.SaveChangesAsync();

                Sedatives sedatives = request.SedativesDto.Adapt<Sedatives>();
                sedatives.PreviousPsychotropicMedicationMasterId = previousPsychotropicMedicationMaster.PreviousPsychotropicMedicationMasterId;
                await _dbContext.Set<Sedatives>().AddAsync(sedatives);
                await _dbContext.SaveChangesAsync();

                CognitiveEnhancers cognitiveEnhancers = request.CognitiveEnhancersDto.Adapt<CognitiveEnhancers>();
                cognitiveEnhancers.PreviousPsychotropicMedicationMasterId = previousPsychotropicMedicationMaster.PreviousPsychotropicMedicationMasterId;
                await _dbContext.Set<CognitiveEnhancers>().AddAsync(cognitiveEnhancers);
                await _dbContext.SaveChangesAsync();

                MedicationOrAssistedTreatments medicationOrAssistedTreatments = request.MedicationOrAssistedTreatmentsDto.Adapt<MedicationOrAssistedTreatments>();
                medicationOrAssistedTreatments.PreviousPsychotropicMedicationMasterId = previousPsychotropicMedicationMaster.PreviousPsychotropicMedicationMasterId;
                await _dbContext.Set<MedicationOrAssistedTreatments>().AddAsync(medicationOrAssistedTreatments);
                await _dbContext.SaveChangesAsync();

                Others others = request.OtherPreviousPsychotropicMedicationDto.Adapt<Others>();
                others.PreviousPsychotropicMedicationMasterId = previousPsychotropicMedicationMaster.PreviousPsychotropicMedicationMasterId;
                await _dbContext.Set<Others>().AddAsync(others);
                await _dbContext.SaveChangesAsync();

                return AppResponse.Success("", CommonMessageTemplates.AddedSuccessfully, HttpStatusCodes.OK);
            }
            else
            {
                var masterEntity = await _dbContext.Set<PreviousPsychotropicMedicationMaster>().Where(x => x.ClientId == request.ClientId).FirstOrDefaultAsync();

                if (masterEntity != null)
                {
                    masterEntity.DeniesPsychotropicMedication = request.DeniesPsychotropicMedication;
                    var commonAntidepressants = await _dbContext.Set<CommonAntidepressants>().Where(x => x.CommonAntidepressantsId == request.CommonAntidepressantsDto.CommonAntidepressantsId).FirstOrDefaultAsync();
                    if (commonAntidepressants != null)
                    {
                        commonAntidepressants.Celexa = request.CommonAntidepressantsDto.Celexa;
                        commonAntidepressants.Cymbalta = request.CommonAntidepressantsDto.Cymbalta;
                        commonAntidepressants.Effexor = request.CommonAntidepressantsDto.Effexor;
                        commonAntidepressants.Fetzima = request.CommonAntidepressantsDto.Fetzima;
                        commonAntidepressants.Lexapro = request.CommonAntidepressantsDto.Lexapro;
                        commonAntidepressants.Luvox = request.CommonAntidepressantsDto.Luvox;
                        commonAntidepressants.Paxil = request.CommonAntidepressantsDto.Paxil;
                        commonAntidepressants.Pristiq = request.CommonAntidepressantsDto.Pristiq;
                        commonAntidepressants.Prozac = request.CommonAntidepressantsDto.Prozac;
                        commonAntidepressants.Remeron = request.CommonAntidepressantsDto.Remeron;
                        commonAntidepressants.Serzone = request.CommonAntidepressantsDto.Serzone;
                        commonAntidepressants.Trintellix = request.CommonAntidepressantsDto.Trintellix;
                        commonAntidepressants.Viibryd = request.CommonAntidepressantsDto.Viibryd;
                        commonAntidepressants.Wellbutrin = request.CommonAntidepressantsDto.Wellbutrin;
                        commonAntidepressants.Zoloft = request.CommonAntidepressantsDto.Zoloft;

                        _dbContext.Set<CommonAntidepressants>().Update(commonAntidepressants);
                        await _dbContext.SaveChangesAsync();
                    }

                    var lessCommonAntidepressants = await _dbContext.Set<LessCommonAntidepressants>().Where(x => x.LessCommonAntidepressantsId == request.LessCommonAntidepressantsDto.LessCommonAntidepressantsId).FirstOrDefaultAsync();
                    if (lessCommonAntidepressants != null)
                    {
                        lessCommonAntidepressants.Anafranil = request.LessCommonAntidepressantsDto.Anafranil;
                        lessCommonAntidepressants.Elavil = request.LessCommonAntidepressantsDto.Elavil;
                        lessCommonAntidepressants.Emsam = request.LessCommonAntidepressantsDto.Emsam;
                        lessCommonAntidepressants.Ludiomil = request.LessCommonAntidepressantsDto.Ludiomil;
                        lessCommonAntidepressants.Marpan = request.LessCommonAntidepressantsDto.Marpan;
                        lessCommonAntidepressants.Nardi = request.LessCommonAntidepressantsDto.Nardi;
                        lessCommonAntidepressants.Norpramin = request.LessCommonAntidepressantsDto.Norpramin;
                        lessCommonAntidepressants.Pamelor = request.LessCommonAntidepressantsDto.Pamelor;
                        lessCommonAntidepressants.Parnate = request.LessCommonAntidepressantsDto.Parnate;
                        lessCommonAntidepressants.Spravato = request.LessCommonAntidepressantsDto.Spravato;
                        lessCommonAntidepressants.Sinequan = request.LessCommonAntidepressantsDto.Sinequan;
                        lessCommonAntidepressants.Tofranil = request.LessCommonAntidepressantsDto.Tofranil;

                        _dbContext.Set<LessCommonAntidepressants>().Update(lessCommonAntidepressants);
                        await _dbContext.SaveChangesAsync();
                    }

                    var moodStabilizersOrAnticonvulsants = await _dbContext.Set<MoodStabilizersOrAnticonvulsants>().Where(x => x.MoodStabilizersOrAnticonvulsantsId == request.MoodStabilizersOrAnticonvulsantsDto.MoodStabilizersOrAnticonvulsantsId).FirstOrDefaultAsync();
                    if (moodStabilizersOrAnticonvulsants != null)
                    {
                        moodStabilizersOrAnticonvulsants.Depakote = request.MoodStabilizersOrAnticonvulsantsDto.Depakote;
                        moodStabilizersOrAnticonvulsants.Lamictal = request.MoodStabilizersOrAnticonvulsantsDto.Lamictal;
                        moodStabilizersOrAnticonvulsants.Lithium = request.MoodStabilizersOrAnticonvulsantsDto.Lithium;
                        moodStabilizersOrAnticonvulsants.Neurontin = request.MoodStabilizersOrAnticonvulsantsDto.Neurontin;
                        moodStabilizersOrAnticonvulsants.Topamax = request.MoodStabilizersOrAnticonvulsantsDto.Topamax;
                        moodStabilizersOrAnticonvulsants.Trileptal = request.MoodStabilizersOrAnticonvulsantsDto.Trileptal;

                        _dbContext.Set<MoodStabilizersOrAnticonvulsants>().Update(moodStabilizersOrAnticonvulsants);
                        await _dbContext.SaveChangesAsync();
                    }

                    var moodStabilizersAntipsychotics = await _dbContext.Set<MoodStabilizersAntipsychotics>().Where(x => x.MoodStabilizersAntipsychoticsId == request.MoodStabilizersAntipsychoticsDto.MoodStabilizersAntipsychoticsId).FirstOrDefaultAsync();
                    if (moodStabilizersAntipsychotics != null)
                    {
                        moodStabilizersAntipsychotics.Abilify = request.MoodStabilizersAntipsychoticsDto.Abilify;
                        moodStabilizersAntipsychotics.Caplyta = request.MoodStabilizersAntipsychoticsDto.Caplyta;
                        moodStabilizersAntipsychotics.Clozaril = request.MoodStabilizersAntipsychoticsDto.Clozaril;
                        moodStabilizersAntipsychotics.Fanapt = request.MoodStabilizersAntipsychoticsDto.Fanapt;
                        moodStabilizersAntipsychotics.Geodon = request.MoodStabilizersAntipsychoticsDto.Geodon;
                        moodStabilizersAntipsychotics.Haldol = request.MoodStabilizersAntipsychoticsDto.Haldol;
                        moodStabilizersAntipsychotics.Invega = request.MoodStabilizersAntipsychoticsDto.Invega;
                        moodStabilizersAntipsychotics.Latuda = request.MoodStabilizersAntipsychoticsDto.Latuda;
                        moodStabilizersAntipsychotics.Loxitane = request.MoodStabilizersAntipsychoticsDto.Loxitane;
                        moodStabilizersAntipsychotics.Mellaril = request.MoodStabilizersAntipsychoticsDto.Mellaril;
                        moodStabilizersAntipsychotics.Moban = request.MoodStabilizersAntipsychoticsDto.Moban;
                        moodStabilizersAntipsychotics.Navane = request.MoodStabilizersAntipsychoticsDto.Navane;
                        moodStabilizersAntipsychotics.Prolixin = request.MoodStabilizersAntipsychoticsDto.Prolixin;
                        moodStabilizersAntipsychotics.Rexulti = request.MoodStabilizersAntipsychoticsDto.Rexulti;
                        moodStabilizersAntipsychotics.Risperdal = request.MoodStabilizersAntipsychoticsDto.Risperdal;
                        moodStabilizersAntipsychotics.Saphris = request.MoodStabilizersAntipsychoticsDto.Saphris;
                        moodStabilizersAntipsychotics.Seroquel = request.MoodStabilizersAntipsychoticsDto.Seroquel;
                        moodStabilizersAntipsychotics.Stelazine = request.MoodStabilizersAntipsychoticsDto.Stelazine;
                        moodStabilizersAntipsychotics.Thorazine = request.MoodStabilizersAntipsychoticsDto.Thorazine;
                        moodStabilizersAntipsychotics.Trilafon = request.MoodStabilizersAntipsychoticsDto.Trilafon;
                        moodStabilizersAntipsychotics.Vraylar = request.MoodStabilizersAntipsychoticsDto.Vraylar;
                        moodStabilizersAntipsychotics.Zyprexa = request.MoodStabilizersAntipsychoticsDto.Zyprexa;

                        _dbContext.Set<MoodStabilizersAntipsychotics>().Update(moodStabilizersAntipsychotics);
                        await _dbContext.SaveChangesAsync();
                    }

                    var aDHDOrPsychostimulants = await _dbContext.Set<ADHDOrPsychostimulants>().Where(x => x.ADHDOrPsychostimulantsId == request.ADHDOrPsychostimulantsDto.ADHDOrPsychostimulantsId).FirstOrDefaultAsync();
                    if (aDHDOrPsychostimulants != null)
                    {
                        aDHDOrPsychostimulants.Adderall = request.ADHDOrPsychostimulantsDto.Adderall;
                        aDHDOrPsychostimulants.ConcertaOrMetadate = request.ADHDOrPsychostimulantsDto.ConcertaOrMetadate;
                        aDHDOrPsychostimulants.Dexedrine = request.ADHDOrPsychostimulantsDto.Dexedrine;
                        aDHDOrPsychostimulants.Focalin = request.ADHDOrPsychostimulantsDto.Focalin;
                        aDHDOrPsychostimulants.IntunivOrTenex = request.ADHDOrPsychostimulantsDto.IntunivOrTenex;
                        aDHDOrPsychostimulants.Nuvigil = request.ADHDOrPsychostimulantsDto.Nuvigil;
                        aDHDOrPsychostimulants.Provigil = request.ADHDOrPsychostimulantsDto.Provigil;
                        aDHDOrPsychostimulants.Qelbree = request.ADHDOrPsychostimulantsDto.Qelbree;
                        aDHDOrPsychostimulants.Ritalin = request.ADHDOrPsychostimulantsDto.Ritalin;
                        aDHDOrPsychostimulants.Strattera = request.ADHDOrPsychostimulantsDto.Strattera;
                        aDHDOrPsychostimulants.Vyvanse = request.ADHDOrPsychostimulantsDto.Vyvanse;

                        _dbContext.Set<ADHDOrPsychostimulants>().Update(aDHDOrPsychostimulants);
                        await _dbContext.SaveChangesAsync();
                    }

                    var tranquilizersOrAntiAnxietyAgents = await _dbContext.Set<TranquilizersOrAntiAnxietyAgents>().Where(x => x.TranquilizersOrAntiAnxietyAgentsId == request.TranquilizersOrAntiAnxietyAgentsDto.TranquilizersOrAntiAnxietyAgentsId).FirstOrDefaultAsync();
                    if (tranquilizersOrAntiAnxietyAgents != null)
                    {
                        tranquilizersOrAntiAnxietyAgents.Ativan = request.TranquilizersOrAntiAnxietyAgentsDto.Ativan;
                        tranquilizersOrAntiAnxietyAgents.Buspar = request.TranquilizersOrAntiAnxietyAgentsDto.Buspar;
                        tranquilizersOrAntiAnxietyAgents.Catapres = request.TranquilizersOrAntiAnxietyAgentsDto.Catapres;
                        tranquilizersOrAntiAnxietyAgents.Halcion = request.TranquilizersOrAntiAnxietyAgentsDto.Halcion;
                        tranquilizersOrAntiAnxietyAgents.Inderal = request.TranquilizersOrAntiAnxietyAgentsDto.Inderal;
                        tranquilizersOrAntiAnxietyAgents.Klonopin = request.TranquilizersOrAntiAnxietyAgentsDto.Klonopin;
                        tranquilizersOrAntiAnxietyAgents.Librium = request.TranquilizersOrAntiAnxietyAgentsDto.Librium;
                        tranquilizersOrAntiAnxietyAgents.Serax = request.TranquilizersOrAntiAnxietyAgentsDto.Serax;
                        tranquilizersOrAntiAnxietyAgents.Tenormin = request.TranquilizersOrAntiAnxietyAgentsDto.Tenormin;
                        tranquilizersOrAntiAnxietyAgents.Tranxene = request.TranquilizersOrAntiAnxietyAgentsDto.Tranxene;
                        tranquilizersOrAntiAnxietyAgents.Valium = request.TranquilizersOrAntiAnxietyAgentsDto.Valium;
                        tranquilizersOrAntiAnxietyAgents.Vistaril = request.TranquilizersOrAntiAnxietyAgentsDto.Vistaril;
                        tranquilizersOrAntiAnxietyAgents.Xanax = request.TranquilizersOrAntiAnxietyAgentsDto.Xanax;

                        _dbContext.Set<TranquilizersOrAntiAnxietyAgents>().Update(tranquilizersOrAntiAnxietyAgents);
                        await _dbContext.SaveChangesAsync();
                    }

                    var sedatives = await _dbContext.Set<Sedatives>().Where(x => x.SedativesId == request.SedativesDto.SedativesId).FirstOrDefaultAsync();
                    if (sedatives != null)
                    {
                        sedatives.Ambien = request.SedativesDto.Ambien;
                        sedatives.Belsomra = request.SedativesDto.Belsomra;
                        sedatives.Dayvigo = request.SedativesDto.Dayvigo;
                        sedatives.Desyrel = request.SedativesDto.Desyrel;
                        sedatives.Lunesta = request.SedativesDto.Lunesta;
                        sedatives.Quviviq = request.SedativesDto.Quviviq;
                        sedatives.Restoril = request.SedativesDto.Restoril;
                        sedatives.Rozerem = request.SedativesDto.Rozerem;
                        sedatives.Sonata = request.SedativesDto.Sonata;

                        _dbContext.Set<Sedatives>().Update(sedatives);
                        await _dbContext.SaveChangesAsync();
                    }

                    var cognitiveEnhancers = await _dbContext.Set<CognitiveEnhancers>().Where(x => x.CognitiveEnhancersId == request.CognitiveEnhancersDto.CognitiveEnhancersId).FirstOrDefaultAsync();
                    if (cognitiveEnhancers != null)
                    {
                        cognitiveEnhancers.Aricept = request.CognitiveEnhancersDto.Aricept;
                        cognitiveEnhancers.Axona = request.CognitiveEnhancersDto.Axona;
                        cognitiveEnhancers.Exelon = request.CognitiveEnhancersDto.Exelon;
                        cognitiveEnhancers.Namenda = request.CognitiveEnhancersDto.Namenda;
                        cognitiveEnhancers.Razadyne = request.CognitiveEnhancersDto.Razadyne;

                        _dbContext.Set<CognitiveEnhancers>().Update(cognitiveEnhancers);
                        await _dbContext.SaveChangesAsync();
                    }

                    var medicationOrAssistedTreatments = await _dbContext.Set<MedicationOrAssistedTreatments>().Where(x => x.MedicationOrAssistedTreatmentsId == request.MedicationOrAssistedTreatmentsDto.MedicationOrAssistedTreatmentsId).FirstOrDefaultAsync();
                    if (medicationOrAssistedTreatments != null)
                    {
                        medicationOrAssistedTreatments.Antabuse = request.MedicationOrAssistedTreatmentsDto.Antabuse;
                        medicationOrAssistedTreatments.Campral = request.MedicationOrAssistedTreatmentsDto.Campral;
                        medicationOrAssistedTreatments.Chantix = request.MedicationOrAssistedTreatmentsDto.Chantix;
                        medicationOrAssistedTreatments.SuboxoneOrSubutex = request.MedicationOrAssistedTreatmentsDto.SuboxoneOrSubutex;
                        medicationOrAssistedTreatments.Methadose = request.MedicationOrAssistedTreatmentsDto.Methadose;
                        medicationOrAssistedTreatments.VivitrolOrRevia = request.MedicationOrAssistedTreatmentsDto.VivitrolOrRevia;

                        _dbContext.Set<MedicationOrAssistedTreatments>().Update(medicationOrAssistedTreatments);
                        await _dbContext.SaveChangesAsync();
                    }

                    var otherPreviousPsychotropicMedication = await _dbContext.Set<Others>().Where(x => x.OtherPreviousPsychotropicMedicationId == request.OtherPreviousPsychotropicMedicationDto.OtherPreviousPsychotropicMedicationId).FirstOrDefaultAsync();
                    if (otherPreviousPsychotropicMedication != null)
                    {
                        otherPreviousPsychotropicMedication.OtherOne = request.OtherPreviousPsychotropicMedicationDto.OtherOne;
                        otherPreviousPsychotropicMedication.OtherTwo = request.OtherPreviousPsychotropicMedicationDto.OtherTwo;
                        otherPreviousPsychotropicMedication.OtherThree = request.OtherPreviousPsychotropicMedicationDto.OtherThree;
                        _dbContext.Set<Others>().Update(otherPreviousPsychotropicMedication);
                        await _dbContext.SaveChangesAsync();
                    }
                    await _dbContext.SaveChangesAsync();
                    return AppResponse.Success("", CommonMessageTemplates.UpdatedSuccessfully, HttpStatusCodes.OK);
                }
                return AppResponse.Fail("", CommonMessageTemplates.DoesNotExists, HttpStatusCodes.OK);
            }
        }

        public async Task<AppResponse<PreviousPsychotropicMedicationDto>> GetPreviousPsychotropicMedicationById(int ClientId)
        {
            PreviousPsychotropicMedicationDto response = new PreviousPsychotropicMedicationDto();
            response = await _dbContext.Set<PreviousPsychotropicMedicationMaster>().Where(x => x.ClientId == ClientId).Select(data => new PreviousPsychotropicMedicationDto()
            {
                PreviousPsychotropicMedicationMasterId = data.PreviousPsychotropicMedicationMasterId,
                ClientId = data.ClientId,
                DeniesPsychotropicMedication = data.DeniesPsychotropicMedication
            }).FirstOrDefaultAsync();

            if (response != null)
            {
                var commonAntidepressants = await _dbContext.Set<CommonAntidepressants>().Where(x => x.PreviousPsychotropicMedicationMasterId == response.PreviousPsychotropicMedicationMasterId).FirstOrDefaultAsync();
                response.CommonAntidepressantsDto = commonAntidepressants.Adapt<CommonAntidepressantsDto>();

                var lessCommonAntidepressants = await _dbContext.Set<LessCommonAntidepressants>().Where(x => x.PreviousPsychotropicMedicationMasterId == response.PreviousPsychotropicMedicationMasterId).FirstOrDefaultAsync();
                response.LessCommonAntidepressantsDto = lessCommonAntidepressants.Adapt<LessCommonAntidepressantsDto>();

                var moodStabilizersOrAnticonvulsants = await _dbContext.Set<MoodStabilizersOrAnticonvulsants>().Where(x => x.PreviousPsychotropicMedicationMasterId == response.PreviousPsychotropicMedicationMasterId).FirstOrDefaultAsync();
                response.MoodStabilizersOrAnticonvulsantsDto = moodStabilizersOrAnticonvulsants.Adapt<MoodStabilizersOrAnticonvulsantsDto>();

                var moodStabilizersAntipsychotics = await _dbContext.Set<MoodStabilizersAntipsychotics>().Where(x => x.PreviousPsychotropicMedicationMasterId == response.PreviousPsychotropicMedicationMasterId).FirstOrDefaultAsync();
                response.MoodStabilizersAntipsychoticsDto = moodStabilizersAntipsychotics.Adapt<MoodStabilizersAntipsychoticsDto>();

                var aDHDOrPsychostimulants = await _dbContext.Set<ADHDOrPsychostimulants>().Where(x => x.PreviousPsychotropicMedicationMasterId == response.PreviousPsychotropicMedicationMasterId).FirstOrDefaultAsync();
                response.ADHDOrPsychostimulantsDto = aDHDOrPsychostimulants.Adapt<ADHDOrPsychostimulantsDto>();

                var tranquilizersOrAntiAnxietyAgents = await _dbContext.Set<TranquilizersOrAntiAnxietyAgents>().Where(x => x.PreviousPsychotropicMedicationMasterId == response.PreviousPsychotropicMedicationMasterId).FirstOrDefaultAsync();
                response.TranquilizersOrAntiAnxietyAgentsDto = tranquilizersOrAntiAnxietyAgents.Adapt<TranquilizersOrAntiAnxietyAgentsDto>();

                var sedatives = await _dbContext.Set<Sedatives>().Where(x => x.PreviousPsychotropicMedicationMasterId == response.PreviousPsychotropicMedicationMasterId).FirstOrDefaultAsync();
                response.SedativesDto = sedatives.Adapt<SedativesDto>();

                var cognitiveEnhancers = await _dbContext.Set<CognitiveEnhancers>().Where(x => x.PreviousPsychotropicMedicationMasterId == response.PreviousPsychotropicMedicationMasterId).FirstOrDefaultAsync();
                response.CognitiveEnhancersDto = cognitiveEnhancers.Adapt<CognitiveEnhancersDto>();

                var medicationOrAssistedTreatments = await _dbContext.Set<MedicationOrAssistedTreatments>().Where(x => x.PreviousPsychotropicMedicationMasterId == response.PreviousPsychotropicMedicationMasterId).FirstOrDefaultAsync();
                response.MedicationOrAssistedTreatmentsDto = medicationOrAssistedTreatments.Adapt<MedicationOrAssistedTreatmentsDto>();

                var otherPreviousPsychotropicMedication = await _dbContext.Set<Others>().Where(x => x.PreviousPsychotropicMedicationMasterId == response.PreviousPsychotropicMedicationMasterId).FirstOrDefaultAsync();
                response.OtherPreviousPsychotropicMedicationDto = otherPreviousPsychotropicMedication.Adapt<OtherPreviousPsychotropicMedicationDto>();

                return AppResponse.Success(response, CommonMessageTemplates.Found, HttpStatusCodes.OK);
            }
            else
            {
                return AppResponse.Success(response, CommonMessageTemplates.NotFound, HttpStatusCodes.OK);
            }
        }
    }
}
