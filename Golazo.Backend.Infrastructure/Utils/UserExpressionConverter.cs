using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Infrastructure.Identity;
using System.Linq.Expressions;

namespace Golazo.Backend.Infrastructure.Utils
{
    /// <summary>
    /// Rewrites expressions written against the domain <see cref="User"/> so EF can run them against <see cref="AppUser"/>
    /// (members are matched by name).
    /// </summary>
    internal static class UserExpressionConverter
    {
        public static Expression<Func<AppUser, TResult>> Convert<TResult>(Expression<Func<User, TResult>> source)
        {
            var parameter = Expression.Parameter(typeof(AppUser), source.Parameters[0].Name);
            var body = new Visitor(source.Parameters[0], parameter).Visit(source.Body)!;
            return Expression.Lambda<Func<AppUser, TResult>>(body, parameter);
        }

        private sealed class Visitor : ExpressionVisitor
        {
            private readonly ParameterExpression _from;
            private readonly ParameterExpression _to;

            public Visitor(ParameterExpression from, ParameterExpression to)
            {
                _from = from;
                _to = to;
            }

            protected override Expression VisitParameter(ParameterExpression node)
                => node == _from ? _to : base.VisitParameter(node);

            protected override Expression VisitMember(MemberExpression node)
            {
                if (node.Expression == _from)
                {
                    var member = typeof(AppUser).GetProperty(node.Member.Name)
                        ?? throw new InvalidOperationException($"AppUser has no property '{node.Member.Name}'.");
                    return Expression.MakeMemberAccess(_to, member);
                }
                return base.VisitMember(node);
            }
        }
    }
}
