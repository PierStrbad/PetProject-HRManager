namespace HRManagerAPIwPostgerSQL.Entities.Role.Interface
{
    public interface IRoleService
    {
        Task<List<string>> GetUserRolesService(string userId);
    }
}
