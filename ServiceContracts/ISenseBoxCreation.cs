using ServiceContracts.DTO;

namespace ServiceContracts
{
    /// <summary>
    /// Represents a contract to create new sensebox
    /// </summary>
    public interface ISenseBoxCreation
    {
        /// <summary>
        /// Create new sensebox
        /// </summary>
        /// <param name="createNewSenseBoxRequest"></param>
        /// <returns>CreateNewSenseBoxResponse</returns>
        Task<CreateNewSenseBoxResponse> CreateNewSenseBox(CreateNewSenseBoxRequest createNewSenseBoxRequest);
    }
}
