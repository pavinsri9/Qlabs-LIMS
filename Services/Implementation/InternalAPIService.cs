using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Qlabs.Models.DTOs;
using Qlabs.Services.Interface;
using FluentResults;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;

namespace Qlabs.Services.Implementation
{
    public class InternalAPIService : IInternalAPIService
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;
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
        private readonly string _washCareImagesApiUrl;
        private readonly string _washCareImagesApiKey;
        private readonly string _ftpDownloadApiUrl;
        private readonly string _ftpKey;
        private readonly string _ftpDirectoryName;
        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        public InternalAPIService(HttpClient httpClient, IConfiguration configuration, IMemoryCache cache)
        {
            _httpClient = httpClient;
            _cache = cache;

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

            _washCareImagesApiUrl = configuration["InternalApis:WashCareImagesApiUrl"]
                ?? "http://192.23.2.5:191/api/WashCare/images";

            _washCareImagesApiKey = configuration["InternalApis:WashCareImagesApiKey"]
                ?? "8fK2mQ9vX7pL4nR6tY3wB5cD1hJ0sA8eZ9uG2iM";

            _ftpDownloadApiUrl = configuration["InternalApis:FtpDownloadApiUrl"]
                ?? "http://sky:261/FTP/download-dir";

            _ftpKey = configuration["InternalApis:FtpKey"]
                ?? "NWSTRC";

            _ftpDirectoryName = configuration["InternalApis:FtpDirectoryName"]
                ?? "PMORDERSHEET";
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
            const string cacheKey = "internal_api_departments";
            if (_cache.TryGetValue(cacheKey, out List<DepartmentDto>? cached) && cached != null)
                return Result.Ok(cached);

            try
            {
                var response = await _httpClient.GetAsync(_departmentApiUrl);
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(content))
                    return Result.Ok(new List<DepartmentDto>());

                var departments = JsonSerializer.Deserialize<List<DepartmentDto>>(content, _jsonOptions);
                var result = departments ?? new List<DepartmentDto>();

                _cache.Set(cacheKey, result, TimeSpan.FromHours(2));
                return Result.Ok(result);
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
            const string cacheKey = "internal_api_job_no_list";
            if (_cache.TryGetValue(cacheKey, out List<OrderSheetJobNoDto>? cached) && cached != null)
                return Result.Ok(cached);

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
                var result = list ?? new List<OrderSheetJobNoDto>();

                _cache.Set(cacheKey, result, TimeSpan.FromHours(2));
                return Result.Ok(result);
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
            if (string.IsNullOrWhiteSpace(jobId))
                return Result.Fail<List<FabricDetailsDto>>("Job ID parameter is required.");

            string cacheKey = $"internal_api_fabric_{jobId.Trim()}";
            if (_cache.TryGetValue(cacheKey, out List<FabricDetailsDto>? cached) && cached != null)
                return Result.Ok(cached);

            try
            {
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

                _cache.Set(cacheKey, resultList, TimeSpan.FromMinutes(30));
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
            if (string.IsNullOrWhiteSpace(jobId) && string.IsNullOrWhiteSpace(jobNoId))
                return Result.Ok(new OrderComboResponseDto());

            string cacheKey = $"internal_api_order_combo_{jobId?.Trim()}_{jobNoId?.Trim()}_{fabricId?.Trim()}";
            if (_cache.TryGetValue(cacheKey, out OrderComboResponseDto? cached) && cached != null)
                return Result.Ok(cached);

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
                var result = comboResponse ?? new OrderComboResponseDto();

                _cache.Set(cacheKey, result, TimeSpan.FromHours(2));
                return Result.Ok(result);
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
            if (string.IsNullOrWhiteSpace(jobId))
                return Result.Fail<JobNumberDto>("Job ID parameter is required.");

            string cacheKey = $"internal_api_job_number_{jobId.Trim()}";
            if (_cache.TryGetValue(cacheKey, out JobNumberDto? cached) && cached != null)
                return Result.Ok(cached);

            try
            {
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

                    _cache.Set(cacheKey, jobDto, TimeSpan.FromMinutes(10));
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
            string cacheKey = $"internal_api_user_bio_{userBioId}";
            if (_cache.TryGetValue(cacheKey, out UserDetailsDto? cached) && cached != null)
                return Result.Ok(cached);

            try
            {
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

                if (string.Equals(userDetails.EmpStatus, "Y", StringComparison.OrdinalIgnoreCase))
                    return Result.Fail<UserDetailsDto>("Inactive employee.");

                _cache.Set(cacheKey, userDetails, TimeSpan.FromHours(4));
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
            const string cacheKey = "internal_api_concern_details";
            if (_cache.TryGetValue(cacheKey, out List<ConcernDetailsDto>? cached) && cached != null)
                return Result.Ok(cached);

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
                var result = list ?? new List<ConcernDetailsDto>();

                _cache.Set(cacheKey, result, TimeSpan.FromHours(2));
                return Result.Ok(result);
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
            string cacheKey = $"internal_api_concern_addr_{concernId}_{concernAddressId}";
            if (_cache.TryGetValue(cacheKey, out List<ConcernAddressDto>? cached) && cached != null)
                return Result.Ok(cached);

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
                var result = list ?? new List<ConcernAddressDto>();

                _cache.Set(cacheKey, result, TimeSpan.FromHours(2));
                return Result.Ok(result);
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

        public async Task<Result<List<WashCareImageItemDto>>> GetWashCareImagesByJobNoAsync(string jobNo)
        {
            if (string.IsNullOrWhiteSpace(jobNo))
                return Result.Fail<List<WashCareImageItemDto>>("JobNo is required.");

            string cleanJobNo = jobNo.Trim();
            string cacheKey = $"internal_api_washcare_images_{cleanJobNo}";
            if (_cache.TryGetValue(cacheKey, out List<WashCareImageItemDto>? cached) && cached != null)
                return Result.Ok(cached);

            try
            {
                var url = $"{_washCareImagesApiUrl}?jobNo={Uri.EscapeDataString(cleanJobNo)}";
                using var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.TryAddWithoutValidation("x-api-key", _washCareImagesApiKey);

                var response = await _httpClient.SendAsync(request);
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return Result.Fail<List<WashCareImageItemDto>>(
                        $"WashCare image service returned {(int)response.StatusCode} ({response.ReasonPhrase}): {content}");
                }

                if (string.IsNullOrWhiteSpace(content))
                    return Result.Ok(new List<WashCareImageItemDto>());

                var list = JsonSerializer.Deserialize<List<WashCareImageItemDto>>(content, _jsonOptions);
                var result = list ?? new List<WashCareImageItemDto>();

                _cache.Set(cacheKey, result, TimeSpan.FromHours(2));
                return Result.Ok(result);
            }
            catch (HttpRequestException ex)
            {
                return Result.Fail<List<WashCareImageItemDto>>($"WashCare image service is currently unavailable: {ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<List<WashCareImageItemDto>>($"Unexpected error while fetching wash care images: {ex.Message}");
            }
        }

        public async Task<Result<(byte[] Data, string ContentType)>> GetWashCareImageFileAsync(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return Result.Fail<(byte[] Data, string ContentType)>("FileName is required.");

            string cleanFileName = fileName.Trim();
            string cacheKey = $"internal_api_ftp_image_{cleanFileName}";
            if (_cache.TryGetValue(cacheKey, out (byte[] Data, string ContentType) cached) && cached.Data != null)
                return Result.Ok(cached);

            try
            {
                var queryParams = new List<string>
                {
                    $"fileName={Uri.EscapeDataString(cleanFileName)}",
                    $"Key={Uri.EscapeDataString(_ftpKey)}",
                    $"directoryName={Uri.EscapeDataString(_ftpDirectoryName)}"
                };

                var url = $"{_ftpDownloadApiUrl}?{string.Join("&", queryParams)}";
                using var request = new HttpRequestMessage(HttpMethod.Get, url);

                var response = await _httpClient.SendAsync(request);
                if (!response.IsSuccessStatusCode)
                {
                    var errContent = await response.Content.ReadAsStringAsync();
                    return Result.Fail<(byte[] Data, string ContentType)>(
                        $"FTP download service returned {(int)response.StatusCode} ({response.ReasonPhrase}): {errContent}");
                }

                var bytes = await response.Content.ReadAsByteArrayAsync();
                var contentType = response.Content.Headers.ContentType?.MediaType ?? "image/png";

                var result = (Data: bytes, ContentType: contentType);
                _cache.Set(cacheKey, result, TimeSpan.FromHours(1));
                return Result.Ok(result);
            }
            catch (HttpRequestException ex)
            {
                return Result.Fail<(byte[] Data, string ContentType)>($"FTP download service is currently unavailable: {ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Fail<(byte[] Data, string ContentType)>($"Unexpected error while downloading FTP image: {ex.Message}");
            }
        }
    }
}