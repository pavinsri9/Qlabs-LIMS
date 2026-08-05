using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Qlabs.Models.Entity
{
    public class WashCareInstruction : BaseEntity
    {
        public int WashCareInstructionId{get; set;}
        public int groupId {get; set;}    
        public string WashCareInstructionName{get; set;} = string.Empty;
    }
}