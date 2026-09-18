using Moq;
using AutoMapper;
using Xunit;
using Microsoft.AspNetCore.Identity;
using ClinicManagementSystem.BLL.DTOS.PatientDTOS;
using ClinicManagementSystem.BLL.Services;
using ClinicManagementSystem.BLL.Specifications;
using ClinicManagementSystem.DAL.presistence.models;
using ClinicManagementSystem.DAL.Repository;

namespace ClinicManagementSystem.Tests.Services
{
    public class PatientServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<UserManager<User>> _mockUserManager;
        private readonly Mock<RoleManager<IdentityRole>> _mockRoleManager;
        private readonly PatientService _patientService;

        public PatientServiceTests()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockMapper = new Mock<IMapper>();

            var userStore = new Mock<IUserStore<User>>();
            _mockUserManager = new Mock<UserManager<User>>(userStore.Object, null, null, null, null, null, null, null, null);

            var roleStore = new Mock<IRoleStore<IdentityRole>>();
            _mockRoleManager = new Mock<RoleManager<IdentityRole>>(roleStore.Object, null, null, null, null);

            _patientService = new PatientService(_mockUnitOfWork.Object, _mockMapper.Object, _mockUserManager.Object, _mockRoleManager.Object);
        }

        #region GetAllAsync Tests

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllPatients()
        {
            // Arrange
            var patients = new List<Patient>
            {
                new Patient { Id = 1, FullName = "John Doe", PhoneNumber = "123456", UserId = "user1" },
                new Patient { Id = 2, FullName = "Jane Smith", PhoneNumber = "654321", UserId = "user2" }
            };

            var patientDTOs = new List<GetPatientDetailsDTO>
            {
                new GetPatientDetailsDTO { Id = 1, FullName = "John Doe", PhoneNumber = "123456" },
                new GetPatientDetailsDTO { Id = 2, FullName = "Jane Smith", PhoneNumber = "654321" }
            };

            var mockRepository = new Mock<IGenericRepository<int, Patient>>();
            mockRepository.Setup(r => r.GetAllAsync(It.IsAny<PatientWithAppointmentsSpecification>()))
                .ReturnsAsync(patients);

            _mockUnitOfWork.Setup(u => u.Repository<int, Patient>())
                .Returns(mockRepository.Object);

            _mockMapper.Setup(m => m.Map<IEnumerable<Patient>, IEnumerable<GetPatientDetailsDTO>>(patients))
                .Returns(patientDTOs);

            // Act
            var result = await _patientService.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        #endregion

        #region GetEntityByIdAsync Tests

        [Fact]
        public async Task GetEntityByIdAsync_WithValidId_ShouldReturnPatient()
        {
            // Arrange
            int patientId = 1;
            var patient = new Patient
            {
                Id = patientId,
                FullName = "John Doe",
                PhoneNumber = "123456",
                UserId = "user1"
            };

            var patientDTO = new GetPatientDetailsDTO
            {
                Id = patientId,
                FullName = "John Doe",
                PhoneNumber = "123456"
            };

            var mockRepository = new Mock<IGenericRepository<int, Patient>>();
            mockRepository.Setup(r => r.GetEntityByIdAsync(It.IsAny<PatientWithAppointmentsSpecification>()))
                .ReturnsAsync(patient);

            _mockUnitOfWork.Setup(u => u.Repository<int, Patient>())
                .Returns(mockRepository.Object);

            _mockMapper.Setup(m => m.Map<Patient, GetPatientDetailsDTO>(patient))
                .Returns(patientDTO);

            // Act
            var result = await _patientService.GetEntityByIdAsync(patientId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(patientId, result.Id);
        }

        [Fact]
        public async Task GetEntityByIdAsync_WithInvalidId_ShouldThrowArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _patientService.GetEntityByIdAsync(0));
        }

        [Fact]
        public async Task GetEntityByIdAsync_WhenNotFound_ShouldThrowKeyNotFoundException()
        {
            // Arrange
            var mockRepository = new Mock<IGenericRepository<int, Patient>>();
            mockRepository.Setup(r => r.GetEntityByIdAsync(It.IsAny<PatientWithAppointmentsSpecification>()))
                .ReturnsAsync((Patient)null);

            _mockUnitOfWork.Setup(u => u.Repository<int, Patient>())
                .Returns(mockRepository.Object);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() => _patientService.GetEntityByIdAsync(999));
        }

        #endregion

        #region AddAsync Tests

        [Fact]
        public async Task AddAsync_WithValidDataFromAdmin_ShouldCreateUserAndPatient()
        {
            // Arrange
            var createDto = new CreatePatientDTO
            {
                FullName = "John Doe",
                PhoneNumber = "123456789",
                UserId = null
            };

            var user = new User
            {
                Id = "user1",
                UserName = "JohnDoe",
                Email = "johndoe@gmail.com",
                PhoneNumber = "123456789"
            };

            var patient = new Patient
            {
                FullName = "John Doe",
                PhoneNumber = "123456789",
                UserId = "user1"
            };

            _mockUserManager.Setup(u => u.CreateAsync(It.IsAny<User>(), It.IsAny<string>()))
                .ReturnsAsync(IdentityResult.Success);
            _mockRoleManager.Setup(r => r.RoleExistsAsync("Patient"))
                .ReturnsAsync(true);
            _mockUserManager.Setup(u => u.AddToRoleAsync(It.IsAny<User>(), "Patient"))
                .ReturnsAsync(IdentityResult.Success);

            var mockRepository = new Mock<IGenericRepository<int, Patient>>();
            mockRepository.Setup(r => r.AddAsync(It.IsAny<Patient>()))
                .Returns(Task.CompletedTask);

            _mockUnitOfWork.Setup(u => u.Repository<int, Patient>())
                .Returns(mockRepository.Object);
            _mockUnitOfWork.Setup(u => u.CompleteAsync())
                .Returns(Task.CompletedTask);

            _mockMapper.Setup(m => m.Map<CreatePatientDTO, Patient>(createDto))
                .Returns(patient);

            // Act
            await _patientService.AddAsync(createDto);

            // Assert
            _mockUserManager.Verify(u => u.CreateAsync(It.IsAny<User>(), It.IsAny<string>()), Times.Once);
            mockRepository.Verify(r => r.AddAsync(It.IsAny<Patient>()), Times.Once);
        }

        [Fact]
        public async Task AddAsync_WithNullEntity_ShouldThrowArgumentNullException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => _patientService.AddAsync(null));
        }

        [Fact]
        public async Task AddAsync_WithEmptyFullName_ShouldThrowArgumentException()
        {
            // Arrange
            var createDto = new CreatePatientDTO
            {
                FullName = "   ",
                PhoneNumber = "123456789"
            };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _patientService.AddAsync(createDto));
        }

        [Fact]
        public async Task AddAsync_WithEmptyPhoneNumber_ShouldThrowArgumentException()
        {
            // Arrange
            var createDto = new CreatePatientDTO
            {
                FullName = "John Doe",
                PhoneNumber = "   "
            };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _patientService.AddAsync(createDto));
        }

        #endregion

        #region UpdateAsync Tests

        [Fact]
        public async Task UpdateAsync_WithValidData_ShouldUpdatePatient()
        {
            // Arrange
            var updateDto = new EditPatientDTO
            {
                Id = 1,
                UserId = "user1",
                FullName = "Jane Doe",
                PhoneNumber = "987654321"
            };

            var user = new User
            {
                Id = "user1",
                UserName = "JaneDoe",
                Email = "janedoe@gmail.com"
            };

            var patient = new Patient
            {
                Id = 1,
                FullName = "Jane Doe",
                PhoneNumber = "987654321",
                UserId = "user1"
            };

            _mockUserManager.Setup(u => u.FindByIdAsync("user1"))
                .ReturnsAsync(user);
            _mockUserManager.Setup(u => u.UpdateAsync(It.IsAny<User>()))
                .ReturnsAsync(IdentityResult.Success);

            var mockRepository = new Mock<IGenericRepository<int, Patient>>();
            mockRepository.Setup(r => r.Update(It.IsAny<Patient>()))
                .Callback<Patient>(p => { });

            _mockUnitOfWork.Setup(u => u.Repository<int, Patient>())
                .Returns(mockRepository.Object);
            _mockUnitOfWork.Setup(u => u.CompleteAsync())
                .Returns(Task.CompletedTask);

            _mockMapper.Setup(m => m.Map<EditPatientDTO, Patient>(updateDto))
                .Returns(patient);

            // Act
            await _patientService.UpdateAsync(updateDto);

            // Assert
            mockRepository.Verify(r => r.Update(It.IsAny<Patient>()), Times.Once);
            _mockUnitOfWork.Verify(u => u.CompleteAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_WithNullEntity_ShouldThrowArgumentNullException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => _patientService.UpdateAsync(null));
        }

        [Fact]
        public async Task UpdateAsync_WithEmptyUserId_ShouldThrowArgumentException()
        {
            // Arrange
            var updateDto = new EditPatientDTO
            {
                Id = 1,
                UserId = "",
                FullName = "Jane Doe",
                PhoneNumber = "987654321"
            };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _patientService.UpdateAsync(updateDto));
        }

        [Fact]
        public async Task UpdateAsync_WhenUserNotFound_ShouldThrowKeyNotFoundException()
        {
            // Arrange
            var updateDto = new EditPatientDTO
            {
                Id = 1,
                UserId = "user999",
                FullName = "Jane Doe",
                PhoneNumber = "987654321"
            };

            _mockUserManager.Setup(u => u.FindByIdAsync("user999"))
                .ReturnsAsync((User)null);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() => _patientService.UpdateAsync(updateDto));
        }

        #endregion

        #region DeleteAsync Tests

        [Fact]
        public async Task DeleteAsync_WithValidData_ShouldDeletePatient()
        {
            // Arrange
            var deleteDto = new GetPatientDetailsDTO
            {
                Id = 1,
                FullName = "John Doe",
                PhoneNumber = "123456789"
            };

            var patient = new Patient
            {
                Id = 1,
                FullName = "John Doe",
                PhoneNumber = "123456789"
            };

            var mockRepository = new Mock<IGenericRepository<int, Patient>>();
            mockRepository.Setup(r => r.Delete(It.IsAny<Patient>()))
                .Callback<Patient>(p => { });

            _mockUnitOfWork.Setup(u => u.Repository<int, Patient>())
                .Returns(mockRepository.Object);
            _mockUnitOfWork.Setup(u => u.CompleteAsync())
                .Returns(Task.CompletedTask);

            _mockMapper.Setup(m => m.Map<GetPatientDetailsDTO, Patient>(deleteDto))
                .Returns(patient);

            // Act
            await _patientService.DeleteAsync(deleteDto);

            // Assert
            mockRepository.Verify(r => r.Delete(It.IsAny<Patient>()), Times.Once);
            _mockUnitOfWork.Verify(u => u.CompleteAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_WithNullEntity_ShouldThrowArgumentNullException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => _patientService.DeleteAsync(null));
        }

        [Fact]
        public async Task DeleteAsync_WithInvalidId_ShouldThrowArgumentException()
        {
            // Arrange
            var deleteDto = new GetPatientDetailsDTO
            {
                Id = 0,
                FullName = "John Doe",
                PhoneNumber = "123456789"
            };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _patientService.DeleteAsync(deleteDto));
        }

        #endregion
    }
}
