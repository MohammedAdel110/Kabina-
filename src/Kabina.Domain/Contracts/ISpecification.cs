using System.Linq.Expressions;

namespace Kabina.Domain.Contracts;

public interface ISpecification<T> where T : class
{
    Expression<Func<T, bool>>? Criteria { get; }
    List<Expression<Func<T, object>>> Includes { get; }
}
