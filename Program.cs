using EmployeeManagement.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileSystemGlobbing.Internal.Patterns;
using Microsoft.Extensions.Options;
using System.Diagnostics.Eventing.Reader;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContextPool<AppDBContext>(options=>
options.UseSqlServer(builder.Configuration.GetConnectionString("EmployeeDBConnection")));
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IEmployeeRepository, SQLEmployeeRepository>();
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDBContext>();
var app = builder.Build();


if (app.Environment.IsDevelopment())
{ 
    app.UseDeveloperExceptionPage(); 
}

app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute(
  name: "Default",
pattern: "{Controller=Home}/{action=Index}/{id?}");

app.Run();






// logger=app.Logger;
/*
DeveloperExceptionPageOptions developerExceptionPageOptions = new DeveloperExceptionPageOptions()
{
    SourceCodeLineCount=1
};*/



/*app.MapGet("/", (IConfiguration config) =>
{
    return config["MyKey"];
});*/


/*
 * Currently not needed implemented to understand middleware
 * app.Use(async (context, next) =>
{
    logger.LogInformation("MW1: Incoming Request");
    await next();
    logger.LogInformation("MW1: Outgoing Request");
}
   );

app.Use(async (context, next) =>
{
    logger.LogInformation("MW2: Incoming Request");
    await next();
    logger.LogInformation("MW2: Outgoing Request");
}
   );
*/

/*DefaultFilesOptions defaultFilesOptions = new DefaultFilesOptions();
defaultFilesOptions.DefaultFileNames.Clear();
defaultFilesOptions.DefaultFileNames.Add("foo");
app.UseDefaultFiles(defaultFilesOptions);
app.UseStaticFiles();

FileServerOptions fileServerOptions = new FileServerOptions();
fileServerOptions.DefaultFilesOptions.DefaultFileNames.Add("foo.html");
app.UseFileServer(fileServerOptions);
*/
//app.UseFileServer();