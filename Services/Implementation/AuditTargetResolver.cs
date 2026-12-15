using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Qlabs.API.Data;
using Qlabs.Services.Interface;

namespace Qlabs.Services.Implementation
{
    public class AuditTargetResolver : IAuditTargetResolver
    {
        private readonly AppDbContext _context;

        public AuditTargetResolver(AppDbContext context)
        {
            _context = context;
        }

        public async Task<string> ResolveDivisionAsync(int id)
        {
            var name = await _context.Divisions.AsNoTracking().IgnoreQueryFilters()
                .Where(x => x.DivisionId == id)
                .Select(x => x.Name)
                .FirstOrDefaultAsync();
            return string.IsNullOrWhiteSpace(name) ? $"Division #{id}" : name;
        }

        public async Task<string> ResolveCustomerReviewAsync(int id)
        {
            var name = await _context.CustomerReviews.AsNoTracking().IgnoreQueryFilters()
                .Where(x => x.CustomerReviewId == id)
                .Select(x => x.Review)
                .FirstOrDefaultAsync();
            return string.IsNullOrWhiteSpace(name) ? $"Customer Review #{id}" : name;
        }

        public async Task<string> ResolveLabLocationAsync(int id)
        {
            var name = await _context.LabLocations.AsNoTracking().IgnoreQueryFilters()
                .Where(x => x.LabLocationId == id)
                .Select(x => x.LabName)
                .FirstOrDefaultAsync();
            return string.IsNullOrWhiteSpace(name) ? $"Lab Location #{id}" : name;
        }

        public async Task<string> ResolveLevelAsync(int id)
        {
            var name = await _context.Levels.AsNoTracking().IgnoreQueryFilters()
                .Where(x => x.LevelId == id)
                .Select(x => x.LevelName)
                .FirstOrDefaultAsync();
            return string.IsNullOrWhiteSpace(name) ? $"Level #{id}" : name;
        }

        public async Task<string> ResolvePermissionTypeAsync(int id)
        {
            var name = await _context.PermissionTypes.AsNoTracking().IgnoreQueryFilters()
                .Where(x => x.Id == id)
                .Select(x => x.Name)
                .FirstOrDefaultAsync();
            return string.IsNullOrWhiteSpace(name) ? $"Permission Type #{id}" : name;
        }

        public async Task<string> ResolvePrintTypeAsync(int id)
        {
            var name = await _context.PrintTypes.AsNoTracking().IgnoreQueryFilters()
                .Where(x => x.Id == id)
                .Select(x => x.PrintTyp)
                .FirstOrDefaultAsync();
            return string.IsNullOrWhiteSpace(name) ? $"Print Type #{id}" : name;
        }

        public async Task<string> ResolveColorClassificationAsync(int id)
        {
            var name = await _context.ColorClassifications.AsNoTracking().IgnoreQueryFilters()
                .Where(x => x.Id == id)
                .Select(x => x.ClassificationName)
                .FirstOrDefaultAsync();
            return string.IsNullOrWhiteSpace(name) ? $"Color Classification #{id}" : name;
        }

        public async Task<string> ResolveSampleTypeAsync(int id)
        {
            var name = await _context.SampleTypes.AsNoTracking().IgnoreQueryFilters()
                .Where(x => x.SampleId == id)
                .Select(x => x.SampleName)
                .FirstOrDefaultAsync();
            return string.IsNullOrWhiteSpace(name) ? $"Sample Type #{id}" : name;
        }

        public async Task<string> ResolveTestAsync(int id)
        {
            var name = await _context.Tests.AsNoTracking().IgnoreQueryFilters()
                .Where(x => x.Id == id)
                .Select(x => x.TestName)
                .FirstOrDefaultAsync();
            return string.IsNullOrWhiteSpace(name) ? $"Test #{id}" : name;
        }

        public async Task<string> ResolveTestMethodAsync(int id)
        {
            var name = await _context.TestMethods.AsNoTracking().IgnoreQueryFilters()
                .Where(x => x.TestMethodId == id)
                .Select(x => x.TestMethodName)
                .FirstOrDefaultAsync();
            return string.IsNullOrWhiteSpace(name) ? $"Test Method #{id}" : name;
        }

        public async Task<string> ResolveTestStageAsync(int id)
        {
            var name = await _context.TestStages.AsNoTracking().IgnoreQueryFilters()
                .Where(x => x.Id == id)
                .Select(x => x.Name)
                .FirstOrDefaultAsync();
            return string.IsNullOrWhiteSpace(name) ? $"Test Stage #{id}" : name;
        }

