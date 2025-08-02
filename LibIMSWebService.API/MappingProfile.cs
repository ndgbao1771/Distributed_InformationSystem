// LibIMSWebService.API/MappingProfile.cs
using AutoMapper;
using LibIMSWebService.Application.DTOs.Requests;
using LibIMSWebService.Application.DTOs.Responses;
using LibIMSWebService.Data.Entities;

namespace LibIMSWebService.API
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User mappings
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => $"{src.Name} {src.Email}"));

            CreateMap<CreateUserRequest, User>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore()) 
                .ForMember(dest => dest.Password, opt => opt.Ignore()) ;

            CreateMap<UpdateUserRequest, User>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore()) 
                .ForMember(dest => dest.Password, opt => opt.Ignore()) ;

            // Book mappings
            CreateMap<Book, BookDto>();

            CreateMap<CreateBookRequest, Book>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())

                .ForMember(dest => dest.AvailableCopies, opt => opt.MapFrom(src => src.TotalCopies))
                .ForMember(dest => dest.BookLoans, opt => opt.Ignore());

            CreateMap<UpdateBookRequest, Book>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.ISBN, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())

                .ForMember(dest => dest.AvailableCopies, opt => opt.Ignore())
                .ForMember(dest => dest.BookLoans, opt => opt.Ignore());

            // BookLoan mappings
            CreateMap<BookLoan, BookLoanDto>()
                .ForMember(dest => dest.IsOverdue, opt => opt.MapFrom(src =>
                    src.ReturnDate == null && DateTime.UtcNow > src.DueDate))
                .ForMember(dest => dest.DaysOverdue, opt => opt.MapFrom(src =>
                    src.ReturnDate == null && DateTime.UtcNow > src.DueDate
                        ? (DateTime.UtcNow - src.DueDate).Days
                        : 0));

            CreateMap<CreateBookLoanRequest, BookLoan>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.LoanDate, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => "Active"))
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())

                .ForMember(dest => dest.User, opt => opt.Ignore())
                .ForMember(dest => dest.Book, opt => opt.Ignore());
        }
    }
}