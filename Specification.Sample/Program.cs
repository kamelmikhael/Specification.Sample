
using Specification.Sample.Accounts;
using Specification.Sample.Specifications;

var account = new Account()
{
    IsActive = true,
    Amount = 3100
};

var spec = new ActiveAccountSpecification()
    .And(new AmountAccountSpecification(3000));

// if(account.IsActive && account.Amount > 3000)
if (spec.IsSatisfiedBy(account)) Console.WriteLine("Valid rule");
else Console.WriteLine("Invalid rule");

Console.ReadLine();
