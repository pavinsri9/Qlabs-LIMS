namespace Qlabs.Models.DTOs.UnitMasterDto
{
    /// <summary>PUT request body for UnitMaster.</summary>
    public class UpdateUnitMasterDto
    {
        public string UnitName { get; set; } = string.Empty;
        public string Symbol { get; set; } = string.Empty;
    }
}
