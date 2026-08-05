namespace Qlabs.Models.DTOs.UnitMasterDto
{
    /// <summary>
    /// POST request body for UnitMaster.
    /// UnitMaster is a global master table — no DepartmentId.
    /// </summary>
    public class CreateUnitMasterDto
    {
        public string UnitName { get; set; } = string.Empty;
        public string Symbol { get; set; } = string.Empty;
    }
}
