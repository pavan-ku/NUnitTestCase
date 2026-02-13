namespace Naava.Application.Interfaces
{
    public interface IRoleService : IService
    {
        /// <summary>
        /// Delete the record of Role
        /// </summary>
        /// <param name="id"></param>
        /// <returns>returns deleted record Successfully</returns>
        Task<bool> DeleteAsync(Guid id);
    }
}
