using ServiceContracts.DTO;

namespace ServiceContracts
{
    /// <summary>
    /// Represents a contract to retrieve a sensebox by id
    /// </summary>
    public interface ISenseBoxRetrievalById
    {
        /// <summary>
        /// Retrieve a sensebox by id
        /// </summary>
        /// <param name="getSenseBoxByIdRequest"></param>
        /// <returns>GetSenseBoxByIdResponse</returns>
        Task<GetSenseBoxByIdResponse> GetSenseBoxById(GetSenseBoxByIdRequest getSenseBoxByIdRequest);
    }
}
