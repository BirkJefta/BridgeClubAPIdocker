using BridgeClubAPI;
using BridgeClubLib;
using BridgeClubLib.Clubs;
using BridgeClubLib.ClubTournaments;
using BridgeClubLib.ManageRowPairs;
using BridgeClubLib.ManageRowTeams;
using BridgeClubLib.ManageTournamentRows;
using BridgeClubLib.Members;
using BridgeClubLib.TournamentPairs;
using BridgeClubLib.TournamentTeams;
using BridgeClubLib.Memberships;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using BridgeClubLib.RoundFormats;

 
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: "AllowAll",
                              policy =>
                              {
                                  policy.AllowAnyOrigin()
                                        .AllowAnyMethod()
                                        .AllowAnyHeader();
                              });
});

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<MemberRepository>(new MemberRepository());
builder.Services.AddSingleton<ClubTournamentRepository>(new ClubTournamentRepository());
builder.Services.AddSingleton<ClubRepository>(new ClubRepository());


// Brug Secret-klassen til at hente connectionstring
builder.Services.AddDbContext<BridgeClubDbContext>(options =>
	options.UseSqlServer(Secret.ConnectionString));

// Registrer repository

builder.Services.AddScoped<ClubTournamentRepositoryDb>(sp =>
	new ClubTournamentRepositoryDb(
		sp.GetRequiredService<BridgeClubDbContext>(),
		Secret.ConnectionString  // direkte herfra
	));
builder.Services.AddScoped<TournamentPairRepositoryDb>(sp =>
	new TournamentPairRepositoryDb(
		sp.GetRequiredService<BridgeClubDbContext>(),
		Secret.ConnectionString  // direkte herfra
	));
builder.Services.AddScoped<ManageTournamentRowRepositoryDb>(sp =>
	new ManageTournamentRowRepositoryDb(
		sp.GetRequiredService<BridgeClubDbContext>(),
		Secret.ConnectionString
	));
builder.Services.AddScoped<ManageRowPairRepositoryDb>(sp =>
	new ManageRowPairRepositoryDb(
		sp.GetRequiredService<BridgeClubDbContext>(),
		Secret.ConnectionString
	));
builder.Services.AddScoped<ManageRowTeamRepositoryDb>(sp =>
	new ManageRowTeamRepositoryDb(
		sp.GetRequiredService<BridgeClubDbContext>(),
		Secret.ConnectionString
	));
builder.Services.AddScoped<TournamentTeamRepositoryDb>(sp =>
	new TournamentTeamRepositoryDb(
		sp.GetRequiredService<BridgeClubDbContext>(),
		Secret.ConnectionString
	));
builder.Services.AddScoped<MembershipRepositoryDb>(sp =>
    new MembershipRepositoryDb(
        sp.GetRequiredService<BridgeClubDbContext>(),
        Secret.ConnectionString
    ));
builder.Services.AddScoped<MemberRepositoryDb>(sp =>
    new MemberRepositoryDb(
        sp.GetRequiredService<BridgeClubDbContext>(),
        Secret.ConnectionString
    ));
builder.Services.AddScoped<ClubRepositoryDb>();
builder.Services.AddScoped<RoundFormatRepositoryDb>();






var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();


// Configure the HTTP request pipeline.
app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();