using System.Linq.Expressions;

namespace Specification.Sample.Specifications;

public interface ISpecification<T>
{
    bool IsSatisfiedBy(T entity);

    Expression<Func<T, bool>> AsExpression();
}
