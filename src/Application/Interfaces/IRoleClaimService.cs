namespace Naava.Application.Interfaces
{
    public interface IRoleClaimService : IService
    {
        /// <summary>
        /// Delete the record of RoleClaim
        /// </summary>
        /// <param name="id"></param>
        /// <returns>returns deleted record Successfully</returns>
        Task<bool> DeleteAsync(Guid id);

    }
}
