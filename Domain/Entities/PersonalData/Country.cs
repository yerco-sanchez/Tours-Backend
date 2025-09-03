using Domain.Entities.Base;

namespace Domain.Entities.PersonalData;

public class Country : BaseNamedEntity
{
    public virtual ICollection<Person> People { get; set; } = new List<Person>();
}
