namespace BeautyPlanner.BookingService.UnitTests.Builders;

public class LookupResultsBuilder
{
    private Guid _clientVanityId = Guid.Empty;
    private Guid _salonVanityId = Guid.Empty;
    private Guid _professionVanityId = Guid.Empty;

    public LookupResultsBuilder WithClientId(Guid clientVanityId)
    {
        _clientVanityId = clientVanityId;
        return this;
    }

    public LookupResultsBuilder WithSalonId(Guid salonVanityId)
    {
        _salonVanityId = salonVanityId;
        return this;
    }

    public LookupResultsBuilder WithProfessionId(Guid professionVanityId)
    {
        _professionVanityId = professionVanityId;
        return this;
    }

    public ClientLookupResult BuildClientLookupResult()
    {
        return new ClientLookupResult(_clientVanityId, "ClientName", "ClientSurname");
    }

    public StaffLookupResult BuildStaffMemberLookupResult()
    {
        var availabilityPeriods = new List<AvailabilityPeriodLookupResult>
        {
            new(111, Guid.Empty, DayOfWeek.Monday, new TimeSpan(8, 0, 0), new TimeSpan(14, 0, 0)),
            new(222, Guid.Empty, DayOfWeek.Tuesday, new TimeSpan(14, 0, 0), new TimeSpan(20, 0, 0))
        };

        return new StaffLookupResult(Guid.Empty, "StaffName", "StafSurname", _professionVanityId, availabilityPeriods);
    }

    public TreatmentLookupResult BuildTreatmentLookupResult()
    {
        return new TreatmentLookupResult(Guid.Empty, "Treatment 1", 50M, 30, _professionVanityId, _salonVanityId);
    }
}
