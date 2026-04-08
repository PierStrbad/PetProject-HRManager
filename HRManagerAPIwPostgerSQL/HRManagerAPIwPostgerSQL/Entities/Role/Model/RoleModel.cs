namespace HRManagerAPIwPostgerSQL.Entities.Role.Model
{
    public record RoleModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
