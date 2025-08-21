using Microsoft.OpenApi.Models;
using MongoDB.Driver;
using Microsoft.Extensions.Options;
using UsersApi.Options;
using UsersApi.Services;
using UsersApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<MongoOptions>(builder.Configuration.GetSection("Mongo"));

builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var opt = sp.GetRequiredService<IOptions<MongoOptions>>().Value;
    return new MongoClient(opt.ConnectionString);
});

builder.Services.AddSingleton<IMongoDatabase>(sp =>
{
    var client = sp.GetRequiredService<IMongoClient>();
    var opt = sp.GetRequiredService<IOptions<MongoOptions>>().Value;
    return client.GetDatabase(opt.DatabaseName);
});

builder.Services.AddSingleton<IMongoCollection<User>>(sp =>
{
    var db = sp.GetRequiredService<IMongoDatabase>();
    var opt = sp.GetRequiredService<IOptions<MongoOptions>>().Value;
    return db.GetCollection<User>(opt.UsersCollectionName);
});

builder.Services.AddScoped<UsersService>();

builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Users API",
        Version = "v1",
        Description = "CRUD по пользователям (MongoDB) с фильтрацией, пагинацией и сортировкой."
    });
});

var app = builder.Build();

app.UseExceptionHandler(a => a.Run(async ctx =>
{
    ctx.Response.StatusCode = StatusCodes.Status500InternalServerError;
    ctx.Response.ContentType = "application/problem+json";
    await Results.Problem(title: "Unexpected error", statusCode: 500)
        .ExecuteAsync(ctx);
}));

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Users API v1");
    c.RoutePrefix = "";
});

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var users = scope.ServiceProvider.GetRequiredService<IMongoCollection<User>>();
    var keys = Builders<User>.IndexKeys
        .Ascending(u => u.IsDeleted)
        .Ascending(u => u.FirstName)
        .Ascending(u => u.SecondName)
        .Descending(u => u.CreatedAt);

    await users.Indexes.CreateOneAsync(new CreateIndexModel<User>(keys));
}

app.Run();
