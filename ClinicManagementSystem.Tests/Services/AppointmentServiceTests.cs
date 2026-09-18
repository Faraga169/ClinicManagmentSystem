using Moq;
using AutoMapper;
using Xunit;
using ClinicManagementSystem.BLL.DTOS.AppointmentDTOS;
using ClinicManagementSystem.BLL.Services;
using ClinicManagementSystem.BLL.Specifications;
using ClinicManagementSystem.DAL.presistence.models;
using ClinicManagementSystem.DAL.Repository;

namespace ClinicManagementSystem.Tests.Services
{
    public class AppointmentServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<IMapper> _mockMapper;
        private readonly AppointmentService _appointmentService;

        public AppointmentServiceTests()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockMapper = new Mock<IMapper>();
            _appointmentService = new AppointmentService(_mockUnitOfWork.Object, _mockMapper.Object);
        }

        #region GetAllAsync Tests

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllAppointments()
        {
            // Arrange
            var appointments = new List<Appointment>
            {
                new Appointment { Id = 1, PatientId = 1, DoctorId = 1, AppointmentDate = DateTime.Now.AddDays(1) },
                new Appointment { Id = 2, PatientId = 2, DoctorId = 2, AppointmentDate = DateTime.Now.AddDays(2) }
            };

            var appointmentDTOs = new List<GetAppointmentDetailsDTO>
            {
                new GetAppointmentDetailsDTO { Id = 1, PatientId = 1, DoctorId = 1 },
                new GetAppointmentDetailsDTO { Id = 2, PatientId = 2, DoctorId = 2 }
            };

            var mockRepository = new Mock<IGenericRepository<int, Appointment>>();
            mockRepository.Setup(r => r.GetAllAsync(It.IsAny<AppointmentSpecification>()))
                .ReturnsAsync(appointments);

            _mockUnitOfWork.Setup(u => u.Repository<int, Appointment>())
                .Returns(mockRepository.Object);

            _mockMapper.Setup(m => m.Map<IEnumerable<Appointment>, IEnumerable<GetAppointmentDetailsDTO>>(appointments))
                .Returns(appointmentDTOs);

            // Act
            var result = await _appointmentService.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            Assert.Equal(appointmentDTOs, result);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnEmptyList_WhenNoAppointments()
        {
            // Arrange
            var appointments = new List<Appointment>();
            var appointmentDTOs = new List<GetAppointmentDetailsDTO>();

            var mockRepository = new Mock<IGenericRepository<int, Appointment>>();
            mockRepository.Setup(r => r.GetAllAsync(It.IsAny<AppointmentSpecification>()))
                .ReturnsAsync(appointments);

            _mockUnitOfWork.Setup(u => u.Repository<int, Appointment>())
                .Returns(mockRepository.Object);

            _mockMapper.Setup(m => m.Map<IEnumerable<Appointment>, IEnumerable<GetAppointmentDetailsDTO>>(appointments))
                .Returns(appointmentDTOs);

            // Act
            var result = await _appointmentService.GetAllAsync();

            // Assert
            Assert.Empty(result);
        }

        #endregion

        #region GetEntityByIdAsync Tests

        [Fact]
        public async Task GetEntityByIdAsync_WithValidId_ShouldReturnAppointment()
        {
            // Arrange
            int appointmentId = 1;
            var appointment = new Appointment 
            { 
                Id = appointmentId, 
                PatientId = 1, 
                DoctorId = 1,
                AppointmentDate = DateTime.Now.AddDays(1)
            };

            var appointmentDTO = new GetAppointmentDetailsDTO 
            { 
                Id = appointmentId, 
                PatientId = 1, 
                DoctorId = 1 
            };

            var mockRepository = new Mock<IGenericRepository<int, Appointment>>();
            mockRepository.Setup(r => r.GetEntityByIdAsync(It.IsAny<AppointmentSpecification>()))
                .ReturnsAsync(appointment);

            _mockUnitOfWork.Setup(u => u.Repository<int, Appointment>())
                .Returns(mockRepository.Object);

            _mockMapper.Setup(m => m.Map<Appointment, GetAppointmentDetailsDTO>(appointment))
                .Returns(appointmentDTO);

            // Act
            var result = await _appointmentService.GetEntityByIdAsync(appointmentId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(appointmentId, result.Id);
        }

        [Fact]
        public async Task GetEntityByIdAsync_WithInvalidId_ShouldThrowArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _appointmentService.GetEntityByIdAsync(0));
        }

        [Fact]
        public async Task GetEntityByIdAsync_WhenNotFound_ShouldThrowKeyNotFoundException()
        {
            // Arrange
            var mockRepository = new Mock<IGenericRepository<int, Appointment>>();
            mockRepository.Setup(r => r.GetEntityByIdAsync(It.IsAny<AppointmentSpecification>()))
                .ReturnsAsync((Appointment)null);

            _mockUnitOfWork.Setup(u => u.Repository<int, Appointment>())
                .Returns(mockRepository.Object);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() => _appointmentService.GetEntityByIdAsync(999));
        }

        #endregion

        #region AddAsync Tests

        [Fact]
        public async Task AddAsync_WithValidData_ShouldCreateAppointment()
        {
            // Arrange
            var createDto = new CreateAppointmentDTO
            {
                PatientId = 1,
                DoctorId = 1,
                AppointmentDate = DateTime.Now.AddDays(1),
                ReasonForVisit = "Checkup"
            };

            var appointment = new Appointment
            {
                PatientId = 1,
                DoctorId = 1,
                AppointmentDate = DateTime.Now.AddDays(1),
                ReasonForVisit = "Checkup"
            };

            var mockRepository = new Mock<IGenericRepository<int, Appointment>>();
            mockRepository.Setup(r => r.GetAllAsync(It.IsAny<AppointmentSpecification>()))
                .ReturnsAsync(new List<Appointment>());
            mockRepository.Setup(r => r.AddAsync(It.IsAny<Appointment>()))
                .Returns(Task.CompletedTask);

            _mockUnitOfWork.Setup(u => u.Repository<int, Appointment>())
                .Returns(mockRepository.Object);
            _mockUnitOfWork.Setup(u => u.CompleteAsync())
                .Returns(Task.CompletedTask);

            _mockMapper.Setup(m => m.Map<CreateAppointmentDTO, Appointment>(createDto))
                .Returns(appointment);

            // Act
            await _appointmentService.AddAsync(createDto);

            // Assert
            mockRepository.Verify(r => r.AddAsync(It.IsAny<Appointment>()), Times.Once);
            _mockUnitOfWork.Verify(u => u.CompleteAsync(), Times.Once);
        }

        [Fact]
        public async Task AddAsync_WithNullEntity_ShouldThrowArgumentNullException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => _appointmentService.AddAsync(null));
        }

        [Fact]
        public async Task AddAsync_WithInvalidPatientId_ShouldThrowArgumentException()
        {
            // Arrange
            var createDto = new CreateAppointmentDTO
            {
                PatientId = 0,
                DoctorId = 1,
                AppointmentDate = DateTime.Now.AddDays(1)
            };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _appointmentService.AddAsync(createDto));
        }

        [Fact]
        public async Task AddAsync_WithPastDate_ShouldThrowArgumentException()
        {
            // Arrange
            var createDto = new CreateAppointmentDTO
            {
                PatientId = 1,
                DoctorId = 1,
                AppointmentDate = DateTime.Now.AddDays(-1)
            };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _appointmentService.AddAsync(createDto));
        }

        [Fact]
        public async Task AddAsync_WithDuplicateBooking_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var createDto = new CreateAppointmentDTO
            {
                PatientId = 1,
                DoctorId = 1,
                AppointmentDate = DateTime.Now.AddDays(1)
            };

            var existingAppointment = new Appointment
            {
                PatientId = 1,
                DoctorId = 2,
                AppointmentDate = DateTime.Now.AddDays(1)
            };

            var mockRepository = new Mock<IGenericRepository<int, Appointment>>();
            mockRepository.Setup(r => r.GetAllAsync(It.IsAny<AppointmentSpecification>()))
                .ReturnsAsync(new List<Appointment> { existingAppointment });

            _mockUnitOfWork.Setup(u => u.Repository<int, Appointment>())
                .Returns(mockRepository.Object);

            _mockMapper.Setup(m => m.Map<CreateAppointmentDTO, Appointment>(createDto))
                .Returns(new Appointment());

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => _appointmentService.AddAsync(createDto));
        }

        #endregion

        #region UpdateAsync Tests

        [Fact]
        public async Task UpdateAsync_WithValidData_ShouldUpdateAppointment()
        {
            // Arrange
            var updateDto = new EditAppointmentDTO
            {
                Id = 1,
                PatientId = 1,
                DoctorId = 1,
                AppointmentStatus = Status.Approved,
                ReasonForVisit = "Follow-up"
            };

            var existingAppointment = new Appointment
            {
                Id = 1,
                PatientId = 1,
                DoctorId = 1
            };

            var updatedAppointment = new Appointment
            {
                Id = 1,
                PatientId = 1,
                DoctorId = 1,
                AppointmentStatus = Status.Approved
            };

            var mockRepository = new Mock<IGenericRepository<int, Appointment>>();
            mockRepository.Setup(r => r.GetEntityByIdAsync(It.IsAny<AppointmentSpecification>()))
                .ReturnsAsync(existingAppointment);
            mockRepository.Setup(r => r.Update(It.IsAny<Appointment>()))
                .Callback<Appointment>(a => { });

            _mockUnitOfWork.Setup(u => u.Repository<int, Appointment>())
                .Returns(mockRepository.Object);
            _mockUnitOfWork.Setup(u => u.CompleteAsync())
                .Returns(Task.CompletedTask);

            _mockMapper.Setup(m => m.Map<EditAppointmentDTO, Appointment>(updateDto))
                .Returns(updatedAppointment);

            // Act
            await _appointmentService.UpdateAsync(updateDto);

            // Assert
            mockRepository.Verify(r => r.Update(It.IsAny<Appointment>()), Times.Once);
            _mockUnitOfWork.Verify(u => u.CompleteAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_WithNullEntity_ShouldThrowArgumentNullException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => _appointmentService.UpdateAsync(null));
        }

        [Fact]
        public async Task UpdateAsync_WhenNotFound_ShouldThrowKeyNotFoundException()
        {
            // Arrange
            var updateDto = new EditAppointmentDTO
            {
                Id = 999,
                PatientId = 1,
                DoctorId = 1
            };

            var mockRepository = new Mock<IGenericRepository<int, Appointment>>();
            mockRepository.Setup(r => r.GetEntityByIdAsync(It.IsAny<AppointmentSpecification>()))
                .ReturnsAsync((Appointment)null);

            _mockUnitOfWork.Setup(u => u.Repository<int, Appointment>())
                .Returns(mockRepository.Object);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() => _appointmentService.UpdateAsync(updateDto));
        }

        #endregion

        #region DeleteAsync Tests

        [Fact]
        public async Task DeleteAsync_WithValidData_ShouldCancelAppointment()
        {
            // Arrange
            var deleteDto = new GetAppointmentDetailsDTO
            {
                Id = 1,
                PatientId = 1,
                DoctorId = 1,
                AppointmentStatus = Status.Pending
            };

            var existingAppointment = new Appointment
            {
                Id = 1,
                PatientId = 1,
                DoctorId = 1,
                AppointmentStatus = Status.Pending
            };

            var mockRepository = new Mock<IGenericRepository<int, Appointment>>();
            mockRepository.Setup(r => r.GetEntityByIdAsync(It.IsAny<AppointmentSpecification>()))
                .ReturnsAsync(existingAppointment);
            mockRepository.Setup(r => r.Update(It.IsAny<Appointment>()))
                .Callback<Appointment>(a => { });

            _mockUnitOfWork.Setup(u => u.Repository<int, Appointment>())
                .Returns(mockRepository.Object);
            _mockUnitOfWork.Setup(u => u.CompleteAsync())
                .Returns(Task.CompletedTask);

            _mockMapper.Setup(m => m.Map<GetAppointmentDetailsDTO, Appointment>(deleteDto))
                .Returns(existingAppointment);

            // Act
            await _appointmentService.DeleteAsync(deleteDto);

            // Assert
            mockRepository.Verify(r => r.Update(It.IsAny<Appointment>()), Times.Once);
            _mockUnitOfWork.Verify(u => u.CompleteAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_WithNullEntity_ShouldThrowArgumentNullException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => _appointmentService.DeleteAsync(null));
        }

        [Fact]
        public async Task DeleteAsync_WhenApprovedAppointment_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var deleteDto = new GetAppointmentDetailsDTO
            {
                Id = 1,
                PatientId = 1,
                DoctorId = 1,
                AppointmentStatus = Status.Approved
            };

            var existingAppointment = new Appointment
            {
                Id = 1,
                PatientId = 1,
                DoctorId = 1,
                AppointmentStatus = Status.Approved
            };

            var mockRepository = new Mock<IGenericRepository<int, Appointment>>();
            mockRepository.Setup(r => r.GetEntityByIdAsync(It.IsAny<AppointmentSpecification>()))
                .ReturnsAsync(existingAppointment);

            _mockUnitOfWork.Setup(u => u.Repository<int, Appointment>())
                .Returns(mockRepository.Object);

            _mockMapper.Setup(m => m.Map<GetAppointmentDetailsDTO, Appointment>(deleteDto))
                .Returns(existingAppointment);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => _appointmentService.DeleteAsync(deleteDto));
        }

        #endregion
    }
}
