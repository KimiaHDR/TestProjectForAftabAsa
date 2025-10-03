namespace test.AllServices.CommonServices.Application.Contracts.Dtos
{
    public class PanelIdentityDto<T>
    {
        public T Id { get; set; }
        public int EntityId { get; set; }
        public int RoleId { get; set; }
        public int RoleAccountId { get; set; }
    }
}
