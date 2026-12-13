using Autofac;
using Microsoft.EntityFrameworkCore;
using RiskManagement.Application;
using RiskManagement.Infrastructure.Query;
using RiskManagement.Infrastructure.Persistence.Repository;
using RiskManagement.Infrastructure.Configuration.Service;
using RiskManagement.Presentation.Facade.Command;
using RiskManagement.Presentation.Facade.Query;
using RiskManagement.Presentation.Facade.Contracts.RiskType;
using RiskManagement.Presentation.Facade.Contracts.Probability;
using RiskManagement.Presentation.Facade.Contracts.Consequence;
using RiskManagement.Presentation.Facade.Contracts.Security;
namespace RiskManagement.Infrastructure.Configuration;

public sealed class RiskManagementModule(string connectionString) : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<ActingIdentityResolver>().InstancePerLifetimeScope();
        builder.RegisterType<PositionContext>().AsSelf().As<IPositionContext>().As<IFacadePermissionGuard>().InstancePerLifetimeScope();
        builder.RegisterAssemblyTypes(typeof(RiskTypeRepository).Assembly).Where(t => t.Name.EndsWith("Repository"))
            .AsImplementedInterfaces().InstancePerLifetimeScope();
        builder.RegisterAssemblyTypes(typeof(RiskTypeService).Assembly).Where(t => t.Namespace == typeof(RiskTypeService).Namespace)
            .AsImplementedInterfaces().InstancePerLifetimeScope();
        builder.RegisterAssemblyTypes(typeof(RiskTypeCommandHandler).Assembly, typeof(RiskTypeQueryHandler).Assembly)
            .Where(t => t.Name.EndsWith("Handler")).AsImplementedInterfaces().InstancePerLifetimeScope();
        builder.Register(c => new RiskManagementCommandContext(
            new DbContextOptionsBuilder<RiskManagementCommandContext>().UseSqlServer(connectionString).Options, c.Resolve<IPositionContext>()))
            .AsSelf().As<DbContext>().InstancePerLifetimeScope();
        builder.Register(c => new RiskManagementQueryContext(
            new DbContextOptionsBuilder<RiskManagementQueryContext>().UseSqlServer(connectionString).Options, c.Resolve<IPositionContext>()))
            .AsSelf().InstancePerLifetimeScope();
        Guard<IRiskTypeCommandFacade, RiskTypeCommandFacade>(builder);
        Guard<IRiskTypeQueryFacade, RiskTypeQueryFacade>(builder);
        Guard<IProbabilityCommandFacade, ProbabilityCommandFacade>(builder);
        Guard<IProbabilityQueryFacade, ProbabilityQueryFacade>(builder);
        Guard<IConsequenceCommandFacade, ConsequenceCommandFacade>(builder);
        Guard<IConsequenceQueryFacade, ConsequenceQueryFacade>(builder);
    }

    private static void Guard<T, TImpl>(ContainerBuilder builder) where T : class where TImpl : class, T
    {
        builder.RegisterType<TImpl>().AsSelf().InstancePerLifetimeScope();
        builder.Register(c => PermissionGuardedProxy<T>.Wrap(c.Resolve<TImpl>(), c.Resolve<IFacadePermissionGuard>()))
            .As<T>().InstancePerLifetimeScope();
    }
}
