using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using Plugins.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.Services
{
    public class AppointmentService : ServiceBase
    {
        private const string appointmentEntity = "appointment";
        private const string clientLookupOfAppointment = "optimus_client";

        private const string clientEntity = "account";
        private const string clientPrimaryKey = "accountid";
        private const string cstLookupOfClient = "optimus_clientserviceteam";


        public AppointmentService(LocalPluginContext localPluginContext) : base(localPluginContext)
        {
        }

        public EntityCollection GetAppointmentsForCST(Guid cstId)
        {
            var appointmentQuery = new QueryExpression(appointmentEntity)
            {
                ColumnSet = new ColumnSet("optimus_securityclassification", "optimus_client", "optimus_countryterritory")
            };

            var clientLink = appointmentQuery.AddLink(clientEntity, clientLookupOfAppointment, clientPrimaryKey);

            clientLink.LinkCriteria.AddCondition(cstLookupOfClient, ConditionOperator.Equal, cstId);

            return Service.RetrieveMultiple(appointmentQuery);

        }
    }
}
