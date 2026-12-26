namespace BeautyPlanner.BookingService.Application.Services;

public class AppointmentManagementService : IAppointmentManagementService
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IApiLookupService _apiLookupService;

    public AppointmentManagementService(IAppointmentRepository repository, IUnitOfWork unitOfWork, IApiLookupService apiLookupService)
    {
        _appointmentRepository = repository;
        _unitOfWork = unitOfWork;
        _apiLookupService = apiLookupService;
    }

    public async Task<Result<AppointmentResult>> CreateAppointmentAsync(CreateAppointmentModel model)
    {
        var client = await _apiLookupService.GetClientAsync(model.ClientId);
        if (client is null)
        {
            return Result<AppointmentResult>.Failure("Client does not exist");
        }

        var staffMember = await _apiLookupService.GetStaffMemberAsync(model.StaffMemberId);
        if (staffMember is null)
        {
            return Result<AppointmentResult>.Failure("Staff member does not exist");
        }

        var treatment = await _apiLookupService.GetTreatmentAsync(model.TreatmentId);
        if (treatment is null)
        {
            return Result<AppointmentResult>.Failure("Treatment does not exist");
        }

        // profession validation
        if (staffMember.ProfessionId != treatment.ProfessionId)
        {
            return Result<AppointmentResult>.Failure("Staff member cannot perform the treatment");
        }

        // salon can perform the treatment
        if (treatment.SalonId != model.SalonId)
        {
            return Result<AppointmentResult>.Failure("Salon cannot perform the treatment");
        }

        // staff available
        if (!IsStaffAvailable(staffMember, model.Period))
        {
            return Result<AppointmentResult>.Failure($"Staff not available at selected period ({model.Period})");
        }

        // overlapping appointments
        var conflictAppointment = await _appointmentRepository.GetAppointmentByPeriodAsync(model.Period);
        if (conflictAppointment is not null)
        {
            return Result<AppointmentResult>.Failure($"The selected time conflicts with an existing appointment ({model.Period})");
        }

        // treatment period
        if (model.Period.Duration.TotalMinutes != treatment.DurationInMinutes)
        {
            return Result<AppointmentResult>.Failure($"The appointment duration does not match the treatment");
        }

        var appointment = new Appointment(model.Period, model.ClientId, model.StaffMemberId, model.TreatmentId, model.SalonId);

        await _appointmentRepository.AddAsync(appointment);
        await _unitOfWork.SaveChangesAsync();

        return Result<AppointmentResult>.Success(MapToResult(appointment));
    }

    public async Task<Result> UpdateAppointmentAsync(UpdateAppointmentModel model)
    {
        var appointment = await GetAppointmentOrThrowAsync(model.VanityId);

        appointment.Update(model.Period, model.ClientId, model.StaffMemberId, model.TreatmentId);
        _appointmentRepository.Update(appointment);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success();
    }

    public async Task ConfirmAppointmentAsync(Guid vanityId)
    {
        var appointment = await GetAppointmentOrThrowAsync(vanityId);

        appointment.Confirm();
        _appointmentRepository.Update(appointment);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task CancelAppointmentByClientAsync(Guid vanityId)
    {
        var appointment = await GetAppointmentOrThrowAsync(vanityId);

        appointment.ClientCancel();
        _appointmentRepository.Update(appointment);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task CancelAppointmentByStaffAsync(Guid vanityId)
    {
        var appointment = await GetAppointmentOrThrowAsync(vanityId);

        appointment.StaffCancel();
        _appointmentRepository.Update(appointment);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task CompleteAppointmentAsync(Guid vanityId)
    {
        var appointment = await GetAppointmentOrThrowAsync(vanityId);

        appointment.Complete();
        _appointmentRepository.Update(appointment);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<Result<AppointmentResult>> GetAppointmentAsync(int id)
    {
        var appointment = await _appointmentRepository.GetByIdAsync(id) ?? throw new NotFoundException("Appointment", id);

        return Result<AppointmentResult>.Success(MapToResult(appointment));
    }

    public async Task<Result<AppointmentResult>> GetAppointmentAsync(Guid vanityId)
    {
        var appointment = await GetAppointmentOrThrowAsync(vanityId);

        return Result<AppointmentResult>.Success(MapToResult(appointment));
    }

    public async Task<Result<List<AppointmentResult>>> GetAppointmentsAsync()
    {
        var appointment = await _appointmentRepository.ListAsync();

        return Result<List<AppointmentResult>>.Success(appointment.Select(MapToResult).ToList());
    }

    public async Task<Result<List<AppointmentResult>>> GetAppointmentsByClientAsync(Guid clientVanityId)
    {
        var appointments = await _appointmentRepository.ListAsync();

        return Result<List<AppointmentResult>>.Success(appointments.Where(a => a.ClientId == clientVanityId).Select(MapToResult).ToList());
    }

    private static AppointmentResult MapToResult(Appointment appointment)
    {
        return new AppointmentResult(
            appointment.Id,
            appointment.VanityId,
            appointment.Period,
            appointment.Status,
            appointment.ClientId,
            appointment.StaffMemberId,
            appointment.TreatmentId,
            appointment.SalonId
        );
    }

    private async Task<Appointment> GetAppointmentOrThrowAsync(Guid vanityId)
    {
        return await _appointmentRepository.GetByVanityIdAsync(vanityId) ?? throw new NotFoundException("Appointment", vanityId);
    }

    private static bool IsStaffAvailable(StaffLookupResult staffMember, TimeRange requestedPeriod)
    {
        var requestDay = requestedPeriod.StartTime.DayOfWeek;

        return staffMember.AvailabilityPeriods.Any(ap => ap.DayOfWeek == requestDay
                                                         && requestedPeriod.StartTime.TimeOfDay >= ap.StartTime
                                                         && requestedPeriod.EndTime.TimeOfDay <= ap.EndTime);
    }
}
