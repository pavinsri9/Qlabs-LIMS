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
        private readonly string _factoryApiUrl;
        private readonly string _usernameApiUrl;
        private readonly string _QlabsFormApiUrl;
        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        public InternalAPIService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;

            _departmentApiUrl = configuration["InternalApis:DepartmentApiUrl"]
                ?? "http://sky:777/GlobalData/getall-dept";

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
    }
}