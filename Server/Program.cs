using Server.Hubs;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder.AllowAnyHeader()
               .AllowAnyMethod()
               .SetIsOriginAllowed(origin => true) // Allow any origin
               .AllowCredentials();
    });
});
builder.Services.AddSignalR();

var app = builder.Build();

app.UseCors();
app.MapHub<ChatHub>("/chathub");
app.Run();