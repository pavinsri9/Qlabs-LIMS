using System.Threading.Tasks;

namespace Qlabs.Services.Interface
{
    /// <summary>
    /// Fast, read-only PK-projected label resolver for Audit Log descriptions
    /// when controller routes only provide numeric IDs (e.g. Delete, ToggleStatus, RolePrivileges).
    /// </summary>
    public interface IAuditTargetResolver
    {
        Task<string> ResolveDivisionAsync(int id);
        Task<string> ResolveCustomerReviewAsync(int id);
        Task<string> ResolveLabLocationAsync(int id);
        Task<string> ResolveLevelAsync(int id);
        Task<string> ResolvePermissionTypeAsync(int id);
        Task<string> ResolvePrintTypeAsync(int id);
        Task<string> ResolveColorClassificationAsync(int id);
        Task<string> ResolveSampleTypeAsync(int id);
        Task<string> ResolveTestAsync(int id);
        Task<string> ResolveTestMethodAsync(int id);
        Task<string> ResolveTestStageAsync(int id);
        Task<string> ResolveTestStandardAsync(int id);
        Task<string> ResolveWashCareAsync(int id);
        Task<string> ResolveUserAsync(int id);
        Task<string> ResolveRoleAsync(int id);
        Task<string> ResolveRoleMappingAsync(int id);
        Task<string> ResolveRoleAndUserAsync(int userId, int roleId);
        Task<string> ResolveFeatureAsync(int id);
        Task<string> ResolveTestRequestAsync(int id);
        Task<string> ResolveTestReportAsync(int reportId);
        Task<string> ResolveReportColumnAsync(int reportId, int columnId);
        Task<string> ResolveReportRowAsync(int reportId, int rowId);
        Task<string> ResolveReportTemplateAsync(int id);
        Task<string> ResolveTemplateColumnAsync(int templateId, int columnId);
        Task<string> ResolveTemplateRowAsync(int templateId, int rowId);
        Task<string> ResolveSampleFieldAsync(int id);
        Task<(string Name, bool IsActive)> ResolveSampleFieldStatusAsync(int id);
        Task<string> ResolveSampleDetailAsync(int reportId, int sampleDetailId);
    }
}
