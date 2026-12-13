namespace BeautyPlanner.BookingService.UnitTests.Application.Services;

public class AppointmentManagementServiceTests
{
    private readonly AppointmentManagementServiceFixture _fixture;

    public AppointmentManagementServiceTests()
    {
        _fixture = new AppointmentManagementServiceFixture();
    }

    [Trait("Category", "Create")]
    [Fact]
    public async Task CreateAppointmentAsync_Should_CreateTenant_When_ModelIsValid()
    {
        // Arrange
        var clientId = Guid.NewGuid();
        var salonId = Guid.NewGuid();
        var professionId = Guid.NewGuid();

        var model = new AppointmentBuilder().WithClientId(clientId)
                                            .WithSalonId(salonId)
                                            .BuildCreateModel();

        _fixture.GivenClientExists();
        _fixture.GivenStaffMemberExists(professionId);
        _fixture.GivenTreatmentExists(professionId, salonId);
        _fixture.GivenNoConflictingAppointment();

        // Act
        var result = await _fixture.Sut.CreateAppointmentAsync(model);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(AppointmentStatus.Created, result.Value.Status);

        _fixture.VerifyRequiredLookups();
        _fixture.VerifyPeriodWasChecked();
        _fixture.VerifyAppointmentCreated();
    }

    [Trait("Category", "Create")]
    [Fact]
    public async Task CreateAppointmentAsync_Should_ReturnFailure_When_ClientDoesNotExist()
    {
        // Arrange
        var clientId = Guid.NewGuid();
        var salonId = Guid.NewGuid();

        var model = new AppointmentBuilder().WithClientId(clientId)
                                            .WithSalonId(salonId)
                                            .BuildCreateModel();

        _fixture.GivenClientDoesNotExist();

        // Act
        var result = await _fixture.Sut.CreateAppointmentAsync(model);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Null(result.Value);
        Assert.Equal("Client does not exist", result.Error);

        _fixture.VerifyClientLookup();
        _fixture.VerifyAppointmentWasNotCreated();
    }

    [Trait("Category", "Create")]
    [Fact]
    public async Task CreateAppointmentAsync_Should_ReturnFailure_When_StaffMemberDoesNotExist()
    {
        // Arrange
        var clientId = Guid.NewGuid();
        var salonId = Guid.NewGuid();

        var model = new AppointmentBuilder().WithClientId(clientId)
                                            .WithSalonId(salonId)
                                            .BuildCreateModel();

        _fixture.GivenClientExists();
        _fixture.GivenStaffMemberDoesNotExist();

        // Act
        var result = await _fixture.Sut.CreateAppointmentAsync(model);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Null(result.Value);
        Assert.Equal("Staff member does not exist", result.Error);

        _fixture.VerifyClientLookup();
        _fixture.VerifyStaffMemberLookup();
        _fixture.VerifyAppointmentWasNotCreated();
    }

    [Trait("Category", "Create")]
    [Fact]
    public async Task CreateAppointmentAsync_Should_ReturnFailure_When_TreatmentDoesNotExist()
    {
        // Arrange
        var clientId = Guid.NewGuid();
        var salonId = Guid.NewGuid();
        var professionId = Guid.NewGuid();

        var model = new AppointmentBuilder().WithClientId(clientId)
                                            .WithSalonId(salonId)
                                            .BuildCreateModel();

        _fixture.GivenClientExists();
        _fixture.GivenStaffMemberExists(professionId);
        _fixture.GivenTreatmentDoesNotExist();

        // Act
        var result = await _fixture.Sut.CreateAppointmentAsync(model);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Null(result.Value);
        Assert.Equal("Treatment does not exist", result.Error);

        _fixture.VerifyClientLookup();
        _fixture.VerifyStaffMemberLookup();
        _fixture.VerifyTreatmentLookup();
        _fixture.VerifyAppointmentWasNotCreated();
    }

