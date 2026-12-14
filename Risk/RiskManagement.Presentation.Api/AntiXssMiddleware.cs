using System.Net;
using System.Text;

namespace RiskManagement.Presentation.Api;

public class AntiXssMiddleware(RequestDelegate next)
{
    private readonly RequestDelegate _next = next ?? throw new ArgumentNullException(nameof(next));

    private readonly int _statusCode = (int)HttpStatusCode.BadRequest;

    public async Task Invoke(HttpContext context)
    {
        // Check XSS in URL
        if (!string.IsNullOrWhiteSpace(context.Request.Path.Value))
        {
            var url = context.Request.Path.Value;

            if (CrossSiteScriptingValidation.IsDangerousString(url, out _))
            {
                await RespondWithAnError(context).ConfigureAwait(false);
                return;
            }
        }

        // Check XSS in query string
        if (!string.IsNullOrWhiteSpace(context.Request.QueryString.Value))
        {
            var queryString = WebUtility.UrlDecode(context.Request.QueryString.Value);

            if (CrossSiteScriptingValidation.IsDangerousString(queryString, out _))
            {
                await RespondWithAnError(context).ConfigureAwait(false);
                return;
            }
        }

        // ✅ فقط بدنه‌های JSON/متنی با حجم معقول بررسی می‌شوند؛ آپلود فایل (multipart) قبلاً
        // کامل در حافظه کپی می‌شد (تا ۵۰۰ مگابایت در هر درخواست).
        var contentType = context.Request.ContentType ?? string.Empty;
        var isTextBody = contentType.Contains("json", StringComparison.OrdinalIgnoreCase)
                         || contentType.Contains("text", StringComparison.OrdinalIgnoreCase)
                         || contentType.Contains("x-www-form-urlencoded", StringComparison.OrdinalIgnoreCase);
        if (!isTextBody)
        {
            await _next(context).ConfigureAwait(false);
            return;
        }

        const int limit = 5_000_000;
        if (context.Request.ContentLength > limit)
        {
            context.Response.StatusCode = StatusCodes.Status413PayloadTooLarge;
            return;
        }
        context.Request.EnableBuffering();
        var body = context.Request.Body;
        var buffer = new byte[16384];
        var length = 0;
        while (await body.ReadAsync(buffer, context.RequestAborted) is int count && count > 0)
        {
            length += count;
            if (length <= limit) continue;
            context.Response.StatusCode = StatusCodes.Status413PayloadTooLarge;
            return;
        }
        body.Position = 0;
        using var reader = new StreamReader(body, Encoding.UTF8, leaveOpen: true);
        var content = await reader.ReadToEndAsync(context.RequestAborted);
        body.Position = 0;
        if (contentType.Contains("x-www-form-urlencoded", StringComparison.OrdinalIgnoreCase))
            content = WebUtility.UrlDecode(content);
        if (CrossSiteScriptingValidation.IsDangerousString(content, out _))
        {
            await RespondWithAnError(context);
            return;
        }
        await _next(context);
    }

    private async Task RespondWithAnError(HttpContext context)
    {
        context.Response.Clear();
        context.Response.Headers.AddHeaders();
        context.Response.ContentType = "application/json; charset=utf-8";
        context.Response.StatusCode = _statusCode;

        await context.Response.WriteAsJsonAsync(new ErrorResponse
        {
            Description = "Error from AntiXssMiddleware", ErrorCode = _statusCode
        });
    }
}

public static class AntiXssMiddlewareExtension
{
    public static IApplicationBuilder UseAntiXssMiddleware(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<AntiXssMiddleware>();
    }
}

public static class CrossSiteScriptingValidation
{
    private static readonly string[] Patterns =
        ["<script", "<html", "<css", "<php", "<iframe", "javascript:", "onerror=", "onload="];

    public static bool IsDangerousString(string s, out int matchIndex)
    {
        foreach (var pattern in Patterns)
        {
            matchIndex = s.IndexOf(pattern, StringComparison.OrdinalIgnoreCase);
            if (matchIndex >= 0) return true;
        }
        matchIndex = -1;
        return false;
    }

    public static void AddHeaders(this IHeaderDictionary headers)
    {
        if (headers["P3P"].IsNullOrEmpty())
        {
            headers.TryAdd("P3P", "CP=\"IDC DSP COR ADM DEVi TAIi PSA PSD IVAi IVDi CONi HIS OUR IND CNT\"");
        }
    }

    public static bool IsNullOrEmpty<T>(this IEnumerable<T> source)
    {
        return source == null || !source.Any();
    }
}

public class ErrorResponse
{
    public int ErrorCode { get; set; }
    public required string Description { get; set; }
}
