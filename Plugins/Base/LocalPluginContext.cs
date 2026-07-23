using System;
using Microsoft.Xrm.Sdk;

namespace Plugins.Base
{
    public class LocalPluginContext
    {
        public IPluginExecutionContext PluginExecutionContext { get; }
        public IOrganizationService OrganizationService { get; }
        public ITracingService TracingService { get; }
        public LocalPluginContext(IServiceProvider serviceProvider)
        {
            PluginExecutionContext = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));
            var serviceFactory = (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));
            OrganizationService = serviceFactory.CreateOrganizationService(PluginExecutionContext.UserId);
            TracingService = (ITracingService)serviceProvider.GetService(typeof(ITracingService));
        }
    }
}