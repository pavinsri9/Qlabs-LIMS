using System;
using System.Collections.Generic;
using Qlabs.Models.Common;

namespace Qlabs.Models.Entity
{
    public class WashCareInstruction : BaseEntity
    {
        public int WashCareInstructionId { get; set; }
        public int GroupId { get; set; }    
        public string WashCareInstructionName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}