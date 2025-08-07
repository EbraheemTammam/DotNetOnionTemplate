using App.Presentation.Utilities;

var builder = WebApplication.CreateBuilder(args);

if(builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets<Program>();
}
builder.Services.Configure(builder.Configuration);

var app = builder.Build();
app.Configure();

app.Run();
