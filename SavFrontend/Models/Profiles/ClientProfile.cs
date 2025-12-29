using AutoMapper;
using SavFrontend.ViewModels;

namespace SavFrontend.Models.Profiles
{
	public class ClientProfile : Profile
	{
		public ClientProfile()
		{
			
			CreateMap<EditClientModel, ClientDto>();
		}
	}
}
