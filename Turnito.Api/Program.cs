using Microsoft.EntityFrameworkCore;
using Turnito.Api.Domain.Repositories;
using Turnito.Application.UseCases.Appointment;
using Turnito.Application.UseCases.Schedule;
using Turnito.Application.UseCases.Service;
using Turnito.Application.UseCases.Slots;
using Turnito.Domain.Repositories;
using Turnito.Infrastructure.Persistence;
using Turnito.Infrastructure.Repositories;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new TimeOnlyJsonConverter()
        );
    });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

builder.Services.AddScoped<IServiceRepository, ServiceRepository>();
builder.Services.AddScoped<IScheduleRepository, ScheduleRepository>();
builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();



builder.Services.AddScoped<CreateService>();
builder.Services.AddScoped<GetServices>();
builder.Services.AddScoped<GetServiceById>();
builder.Services.AddScoped<CreateSchedule>();
builder.Services.AddScoped<GetAvailableSlots>();
builder.Services.AddScoped<CreateAppointment>();
builder.Services.AddScoped<GetAppointments>();






var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    try
    {
        db.Database.OpenConnection();
        Console.WriteLine("Database connection successful");
        db.Database.CloseConnection();
    }
    catch (Exception ex)
    {
        Console.WriteLine("Database connection failed");
        Console.WriteLine(ex.Message);
    }
}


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
