using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using Plugins.Base;

namespace Plugins.Services
{
    public class EntitlementService : ServiceBase
    {
        private const string entitlementEntity = "optimus_responsibilityentitlement";

        private const string businessLookup = "optimus_business";
        private const string industryLookup = "optimus_industry";
        private const string geographyLookup = "optimus_geography";
        private const string productLookup = "optimus_product";
        private const string staffLookup = "optimus_user";
        private const string cstManagementTeamLookup = "optimus_cstmanagementteam";
        public EntitlementService(LocalPluginContext localPluginContext) : base(localPluginContext)
        {
        }

        public EntityCollection GetStaffActiveEntitlements(Guid staffId)
        {
            var query = new QueryExpression(entitlementEntity);
            query.ColumnSet = new ColumnSet(
                businessLookup,
                industryLookup,
                geographyLookup,
                productLookup
            );
            query.Criteria.AddCondition(staffLookup, ConditionOperator.Equal, staffId);
            query.Criteria.AddCondition("statecode", ConditionOperator.Equal, 0); // Active status

            return Service.RetrieveMultiple(query);
        }

        public Entity GetEntitlement(Guid entitlementId)
        {
            return Service.Retrieve(entitlementEntity, entitlementId, new ColumnSet(
                businessLookup,
                industryLookup,
                geographyLookup,
                productLookup
            ));
        }
    }
}
