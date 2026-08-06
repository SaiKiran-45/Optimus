using Microsoft.Xrm.Sdk;
using Plugins.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xrm.Sdk.Query;
using Microsoft.Crm.Sdk.Messages;

namespace Plugins.Services
{
    public class TeamService : ServiceBase
    {
        private const string teamEntity = "team";
        private const string systemUserEntity = "systemuser";
        private const string teamMembershipEntity = "teammembership";

        private const string teamId = "teamid";
        private const string teamName = "name";
        private const string teamType = "teamtype";

        private const string businessLookup = "optimus_business";
        private const string geographyLookup = "optimus_geography";
        private const string businessUnitLookup = "businessunitid";

        private const int ownerTeamType = 0; // Owner team type
        public TeamService(LocalPluginContext localPluginContext) : base(localPluginContext)
        {
        }

        public Entity GetResponsibilityTeam(Guid businessId, Guid geographyId)
        {
            TracingService.Trace($"GetResponsibilityTeam called with businessId: {businessId}, geographyId: {geographyId}");
            var query = new QueryExpression(teamEntity);
            query.ColumnSet = new ColumnSet(
                teamId,
                teamName,
                teamType,
                businessLookup,
                geographyLookup,
                businessUnitLookup
            );
            query.Criteria.AddCondition(teamType, ConditionOperator.Equal, ownerTeamType); // Owner team type
            query.Criteria.AddCondition(teamName, ConditionOperator.BeginsWith, "Responsibility Team");
            query.Criteria.AddCondition(businessLookup, ConditionOperator.Equal, businessId);
            query.Criteria.AddCondition(geographyLookup, ConditionOperator.Equal, geographyId);

            var teams = Service.RetrieveMultiple(query);
            TracingService.Trace($"Found {teams.Entities.Count} responsibility teams for businessId: {businessId}, geographyId: {geographyId}");
            if (teams.Entities.Count == 0)
            {
                return null;
            }
            else if(teams.Entities.Count > 1)
            {
                throw new InvalidPluginExecutionException($"Multiple owner teams found for business {businessId} and geography {geographyId}.");
            }
            return teams.Entities[0];
        }

        public EntityCollection GetResponsibilityTeamMembers(Guid teamId)
        {
            var query = new QueryExpression(systemUserEntity);
            query.ColumnSet = new ColumnSet("systemuserid", "fullname");
            var teamMembershipLink = query.AddLink(teamMembershipEntity, "systemuserid", "systemuserid");
            teamMembershipLink.LinkCriteria.AddCondition("teamid", ConditionOperator.Equal, teamId);
            return Service.RetrieveMultiple(query);
        }

        public bool IsMemberofResponsibilityTeam(Guid teamId, Guid userId)
        {
            var members = GetResponsibilityTeamMembers(teamId);
            foreach (var member in members.Entities)
            {
                if (member.Id == userId)
                {
                    return true;
                }
            }
            return false;
        }

        public void AddUserToResponsibilityTeam(Guid teamId, Guid userId)
        {
            Service.Execute(
                new AddMembersTeamRequest
                {
                    TeamId = teamId,
                    MemberIds = new Guid[] { userId }
                });
        }

        public void RemoveUserFromResponsibilityTeam(Guid teamId, Guid userId)
        {
            Service.Execute(
                new RemoveMembersTeamRequest
                {
                    TeamId = teamId,
                    MemberIds = new Guid[] { userId }
                });
        }
    }
}