    [Trait("Category", "Create")]
    [Fact]
    public async Task CreateAppointmentAsync_Should_ReturnFailure_When_SalonCannotPerformTreatment()
    {
        // Arrange
        var clientId = Guid.NewGuid();
        var salonId = Guid.NewGuid();
        var professionId = Guid.NewGuid();

        var model = new AppointmentBuilder().WithClientId(clientId)
                                            .WithSalonId(salonId)
                                            .BuildCreateModel();

        _fixture.GivenClientExists();
        _fixture.GivenStaffMemberExists(professionId);
        _fixture.GivenTreatmentExists(professionId, Guid.NewGuid());

        // Act
        var result = await _fixture.Sut.CreateAppointmentAsync(model);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Null(result.Value);
        Assert.Equal("Salon cannot perform the treatment", result.Error);

        _fixture.VerifyRequiredLookups();
        _fixture.VerifyAppointmentWasNotCreated();
    }

    [Trait("Category", "Create")]
    [Fact]
    public async Task CreateAppointmentAsync_Should_ReturnFailure_When_StaffIsNotAvailable()
    {
        // Arrange
        var clientId = Guid.NewGuid();
        var salonId = Guid.NewGuid();
        var professionId = Guid.NewGuid();
        var timeRange = new TimeRange(new DateTime(2026, 11, 25, 10, 0, 0), new DateTime(2026, 11, 25, 10, 30, 0));


        var model = new AppointmentBuilder().WithClientId(clientId)
                                            .WithSalonId(salonId)
                                            .WithTimeRange(timeRange)
                                            .BuildCreateModel();

        _fixture.GivenClientExists();
        _fixture.GivenStaffMemberExists(professionId);
        _fixture.GivenTreatmentExists(professionId, salonId);

        // Act
        var result = await _fixture.Sut.CreateAppointmentAsync(model);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Null(result.Value);
        Assert.Equal($"Staff not available at selected period ({model.Period})", result.Error);

        _fixture.VerifyRequiredLookups();
        _fixture.VerifyAppointmentWasNotCreated();
    }

    [Trait("Category", "Create")]
    [Fact]
    public async Task CreateAppointmentAsync_Should_ReturnFailure_When_OverlappingAppointments()
    {
        // Arrange
        var clientId = Guid.NewGuid();
        var salonId = Guid.NewGuid();
        var professionId = Guid.NewGuid();

        var model = new AppointmentBuilder().WithClientId(clientId)
                                            .WithSalonId(salonId)
                                            .BuildCreateModel();

        _fixture.GivenClientExists();
        _fixture.GivenStaffMemberExists(professionId);
        _fixture.GivenTreatmentExists(professionId, salonId);
        _fixture.GivenConflictingAppointment();

        // Act
        var result = await _fixture.Sut.CreateAppointmentAsync(model);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Null(result.Value);
        Assert.Equal($"The selected time conflicts with an existing appointment ({model.Period})", result.Error);

        _fixture.VerifyRequiredLookups();
        _fixture.VerifyPeriodWasChecked();
        _fixture.VerifyAppointmentWasNotCreated();
    }

    [Trait("Category", "Create")]
    [Fact]
    public async Task CreateAppointmentAsync_Should_ReturnFailure_When_DurationDoesNotMatchTreatment()
    {
        // Arrange
        var clientId = Guid.NewGuid();
        var salonId = Guid.NewGuid();
        var professionId = Guid.NewGuid();
        var timeRange = new TimeRange(new DateTime(2026, 11, 23, 10, 0, 0), new DateTime(2026, 11, 23, 10, 45, 0));

        var model = new AppointmentBuilder().WithClientId(clientId)
                                            .WithSalonId(salonId)
                                            .WithTimeRange(timeRange)
                                            .BuildCreateModel();

        _fixture.GivenClientExists();
        _fixture.GivenStaffMemberExists(professionId);
        _fixture.GivenTreatmentExists(professionId, salonId);
        _fixture.GivenNoConflictingAppointment();

        // Act
        var result = await _fixture.Sut.CreateAppointmentAsync(model);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Null(result.Value);
        Assert.Equal($"The appointment duration does not match the treatment", result.Error);

        _fixture.VerifyRequiredLookups();
        _fixture.VerifyPeriodWasChecked();
        _fixture.VerifyAppointmentWasNotCreated();
    }
}
