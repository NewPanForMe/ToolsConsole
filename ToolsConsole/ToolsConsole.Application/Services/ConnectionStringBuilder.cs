using System.Text;
using System.Data.Common;
using ToolsConsole.Application.Common;

namespace ToolsConsole.Application.Services;

/// <summary>把数据库连接各元素组装为链接串（当前仅实现 PostgreSQL；其它类型抛出业务异常提示）。</summary>
public static class ConnectionStringBuilder
{
    private const string PgKeywordSslMode = "SSL Mode";

    /// <summary>组装链接串。options 形如 "SSL Mode=Disable;Timeout=15"，可为 null。</summary>
    public static string Build(
        string dbType,
        string host,
        int port,
        string database,
        string username,
        string password,
        string? options, string mongoMode = "Standard")
    {
        var type = (dbType ?? string.Empty).Trim();
        if (type.Equals("MongoDB", StringComparison.OrdinalIgnoreCase))
        {
            if (mongoMode != "Standard" && mongoMode != "SRV") throw ApiException.BadRequest("MongoDB 模式无效");
            var srv = mongoMode == "SRV";
            if (host.IndexOfAny(['/', '?', '#', '@', ',', ' ']) >= 0 || (srv && (host.Contains(':') || !host.Contains('.'))))
                throw ApiException.BadRequest("请填写单个主机，SRV 必须使用不含端口的域名");
            if (!srv && (port < 1 || port > 65535)) throw ApiException.BadRequest("端口必须为 1–65535");
            if (username.Length == 0 && password.Length > 0) throw ApiException.BadRequest("填写密码时必须填写用户名");
            var auth = username.Length == 0 ? "" : $"{Uri.EscapeDataString(username)}:{Uri.EscapeDataString(password)}@";
            var endpoint = srv ? host : $"{(host.Contains(':') && !host.StartsWith('[') ? $"[{host}]" : host)}:{port}";
            var query = (options ?? "").Trim().TrimStart('?');
            if (query.Contains(';')) throw ApiException.BadRequest("MongoDB 参数使用 & 分隔");
            return $"mongodb{(srv ? "+srv" : "")}://{auth}{endpoint}/{Uri.EscapeDataString(database)}{(query.Length > 0 ? "?" + query : "")}";
        }
        if (type.Equals("SqlServer", StringComparison.OrdinalIgnoreCase) || type.Equals("MSSQL", StringComparison.OrdinalIgnoreCase) || type.Equals("MySql", StringComparison.OrdinalIgnoreCase))
        {
            if (port < 1 || port > 65535) throw ApiException.BadRequest("端口必须为 1–65535");
            var builder = new DbConnectionStringBuilder();
            try { builder.ConnectionString = options ?? ""; }
            catch (ArgumentException) { throw ApiException.BadRequest("附加参数格式应为 key=value;key=value"); }
            var mysql = type.Equals("MySql", StringComparison.OrdinalIgnoreCase);
            builder["Server"] = mysql ? host : $"{host},{port}";
            if (mysql) builder["Port"] = port;
            builder["Database"] = database;
            builder["User ID"] = username;
            builder["Password"] = password;
            return builder.ConnectionString;
        }
        return type.ToLowerInvariant() switch
        {
            "postgresql" or "pgsql" or "postgres" => BuildPostgreSql(host, port, database, username, password, options),
            _ => throw ApiException.BadRequest($"暂不支持组装 [{type}] 的链接串（当前仅支持 PostgreSQL）"),
        };
    }

    private static string BuildPostgreSql(
        string host,
        int port,
        string database,
        string username,
        string password,
        string? options)
    {
        var sb = new StringBuilder(256);
        sb.Append("Host=").Append(host)
          .Append(";Port=").Append(port)
          .Append(";Database=").Append(database)
          .Append(";Username=").Append(username)
          .Append(";Password=").Append(password);

        var extra = (options ?? string.Empty).Trim().TrimEnd(';');
        if (extra.Length > 0)
        {
            sb.Append(';').Append(extra);
        }

        // 未显式指定 SSL Mode 时按本机环境的常见方式处理（可经 options 覆盖）。
        if (extra.Length == 0 ||
            !extra.Contains(PgKeywordSslMode, StringComparison.OrdinalIgnoreCase))
        {
            sb.Append(";SSL Mode=Disable");
        }

        return sb.ToString();
    }
}
