using ServiceContracts.DTO;
using ServiceContracts.External.OpenSenseMap.DTO;

namespace ServiceContracts.External.OpenSenseMap.Mappers
{
    public interface IOpenSenseMapRequestMapper
    {
        ExternalRegisterUserRequest Map(RegisterUserRequest request);
        ExternalSignInUserRequest Map(SignInUserRequest request);
        ExternalCreateNewSenseBoxRequest Map(CreateNewSenseBoxRequest request);
        ExternalGetSenseBoxByIdRequest Map(GetSenseBoxByIdRequest request);
    }
}
