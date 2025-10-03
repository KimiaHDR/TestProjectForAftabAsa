using System.ComponentModel.DataAnnotations;

namespace test.AllServices.CommonServices.Infrastructure.Data.Config
{
    public  class EntityId<T>
    {
        [Key]
        public T Id { get; set; }
    }
}
