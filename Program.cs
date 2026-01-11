using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using ProiectSeminarMP.Data;
using System.Globalization;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddRazorPages();

//CONTEXTUL DE DATE (ProiectSeminarMPContext) --pt clase
builder.Services.AddDbContext<ProiectSeminarMPContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ProiectSeminarMPContext")
    ?? throw new InvalidOperationException("Connection string not found.")));

//CONTEXTUL DE LOGIN (CarServiceIdentityContext) --pt useri
builder.Services.AddDbContext<CarServiceIdentityContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ProiectSeminarMPContext")
    ?? throw new InvalidOperationException("Connection string not found.")));

//ACTIVAREA IDENTITY USERS
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
   .AddRoles<IdentityRole>()
   .AddEntityFrameworkStores<CarServiceIdentityContext>();

//SECURITATE PAGINI
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminPolicy", policy =>
    policy.RequireRole("Admin"));
});

builder.Services.AddRazorPages(options =>
{
    //doar clientii logati au access programarile si review urile facute
    options.Conventions.AuthorizeFolder("/Appointments");
    //options.Conventions.AuthorizeFolder("/Cars");
    options.Conventions.AuthorizeFolder("/Feedbacks");

    options.Conventions.AllowAnonymousToPage("/Services/Index");
    options.Conventions.AllowAnonymousToPage("/Services/Details");


    //doar adminii pot accesa lista cu toti clientii
    options.Conventions.AuthorizeFolder("/Clients", "AdminPolicy");
    options.Conventions.AuthorizeFolder("/Cars", "AdminPolicy");

});


//API
//builder.Services.AddControllers().AddNewtonsoftJson();


builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
    });


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

//pentru rezolvare , . la numere
var defaultCulture = new CultureInfo("en-US");
var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(defaultCulture),
    SupportedCultures = new List<CultureInfo> { defaultCulture },
    SupportedUICultures = new List<CultureInfo> { defaultCulture }
};
app.UseRequestLocalization(localizationOptions);

// Activeaza Swagger 
if (app.Environment.IsDevelopment())
{
    //afisare pagina controllers
    app.UseSwagger();    
    app.UseSwaggerUI();  
}




// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllers();
app.MapRazorPages();

app.Run();
