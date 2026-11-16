using ToolsConsole.Application.Services;
using System.Data.Common;

var count = 0;
foreach (var type in new[] { "SqlServer", "MySql" })
{
    var result = ConnectionStringBuilder.Build(type, "localhost", type == "MySql" ? 3306 : 1433, "demo", "user", "a;b\"c", null);
    var parsed = new DbConnectionStringBuilder { ConnectionString = result };
    if ((string)parsed["Password"] != "a;b\"c") throw new Exception("Password escaping failed");
    count++;
}
var mongo = ConnectionStringBuilder.Build("MongoDB", "localhost", 27017, "demo", "u@", "p:/", "authSource=admin");
if (mongo != "mongodb://u%40:p%3A%2F@localhost:27017/demo?authSource=admin") throw new Exception("MongoDB URI escaping failed");
var srv = ConnectionStringBuilder.Build("MongoDB", "cluster.example.com", 27017, "", "", "", null, "SRV");
if (srv != "mongodb+srv://cluster.example.com/") throw new Exception("SRV must omit port");
try { ConnectionStringBuilder.Build("MongoDB", "cluster.example.com:27017", 27017, "", "", "", null, "SRV"); throw new Exception("Invalid SRV accepted"); }
catch (ToolsConsole.Application.Common.ApiException) { count++; }
Console.WriteLine($"Passed {count + 2} connection string tests");
