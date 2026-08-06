using Plugins.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.Services
{
    public class AccessManager : ServiceBase
    {
        private readonly AppointmentAccessService _appointmentAccessService;
        public AccessManager(LocalPluginContext localPluginContext) : base(localPluginContext)
        {
            _appointmentAccessService = new AppointmentAccessService(localPluginContext);
        }

        public void RecalculateAccessforCSTMember(Guid cstMemberId)
        {
            // Implement the logic to recalculate access for the CST member
            TracingService.Trace($"Recalculating access for CST Member with ID: {cstMemberId}");
            _appointmentAccessService.RecalculateAccessForAppointments(cstMemberId);
        }
    }
}
