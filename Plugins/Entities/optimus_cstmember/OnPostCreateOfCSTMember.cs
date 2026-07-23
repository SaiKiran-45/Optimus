using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using Plugins.Base;
using Plugins.Services;

namespace Plugins.optimus_cstmember
{
    public class OnPostCreateOfCSTMember : BasePlugin
    {
        private const string cstMemberEntity = "optimus_cstmember";
        protected override void ExecutePlugin(LocalPluginContext localContext)
        {
            var context = localContext.PluginExecutionContext;
            if (context.MessageName != "Create" || context.Stage != 40)
            {
                return;
            }
            if(context.InputParameters.Contains("Target") && context.InputParameters["Target"] is Entity target && target.LogicalName == cstMemberEntity)
            {
                var cstMemberId = target.Id;
                var accessManager = new AccessManager(localContext);
                accessManager.RecalculateAccessforCSTMember(cstMemberId);

            }
        }
    }
}
