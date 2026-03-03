using System.Collections.Generic;

namespace App.Core.Models.Agency.ClientDetails
{
    public class ClientAddressContactDto
    {

        public int ClientAddressContactInfoId { get; set; }
        public int ClientId { get; set; }
        public string PrimaryAddress { get; set; } = string.Empty;
        public string AptOrUnit { get; set; } = string.Empty;
        public string CityName { get; set; } = string.Empty;
        public int? StateId { get; set; }
        public string? ZipCode { get; set; }
        public ClientsMailingAddressDto? ClientsMailingAddressDto { get; set; }
        public List<ClientsContactInfoDto>? ClientsContactInfoDto { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public string PrimaryAction { get; set; }
        public string ScreenName { get; set; }


    }
    public class ClientsMailingAddressDto
    {
        // primary key
        public int? ClientMailingAddressId { get; set; }
        public int? ClientId { get; set; }
        public string MailingAddress { get; set; } = string.Empty;
        public string MailingAptOrUnit { get; set; } = string.Empty;
        public string MailingCityName { get; set; } = string.Empty;
        public int? MailingStateId { get; set; }
        public string MailingZipCode { get; set; } = string.Empty;
        public string MailingAction { get; set; }
        public bool? SameAsPrimaryAddress { get; set; }

    }
    public class ClientsContactInfoDto
    {
        public int ClientContactInfoId { get; set; }
        public int? ClientId { get; set; }
        public int? ContactTypeId { get; set; }
        public int? SecondaryContactTypeId { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string? SecondaryPhone { get; set; } = string.Empty;
        public int? PreferenceId { get; set; }
        public string PrimaryEmail { get; set; } = string.Empty;
        public string? SecondaryEmail { get; set; } = string.Empty;
        public string? AppointmentRemindersId { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
    }



}