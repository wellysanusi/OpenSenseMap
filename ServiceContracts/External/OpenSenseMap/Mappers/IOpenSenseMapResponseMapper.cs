using ServiceContracts.DTO;
using ServiceContracts.External.OpenSenseMap.DTO;

namespace ServiceContracts.External.OpenSenseMap.Mappers
{
    public interface IOpenSenseMapResponseMapper
    {
        RegisterUserResponse Map(ExternalRegisterUserResponse response);
        SignInUserResponse Map(ExternalSignInUserResponse response);
        SignOutUserResponse Map(ExternalSignOutUserResponse response);
        CreateNewSenseBoxResponse Map(ExternalCreateNewSenseBoxResponse response);
        GetSenseBoxByIdResponse Map(ExternalGetSenseBoxByIdResponse response);
    }
}
