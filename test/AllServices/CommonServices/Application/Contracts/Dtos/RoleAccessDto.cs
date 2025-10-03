namespace test.AllServices.CommonServices.Application.Contracts.Dtos
{
    public class RoleAccessDto
    {
        public int Role { get; set; }
        public string Access { get; set; }
        public RoleAccessDto(int role, string access)
        {
            Role = role;
            Access = access;
        }
    }
}
