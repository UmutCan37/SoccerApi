using SoccerApi.BusýnessLayer.Abstract;
using SoccerApi.BusýnessLayer.Concrete;
using SoccerApi.BusýnessLayer.Mapping;
using SoccerApi.DataAccessLayer.Abstract;
using SoccerApi.DataAccessLayer.Concrete;
using SoccerApi.DataAccessLayer.EntityFramework;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<SoccerApiContext>();

builder.Services.AddScoped<ISeasonDal, EfSeasonDal>();
builder.Services.AddScoped<IWeekDal, EfWeekDal>();
builder.Services.AddScoped<ITeamDal, EfTeamDal>();
builder.Services.AddScoped<IPlayerDal, EfPlayerDal>();
builder.Services.AddScoped<IFixtureDal, EfFixtureDal>();
builder.Services.AddScoped<IMatchEventDal, EfMatchEventDal>();
builder.Services.AddScoped<IMatchStatDal, EfMatchStatDal>();

builder.Services.AddScoped<ISeasonService, SeasonManager>();
builder.Services.AddScoped<IWeekService, WeekManager>();
builder.Services.AddScoped<ITeamService, TeamManager>();
builder.Services.AddScoped<IPlayerService, PlayerManager>();
builder.Services.AddScoped<IFixtureService, FixtureManager>();
builder.Services.AddScoped<IMatchEventService, MatchEventManager>();
builder.Services.AddScoped<IMatchStatService, MatchStatManager>();
builder.Services.AddScoped<IStandingsService, StandingsManager>();

builder.Services.AddAutoMapper(typeof(GeneralMapping));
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
