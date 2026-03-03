namespace App.Common.Constants
{
    public enum TicketPriority
    {
        High = 1,
        Medium = 2,
        Low = 3
    }

    public enum TicketCategory
    {
        Accounting = 1,
        Appeals = 2,
        Balance_Bills = 3,
        Claim = 4,
        Platform_Transfer = 5,
    }

    public enum TicketStatus
    {
        Pending = 1,
        In_progress = 2,
        Closed = 3,
    }
    public enum ProgressNoteTypeEnum
    {
        DischargeNote = 1,
        LateCancellationNote = 2,
        MiscellaneousNote = 3,
        PsychiatricEvaluationNote = 4,
        PsychiatricProgessNote = 5,
        TherapyIntakeNote = 6,
        TherapyProgressNote = 7,
        TreatmentNote = 8,
        TelephoneEncounterNote = 9
    }

    public enum ProgressNoteStausEnum
    {
        InProgress,
        Pending,
        Completed
    }
    public enum RecurrenceType
    {
        Day,
        Week//,
        //Month,
        //Year,
        //Custom
    }

}
