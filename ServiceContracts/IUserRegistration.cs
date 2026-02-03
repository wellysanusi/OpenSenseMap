using ServiceContracts.DTO;

namespace ServiceContracts
{
    /// <summary>
    /// Represents a contract to register new user
    /// </summary>
    public interface IUserRegistration
    {
        /// <summary>
        /// Register new user
        /// </summary>
        /// <param name="registerUserRequest">Name, Email, Password, Language</param>
        /// <returns>RegisterUserResponse</returns>
        Task<RegisterUserResponse> RegisterUser(RegisterUserRequest registerUserRequest);
    }
}
