using Microsoft.Xrm.Sdk;
using Plugins.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xrm.Sdk.Query;
using System.Web;
using Microsoft.Crm.Sdk.Messages;

namespace Plugins.Services
{
    public class AppointmentAccessTeamService : ServiceBase
    {
        private const string teamEntity = "team";

        private const string teamId = "teamid";
        private const string teamName = "name";
        private const string teamType = "teamtype";
        private const string isSystemManaged = "systemmanaged";
        private const string businessUnitLookup = "businessunitid";

        private const int accessTeamType = 1;
        public AppointmentAccessTeamService(LocalPluginContext localPluginContext) : base(localPluginContext)
        {
        }

        public Entity GetAppointmentAccessTeam(Guid appointmentId)
        {
            string accessTeamName = $"appointment|{appointmentId}";
            var query = new QueryExpression(teamEntity);
            query.ColumnSet = new ColumnSet(
                teamId,
                teamName,
                teamType
            );
            query.Criteria.AddCondition(teamType, ConditionOperator.Equal, accessTeamType); // Access team type
            query.Criteria.AddCondition(teamName, ConditionOperator.Equal, accessTeamName);
            query.Criteria.AddCondition(isSystemManaged, ConditionOperator.Equal, false); // Not System managed

            var teams = Service.RetrieveMultiple(query);
            if (teams.Entities.Count == 0)
            {
                return null;
            }
            return teams.Entities[0];
        }

        public Entity CreateAppointmentAccessTeam(Guid appointmentId, EntityReference businessUnitRef)
        {
            string accessTeamName = $"appointment|{appointmentId}";
            var existingTeam = GetAppointmentAccessTeam(appointmentId);
            if (existingTeam != null)
            {
                return existingTeam;
            }
            var newTeam = new Entity(teamEntity);
            newTeam[teamName] = accessTeamName;
            newTeam[teamType] = accessTeamType; // Access team type
            newTeam[isSystemManaged] = false; // Not System managed
            newTeam[businessUnitLookup] = businessUnitRef;
            Guid teamId = Service.Create(newTeam);
            TracingService.Trace($"Created new access team with ID: {teamId} for appointment ID: {appointmentId}");

            //share the appointment with the new access team
            GrantAccessToAppointment(appointmentId, teamId);

            return new Entity(teamEntity, teamId);
        }

        private void GrantAccessToAppointment(Guid appointmentId, Guid teamId)
        {
            // Logic to grant access to the appointment for the access team

            var principalAccess = new PrincipalAccess
            {
                Principal = new EntityReference(teamEntity, teamId),
                AccessMask = AccessRights.ReadAccess | AccessRights.WriteAccess | AccessRights.AppendAccess | AccessRights.AppendToAccess
            };
            var grantAccessRequest = new GrantAccessRequest
            {
                Target = new EntityReference("appointment", appointmentId),
                PrincipalAccess = principalAccess
            };
            Service.Execute(grantAccessRequest);

            TracingService.Trace($"Granted access to appointment ID: {appointmentId} for access team ID: {teamId}.");
        }

        private void AddUserToAccessTeam(Guid teamId, Guid userId)
        {
            Service.Execute(
                new AddMembersTeamRequest
                {
                    TeamId = teamId,
                    MemberIds = new Guid[] { userId }
                });
            TracingService.Trace($"Added user ID: {userId} to access team ID: {teamId}.");
        }

        private void RemoveUserFromAccessTeam(Guid teamId, Guid userId)
        {
            Service.Execute(
                new RemoveMembersTeamRequest
                {
                    TeamId = teamId,
                    MemberIds = new Guid[] { userId }
                });
            TracingService.Trace($"Removed user ID: {userId} from access team ID: {teamId}.");
        }

        private bool IsUserMemberOfAccessTeam(Guid teamId, Guid userId)
        {
            var query = new QueryExpression("systemuser");
            query.ColumnSet = new ColumnSet("systemuserid", "fullname");
            var teamMembershipLink = query.AddLink("teammembership", "systemuserid", "systemuserid");
            teamMembershipLink.LinkCriteria.AddCondition("teamid", ConditionOperator.Equal, teamId);
            query.Criteria.AddCondition("systemuserid", ConditionOperator.Equal, userId);

            var members = Service.RetrieveMultiple(query);
            return members.Entities.Count > 0;
        }
    }
}
