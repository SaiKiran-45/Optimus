using Microsoft.Xrm.Sdk;
using Plugins.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.Services
{
    public abstract class ServiceBase
    {
        protected readonly IOrganizationService Service;
        protected readonly ITracingService TracingService;
        protected readonly IPluginExecutionContext Context;

        protected ServiceBase(LocalPluginContext localPluginContext)
        {
            Service = localPluginContext.OrganizationService;
            TracingService = localPluginContext.TracingService;
            Context = localPluginContext.PluginExecutionContext;
        }

    }
}
