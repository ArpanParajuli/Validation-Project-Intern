using AutoMapper;
using validator.DTOs;
using validator.Models;

namespace validator.Services
{
    public class StudentMappingProfile : Profile
    {
        public StudentMappingProfile()
        {
            // ========== MAIN STUDENT MAPPING ==========
            CreateMap<CreateStudentDto, Student>()
                .ForMember(dest => dest.PersonalInfo, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.PermanentAddress, opt => opt.MapFrom(src => src.PermanentAddress))
                .ForMember(dest => dest.TemporaryAddress, opt => opt.MapFrom(src => src.IsTemporarySameAsPermanent ? null : src.TemporaryAddress))
                .ForMember(dest => dest.Father, opt => opt.MapFrom(src => src.Father))
                .ForMember(dest => dest.Mother, opt => opt.MapFrom(src => src.Mother))
                .ForMember(dest => dest.Guardian, opt => opt.MapFrom(src => src.Guardian))
                .ForMember(dest => dest.AcademicInfo, opt => opt.MapFrom(src => src.AcademicInfo))
                .ForMember(dest => dest.FinancialInfo, opt => opt.MapFrom(src => src.FinancialInfo))
                .ForMember(dest => dest.Extracurriculars, opt => opt.MapFrom(src => src.Extracurriculars))
                .ForMember(dest => dest.DocumentUploads, opt => opt.MapFrom(src => src.Documents))
                .ForMember(dest => dest.Qualifications, opt => opt.MapFrom(src => src.PreviousQualifications))
                .ForMember(dest => dest.Awards, opt => opt.Ignore()) // You can map if you want


                // ignore system fields
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());



            // ========== PERSONAL INFO ==========
            CreateMap<CreateStudentDto, PersonalInfo>()
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
                .ForMember(dest => dest.MiddleName, opt => opt.MapFrom(src => src.MiddleName))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth))
                .ForMember(dest => dest.BirthPlace, opt => opt.MapFrom(src => src.BirthPlace))
                .ForMember(dest => dest.Nationality, opt => opt.MapFrom(src => src.Nationality))
                .ForMember(dest => dest.CitizenshipNumber, opt => opt.MapFrom(src => src.CitizenshipNumber))
                .ForMember(dest => dest.CitizenshipIssueDate, opt => opt.MapFrom(src => src.CitizenshipIssueDate))
                .ForMember(dest => dest.CitizenshipIssueDistrict, opt => opt.MapFrom(src => src.CitizenshipIssueDistrict))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.AlternateEmail, opt => opt.MapFrom(src => src.AlternateEmail))
                .ForMember(dest => dest.PrimaryMobile, opt => opt.MapFrom(src => src.PrimaryMobile))
                .ForMember(dest => dest.SecondaryMobile, opt => opt.MapFrom(src => src.SecondaryMobile))
                .ForMember(dest => dest.EmergencyContactName, opt => opt.MapFrom(src => src.EmergencyContactName))
                .ForMember(dest => dest.EmergencyContactRelation, opt => opt.MapFrom(src => src.EmergencyContactRelation))
                .ForMember(dest => dest.EmergencyContactNumber, opt => opt.MapFrom(src => src.EmergencyContactNumber))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender))
                .ForMember(dest => dest.BloodGroup, opt => opt.MapFrom(src => src.BloodGroup))
                .ForMember(dest => dest.MaritalStatus, opt => opt.MapFrom(src => src.MaritalStatus))
                .ForMember(dest => dest.Religion, opt => opt.MapFrom(src => src.Religion))
                .ForMember(dest => dest.Ethnicity, opt => opt.MapFrom(src => src.Ethnicity))
                .ForMember(dest => dest.DisabilityStatus, opt => opt.MapFrom(src => src.DisabilityStatus))
                .ForMember(dest => dest.DisabilityType, opt => opt.MapFrom(src => src.DisabilityType))
                .ForMember(dest => dest.DisabilityPercentage, opt => opt.MapFrom(src => src.DisabilityPercentage));

            // ========== ADDRESS ==========
            CreateMap<AddressDto, Address>();

            // ========== PARENTS ==========
            CreateMap<ParentDto, ParentInfo>();
            CreateMap<GuardianDto, GuardianInfo>();

            // ========== ACADEMIC ==========
            CreateMap<AcademicInfoDto, AcademicInfo>();

            // ========== FINANCIAL ==========
            CreateMap<FinancialInfoDto, FinancialInfo>();

            // ========== EXTRACURRICULAR ==========
            CreateMap<ExtracurricularsDto, Extracurriculars>();

            // ========== DOCUMENTS ==========
            CreateMap<DocumentUploadsDto, DocumentUploads>();

            // ========== Qualification ==========
            CreateMap<QualificationDto, Qualification>();
        }
    }
}