        public async Task<string> ResolveTestStandardAsync(int id)
        {
            var name = await _context.TestStandards.AsNoTracking().IgnoreQueryFilters()
                .Where(x => x.TestStandardId == id)
                .Select(x => x.TestStandardName)
                .FirstOrDefaultAsync();
            return string.IsNullOrWhiteSpace(name) ? $"Test Standard #{id}" : name;
        }

        public async Task<string> ResolveWashCareAsync(int id)
        {
            var name = await _context.WashCareInstructions.AsNoTracking().IgnoreQueryFilters()
                .Where(x => x.WashCareInstructionId == id)
                .Select(x => x.WashCareInstructionName)
                .FirstOrDefaultAsync();
            return string.IsNullOrWhiteSpace(name) ? $"Wash Care #{id}" : name;
        }

        public async Task<string> ResolveUserAsync(int id)
        {
            var item = await _context.Users.AsNoTracking().IgnoreQueryFilters()
                .Where(x => x.UsersId == id)
                .Select(x => new { x.UserName, x.UserBioId })
                .FirstOrDefaultAsync();
            return item != null ? $"{item.UserName} (Bio ID: {item.UserBioId})" : $"User #{id}";
        }

        public async Task<string> ResolveRoleAsync(int id)
        {
            var name = await _context.Roles.AsNoTracking().IgnoreQueryFilters()
                .Where(x => x.RoleId == id)
                .Select(x => x.RoleName)
                .FirstOrDefaultAsync();
            return string.IsNullOrWhiteSpace(name) ? $"Role #{id}" : name;
        }

        public async Task<string> ResolveRoleMappingAsync(int id)
        {
            var item = await _context.RoleMappings.AsNoTracking().IgnoreQueryFilters()
                .Where(x => x.Id == id)
                .Select(x => new
                {
                    UserName = x.user != null ? x.user.UserName : null,
                    UserBioId = x.user != null ? x.user.UserBioId : 0,
                    RoleName = x.role != null ? x.role.RoleName : null,
                    x.UserId,
                    x.RoleId
                })
                .FirstOrDefaultAsync();

            if (item == null) return $"Role Mapping #{id}";
            var userLabel = !string.IsNullOrWhiteSpace(item.UserName)
                ? $"{item.UserName} ({item.UserBioId})"
                : $"User #{item.UserId}";
            var roleLabel = !string.IsNullOrWhiteSpace(item.RoleName)
                ? item.RoleName
                : $"Role #{item.RoleId}";
            return $"{roleLabel} role from {userLabel}";
        }

        public async Task<string> ResolveRoleAndUserAsync(int userId, int roleId)
        {
            var user = await _context.Users.AsNoTracking().IgnoreQueryFilters()
                .Where(x => x.UsersId == userId)
                .Select(x => new { x.UserName, x.UserBioId })
                .FirstOrDefaultAsync();
            var roleName = await _context.Roles.AsNoTracking().IgnoreQueryFilters()
                .Where(x => x.RoleId == roleId)
                .Select(x => x.RoleName)
                .FirstOrDefaultAsync();

            var userLabel = user != null ? $"{user.UserName} ({user.UserBioId})" : $"User #{userId}";
            var roleLabel = !string.IsNullOrWhiteSpace(roleName) ? roleName : $"Role #{roleId}";
            return $"{roleLabel} role to {userLabel}";
        }

        public async Task<string> ResolveFeatureAsync(int id)
        {
            var name = await _context.Features.AsNoTracking().IgnoreQueryFilters()
                .Where(x => x.Id == id)
                .Select(x => x.Name)
                .FirstOrDefaultAsync();
            return string.IsNullOrWhiteSpace(name) ? $"Feature #{id}" : name;
        }

        public async Task<string> ResolveTestRequestAsync(int id)
        {
            var item = await _context.TestRequests.AsNoTracking().IgnoreQueryFilters()
                .Where(x => x.TestRequestId == id)
                .Select(x => new { x.TestReportNo, x.BarCode })
                .FirstOrDefaultAsync();
            if (item == null) return $"Test Request #{id}";
            return !string.IsNullOrWhiteSpace(item.TestReportNo) ? item.TestReportNo : item.BarCode;
        }

