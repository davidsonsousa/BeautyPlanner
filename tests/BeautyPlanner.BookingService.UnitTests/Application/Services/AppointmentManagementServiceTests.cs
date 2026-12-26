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
    public async Task CreateAppointment_Should_CreateTenant_When_ModelIsValid()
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
    public async Task CreateAppointment_Should_ReturnFailure_When_ClientDoesNotExist()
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
    public async Task CreateAppointment_Should_ReturnFailure_When_StaffMemberDoesNotExist()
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
    public async Task CreateAppointment_Should_ReturnFailure_When_TreatmentDoesNotExist()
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
    public async Task CreateAppointment_Should_ReturnFailure_When_SalonCannotPerformTreatment()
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
    public async Task CreateAppointment_Should_ReturnFailure_When_StaffIsNotAvailable()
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
    public async Task CreateAppointment_Should_ReturnFailure_When_OverlappingAppointments()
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
    public async Task CreateAppointment_Should_ReturnFailure_When_DurationDoesNotMatchTreatment()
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

    [Trait("Category", "Create")]
    [Fact]
    public async Task CreateAppointmentAsync_Should_ReturnFailure_When_StaffCannotPerformTreatment()
    {
        // Arrange
        var model = new AppointmentBuilder().WithClientId(Guid.NewGuid())
                                            .WithSalonId(Guid.NewGuid())
                                            .BuildCreateModel();

        _fixture.GivenClientExists();
        _fixture.GivenStaffMemberExists(Guid.NewGuid());
        _fixture.GivenTreatmentExists(Guid.NewGuid(), model.SalonId);

        // Act
        var result = await _fixture.Sut.CreateAppointmentAsync(model);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Staff member cannot perform the treatment", result.Error);

        _fixture.VerifyRequiredLookups();
        _fixture.VerifyAppointmentWasNotCreated();
    }

    [Trait("Category", "Create")]
    [Fact]
    public async Task CreateAppointmentAsync_Should_ReturnFailure_When_PeriodStartsBeforeAvailability()
    {
        // Arrange
        var professionId = Guid.NewGuid();

        var timeRange = new TimeRange(new DateTime(2026, 11, 23, 7, 0, 0), new DateTime(2026, 11, 23, 7, 30, 0));
        var model = new AppointmentBuilder().WithClientId(Guid.NewGuid())
                                            .WithSalonId(Guid.NewGuid())
                                            .WithTimeRange(timeRange)
                                            .BuildCreateModel();

        _fixture.GivenClientExists();
        _fixture.GivenStaffMemberExists(professionId);
        _fixture.GivenTreatmentExists(professionId, model.SalonId);

        // Act
        var result = await _fixture.Sut.CreateAppointmentAsync(model);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal($"Staff not available at selected period ({model.Period})", result.Error);

        _fixture.VerifyRequiredLookups();
        _fixture.VerifyAppointmentWasNotCreated();
    }

    [Trait("Category", "Create")]
    [Fact]
    public async Task CreateAppointmentAsync_Should_ReturnFailure_When_PeriodEndsAfterAvailability()
    {
        // Arrange
        var professionId = Guid.NewGuid();

        var timeRange = new TimeRange(new DateTime(2026, 11, 23, 13, 45, 0), new DateTime(2026, 11, 23, 14, 15, 0));
        var model = new AppointmentBuilder().WithClientId(Guid.NewGuid())
                                            .WithSalonId(Guid.NewGuid())
                                            .WithTimeRange(timeRange)
                                            .BuildCreateModel();

        _fixture.GivenClientExists();
        _fixture.GivenStaffMemberExists(professionId);
        _fixture.GivenTreatmentExists(professionId, model.SalonId);

        // Act
        var result = await _fixture.Sut.CreateAppointmentAsync(model);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal($"Staff not available at selected period ({model.Period})", result.Error);

        _fixture.VerifyRequiredLookups();
        _fixture.VerifyAppointmentWasNotCreated();
    }

    [Trait("Category", "Update")]
    [Fact]
    public async Task UpdateAppointmentAsync_Should_Update_When_AppointmentExists()
    {
        // Arrange
        _fixture.GivenAppointmentExists();
        var model = new AppointmentBuilder().BuildUpdateModel();

        // Act
        var result = await _fixture.Sut.UpdateAppointmentAsync(model);

        // Assert
        Assert.True(result.IsSuccess);
        _fixture.VerifyAppointmentUpdated();
    }

    [Trait("Category", "Update")]
    [Fact]
    public async Task UpdateAppointmentAsync_Should_Throw_When_AppointmentDoesNotExist()
    {
        // Arrange
        _fixture.GivenAppointmentDoesNotExist();
        var model = new AppointmentBuilder().BuildUpdateModel();

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _fixture.Sut.UpdateAppointmentAsync(model));
    }

    [Trait("Category", "Confirm")]
    [Fact]
    public async Task ConfirmAppointmentAsync_Should_Confirm_When_AppointmentExists()
    {
        // Arrange
        _fixture.GivenAppointmentExists();

        // Act
        await _fixture.Sut.ConfirmAppointmentAsync(Guid.NewGuid());

        // Assert
        _fixture.VerifyAppointmentUpdated();
    }

    [Trait("Category", "Confirm")]
    [Fact]
    public async Task ConfirmAppointmentAsync_Should_Throw_When_AppointmentDoesNotExist()
    {
        // Arrange
        _fixture.GivenAppointmentDoesNotExist();

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _fixture.Sut.ConfirmAppointmentAsync(Guid.NewGuid()));
    }

    [Trait("Category", "Cancel")]
    [Fact]
    public async Task CancelAppointmentByClientAsync_Should_Cancel_When_AppointmentExists()
    {
        // Arrange
        _fixture.GivenAppointmentExists();

        // Act
        await _fixture.Sut.CancelAppointmentByClientAsync(Guid.NewGuid());

        // Assert
        _fixture.VerifyAppointmentUpdated();
    }

    [Trait("Category", "Cancel")]
    [Fact]
    public async Task CancelAppointmentByClientAsync_Should_Throw_When_AppointmentDoesNotExist()
    {
        // Arrange
        _fixture.GivenAppointmentDoesNotExist();

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _fixture.Sut.CancelAppointmentByClientAsync(Guid.NewGuid()));
    }

    [Trait("Category", "Cancel")]
    [Fact]
    public async Task CancelAppointmentByStaffAsync_Should_Cancel_When_AppointmentExists()
    {
        // Arrange
        _fixture.GivenAppointmentExists();

        // Act
        await _fixture.Sut.CancelAppointmentByStaffAsync(Guid.NewGuid());

        // Assert
        _fixture.VerifyAppointmentUpdated();
    }

    [Trait("Category", "Cancel")]
    [Fact]
    public async Task CancelAppointmentByStaffAsync_Should_Throw_When_AppointmentDoesNotExist()
    {
        // Arrange
        _fixture.GivenAppointmentDoesNotExist();

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _fixture.Sut.CancelAppointmentByStaffAsync(Guid.NewGuid()));
    }

    [Trait("Category", "Complete")]
    [Fact]
    public async Task CompleteAppointmentAsync_Should_Complete_When_AppointmentExists()
    {
        // Arrange
        _fixture.GivenAppointmentStarted();

        // Act
        await _fixture.Sut.CompleteAppointmentAsync(Guid.NewGuid());

        // Assert
        _fixture.VerifyAppointmentUpdated();
    }

    [Trait("Category", "Complete")]
    [Fact]
    public async Task CompleteAppointmentAsync_Should_Throw_When_AppointmentDoesNotExist()
    {
        // Arrange
        _fixture.GivenAppointmentDoesNotExist();

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _fixture.Sut.CompleteAppointmentAsync(Guid.NewGuid()));
    }

    [Trait("Category", "Get")]
    [Fact]
    public async Task GetAppointmentAsync_Should_Return_When_ExistsById()
    {
        // Arrange
        _fixture.GivenAppointmentExistsById();

        // Act
        var result = await _fixture.Sut.GetAppointmentAsync(999);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
    }

    [Trait("Category", "Get")]
    [Fact]
    public async Task GetAppointmentAsync_Should_Throw_When_NotFoundById()
    {
        // Arrange
        _fixture.GivenAppointmentDoesNotExistById();

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _fixture.Sut.GetAppointmentAsync(999));
    }

    [Trait("Category", "Get")]
    [Fact]
    public async Task GetAppointmentAsync_Should_Return_When_ExistsByVanityId()
    {
        // Arrange
        _fixture.GivenAppointmentExists();

        // Act
        var result = await _fixture.Sut.GetAppointmentAsync(Guid.NewGuid());

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
    }

    [Trait("Category", "Get")]
    [Fact]
    public async Task GetAppointmentAsync_Should_Throw_When_NotFoundByVanityId()
    {
        // Arrange
        _fixture.GivenAppointmentDoesNotExist();

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _fixture.Sut.GetAppointmentAsync(Guid.NewGuid()));
    }

    [Trait("Category", "Get")]
    [Fact]
    public async Task GetAppointmentsAsync_Should_ReturnList_When_AppointmentsExist()
    {
        // Arrange
        _fixture.GivenAppointmentsExist();

        // Act
        var result = await _fixture.Sut.GetAppointmentsAsync();

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Single(result.Value);
    }

    [Trait("Category", "Get")]
    [Fact]
    public async Task GetAppointmentsAsync_Should_ReturnEmptyList_When_NoAppointments()
    {
        // Arrange
        _fixture.GivenNoAppointments();

        // Act
        var result = await _fixture.Sut.GetAppointmentsAsync();

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value);
    }

    [Trait("Category", "Get")]
    [Fact]
    public async Task GetAppointmentsByClient_Should_ReturnOnlyThatClientsAppointments()
    {
        // Arrange
        var clientId = Guid.NewGuid();
        var otherClientId = Guid.NewGuid();

        _fixture.RepositoryMock
               .Setup(x => x.ListAsync())
               .ReturnsAsync(new List<Appointment>
               {
                   new AppointmentBuilder().WithClientId(clientId).Build(),
                   new AppointmentBuilder().WithClientId(otherClientId).Build(),
               });

        // Act
        var result = await _fixture.Sut.GetAppointmentsByClientAsync(clientId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Single(result.Value);
        Assert.Equal(clientId, result.Value[0].ClientId);
    }
}
