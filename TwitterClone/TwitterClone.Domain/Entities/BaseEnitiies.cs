
namespace TwitterClone.Domain.Entities
{
    public class BaseEnitiies
    {
       


        public Guid Id { get;  set; }
        public DateTime CreatedAt { get;  set; }
        public DateTime? ModifiedAt { get;  set; }
        public Guid CreatedBy { get;  set; }
        public Guid? ModifiedBy { get;  set; }

     

        public BaseEnitiies( Guid id ) {
            Id = id;
            CreatedAt = DateTime.UtcNow;
        }

        public void MarkAsModified()
        {
            ModifiedAt = DateTime.UtcNow;
        }


        public virtual string Description()
        {
            return $"BaseEntity: Id: {Id}, CreatedAt: {CreatedAt}, ModifiedAt: {ModifiedAt}, CreatedBy: {CreatedBy}, ModifiedBy: {ModifiedAt}";
        }




    }
}
