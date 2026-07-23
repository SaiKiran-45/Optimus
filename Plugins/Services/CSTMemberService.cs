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
    public class CSTMemberService : ServiceBase
    {
        private const string cstMemberEntity = "optimus_cstmember";
        public CSTMemberService(LocalPluginContext localPluginContext) : base(localPluginContext)
        {
        }

        public Entity GetCSTMember(Guid cstMemberId)
        {
            return Service.Retrieve(cstMemberEntity, cstMemberId, 
                new ColumnSet(
                    "optimus_clientserviceteam", 
                    "optimus_staff", 
                    "optimus_membershiptype",
                    "statecode"
                    ));
        }
    }
}
