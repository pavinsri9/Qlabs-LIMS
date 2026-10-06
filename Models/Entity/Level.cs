using Qlabs.Models.Common;

namespace Qlabs_Api_main.Models.Entity
{
    public class Level : BaseEntity
    {
        public int LevelId { get; set; }
        public string LevelName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

    }
}