        public async Task<string> ResolveTestReportAsync(int reportId)
        {
            var item = await _context.TestReports.AsNoTracking().IgnoreQueryFilters()
                .Where(r => r.Id == reportId)
                .Select(r => new
                {
                    ReportNo = r.TestRequest != null ? r.TestRequest.TestReportNo : null,
                    r.BarCode,
                    r.IsRevision,
                    r.RevisionSuffix
                })
                .FirstOrDefaultAsync();

            if (item == null) return $"Test Report #{reportId}";
            var baseNo = !string.IsNullOrWhiteSpace(item.ReportNo) ? item.ReportNo : item.BarCode;
            return item.IsRevision ? $"{baseNo}{item.RevisionSuffix ?? "A"}" : baseNo;
        }

        public async Task<string> ResolveReportColumnAsync(int reportId, int columnId)
        {
            var colName = await _context.ReportColumns.AsNoTracking().IgnoreQueryFilters()
                .Where(c => c.Id == columnId)
                .Select(c => c.Name)
                .FirstOrDefaultAsync();
            var reportNo = await ResolveTestReportAsync(reportId);
            return $"{(string.IsNullOrWhiteSpace(colName) ? $"Column #{columnId}" : colName)} in {reportNo}";
        }

        public async Task<string> ResolveReportRowAsync(int reportId, int rowId)
        {
            var rowName = await _context.ReportRows.AsNoTracking().IgnoreQueryFilters()
                .Where(r => r.Id == rowId)
                .Select(r => r.Name)
                .FirstOrDefaultAsync();
            var reportNo = await ResolveTestReportAsync(reportId);
            return $"{(string.IsNullOrWhiteSpace(rowName) ? $"Row #{rowId}" : rowName)} in {reportNo}";
        }

        public async Task<string> ResolveReportTemplateAsync(int id)
        {
            var name = await _context.ReportTemplates.AsNoTracking().IgnoreQueryFilters()
                .Where(t => t.Id == id)
                .Select(t => t.Name)
                .FirstOrDefaultAsync();
            return string.IsNullOrWhiteSpace(name) ? $"Template #{id}" : name;
        }

        public async Task<string> ResolveTemplateColumnAsync(int templateId, int columnId)
        {
            var colName = await _context.TemplateColumns.AsNoTracking().IgnoreQueryFilters()
                .Where(c => c.Id == columnId)
                .Select(c => c.Name)
                .FirstOrDefaultAsync();
            var tplName = await ResolveReportTemplateAsync(templateId);
            return $"{(string.IsNullOrWhiteSpace(colName) ? $"Column #{columnId}" : colName)} in {tplName}";
        }

        public async Task<string> ResolveTemplateRowAsync(int templateId, int rowId)
        {
            var rowName = await _context.TemplateRows.AsNoTracking().IgnoreQueryFilters()
                .Where(r => r.Id == rowId)
                .Select(r => r.Name)
                .FirstOrDefaultAsync();
            var tplName = await ResolveReportTemplateAsync(templateId);
            return $"{(string.IsNullOrWhiteSpace(rowName) ? $"Row #{rowId}" : rowName)} in {tplName}";
        }

        public async Task<string> ResolveSampleFieldAsync(int id)
        {
            var name = await _context.SampleFieldMasters.AsNoTracking().IgnoreQueryFilters()
                .Where(f => f.Id == id)
                .Select(f => f.FieldName)
                .FirstOrDefaultAsync();
            return string.IsNullOrWhiteSpace(name) ? $"Sample Field #{id}" : name;
        }

        public async Task<(string Name, bool IsActive)> ResolveSampleFieldStatusAsync(int id)
        {
            var item = await _context.SampleFieldMasters.AsNoTracking().IgnoreQueryFilters()
                .Where(f => f.Id == id)
                .Select(f => new { f.FieldName, f.IsActive })
                .FirstOrDefaultAsync();
            if (item == null) return ($"Sample Field #{id}", false);
            return (string.IsNullOrWhiteSpace(item.FieldName) ? $"Sample Field #{id}" : item.FieldName, item.IsActive);
        }

        public async Task<string> ResolveSampleDetailAsync(int reportId, int sampleDetailId)
        {
            var fieldName = await _context.SampleDetails.AsNoTracking().IgnoreQueryFilters()
                .Where(sd => sd.Id == sampleDetailId)
                .Select(sd => sd.SampleField != null ? sd.SampleField.FieldName : null)
                .FirstOrDefaultAsync();
            var reportNo = await ResolveTestReportAsync(reportId);
            return $"{(string.IsNullOrWhiteSpace(fieldName) ? $"Sample Detail #{sampleDetailId}" : fieldName)} in {reportNo}";
        }
    }
}
