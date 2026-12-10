using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ToolsConsole.Application.Common;
using ToolsConsole.Application.Dtos;
using ToolsConsole.Application.Interfaces;

namespace ToolsConsole.Api.Controllers;

/// <summary>站点展示配置（只暴露允许前台读取的白名单配置）。</summary>
[ApiController]
[Route("[controller]/[action]")]
public sealed class SiteConfigController : ControllerBase
{
    public const string TechStackKey = "SiteConfig:TechStack";
    public const string ProjectsKey = "SiteConfig:Projects";
    public const string SystemLinksKey = "SiteConfig:SystemLinks";
    public const string AvatarKey = "SiteConfig:AvatarUrl";

    private readonly ISystemConfigService _systemConfigService;

    public SiteConfigController(ISystemConfigService systemConfigService)
    {
        _systemConfigService = systemConfigService;
    }

    /// <summary>GET /SiteConfig/Get</summary>
    [HttpGet]
    [AllowAnonymous]
    [ActionName("Get")]
    public async Task<IActionResult> GetAsync(CancellationToken cancellationToken)
    {
        var techStack = await _systemConfigService.GetByKeyAsync(TechStackKey, cancellationToken);
        var projects = await _systemConfigService.GetByKeyAsync(ProjectsKey, cancellationToken);
        var systemLinks = await _systemConfigService.GetByKeyAsync(SystemLinksKey, cancellationToken);
        var avatar = await _systemConfigService.GetByKeyAsync(AvatarKey, cancellationToken);
        var resume = await _systemConfigService.GetByKeyAsync("SiteConfig:ResumeProfile", cancellationToken);

        var dto = new SiteConfigDtos.SiteConfigDto
        {
            AvatarUrl = avatar?.ConfigValue,
            ResumeProfile = ParseJsonArray(resume?.ConfigValue),
            TechStack = ParseJsonArray(techStack?.ConfigValue),
            Projects = ParseJsonArray(projects?.ConfigValue),
            SystemLinks = ParseJsonArray(systemLinks?.ConfigValue),
        };

        return Ok(ApiResult<SiteConfigDtos.SiteConfigDto>.Ok(dto));
    }

    [HttpPost]
    [Authorize]
    [RequestSizeLimit(3 * 1024 * 1024)]
    public async Task<IActionResult> UploadAvatarAsync(
        [FromForm] IFormFile file, [FromServices] IWebHostEnvironment environment,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0 || file.Length > 2 * 1024 * 1024)
            throw ApiException.BadRequest("请选择不超过 2MB 的 JPG、PNG 或 WebP 图片");
        using var buffer = new MemoryStream();
        await file.CopyToAsync(buffer, cancellationToken);
        var bytes = buffer.ToArray();
        var extension = DetectImage(bytes);
        if (extension is null) throw ApiException.BadRequest("仅支持 JPG、PNG 和 WebP 图片");
        var fileName = Guid.NewGuid().ToString("N") + extension;
        var directory = Path.Combine(environment.ContentRootPath, "uploads", "avatars");
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, fileName);
        await System.IO.File.WriteAllBytesAsync(path, bytes, cancellationToken);
        var url = $"/ToolsConsole/SiteConfig/Avatar/{fileName}";
        try
        {
            await _systemConfigService.SaveByKeyAsync(new SystemConfigDtos.SaveSystemConfigByKeyRequest
            {
                ConfigKey = AvatarKey, ConfigValue = url, Remark = "首页头像",
            }, cancellationToken);
        }
        catch
        {
            System.IO.File.Delete(path);
            throw;
        }
        return Ok(ApiResult<object>.Ok(new { url }));
    }

    [HttpGet("{fileName}")]
    [ActionName("Avatar")]
    [AllowAnonymous]
    public IActionResult Avatar(string fileName, [FromServices] IWebHostEnvironment environment)
    {
        if (!System.Text.RegularExpressions.Regex.IsMatch(fileName, @"\A[a-f0-9]{32}\.(jpg|png|webp)\z"))
            return NotFound();
        var path = Path.Combine(environment.ContentRootPath, "uploads", "avatars", fileName);
        if (!System.IO.File.Exists(path)) return NotFound();
        var contentType = Path.GetExtension(fileName) switch
        {
            ".jpg" => "image/jpeg", ".png" => "image/png", _ => "image/webp",
        };
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        return PhysicalFile(path, contentType);
    }

    private static string? DetectImage(byte[] bytes)
    {
        if (bytes.Length >= 3 && bytes[0] == 0xff && bytes[1] == 0xd8 && bytes[2] == 0xff) return ".jpg";
        if (bytes.Length >= 8 && bytes.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 })) return ".png";
        if (bytes.Length >= 12 && System.Text.Encoding.ASCII.GetString(bytes, 0, 4) == "RIFF"
            && System.Text.Encoding.ASCII.GetString(bytes, 8, 4) == "WEBP") return ".webp";
        return null;
    }

    private static JsonNode? ParseJsonArray(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        try
        {
            return JsonNode.Parse(value);
        }
        catch
        {
            return null;
        }
    }
}
