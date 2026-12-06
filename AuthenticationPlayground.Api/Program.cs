using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


builder.Services.AddControllers();




builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options
    .UseSqlServer(builder.Configuration.GetConnectionString("SqlServer"), o => o.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery))

    );



builder.Services.AddIdentityApiEndpoints<IdentityUser>()
    .AddEntityFrameworkStores<ApplicationDbContext>();


builder.Services.AddAuthentication();
builder.Services.AddAuthorization();

builder.Services.AddOpenApi();


// Swagger UI generator
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

//for (int i = 0; i < 20; i++)
//{
//    Debug.WriteLine($"_");
//}
//var g = builder.Services.Count;
//Debug.WriteLine(($"Count Is{g}"));

//for (int i = 0; i < g; i++)
//{
//    var serviceDescriptor = builder.Services[i];
//    //if (serviceDescriptor.ServiceType == typeof(IConfigureOptions<IdentityOptions>))
//    //{

//    //    builder.Services.RemoveAt(i);
//    //    break;
//    //}
//    Debug.WriteLine(serviceDescriptor.ServiceType.ToString());
//}

//for (int i = 0; i < 20; i++)
//{
//    Debug.WriteLine(($"_"));
//}

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapSwagger();
    app.MapSwaggerUI();
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();


app.UseCors("AllowAll");
app.MapIdentityApi<IdentityUser>();
app.UseHttpsRedirection();


app.MapControllers();

app.Run();
