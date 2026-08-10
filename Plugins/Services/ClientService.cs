using Microsoft.Xrm.Sdk;
using Plugins.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xrm.Sdk.Query;

namespace Plugins.Services
{
    public class ClientService : ServiceBase
    {
        private const string clientEntity = "account";
        public ClientService(LocalPluginContext localPluginContext) : base(localPluginContext)
        {
        }

        public Entity GetClient(Guid clientId)
        {
            var query = new QueryExpression(clientEntity)
            {
                ColumnSet = new ColumnSet("name", "optimus_businesssegment")
            };
            query.Criteria.AddCondition("accountid", ConditionOperator.Equal, clientId);
            var clients = Service.RetrieveMultiple(query);
            if(clients.Entities.Count == 0)
            {
                TracingService.Trace($"Client with ID: {clientId} not found.");
                return null;
            }
            return clients.Entities[0];
        }
    }
}
