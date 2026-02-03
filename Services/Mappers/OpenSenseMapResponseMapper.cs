using ServiceContracts.DTO;
using ServiceContracts.External.OpenSenseMap.DTO;
using ServiceContracts.External.OpenSenseMap.Mappers;

namespace Services.Mappers
{
    public class OpenSenseMapResponseMapper : IOpenSenseMapResponseMapper
    {
        public RegisterUserResponse Map(ExternalRegisterUserResponse response)
        {
            return new RegisterUserResponse
            {
                Code = response.Code,
                Message = response.Message,
                Token = response.Token,
                RefreshToken = response.RefreshToken,
                Data = response.Data
            };
        }

        public SignInUserResponse Map(ExternalSignInUserResponse response)
        {
            return new SignInUserResponse
            {
                Code = response.Code,
                Message = response.Message,
                Token = response.Token,
                RefreshToken = response.RefreshToken,
                Data = response.Data
            };
        }

        public SignOutUserResponse Map(ExternalSignOutUserResponse response)
        {
            return new SignOutUserResponse
            {
                Code = response.Code,
                Message = response.Message
            };
        }

        public CreateNewSenseBoxResponse Map(ExternalCreateNewSenseBoxResponse response)
        {
            return new CreateNewSenseBoxResponse
            {
                Message = response.Message,
                Data = response.Data
            };
        }

        public GetSenseBoxByIdResponse Map(ExternalGetSenseBoxByIdResponse response)
        {
            return new GetSenseBoxByIdResponse
            {
                Code = response.Code,
                Message = response.Message,
                _Id = response._Id,
                Name = response.Name,
                Exposure = response.Exposure,
                Model = response.Model,
                LastMeasurementAt = response.LastMeasurementAt,
                Weblink = response.Weblink,
                Description = response.Description,
                CreatedAt = response.CreatedAt,
                UpdatedAt = response.UpdatedAt,
                Loc = response.Loc,
                GroupTag = response.GroupTag,
                CurrentLocation = response.CurrentLocation,
                Image = response.Image,
                Sensors = response.Sensors,
                Type = response.Type,
                Properties = response.Properties,
                Geometries = response.Geometries
            };
        }
    }
}
