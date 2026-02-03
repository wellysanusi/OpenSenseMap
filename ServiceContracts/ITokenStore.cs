namespace ServiceContracts
{
    public interface ITokenStore
    {
        /// <summary>
        /// Represents business logic for token retrieval
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        Task<string?> GetToken(string email);

        /// <summary>
        /// Represents business logic for token removal
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        Task RemoveToken(string email);

        /// <summary>
        /// Represents business logic for token storage
        /// </summary>
        /// <param name="email"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        Task StoreToken(string email, string token);
    }
}
