using Holistic_1_.AllCustoms.GuestCustom;
using Holistic_1_.AllCustoms.StaffCustom;
using Holistic_1_.Genarics;
using Holistic_1_.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<Context>
    (opt => 
    opt.UseSqlServer(builder.Configuration.GetConnectionString("c")));
builder.Services.AddScoped(typeof(IGenaricRepo<>), typeof(GenaricRepo<>));
builder.Services.AddScoped<IStaffRepo,StaffRepo>();
builder.Services.AddScoped<IGuestRepo,GuestRepo>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
