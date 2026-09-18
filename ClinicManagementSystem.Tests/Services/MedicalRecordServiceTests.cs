using Moq;
using AutoMapper;
using Xunit;
using ClinicManagementSystem.BLL.DTOS.MedicalRecordDTOS;
using ClinicManagementSystem.BLL.Services;
using ClinicManagementSystem.BLL.Specifications;
using ClinicManagementSystem.DAL.presistence.models;
using ClinicManagementSystem.DAL.Repository;

namespace ClinicManagementSystem.Tests.Services
{
    public class MedicalRecordServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<IMapper> _mockMapper;
        private readonly MedicalRecordService _medicalRecordService;

        public MedicalRecordServiceTests()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockMapper = new Mock<IMapper>();
            _medicalRecordService = new MedicalRecordService(_mockUnitOfWork.Object, _mockMapper.Object);
        }

        #region GetAllAsync Tests

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllMedicalRecords()
        {
            // Arrange
            var records = new List<MedicalRecord>
            {
                new MedicalRecord { Id = 1, AppointmentId = 1, Diagnosis = "Flu", Prescription = "Rest" },
                new MedicalRecord { Id = 2, AppointmentId = 2, Diagnosis = "Headache", Prescription = "Aspirin" }
            };

            var recordDTOs = new List<GetMedicalRecordDetailsDTO>
            {
                new GetMedicalRecordDetailsDTO { ID = 1, AppointmentId = 1, Diagnosis = "Flu", Prescription = "Rest" },
                new GetMedicalRecordDetailsDTO { ID = 2, AppointmentId = 2, Diagnosis = "Headache", Prescription = "Aspirin" }
            };

            var mockRepository = new Mock<IGenericRepository<int, MedicalRecord>>();
            mockRepository.Setup(r => r.GetAllAsync(It.IsAny<MedicalSpecification>()))
                .ReturnsAsync(records);

            _mockUnitOfWork.Setup(u => u.Repository<int, MedicalRecord>())
                .Returns(mockRepository.Object);

            _mockMapper.Setup(m => m.Map<IEnumerable<MedicalRecord>, IEnumerable<GetMedicalRecordDetailsDTO>>(records))
                .Returns(recordDTOs);

            // Act
            var result = await _medicalRecordService.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            Assert.Equal(recordDTOs, result);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnEmptyList_WhenNoRecords()
        {
            // Arrange
            var records = new List<MedicalRecord>();
            var recordDTOs = new List<GetMedicalRecordDetailsDTO>();

            var mockRepository = new Mock<IGenericRepository<int, MedicalRecord>>();
            mockRepository.Setup(r => r.GetAllAsync(It.IsAny<MedicalSpecification>()))
                .ReturnsAsync(records);

            _mockUnitOfWork.Setup(u => u.Repository<int, MedicalRecord>())
                .Returns(mockRepository.Object);

            _mockMapper.Setup(m => m.Map<IEnumerable<MedicalRecord>, IEnumerable<GetMedicalRecordDetailsDTO>>(records))
                .Returns(recordDTOs);

            // Act
            var result = await _medicalRecordService.GetAllAsync();

            // Assert
            Assert.Empty(result);
        }

        #endregion

        #region GetEntityByIdAsync Tests

        [Fact]
        public async Task GetEntityByIdAsync_WithValidId_ShouldReturnRecord()
        {
            // Arrange
            int recordId = 1;
            var record = new MedicalRecord
            {
                Id = recordId,
                AppointmentId = 1,
                Diagnosis = "Flu",
                Prescription = "Rest"
            };

            var recordDTO = new GetMedicalRecordDetailsDTO
            {
                ID = recordId,
                AppointmentId = 1,
                Diagnosis = "Flu",
                Prescription = "Rest"
            };

            var mockRepository = new Mock<IGenericRepository<int, MedicalRecord>>();
            mockRepository.Setup(r => r.GetEntityByIdAsync(It.IsAny<MedicalSpecification>()))
                .ReturnsAsync(record);

            _mockUnitOfWork.Setup(u => u.Repository<int, MedicalRecord>())
                .Returns(mockRepository.Object);

            _mockMapper.Setup(m => m.Map<MedicalRecord, GetMedicalRecordDetailsDTO>(record))
                .Returns(recordDTO);

            // Act
            var result = await _medicalRecordService.GetEntityByIdAsync(recordId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(recordId, result.ID);
        }

        [Fact]
        public async Task GetEntityByIdAsync_WhenNotFound_ShouldThrowKeyNotFoundException()
        {
            // Arrange
            var mockRepository = new Mock<IGenericRepository<int, MedicalRecord>>();
            mockRepository.Setup(r => r.GetEntityByIdAsync(It.IsAny<MedicalSpecification>()))
                .ReturnsAsync((MedicalRecord)null);

            _mockUnitOfWork.Setup(u => u.Repository<int, MedicalRecord>())
                .Returns(mockRepository.Object);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() => _medicalRecordService.GetEntityByIdAsync(999));
        }

        #endregion

        #region AddAsync Tests

        [Fact]
        public async Task AddAsync_WithValidData_ShouldCreateRecord()
        {
            // Arrange
            var createDto = new CreateMedicalRecordDTO
            {
                AppointmentId = 1,
                Diagnosis = "Common Cold",
                Prescription = "Vitamin C"
            };

            var record = new MedicalRecord
            {
                AppointmentId = 1,
                Diagnosis = "Common Cold",
                Prescription = "Vitamin C"
            };

            var mockRepository = new Mock<IGenericRepository<int, MedicalRecord>>();
            mockRepository.Setup(r => r.AddAsync(It.IsAny<MedicalRecord>()))
                .Returns(Task.CompletedTask);

            _mockUnitOfWork.Setup(u => u.Repository<int, MedicalRecord>())
                .Returns(mockRepository.Object);
            _mockUnitOfWork.Setup(u => u.CompleteAsync())
                .Returns(Task.CompletedTask);

            _mockMapper.Setup(m => m.Map<CreateMedicalRecordDTO, MedicalRecord>(createDto))
                .Returns(record);

            // Act
            await _medicalRecordService.AddAsync(createDto);

            // Assert
            mockRepository.Verify(r => r.AddAsync(It.IsAny<MedicalRecord>()), Times.Once);
            _mockUnitOfWork.Verify(u => u.CompleteAsync(), Times.Once);
        }

        [Fact]
        public async Task AddAsync_WithNullEntity_ShouldThrowArgumentNullException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => _medicalRecordService.AddAsync(null));
        }

        [Fact]
        public async Task AddAsync_WithInvalidAppointmentId_ShouldThrowArgumentException()
        {
            // Arrange
            var createDto = new CreateMedicalRecordDTO
            {
                AppointmentId = 0,
                Diagnosis = "Flu",
                Prescription = "Rest"
            };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _medicalRecordService.AddAsync(createDto));
        }

        [Fact]
        public async Task AddAsync_WithEmptyDiagnosis_ShouldThrowArgumentException()
        {
            // Arrange
            var createDto = new CreateMedicalRecordDTO
            {
                AppointmentId = 1,
                Diagnosis = "   ",
                Prescription = "Rest"
            };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _medicalRecordService.AddAsync(createDto));
        }

        [Fact]
        public async Task AddAsync_WithEmptyPrescription_ShouldThrowArgumentException()
        {
            // Arrange
            var createDto = new CreateMedicalRecordDTO
            {
                AppointmentId = 1,
                Diagnosis = "Flu",
                Prescription = "   "
            };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _medicalRecordService.AddAsync(createDto));
        }

        #endregion

        #region UpdateAsync Tests

        [Fact]
        public async Task UpdateAsync_WithValidData_ShouldUpdateRecord()
        {
            // Arrange
            var updateDto = new EditMedicalRecordDTO
            {
                Id = 1,
                AppointmentId = 1,
                Diagnosis = "Updated Flu",
                Prescription = "Updated Rest"
            };

            var existingRecord = new MedicalRecord
            {
                Id = 1,
                AppointmentId = 1,
                Diagnosis = "Flu",
                Prescription = "Rest"
            };

            var updatedRecord = new MedicalRecord
            {
                Id = 1,
                AppointmentId = 1,
                Diagnosis = "Updated Flu",
                Prescription = "Updated Rest"
            };

            var mockRepository = new Mock<IGenericRepository<int, MedicalRecord>>();
            mockRepository.Setup(r => r.GetEntityByIdAsync(It.IsAny<MedicalSpecification>()))
                .ReturnsAsync(existingRecord);
            mockRepository.Setup(r => r.Update(It.IsAny<MedicalRecord>()))
                .Callback<MedicalRecord>(r => { });

            _mockUnitOfWork.Setup(u => u.Repository<int, MedicalRecord>())
                .Returns(mockRepository.Object);
            _mockUnitOfWork.Setup(u => u.CompleteAsync())
                .Returns(Task.CompletedTask);

            _mockMapper.Setup(m => m.Map<EditMedicalRecordDTO, MedicalRecord>(updateDto))
                .Returns(updatedRecord);

            // Act
            await _medicalRecordService.UpdateAsync(updateDto);

            // Assert
            mockRepository.Verify(r => r.Update(It.IsAny<MedicalRecord>()), Times.Once);
            _mockUnitOfWork.Verify(u => u.CompleteAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_WithNullEntity_ShouldThrowArgumentNullException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => _medicalRecordService.UpdateAsync(null));
        }

        [Fact]
        public async Task UpdateAsync_WhenNotFound_ShouldThrowKeyNotFoundException()
        {
            // Arrange
            var updateDto = new EditMedicalRecordDTO
            {
                Id = 999,
                AppointmentId = 1,
                Diagnosis = "Flu",
                Prescription = "Rest"
            };

            var mockRepository = new Mock<IGenericRepository<int, MedicalRecord>>();
            mockRepository.Setup(r => r.GetEntityByIdAsync(It.IsAny<MedicalSpecification>()))
                .ReturnsAsync((MedicalRecord)null);

            _mockUnitOfWork.Setup(u => u.Repository<int, MedicalRecord>())
                .Returns(mockRepository.Object);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() => _medicalRecordService.UpdateAsync(updateDto));
        }

        #endregion

        #region DeleteAsync Tests

        [Fact]
        public async Task DeleteAsync_WithValidData_ShouldDeleteRecord()
        {
            // Arrange
            var deleteDto = new GetMedicalRecordDetailsDTO
            {
                ID = 1,
                AppointmentId = 1,
                Diagnosis = "Flu",
                Prescription = "Rest"
            };

            var existingRecord = new MedicalRecord
            {
                Id = 1,
                AppointmentId = 1,
                Diagnosis = "Flu",
                Prescription = "Rest"
            };

            var mockRepository = new Mock<IGenericRepository<int, MedicalRecord>>();
            mockRepository.Setup(r => r.GetEntityByIdAsync(It.IsAny<MedicalSpecification>()))
                .ReturnsAsync(existingRecord);
            mockRepository.Setup(r => r.Delete(It.IsAny<MedicalRecord>()))
                .Callback<MedicalRecord>(r => { });

            _mockUnitOfWork.Setup(u => u.Repository<int, MedicalRecord>())
                .Returns(mockRepository.Object);
            _mockUnitOfWork.Setup(u => u.CompleteAsync())
                .Returns(Task.CompletedTask);

            _mockMapper.Setup(m => m.Map<GetMedicalRecordDetailsDTO, MedicalRecord>(deleteDto))
                .Returns(existingRecord);

            // Act
            await _medicalRecordService.DeleteAsync(deleteDto);

            // Assert
            mockRepository.Verify(r => r.Delete(It.IsAny<MedicalRecord>()), Times.Once);
            _mockUnitOfWork.Verify(u => u.CompleteAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_WithNullEntity_ShouldThrowArgumentNullException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => _medicalRecordService.DeleteAsync(null));
        }

        [Fact]
        public async Task DeleteAsync_WhenNotFound_ShouldThrowKeyNotFoundException()
        {
            // Arrange
            var deleteDto = new GetMedicalRecordDetailsDTO
            {
                ID = 999,
                AppointmentId = 1,
                Diagnosis = "Flu",
                Prescription = "Rest"
            };

            var mockRepository = new Mock<IGenericRepository<int, MedicalRecord>>();
            mockRepository.Setup(r => r.GetEntityByIdAsync(It.IsAny<MedicalSpecification>()))
                .ReturnsAsync((MedicalRecord)null);

            _mockUnitOfWork.Setup(u => u.Repository<int, MedicalRecord>())
                .Returns(mockRepository.Object);

            _mockMapper.Setup(m => m.Map<GetMedicalRecordDetailsDTO, MedicalRecord>(deleteDto))
                .Returns(new MedicalRecord());

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() => _medicalRecordService.DeleteAsync(deleteDto));
        }

        #endregion
    }
}
