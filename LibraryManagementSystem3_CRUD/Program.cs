
using LibraryManagementData.Data;
using Microsoft.CodeAnalysis.Options;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(static options =>
    options.UseInMemoryDatabase("Books"));

var app = builder.Build();
