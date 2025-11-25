using Specification.Sample.Specifications;
using System.Linq.Expressions;

namespace Specification.Sample.Accounts;

public class AmountAccountSpecification(int amount) : SpecificationBase<Account>
{
    private readonly int _amount = amount;

    public override Expression<Func<Account, bool>> AsExpression()
        => x => x.Amount > _amount;
}
