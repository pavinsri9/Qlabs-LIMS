using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Qlabs.Models.Enums;

namespace Qlabs.Models.DTOs.SampleFieldDto
{
    public record CategorySummaryDto(int Id, string Name);

    public record CreateSampleFieldDto(
        [Required] string FieldName,
        [Required] SampleFieldType Type,
        string? ApiFieldKey,
        List<int>? CategoryIds,
        bool IsActive = true,
        bool IsEditable = true
    );

    public record UpdateSampleFieldDto(
        [Required] string FieldName,
        [Required] SampleFieldType Type,
        string? ApiFieldKey,
        List<int>? CategoryIds,
        bool IsActive = true,
        bool IsEditable = true
    );

    public record SampleFieldResponseDto(
        int Id,
        string FieldName,
        SampleFieldType Type,
        string? ApiFieldKey,
        bool IsActive,
        bool IsEditable,
        List<CategorySummaryDto> Categories
    );
}

