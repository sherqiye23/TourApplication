namespace Domain.Models.Base_Entities
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CreatedDate { get; private set; } = DateTime.Now;
    }
}
