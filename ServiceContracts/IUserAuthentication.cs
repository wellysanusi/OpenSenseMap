using ServiceContracts.DTO;

namespace ServiceContracts
{
    /// <summary>
    /// Represents a contract to sign-in registered user
    /// </summary>
    public interface IUserAuthentication
    {
        /// <summary>
        /// Sign-in registered user
        /// </summary>
        /// <param name="signInUserResponse">Email, Password</param>
        /// <returns>SignInUserResponse</returns>
        Task<SignInUserResponse> SignInUser(SignInUserRequest signInUserResponse);
    }
}
