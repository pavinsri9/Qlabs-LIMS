using Qlabs.Exceptions;
using Testing_Module.Models.DTOs.ReportTemplateDto;
using Testing_Module.Models.Entity;
using Testing_Module.Repositories.Interface;
using Testing_Module.Services.Interface;

namespace Testing_Module.Services.Implementation;

public class TemplateService : ITemplateService
{
    private readonly IReportTemplateRepository _repository;

    public TemplateService(IReportTemplateRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ReportTemplateSummaryDto>> GetTemplatesAsync(bool? isActive = null)
    {
        var templates = await _repository.GetAllAsync(isActive);

        return templates.Select(t => new ReportTemplateSummaryDto(
            t.Id,
            t.Name,
            t.Description,
            t.Note,
            t.Version,
            t.IsActive,
            t.CreatedDate,
            t.UpdateDate)).ToList();
    }

    public async Task<ReportTemplateDetailDto> GetTemplateByIdAsync(int id)
    {
        var template = await _repository.GetByIdWithDetailsAsync(id)
            ?? throw new NotFoundException($"Report template with ID {id} was not found.");

        return MapToDetailDto(template);
    }

    public async Task<ReportTemplateDetailDto> CreateTemplateAsync(CreateTemplateDto dto)
    {
        if (await _repository.ExistsByNameAsync(dto.Name))
        {
            throw new ConflictException($"An active template with the name '{dto.Name}' already exists.");
        }

        var template = new ReportTemplate
        {
            Name = dto.Name,
            Description = dto.Description,
            Note = dto.Note,
            Version = 1,
            IsActive = true,
            CreatedDate = DateTime.UtcNow,
            UpdateDate = DateTime.UtcNow
        };

        if (dto.Columns != null && dto.Columns.Count > 0)
        {
            int colSeq = 1;
            foreach (var col in dto.Columns)
            {
                template.Columns.Add(new TemplateColumn
                {
                    Name = col.Name,
                    DataType = col.DataType,
                    Sequence = col.Sequence > 0 ? col.Sequence : colSeq++,
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow
                });
            }
        }

        if (dto.Rows != null && dto.Rows.Count > 0)
        {
            int rowSeq = 1;
            foreach (var row in dto.Rows)
            {
                template.Rows.Add(new TemplateRow
                {
                    Name = row.Name,
                    Sequence = row.Sequence > 0 ? row.Sequence : rowSeq++,
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow
                });
            }
        }

        await _repository.CreateAsync(template);
        return MapToDetailDto(template);
    }

    public async Task<ReportTemplateDetailDto> UpdateTemplateAsync(int id, UpdateTemplateDto dto)
    {
        var template = await _repository.GetByIdWithDetailsAsync(id)
            ?? throw new NotFoundException($"Report template with ID {id} was not found.");

        if (await _repository.ExistsByNameAsync(dto.Name, id))
        {
            throw new ConflictException($"An active template with the name '{dto.Name}' already exists.");
        }

        template.Name = dto.Name;
        template.Description = dto.Description;
        template.Note = dto.Note;
        template.IsActive = dto.IsActive;
        template.UpdateDate = DateTime.UtcNow;

        await _repository.UpdateAsync(template);
        return MapToDetailDto(template);
    }

    public async Task SoftDeleteTemplateAsync(int id)
    {
        var result = await _repository.DeleteAsync(id);
        if (result.IsFailed)
        {
            throw new NotFoundException(result.Errors.First().Message);
        }
    }

    public async Task<TemplateColumnDto> AddColumnAsync(int templateId, CreateTemplateColumnDto dto)
    {

        var template = await _repository.GetByIdWithDetailsAsync(templateId)
            ?? throw new NotFoundException($"Report template with ID {templateId} was not found.");

        if (template.Columns.Any(c => c.Name.Equals(dto.Name, StringComparison.OrdinalIgnoreCase) && c.IsActive))
        {
            throw new ConflictException($"Column with name '{dto.Name}' already exists in template.");
        }

        int maxSeq = template.Columns.Count > 0 ? template.Columns.Max(c => c.Sequence) : 0;
        int sequence = dto.Sequence > 0 ? dto.Sequence : maxSeq + 1;

        var column = new TemplateColumn
        {
            TemplateId = templateId,
            Name = dto.Name,
            DataType = dto.DataType,
            Sequence = sequence,
            IsActive = true,
            CreatedDate = DateTime.UtcNow
        };

        template.Columns.Add(column);
        template.Version++;
        template.UpdateDate = DateTime.UtcNow;

        await _repository.SaveChangesAsync();
        return new TemplateColumnDto(column.Id, column.Name, column.DataType.ToString(), column.Sequence, column.IsActive);
    }

    public async Task<TemplateColumnDto> UpdateColumnAsync(int templateId, int columnId, UpdateTemplateColumnDto dto)
    {
        var template = await _repository.GetByIdWithDetailsAsync(templateId)
            ?? throw new NotFoundException($"Report template with ID {templateId} was not found.");

        var column = template.Columns.FirstOrDefault(c => c.Id == columnId)
            ?? throw new NotFoundException($"Column with ID {columnId} was not found in template {templateId}.");

        if (template.Columns.Any(c => c.Id != columnId && c.Name.Equals(dto.Name, StringComparison.OrdinalIgnoreCase) && c.IsActive))
        {
            throw new ConflictException($"Column with name '{dto.Name}' already exists in template.");
        }

        column.Name = dto.Name;
        column.DataType = dto.DataType;
        column.Sequence = dto.Sequence;
        column.IsActive = dto.IsActive;
        column.UpdateDate = DateTime.UtcNow;

        template.Version++;
        template.UpdateDate = DateTime.UtcNow;

        await _repository.SaveChangesAsync();
        return new TemplateColumnDto(column.Id, column.Name, column.DataType.ToString(), column.Sequence, column.IsActive);
    }

    public async Task DeleteColumnAsync(int templateId, int columnId)
    {
        var template = await _repository.GetByIdWithDetailsAsync(templateId)
            ?? throw new NotFoundException($"Report template with ID {templateId} was not found.");

        var column = template.Columns.FirstOrDefault(c => c.Id == columnId)
            ?? throw new NotFoundException($"Column with ID {columnId} was not found in template {templateId}.");

        column.IsDelete = true;
        column.UpdateDate = DateTime.UtcNow;
        template.Version++;
        template.UpdateDate = DateTime.UtcNow;

        await _repository.SaveChangesAsync();
    }

    public async Task ReorderColumnsAsync(int templateId, List<ReorderItemDto> items)
    {
        var template = await _repository.GetByIdWithDetailsAsync(templateId)
            ?? throw new NotFoundException($"Report template with ID {templateId} was not found.");

        foreach (var item in items)
        {
            var col = template.Columns.FirstOrDefault(c => c.Id == item.Id);
            if (col != null)
            {
                col.Sequence = item.Sequence;
                col.UpdateDate = DateTime.UtcNow;
            }
        }

        template.Version++;
        template.UpdateDate = DateTime.UtcNow;
        await _repository.SaveChangesAsync();
    }

    public async Task<TemplateRowDto> AddRowAsync(int templateId, CreateTemplateRowDto dto)
    {
        var template = await _repository.GetByIdWithDetailsAsync(templateId)
            ?? throw new NotFoundException($"Report template with ID {templateId} was not found.");

        if (template.Rows.Any(r => r.Name.Equals(dto.Name, StringComparison.OrdinalIgnoreCase) && r.IsActive))
        {
            throw new ConflictException($"Row with name '{dto.Name}' already exists in template.");
        }

        int maxSeq = template.Rows.Count > 0 ? template.Rows.Max(r => r.Sequence) : 0;
        int sequence = dto.Sequence > 0 ? dto.Sequence : maxSeq + 1;

        var row = new TemplateRow
        {
            TemplateId = templateId,
            Name = dto.Name,
            Sequence = sequence,
            IsActive = true,
            CreatedDate = DateTime.UtcNow
        };

        template.Rows.Add(row);
        template.Version++;
        template.UpdateDate = DateTime.UtcNow;

        await _repository.SaveChangesAsync();
        return new TemplateRowDto(row.Id, row.Name, row.Sequence, row.IsActive);
    }

    public async Task<TemplateRowDto> UpdateRowAsync(int templateId, int rowId, UpdateTemplateRowDto dto)
    {
        var template = await _repository.GetByIdWithDetailsAsync(templateId)
            ?? throw new NotFoundException($"Report template with ID {templateId} was not found.");

        var row = template.Rows.FirstOrDefault(r => r.Id == rowId)
            ?? throw new NotFoundException($"Row with ID {rowId} was not found in template {templateId}.");

        if (template.Rows.Any(r => r.Id != rowId && r.Name.Equals(dto.Name, StringComparison.OrdinalIgnoreCase) && r.IsActive))
        {
            throw new ConflictException($"Row with name '{dto.Name}' already exists in template.");
        }

        row.Name = dto.Name;
        row.Sequence = dto.Sequence;
        row.IsActive = dto.IsActive;
        row.UpdateDate = DateTime.UtcNow;

        template.Version++;
        template.UpdateDate = DateTime.UtcNow;

        await _repository.SaveChangesAsync();
        return new TemplateRowDto(row.Id, row.Name, row.Sequence, row.IsActive);
    }

    public async Task DeleteRowAsync(int templateId, int rowId)
    {
        var template = await _repository.GetByIdWithDetailsAsync(templateId)
            ?? throw new NotFoundException($"Report template with ID {templateId} was not found.");

        var row = template.Rows.FirstOrDefault(r => r.Id == rowId)
            ?? throw new NotFoundException($"Row with ID {rowId} was not found in template {templateId}.");

        row.IsDelete = true;
        row.UpdateDate = DateTime.UtcNow;
        template.Version++;
        template.UpdateDate = DateTime.UtcNow;

        await _repository.SaveChangesAsync();
    }

    public async Task ReorderRowsAsync(int templateId, List<ReorderItemDto> items)
    {
        var template = await _repository.GetByIdWithDetailsAsync(templateId)
            ?? throw new NotFoundException($"Report template with ID {templateId} was not found.");

        foreach (var item in items)
        {
            var row = template.Rows.FirstOrDefault(r => r.Id == item.Id);
            if (row != null)
            {
                row.Sequence = item.Sequence;
                row.UpdateDate = DateTime.UtcNow;
            }
        }

        template.Version++;
        template.UpdateDate = DateTime.UtcNow;
        await _repository.SaveChangesAsync();
    }

    private static ReportTemplateDetailDto MapToDetailDto(ReportTemplate template)
    {
        return new ReportTemplateDetailDto(
            template.Id,
            template.Name,
            template.Description,
            template.Note,
            template.Version,
            template.IsActive,
            template.CreatedDate,
            template.UpdateDate,
            template.Columns.Select(c => new TemplateColumnDto(c.Id, c.Name, c.DataType.ToString(), c.Sequence, c.IsActive)).ToList(),
            template.Rows.Select(r => new TemplateRowDto(r.Id, r.Name, r.Sequence, r.IsActive)).ToList()
        );
    }
}
