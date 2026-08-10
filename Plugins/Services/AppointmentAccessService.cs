using Microsoft.Xrm.Sdk;
using Plugins.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.Services
{
    public class AppointmentAccessService : ServiceBase
    {
        private readonly AppointmentService _appointmentService;
        private readonly CSTMemberService _cstMemberService;
        private readonly TeamService _teamService;
        private readonly CSTService _cstService;
        private readonly ClientService _clientService;
        public AppointmentAccessService(LocalPluginContext localPluginContext) : base(localPluginContext)
        {
            _appointmentService = new AppointmentService(localPluginContext);
            _cstMemberService = new CSTMemberService(localPluginContext);
            _teamService = new TeamService(localPluginContext);
            _cstService = new CSTService(localPluginContext);
            _clientService = new ClientService(localPluginContext);
        }

        public void RecalculateAccessForAppointments(Guid cstMemberId)
        {
            // Implement the logic to recalculate access for the appointment
            TracingService.Trace($"Recalculating access of Appointments for CST Member with ID: {cstMemberId}");

            Entity cstMember = _cstMemberService.GetCSTMember(cstMemberId);
            if (cstMember == null)
            {
                TracingService.Trace($"CST Member with ID: {cstMemberId} not found.");
                return;
            }

            EntityReference cstRef = cstMember.GetAttributeValue<EntityReference>("optimus_clientserviceteam");
            EntityReference staffRef = cstMember.GetAttributeValue<EntityReference>("optimus_staff");

            if (cstRef == null || staffRef == null)
            {
                TracingService.Trace($"CST Member with ID: {cstMemberId} does not have a valid CST or Staff reference.");
                return;
            }

            var appointments = _appointmentService.GetAppointmentsForCST(cstRef.Id);
            if (appointments.Entities.Count == 0)
            {
                TracingService.Trace($"No appointments found for CST with ID: {cstRef.Id}");
                return;
            }

            foreach (var appointment in appointments.Entities)
            {
                // Logic to update the access for each appointment
                TracingService.Trace($"Updating access for Appointment with ID: {appointment.Id} for CST Member with ID: {cstMemberId}");
                EvaluateAppointmentAccess(appointment, cstMember);
            }
        }

        private void EvaluateAppointmentAccess(Entity appointment, Entity cstMember)
        {
            // Implement the logic to evaluate and update access for the appointment based on the staff reference
            TracingService.Trace($"Evaluating access for Appointment with ID: {appointment.Id} for Cst Member with ID: {cstMember.Id}");

            var membershipType = cstMember.GetAttributeValue<OptionSetValue>("optimus_membershiptype")?.Value;
            if (membershipType == null)
            {
                TracingService.Trace($"CST Member with ID: {cstMember.Id} does not have a valid membership type.");
                return;
            }

            var securityClassification = appointment.GetAttributeValue<OptionSetValue>("optimus_securityclassification")?.Value;
            if (securityClassification == null)
            {
                TracingService.Trace($"Appointment {appointment.Id} does not have a Security Classification.");
                return;
            }

            bool shouldHaveAccess = false;

            //Inner CST Member
            if (membershipType == 539310000)
            {
                if (securityClassification == 539310002 || securityClassification == 539310003) //SL3 & SL4
                {
                    shouldHaveAccess = true;
                }
            }

            //Outer CST Member
            if (membershipType == 539310001)
            {
                if (securityClassification == 539310003) // SL4
                {
                    shouldHaveAccess = HasEntitlementAccess(appointment, cstMember);
                }
            }

            updateAppointmentAccess(appointment, cstMember, true);
        }

        private bool HasEntitlementAccess(Entity appointment, Entity cstMember)
        {
            var clientRef = appointment.GetAttributeValue<EntityReference>("optimus_client");
            var countryRef = appointment.GetAttributeValue<EntityReference>("optimus_countryterritory");
            var staffRef = cstMember.GetAttributeValue<EntityReference>("optimus_staff");
            if (clientRef == null || countryRef == null || staffRef == null)
            {
                TracingService.Trace($"Appointment {appointment.Id} or CST Member {cstMember.Id} does not have valid references for client, country, or staff.");
                return false;
            }

            var client = _clientService.GetClient(clientRef.Id);
            if (client == null)
            {
                TracingService.Trace($"Client with ID: {clientRef.Id} not found.");
                return false;
            }
            var businessSegmentRef = client.GetAttributeValue<EntityReference>("optimus_businesssegment");
            if (businessSegmentRef == null)
            {
                TracingService.Trace($"Client with ID: {clientRef.Id} does not have a Business Segment");
                return false;
            }

            var responsibilityTeam = _teamService.GetResponsibilityTeam(businessSegmentRef.Id, countryRef.Id);
            if (responsibilityTeam == null)
            {
                TracingService.Trace($"No responsibility team found for Business Segment {businessSegmentRef.Id} and Country {countryRef.Id}");
                return false;
            }

            return _teamService.IsMemberOfResponsibilityTeam(responsibilityTeam.Id, staffRef.Id);
        }

        private void updateAppointmentAccess(Entity appointment, Entity cstMember, bool shouldHaveAccess)
        {
            // Implement the logic to update the access for the appointment based on shouldHaveAccess
            TracingService.Trace($"Updating access for Appointment with ID: {appointment.Id} for CST Member with ID: {cstMember.Id}. Should have access: {shouldHaveAccess}");
            // Here you would implement the logic to actually update the access in your system.
            if (shouldHaveAccess)
            {
                // Grant access logic
                TracingService.Trace($"Granting access to Appointment {appointment.Id} for CST Member {cstMember.Id}");
            }
            else
            {
                // Revoke access logic
                TracingService.Trace($"CST Member {cstMember.Id} should not have access to Appointment {appointment.Id}");
            }
        }

    }
}
