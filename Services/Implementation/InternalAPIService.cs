using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Qlabs.Models.DTOs;
using Qlabs.Services.Interface;
using FluentResults;
using Microsoft.Extensions.Configuration;

namespace Qlabs.Services.Implementation
{
    public class InternalAPIService : IInternalAPIService
    {
        private readonly HttpClient _httpClient;
        private readonly string _departmentApiUrl;
        private readonly string _jobNumberApiUrl;
        private readonly string _jobNumberAccessKey;
        private readonly string _batchNoApiUrl;
        private readonly string _batchNoAccessKey;

        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        public InternalAPIService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;

            _departmentApiUrl = configuration["InternalApis:DepartmentApiUrl"]
                ?? "http://sky:777/GlobalData/getall-dept";

            _jobNumberApiUrl = configuration["InternalApis:JobNumberApiUrl"]
                ?? "http://sky:777/JobNumber";

            _jobNumberAccessKey = configuration["InternalApis:JobNumberAccessKey"]
                ?? "fhjbjhfbhjb";

            _batchNoApiUrl = configuration["InternalApis:BatchNoApiUrl"]
                ?? "http://sky:1014/api/tna/Get-batch-jobs";

            _batchNoAccessKey = configuration["InternalApis:BatchNoAccessKey"]
                ?? "$eYSdfe4#$$#%GDfw3fddfMySuperSecretSecureCode2024%%Dgrf$Zhirsfd!";
        }

        public async Task<Result<List<DepartmentDto>>> GetDepartmentsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync(_departmentApiUrl);
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(content))
                    return Result.Ok(new List<DepartmentDto>());

                var departments = JsonSerializer.Deserialize<List<DepartmentDto>>(content, _jsonOptions);

                return Result.Ok(departments ?? new List<DepartmentDto>());
            }
            catch (HttpRequestException ex)
            {
                return Result.Fail<List<DepartmentDto>>($"Department service is currently unavailable: {ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<List<DepartmentDto>>($"Unexpected error while getting departments: {ex.Message}");
            }
        }

        public async Task<Result<JobNumberDto>> GetJobNumberAsync(string jobNumber)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(jobNumber))
                    return Result.Fail<JobNumberDto>("Job number parameter is required.");

                var encoded = Uri.EscapeDataString(jobNumber.Trim());
                var url = $"{_jobNumberApiUrl}?jobNo={encoded}&jobNumber={encoded}";

                using var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.TryAddWithoutValidation("AccessKey", _jobNumberAccessKey);
                request.Headers.TryAddWithoutValidation("AccesKey", _jobNumberAccessKey);
                request.Headers.TryAddWithoutValidation("X-Security-Code", _jobNumberAccessKey);
                if (!string.IsNullOrWhiteSpace(_jobNumberAccessKey))
                {
                    var bearerToken = _jobNumberAccessKey.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
                        ? _jobNumberAccessKey
                        : $"Bearer {_jobNumberAccessKey}";
                    request.Headers.TryAddWithoutValidation("Authorization", bearerToken);
                }

                var response = await _httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(content))
                    return Result.Fail<JobNumberDto>("Job details response was empty.");

                JobNumberDto? jobDetails = null;

                using (var doc = JsonDocument.Parse(content))
                {
                    var root = doc.RootElement;
                    if (root.ValueKind == JsonValueKind.Array)
                    {
                        var list = JsonSerializer.Deserialize<List<JobNumberDto>>(content, _jsonOptions);
                        if (list != null && list.Count > 0)
                        {
                            jobDetails = list[0];
                            var allColors = list.Where(x => x.Color != null)
                                                .SelectMany(x => x.Color)
                                                .Where(c => !string.IsNullOrWhiteSpace(c))
                                                .Distinct()
                                                .ToList();
                            jobDetails.Color = allColors;
                        }
                    }
                    else if (root.ValueKind == JsonValueKind.Object)
                    {
                        jobDetails = JsonSerializer.Deserialize<JobNumberDto>(content, _jsonOptions);
                    }
                }

                return jobDetails != null
                    ? Result.Ok(jobDetails)
                    : Result.Fail<JobNumberDto>("Failed to deserialize job details.");
            }
            catch (HttpRequestException ex)
            {
                return Result.Fail<JobNumberDto>($"Job number service is currently unavailable: {ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<JobNumberDto>($"Unexpected error while fetching job details: {ex.Message}");
            }
        }

        public async Task<Result<List<BatchNoDto>>> GetBatchNoAsync()
        {
            try
            {
                var url = _batchNoApiUrl;

                using var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.TryAddWithoutValidation("AccessKey", _batchNoAccessKey);
                request.Headers.TryAddWithoutValidation("AccesKey", _batchNoAccessKey);
                request.Headers.TryAddWithoutValidation("X-Security-Code", _batchNoAccessKey);
                if (!string.IsNullOrWhiteSpace(_batchNoAccessKey))
                {
                    var bearerToken = _batchNoAccessKey.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
                        ? _batchNoAccessKey
                        : $"Bearer {_batchNoAccessKey}";
                    request.Headers.TryAddWithoutValidation("Authorization", bearerToken);
                }

                var response = await _httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(content))
                    return Result.Ok(new List<BatchNoDto>());

                var batchDetails = JsonSerializer.Deserialize<List<BatchNoDto>>(content, _jsonOptions);

                return Result.Ok(batchDetails ?? new List<BatchNoDto>());
            }
            catch (HttpRequestException ex)
            {
                return Result.Fail<List<BatchNoDto>>($"Batch jobs service is currently unavailable: {ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<List<BatchNoDto>>($"Unexpected error while fetching batch jobs: {ex.Message}");
            }
        }
    }
}