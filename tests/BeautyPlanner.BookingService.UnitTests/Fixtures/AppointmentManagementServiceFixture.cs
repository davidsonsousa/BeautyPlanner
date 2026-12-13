namespace BeautyPlanner.BookingService.UnitTests.Fixtures;

public class AppointmentManagementServiceFixture
{
    public Mock<IAppointmentRepository> RepositoryMock { get; } = new();
    public Mock<IUnitOfWork> UnitOfWorkMock { get; } = new();
    public Mock<IApiLookupService> ApiLookupServiceMock { get; } = new();
    public AppointmentManagementService Sut { get; }

    public AppointmentManagementServiceFixture()
    {
        Sut = new AppointmentManagementService(RepositoryMock.Object, UnitOfWorkMock.Object, ApiLookupServiceMock.Object);
    }

    public void GivenClientExists()
    {
        ApiLookupServiceMock.Setup(x => x.GetClientAsync(It.IsAny<Guid>()))
                            .ReturnsAsync(new LookupResultsBuilder().BuildClientLookupResult());
    }

    public void GivenClientDoesNotExist()
    {
        ApiLookupServiceMock.Setup(x => x.GetClientAsync(It.IsAny<Guid>()))
                            .ReturnsAsync((ClientLookupResult?)null);
    }

    public void GivenStaffMemberExists(Guid professionId)
    {
        ApiLookupServiceMock.Setup(x => x.GetStaffMemberAsync(It.IsAny<Guid>()))
                            .ReturnsAsync(new LookupResultsBuilder().WithProfessionId(professionId)
                                                                    .BuildStaffMemberLookupResult());
    }

    public void GivenStaffMemberDoesNotExist()
    {
        ApiLookupServiceMock.Setup(x => x.GetStaffMemberAsync(It.IsAny<Guid>()))
                            .ReturnsAsync((StaffLookupResult?)null);
    }

    public void GivenTreatmentExists(Guid professionId, Guid salonId)
    {
        ApiLookupServiceMock.Setup(x => x.GetTreatmentAsync(It.IsAny<Guid>()))
                            .ReturnsAsync(new LookupResultsBuilder().WithProfessionId(professionId)
                                                                    .WithSalonId(salonId)
                                                                    .BuildTreatmentLookupResult());
    }

    public void GivenTreatmentDoesNotExist()
    {
        ApiLookupServiceMock.Setup(x => x.GetTreatmentAsync(It.IsAny<Guid>()))
                            .ReturnsAsync((TreatmentLookupResult?)null);
    }

    public void GivenNoConflictingAppointment()
    {
        RepositoryMock.Setup(x => x.GetAppointmentByPeriodAsync(It.IsAny<TimeRange>()))
                      .ReturnsAsync((Appointment?)null);
    }

    public void GivenConflictingAppointment()
    {
        RepositoryMock.Setup(x => x.GetAppointmentByPeriodAsync(It.IsAny<TimeRange>()))
                      .ReturnsAsync(new AppointmentBuilder().Build());
    }

    public void GivenAppointmentCanBeSaved()
    {
        RepositoryMock.Setup(x => x.AddAsync(It.IsAny<Appointment>()))
                      .Returns(Task.CompletedTask);

        UnitOfWorkMock.Setup(x => x.SaveChangesAsync())
                      .ReturnsAsync(1);
    }

    public void GivenAppointmentExists()
    {
        RepositoryMock.Setup(x => x.GetByVanityIdAsync(It.IsAny<Guid>()))
                      .ReturnsAsync(new AppointmentBuilder().Build());
    }

    public void GivenAppointmentStarted()
    {
        RepositoryMock.Setup(x => x.GetByVanityIdAsync(It.IsAny<Guid>()))
                      .ReturnsAsync(new AppointmentBuilder().BuildStarted());
    }

    public void GivenAppointmentDoesNotExist()
    {
        RepositoryMock.Setup(x => x.GetByVanityIdAsync(It.IsAny<Guid>()))
                      .ReturnsAsync((Appointment?)null);
    }

    public void GivenAppointmentExistsById()
    {
        RepositoryMock.Setup(x => x.GetByIdAsync(It.IsAny<int>()))
                      .ReturnsAsync(new AppointmentBuilder().Build());
    }

    public void GivenAppointmentDoesNotExistById()
    {
        RepositoryMock.Setup(x => x.GetByIdAsync(It.IsAny<int>()))
                      .ReturnsAsync((Appointment?)null);
    }

    public void GivenAppointmentsExist()
    {
        RepositoryMock.Setup(x => x.ListAsync())
                      .ReturnsAsync(new List<Appointment> { new AppointmentBuilder().Build() });
    }

    public void GivenNoAppointments()
    {
        RepositoryMock.Setup(x => x.ListAsync())
                      .ReturnsAsync(new List<Appointment>());
    }

    public void VerifyClientLookup()
    {
        ApiLookupServiceMock.Verify(x => x.GetClientAsync(It.IsAny<Guid>()), Times.Once);
    }

    public void VerifyStaffMemberLookup()
    {
        ApiLookupServiceMock.Verify(x => x.GetStaffMemberAsync(It.IsAny<Guid>()), Times.Once);
    }

    public void VerifyTreatmentLookup()
    {
        ApiLookupServiceMock.Verify(x => x.GetTreatmentAsync(It.IsAny<Guid>()), Times.Once);
    }

    public void VerifyRequiredLookups()
    {
        VerifyClientLookup();
        VerifyStaffMemberLookup();
        VerifyTreatmentLookup();
    }

    public void VerifyPeriodWasChecked()
    {
        RepositoryMock.Verify(x => x.GetAppointmentByPeriodAsync(It.IsAny<TimeRange>()), Times.Once);
    }

    public void VerifyAppointmentCreated()
    {
        RepositoryMock.Verify(x => x.AddAsync(It.IsAny<Appointment>()), Times.Once);
        UnitOfWorkMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    public void VerifyAppointmentWasNotCreated()
    {
        RepositoryMock.Verify(x => x.AddAsync(It.IsAny<Appointment>()), Times.Never);
        UnitOfWorkMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    public void VerifyAppointmentUpdated()
    {
        RepositoryMock.Verify(x => x.Update(It.IsAny<Appointment>()), Times.Once);
        UnitOfWorkMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }
}
