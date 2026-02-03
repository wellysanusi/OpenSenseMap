using ServiceContracts.DTO;
using ServiceContracts.External.OpenSenseMap.DTO;
using ServiceContracts.External.OpenSenseMap.Mappers;

namespace Services.Mappers
{
    public class OpenSenseMapRequestMapper : IOpenSenseMapRequestMapper
    {
        public ExternalRegisterUserRequest Map(RegisterUserRequest request)
        {
            return new ExternalRegisterUserRequest
            {
                Name = request.Name,
                Email = request.Email,
                Password = request.Password,
                Language = request.Language
            };
        }

        public ExternalSignInUserRequest Map(SignInUserRequest request)
        {
            return new ExternalSignInUserRequest
            {
                Email = request.Email,
                Password = request.Password
            };
        }

        public ExternalCreateNewSenseBoxRequest Map(CreateNewSenseBoxRequest request)
        {
            return new ExternalCreateNewSenseBoxRequest
            {
                Name = request.Name,
                Description = request.Description,
                Grouptag = request.Grouptag,
                Exposure = request.Exposure,
                Location = request.Location,
                Model = request.Model,
                Sensors = request.Sensors,
                SensorTemplates = request.SensorTemplates,
                Mqtt = request.Mqtt,
                Ttn = request.Ttn,
                UseAuth = request.UseAuth,
                SharedBox = request.SharedBox
            };
        }

        public ExternalGetSenseBoxByIdRequest Map(GetSenseBoxByIdRequest request)
        {
            return new ExternalGetSenseBoxByIdRequest
            {
                SenseBoxId = request.SenseBoxId,
                Format = request.Format
            };
        }
    }
}
