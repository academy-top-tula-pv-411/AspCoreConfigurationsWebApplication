var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

//app.Configuration["admin_name"] = "Bobby";
//app.Configuration["role"] = "admin";

//builder.Configuration.AddJsonFile("config.json");
//.AddJsonFile("appconfig.json");

//builder.Configuration.AddXmlFile("config.xml");

builder.Configuration.AddJsonFile("config.json")
                     .AddIniFile("config.ini");

app.MapGet("/", (IConfiguration appConfig) => 
        $"Name: {appConfig["name"]}, Role: {appConfig["role"]}");

app.Map("/company", (IConfiguration ac) =>
{
    return $"Company: Title: {ac["company:title"]}, City: {ac["company:address:city"]}";
});

app.Run();
