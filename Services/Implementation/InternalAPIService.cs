using System;
using System.Collections.Generic;
using System.Linq;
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
        private readonly string _jobNoListApiUrl;
        private readonly string _fabricDetailsApiUrl;
        private readonly string _orderComboApiUrl;
        private readonly string _jobIdAccessKey;
        private readonly string _batchNoApiUrl;
        private readonly string _batchNoAccessKey;
        private readonly string _usernameApiUrl;
        private readonly string _usernameAccessKey;
        private readonly string _concernDetailsApiUrl;
        private readonly string _concernAddressApiUrl;
        private readonly string _concernAccessKey;
        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        public InternalAPIService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;

            _departmentApiUrl = configuration["InternalApis:DepartmentApiUrl"]
                ?? "http://sky:777/GlobalData/getall-dept";

            _jobNoListApiUrl = configuration["InternalApis:JobNoListApiUrl"]
                ?? "http://sky:1014/api/Qlabs/get-order-sheet-jobno-qlab";

            _fabricDetailsApiUrl = configuration["InternalApis:FabricDetailsApiUrl"]
                ?? "http://sky:1014/api/Qlabs/get-order-sheet-fabric-name-list";

            _orderComboApiUrl = configuration["InternalApis:OrderComboApiUrl"]
                ?? "http://sky:1014/api/Qlabs/get-order-sheet-ordercombo-color-name";

            _jobIdAccessKey = configuration["InternalApis:JobIdAccessKey"]
                ?? "sgsvfsvd";

            _batchNoApiUrl = configuration["InternalApis:BatchNoApiUrl"]
                ?? "http://sky:1014/api/tna/Get-batch-jobs";

            _batchNoAccessKey = configuration["InternalApis:BatchNoAccessKey"]
                ?? "$eYSdfe4#$$#%GDfw3fddfMySuperSecretSecureCode2024%%Dgrf$Zhirsfd!";

            _usernameApiUrl = configuration["InternalApis:UsernameApiUrl"]
                ?? "http://sky:290/Auth/get-validate-user-status";

            _usernameAccessKey = configuration["InternalApis:UsernameAccessKey"]
                ?? "X9K4M72Q8NL5D3VR8T2JA6Z7C";

            _concernDetailsApiUrl = configuration["InternalApis:ConcernDetailsApiUrl"]
                ?? "http://sky:777/GlobalData/getall-concern-details";

            _concernAddressApiUrl = configuration["InternalApis:ConcernAddressApiUrl"]
                ?? "http://sky:777/GlobalData/getall-vendor-address";

            _concernAccessKey = configuration["InternalApis:ConcernAccessKey"]
                ?? "Basic A7fK9xP2vL4qR8sW1zY6nB3cD5eT0mH";
        }

        private void AddAccessKeyHeaders(HttpRequestMessage request, string accessKey)
        {
            if (string.IsNullOrWhiteSpace(accessKey))
                return;

            string fullKey = accessKey.Trim();

            // Set x-api-key and variants with the exact accessKey
            request.Headers.TryAddWithoutValidation("x-api-key", fullKey);
            request.Headers.TryAddWithoutValidation("X-Api-Key", fullKey);
            request.Headers.TryAddWithoutValidation("AccessKey", fullKey);
            request.Headers.TryAddWithoutValidation("AccesKey", fullKey);
            request.Headers.TryAddWithoutValidation("X-Security-Code", fullKey);

            if (fullKey.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) ||
                fullKey.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
            {
                request.Headers.TryAddWithoutValidation("Authorization", fullKey);
            }
            else
            {
                request.Headers.TryAddWithoutValidation("Authorization", $"Bearer {fullKey}");
            }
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

        public async Task<Result<List<OrderSheetJobNoDto>>> GetOrderSheetJobNoListAsync()
        {
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, _jobNoListApiUrl);
                AddAccessKeyHeaders(request, _jobIdAccessKey);

                var response = await _httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(content))
                    return Result.Ok(new List<OrderSheetJobNoDto>());

                var list = JsonSerializer.Deserialize<List<OrderSheetJobNoDto>>(content, _jsonOptions);

                return Result.Ok(list ?? new List<OrderSheetJobNoDto>());
            }
            catch (HttpRequestException ex)
            {
                return Result.Fail<List<OrderSheetJobNoDto>>($"JobNo list service is currently unavailable: {ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<List<OrderSheetJobNoDto>>($"Unexpected error while fetching job number list: {ex.Message}");
            }
        }

        public async Task<Result<List<FabricDetailsDto>>> GetFabricDetailsAsync(string jobId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(jobId))
                    return Result.Fail<List<FabricDetailsDto>>("Job ID parameter is required.");

                var encodedJobId = Uri.EscapeDataString(jobId.Trim());
                var url = $"{_fabricDetailsApiUrl}?JobId={encodedJobId}";

                using var request = new HttpRequestMessage(HttpMethod.Get, url);
                AddAccessKeyHeaders(request, _jobIdAccessKey);

                var response = await _httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(content))
                    return Result.Ok(new List<FabricDetailsDto>());

                List<FabricDetailsDto> resultList = new List<FabricDetailsDto>();

                using (var doc = JsonDocument.Parse(content))
                {
                    var root = doc.RootElement;
                    if (root.ValueKind == JsonValueKind.Array)
                    {
                        var list = JsonSerializer.Deserialize<List<FabricDetailsDto>>(content, _jsonOptions);
                        if (list != null)
                            resultList = list;
                    }
                    else if (root.ValueKind == JsonValueKind.Object)
                    {
                        var single = JsonSerializer.Deserialize<FabricDetailsDto>(content, _jsonOptions);
                        if (single != null)
                            resultList.Add(single);
                    }
                }

                return Result.Ok(resultList);
            }
            catch (HttpRequestException ex)
            {
                return Result.Fail<List<FabricDetailsDto>>($"Fabric details service is currently unavailable: {ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<List<FabricDetailsDto>>($"Unexpected error while fetching fabric details: {ex.Message}");
            }
        }

        public async Task<Result<OrderComboResponseDto>> GetOrderComboAsync(string jobId, string jobNoId, string fabricId)
        {
            try
            {
                var queryParams = new List<string>();

                if (!string.IsNullOrWhiteSpace(jobId))
                    queryParams.Add($"JobId={Uri.EscapeDataString(jobId.Trim())}");

                if (!string.IsNullOrWhiteSpace(jobNoId))
                    queryParams.Add($"JobNoId={Uri.EscapeDataString(jobNoId.Trim())}");

                if (!string.IsNullOrWhiteSpace(fabricId))
                    queryParams.Add($"fabricid={Uri.EscapeDataString(fabricId.Trim())}");

                var url = queryParams.Count > 0
                    ? $"{_orderComboApiUrl}?{string.Join("&", queryParams)}"
                    : _orderComboApiUrl;

                using var request = new HttpRequestMessage(HttpMethod.Get, url);
                AddAccessKeyHeaders(request, _jobIdAccessKey);

                var response = await _httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(content))
                    return Result.Ok(new OrderComboResponseDto());

                var comboResponse = JsonSerializer.Deserialize<OrderComboResponseDto>(content, _jsonOptions);

                return Result.Ok(comboResponse ?? new OrderComboResponseDto());
            }
            catch (HttpRequestException ex)
            {
                return Result.Fail<OrderComboResponseDto>($"Order combo service is currently unavailable: {ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<OrderComboResponseDto>($"Unexpected error while fetching order combo: {ex.Message}");
            }
        }

        public async Task<Result<JobNumberDto>> GetJobNumberAsync(string jobId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(jobId))
                    return Result.Fail<JobNumberDto>("Job ID parameter is required.");

                // Attempt to fetch from OrderCombo API using jobId
                var comboResult = await GetOrderComboAsync(jobId, "", "");
                if (comboResult.IsSuccess && comboResult.Value != null)
                {
                    var comboData = comboResult.Value;
                    var detail = comboData.JobDetails?.FirstOrDefault();

                    var colors = comboData.Combos?
                        .Select(c => c.Name)
                        .Where(n => !string.IsNullOrWhiteSpace(n))
                        .Select(n => n!)
                        .Distinct()
                        .ToList() ?? new List<string>();

                    var jobDto = new JobNumberDto
                    {
                        JobId = detail?.JobId.ToString() ?? jobId,
                        StyleNo = detail?.StyleNo,
                        Buyer = detail?.Buyer,
                        AgeGroup = detail?.AgeGroup,
                        Color = colors
                    };

                    return Result.Ok(jobDto);
                }

                return Result.Fail<JobNumberDto>("Failed to fetch job details from order combo service.");
            }
            catch (Exception ex)
            {
                return Result.Fail<JobNumberDto>($"Unexpected error while fetching job details: {ex.Message}");
            }
        }

        public async Task<Result<UserDetailsDto>> GetNameByBioIdAsync(int userBioId)
        {
            try
            {
                // Param names must match the external API spec exactly: "bioid" and "accesskey" (lowercase)
                var url = $"{_usernameApiUrl}?accesskey={Uri.EscapeDataString(_usernameAccessKey)}&bioid={userBioId}";
                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    var errorBody = await response.Content.ReadAsStringAsync();
                    return Result.Fail<UserDetailsDto>(
                        $"User service is currently unavailable: {(int)response.StatusCode} {response.ReasonPhrase}. URL: {url}. Body: {errorBody}");
                }

                var content = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(content))
                    return Result.Ok(new UserDetailsDto());

                var userDetails = JsonSerializer.Deserialize<UserDetailsDto>(content, _jsonOptions);

                if (userDetails == null)
                    return Result.Ok(new UserDetailsDto());

                // EmpStatus "Y" means the employee is inactive / resigned
                if (string.Equals(userDetails.EmpStatus, "Y", StringComparison.OrdinalIgnoreCase))
                    return Result.Fail<UserDetailsDto>("Inactive employee.");

                return Result.Ok(userDetails);
            }
            catch (HttpRequestException ex)
            {
                return Result.Fail<UserDetailsDto>($"User service is currently unavailable: {ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<UserDetailsDto>($"Unexpected error while getting user details: {ex.Message}");
            }
        }

        public async Task<Result<List<ConcernDetailsDto>>> GetConcernDetailsAsync()
        {
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, _concernDetailsApiUrl);
                request.Headers.TryAddWithoutValidation("x-api-key", _concernAccessKey);

                var response = await _httpClient.SendAsync(request);
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return Result.Fail<List<ConcernDetailsDto>>(
                        $"Concern details service returned {(int)response.StatusCode} ({response.ReasonPhrase}): {content}");
                }

                if (string.IsNullOrWhiteSpace(content))
                    return Result.Ok(new List<ConcernDetailsDto>());

                var list = JsonSerializer.Deserialize<List<ConcernDetailsDto>>(content, _jsonOptions);

                return Result.Ok(list ?? new List<ConcernDetailsDto>());
            }
            catch (HttpRequestException ex)
            {
                return Result.Fail<List<ConcernDetailsDto>>($"Concern details service is currently unavailable: {ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<List<ConcernDetailsDto>>($"Unexpected error while fetching concern details: {ex.Message}");
            }
        }

        public async Task<Result<List<ConcernAddressDto>>> GetConcernAddressAsync(int? concernId = null, int? concernAddressId = null)
        {
            try
            {
                var queryParams = new List<string>();
                if (concernId.HasValue)
                    queryParams.Add($"VendorId={concernId.Value}");
                if (concernAddressId.HasValue)
                    queryParams.Add($"VendorAddressId={concernAddressId.Value}");

                var url = queryParams.Any()
                    ? $"{_concernAddressApiUrl}?{string.Join("&", queryParams)}"
                    : _concernAddressApiUrl;

                using var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.TryAddWithoutValidation("x-api-key", _concernAccessKey);

                var response = await _httpClient.SendAsync(request);
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return Result.Fail<List<ConcernAddressDto>>(
                        $"Concern address service returned {(int)response.StatusCode} ({response.ReasonPhrase}): {content}");
                }

                if (string.IsNullOrWhiteSpace(content))
                    return Result.Ok(new List<ConcernAddressDto>());

                var list = JsonSerializer.Deserialize<List<ConcernAddressDto>>(content, _jsonOptions);

                return Result.Ok(list ?? new List<ConcernAddressDto>());
            }
            catch (HttpRequestException ex)
            {
                return Result.Fail<List<ConcernAddressDto>>($"Concern address service is currently unavailable: {ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<List<ConcernAddressDto>>($"Unexpected error while fetching concern address: {ex.Message}");
            }
        }
    }
}