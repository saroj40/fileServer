using System.Net.Http.Headers;

public class FileServerClient
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;

    public FileServerClient(string baseUrl)
    {
        _baseUrl = baseUrl.TrimEnd('/');
        _httpClient = new HttpClient();
    }

    public async Task<string> UploadFileAsync(string localFilePath, string category)
    {
        using var form = new MultipartFormDataContent();
        using var fileStream = File.OpenRead(localFilePath);
        using var streamContent = new StreamContent(fileStream);
        
        var fileName = Path.GetFileName(localFilePath);
        streamContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        
        form.Add(streamContent, "file", fileName);

        // Upload to specific category endpoint e.g., /api/images/upload
        var response = await _httpClient.PostAsync($"{_baseUrl}/api/{category.ToLower()}/upload", form);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadAsStringAsync();
        return result; 
    }

    public async Task DownloadFileAsync(string category, string fileName, string destinationPath)
    {
        // Download from specific category endpoint e.g., /api/images/download/{fileName}
        var response = await _httpClient.GetAsync($"{_baseUrl}/api/{category.ToLower()}/download/{fileName}");
        response.EnsureSuccessStatusCode();

        using var fileStream = File.Create(destinationPath);
        await response.Content.CopyToAsync(fileStream);
    }

}
