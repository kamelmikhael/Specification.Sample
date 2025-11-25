using Specification.Sample.Specifications;
using System.Linq.Expressions;

namespace Specification.Sample.Accounts;

public class ActiveAccountSpecification : SpecificationBase<Account>
{
    public override Expression<Func<Account, bool>> AsExpression()
        => x => x.IsActive;
}
