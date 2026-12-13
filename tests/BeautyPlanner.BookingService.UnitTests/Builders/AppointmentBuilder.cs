namespace BeautyPlanner.BookingService.UnitTests.Builders;

public class AppointmentBuilder
{
    private readonly int _id = 999;
    private readonly Guid _vanityId = Guid.Empty;
    private readonly Guid _treatmentVanityId = Guid.Empty;
    private readonly Guid _staffMemberVanityId = Guid.Empty;
    private Guid _clientVanityId = Guid.Empty;
    private Guid _salonVanityId = Guid.Empty;
    private TimeRange _timeRange = new(new DateTime(2026, 11, 23, 10, 0, 0), new DateTime(2026, 11, 23, 10, 30, 0));
    private AppointmentStatus _status = AppointmentStatus.Created;

    public AppointmentBuilder WithTimeRange(TimeRange timerange)
    {
        _timeRange = timerange;
        return this;
    }

    public AppointmentBuilder WithClientId(Guid clientVanityId)
    {
        _clientVanityId = clientVanityId;
        return this;
    }

    public AppointmentBuilder WithSalonId(Guid salonVanityId)
    {
        _salonVanityId = salonVanityId;
        return this;
    }

    public AppointmentBuilder WithStatus(AppointmentStatus status)
    {
        _status = status;
        return this;
    }

    public Appointment Build()
    {
        return new Appointment(_timeRange, _clientVanityId, _staffMemberVanityId, _treatmentVanityId, _salonVanityId);
    }

    public Appointment BuildStarted()
    {
        var appointment = Build();
        appointment.Confirm();
        appointment.Start();

        return appointment;
    }

    public CreateAppointmentModel BuildCreateModel()
    {
        return new CreateAppointmentModel(_timeRange, AppointmentStatus.Created, _clientVanityId, _staffMemberVanityId, _treatmentVanityId, _salonVanityId);
    }

    public UpdateAppointmentModel BuildUpdateModel()
    {
        return new UpdateAppointmentModel(_id, _vanityId, _timeRange, _status, _clientVanityId, _staffMemberVanityId, _treatmentVanityId, _salonVanityId);
    }
}
