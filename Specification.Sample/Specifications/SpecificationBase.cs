using System.Linq.Expressions;

namespace Specification.Sample.Specifications;

public abstract class SpecificationBase<T> : ISpecification<T>
{
    public abstract Expression<Func<T, bool>> AsExpression();

    public bool IsSatisfiedBy(T entity)
    {
        var exp = AsExpression().Compile();
        return exp(entity);
    }
}
