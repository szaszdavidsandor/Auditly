using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.Internal;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using System.Linq.Expressions;

namespace Tests.Test
{
    public abstract class RepositoryTestBase<TEntity> where TEntity : class
    {
        protected readonly ConnectionDbContext context;

        protected readonly DbSet<TEntity> mockedDbSet = Substitute.For<DbSet<TEntity>, IAsyncEnumerable<TEntity>, IQueryable>();

        protected readonly IQueryable<bool> boolQuery = Substitute.For<IQueryable<bool>, IAsyncEnumerable<bool>>();

        protected readonly IAsyncEnumerable<TEntity> dbSetRows;

        protected readonly IAsyncEnumerable<bool> boolQueryRows;

        protected readonly IAsyncQueryProvider fromSqlProvider = Substitute.For<IAsyncQueryProvider>();

        protected readonly IAsyncQueryProvider sqlQueryProvider = Substitute.For<IAsyncQueryProvider>();

        protected RepositoryTestBase(Action<ConnectionDbContext, DbSet<TEntity>> dbSet)
        {
            var options = new DbContextOptionsBuilder<ConnectionDbContext>()
                .UseNpgsql("Host=localhost")
                .Options;

            context = Substitute.ForPartsOf<ConnectionDbContext>(options);
            dbSet(context, mockedDbSet);

            dbSetRows = (IAsyncEnumerable<TEntity>)mockedDbSet;
            boolQueryRows = (IAsyncEnumerable<bool>)boolQuery;

            var entityType = context.Model.FindEntityType(typeof(TEntity))!;
            var queryRoot = new EntityQueryRootExpression(fromSqlProvider, entityType);

            ((IQueryable)mockedDbSet).Provider.Returns(fromSqlProvider);
            ((IQueryable)mockedDbSet).Expression.Returns(queryRoot);

            fromSqlProvider.CreateQuery<TEntity>(Arg.Any<Expression>()).Returns((IQueryable<TEntity>)mockedDbSet);

            var services = ((IInfrastructure<IServiceProvider>)context).Instance;

            var databaseDependencies = Substitute.For<IRelationalDatabaseFacadeDependencies>();
            databaseDependencies.QueryProvider.Returns(sqlQueryProvider);
            databaseDependencies.AdHocMapper.Returns(services.GetRequiredService<IAdHocMapper>());
            databaseDependencies.TypeMappingSource.Returns(services.GetRequiredService<IRelationalTypeMappingSource>());

            var database = Substitute.For<DatabaseFacade, IDatabaseFacadeDependenciesAccessor>(context);
            ((IDatabaseFacadeDependenciesAccessor)database).Dependencies.Returns(databaseDependencies);

            context.Database.Returns(database);

            sqlQueryProvider.CreateQuery<bool>(Arg.Any<Expression>()).Returns(boolQuery);
        }

        protected static string CalledFunctionName(IAsyncQueryProvider provider)
        {
            var call = provider.ReceivedCalls().First();

            var queryExpression = call.GetArguments()[0];

            string sql;

            if (queryExpression is FromSqlQueryRootExpression fromSqlQuery)
                sql = fromSqlQuery.Sql;
            else
                sql = ((SqlQueryRootExpression)queryExpression!).Sql;

            int openingBracket = sql.IndexOf('(');
            int nameStart = sql.LastIndexOf(' ', openingBracket) + 1;

            string functionName = sql.Substring(nameStart, openingBracket - nameStart);

            return functionName + "()";
        }
    }
}
