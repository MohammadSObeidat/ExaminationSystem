namespace ExaminationSystem.Domain.Common
{
    public interface IBaseEntity<TKey> where TKey : struct
    {
        TKey Id { get; set; }
    }
}
