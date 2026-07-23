using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.Models
{
    public class AccessContext
    {

        public Guid? BusinessSegmentId { get; set; }

        public Guid? IndustryId { get; set; }

        public Guid? GeographyId { get; set; }

        public Guid? ProductId { get; set; }
    }
}

