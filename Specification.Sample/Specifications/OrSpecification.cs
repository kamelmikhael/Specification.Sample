using System.Linq.Expressions;

namespace Specification.Sample.Specifications;

public class OrSpecification<T> : SpecificationBase<T>
{
    private readonly ISpecification<T> _leftSpec;
    private readonly ISpecification<T> _rightSpec;

    public OrSpecification(ISpecification<T> leftSpec,
                            ISpecification<T> rightSpec)
    {
        _leftSpec = leftSpec;
        _rightSpec = rightSpec;
    }

    public override Expression<Func<T, bool>> AsExpression()
    {
        var leftExp = _leftSpec.AsExpression();
        var rightExp = _rightSpec.AsExpression();

        var param = Expression.Parameter(typeof(T));
        var body = Expression.OrElse(Expression.Invoke(leftExp, param)
            , Expression.Invoke(rightExp, param));

        return Expression.Lambda<Func<T, bool>>(body, param);
    }
}