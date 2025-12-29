using AutoMapper;
using SavFrontend.ViewModels;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SavFrontend.Models.Profiles
{
	public class UserProfile : Profile
	{
		public UserProfile()
		{
			CreateMap<UserDto, EditUserModel>()
				.ForMember(dest => dest.ConfirmEmail,
						   opt => opt.MapFrom(src => src.email));

			CreateMap<EditUserModel, UserDto>();
		}
	}
}