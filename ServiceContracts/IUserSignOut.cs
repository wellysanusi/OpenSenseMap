using ServiceContracts.DTO;

namespace ServiceContracts
{
    /// <summary>
    /// Represents a contract to sign-out user
    /// </summary>
    public interface IUserSignOut
    {
        /// <summary>
        /// Sign-out user
        /// </summary>
        /// <returns>SignOutUserResponse</returns>
        Task<SignOutUserResponse> SignOutUser(SignOutUserRequest signOutUserRequest);
    }
}
