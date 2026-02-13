namespace Naava.Application.Interfaces
{
    public interface IUserClaimService : IService
    {
        /// <summary>
        /// Delete the record of User Claim
        /// </summary>
        /// <param name="id"></param>
        /// <returns>returns deleted record Successfully</returns>
        Task<bool> DeleteAsync(Guid id);
    }
}
