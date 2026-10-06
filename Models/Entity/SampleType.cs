using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Qlabs.Models.Common;

namespace Qlabs.Models.Entity
{
    public class SampleType : BaseEntity
    {
        public int SampleId{get; set;}
        public string SampleName{get; set;} = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}