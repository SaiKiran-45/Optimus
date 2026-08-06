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

        public AppointmentAccessService(LocalPluginContext localPluginContext) : base(localPluginContext)
        {
            _appointmentService = new AppointmentService(localPluginContext);
            _cstMemberService = new CSTMemberService(localPluginContext);
            _teamService = new TeamService(localPluginContext);
            _cstService = new CSTService(localPluginContext);
        }

        public void RecalculateAccessForAppointments(Guid cstMemberId)
        {
            // Implement the logic to recalculate access for the appointment
            TracingService.Trace($"Recalculating access of Appointments for CST Member with ID: {cstMemberId}");

            Entity cstMember = _cstMemberService.GetCSTMember(cstMemberId);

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
                EvaluateAppointmentAccess(appointment, staffRef);
            }
        }

        private void EvaluateAppointmentAccess(Entity appointment, EntityReference staffRef)
        {
            // Implement the logic to evaluate and update access for the appointment based on the staff reference
            TracingService.Trace($"Evaluating access for Appointment with ID: {appointment.Id} for Staff with ID: {staffRef.Id}");

        }
    }
}
