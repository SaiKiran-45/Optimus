using Microsoft.Xrm.Sdk;
using Plugins.Base;
using Plugins.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.Entities.optimus_cstmember
{
    public class OnPreDeleteOfCSTMember : BasePlugin
    {
        private const string cstMemberEntity = "optimus_cstmember";
        protected override void ExecutePlugin(LocalPluginContext localContext)
        {
            var context = localContext.PluginExecutionContext;

            if (context.MessageName != "Delete" || context.Stage != 20)
            {
                return;
            }
            if(context.InputParameters.Contains("Target") && context.InputParameters["Target"] is EntityReference targetRef)
            {
                if(targetRef.LogicalName != cstMemberEntity)
                {
                    return;
                }

                var accessManager = new AccessManager(localContext);
                accessManager.RecalculateAccessforCSTMember(targetRef.Id);
            }
        }
    }
}
