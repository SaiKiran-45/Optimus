using Microsoft.Xrm.Sdk;
using Plugins.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.Services
{
    public class CSTService : ServiceBase
    {
        private const string cstEntity = "optimus_clientserviceteam";
        private const string clientEntity = "account";
        private const string cstMemberEntity = "optimus_cstmember";

        public CSTService(LocalPluginContext localPluginContext) : base(localPluginContext)
        {
        }

        //Create CST
        public Guid CreateCST(Guid clientId, string clientName, EntityReference staffRef)
        {
            Entity cst = new Entity(cstEntity);
            cst["optimus_name"] = "CST - " + clientName;
            Guid cstId = Service.Create(cst);
            TracingService.Trace("CST created with ID: " + cstId.ToString() + "for client " + clientName);
            CreateDefaultCSTMember(cstId, staffRef);
            return cstId;
        }

        private void CreateDefaultCSTMember(Guid cstId, EntityReference staffRef)
        {
            Entity cstMember = new Entity(cstMemberEntity);
            cstMember["optimus_clientserviceteam"] = new EntityReference(cstEntity, cstId);
            cstMember["optimus_staff"] = staffRef;
            cstMember["optimus_membershiptype"] = new OptionSetValue(539310000);
            cstMember["optimus_cstmemberrole"] = new OptionSetValue(539310000);
            cstMember["optimus_admin"] = true ;
            cstMember["optimus_cstapprovaladmin"] = true;
            Service.Create(cstMember);
            TracingService.Trace("Default CST Member created for CST ID: " + cstId.ToString());
        }
        public void LinkClientToCST(Guid clientId, Guid cstId)
        {
            Entity client = new Entity(clientEntity, clientId);
            client["optimus_clientserviceteam"] = new EntityReference(cstEntity, cstId);
            Service.Update(client);
        }
    }
}
