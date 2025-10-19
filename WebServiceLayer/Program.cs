using Assignment4;

namespace WebServiceLayer;

using Assignment4;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container
        builder.Services.AddSingleton<IDataService, DataService>();
        builder.Services.AddControllers();
        
        // Add LinkGenerator for URL generation
        builder.Services.AddHttpContextAccessor();

        var app = builder.Build();


        // Configure the HTTP request pipeline
        app.UseRouting();
        app.UseAuthorization();
        app.MapControllers();
        
        // Set the application URL to port 5001
        app.Urls.Add("http://localhost:5001");
        
        app.Run();
    }
}

