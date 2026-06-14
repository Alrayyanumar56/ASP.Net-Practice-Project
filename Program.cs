using System.Diagnostics.Eventing.Reader;

void ConfigureServices(IServiceCollection services)
{
    services.AddMvc();
}


var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
// logger=app.Logger;
/*
DeveloperExceptionPageOptions developerExceptionPageOptions = new DeveloperExceptionPageOptions()
{
    SourceCodeLineCount=1
};*/



if (app.Environment.IsDevelopment())
{ 
    app.UseDeveloperExceptionPage(); 
}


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


app.Run(async (context) => {
   // throw new Exception("Some error processing the request");
    await context.Response.WriteAsync("Hosting Enviroment: "+app.Environment.EnvironmentName);
});

/*app.MapGet("/", (IConfiguration config) =>
{
    return config["MyKey"];
});*/
app.Run();


