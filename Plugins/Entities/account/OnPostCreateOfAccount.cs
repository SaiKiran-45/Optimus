using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xrm.Sdk;
using Plugins.Base;
using Plugins.Services;

namespace Plugins.account
{
    public class OnPostCreateOfAccount : BasePlugin
    {
        private const string clientEntity = "account";
        protected override void ExecutePlugin(LocalPluginContext localContext)
        {
            var context = localContext.PluginExecutionContext;
            if (context.MessageName != "Create" || context.Stage != 40)
            {
                return;
            }
            if (context.InputParameters.Contains("Target") && context.InputParameters["Target"] is Entity target && target.LogicalName == clientEntity)
            {
                Guid clientId = target.Id;
                string clientName = target.GetAttributeValue<string>("name");
                EntityReference staffRef = target.GetAttributeValue<EntityReference>("ownerid");

                var cstService = new CSTService(localContext);
                Guid cstId = cstService.CreateCST(clientId, clientName, staffRef);

                cstService.LinkClientToCST(clientId, cstId);
                //Hello git
            }
        }
    }
}
