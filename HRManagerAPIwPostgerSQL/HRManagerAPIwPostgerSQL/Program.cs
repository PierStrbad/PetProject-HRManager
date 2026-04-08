using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json.Serialization;
using Microsoft.OpenApi.Models;
using System.Text;
using HRManagerAPIwPostgerSQL.Entities.Account.Interfaces;
using HRManagerAPIwPostgerSQL.Entities.Account.Services;
using HRManagerAPIwPostgerSQL.Entities.Candidate.Interface;
using HRManagerAPIwPostgerSQL.Entities.Candidate.Services;
using HRManagerAPIwPostgerSQL.Entities.Interview.Interface;
using HRManagerAPIwPostgerSQL.Entities.Interview.Services;
using HRManagerAPIwPostgerSQL.Entities.EmailSender.Services;
using HRManagerAPIwPostgerSQL.Helpers.CodeGenerator;
using HRManagerAPIwPostgerSQL.Helpers.PasswordHandler;
using HRManagerAPIwPostgerSQL.Entities.EmailSender.Interface;
using HRManagerAPIwPostgerSQL.Entities.Role.Services;
using HRManagerAPIwPostgerSQL.Entities.Role.Interface;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please enter token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "bearer"
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] { }
        }
    });
});

builder.Services.AddControllersWithViews()
    .AddNewtonsoftJson(options => options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore)
    .AddNewtonsoftJson(options => options.SerializerSettings.ContractResolver = new DefaultContractResolver());

builder.Services.AddScoped<IAuthenticationService, JwtTokenService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<ICodeGenerator, CODEGenerator>();
builder.Services.AddScoped<IPasswordControler, PasswordControler>();

builder.Services.Configure<FormOptions>(options =>
{
    options.ValueLengthLimit = int.MaxValue;
    options.MultipartBoundaryLengthLimit = int.MaxValue;
    options.MemoryBufferThreshold = int.MaxValue;
});

builder.Services.AddScoped<ICandidateService, CandidateService>();
builder.Services.AddScoped<IInterviewService, InterviewService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IAuthorizationHandler, RoleHandler>();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = "UserAuthentication";
    options.DefaultChallengeScheme = "UserAuthentication";

}).AddJwtBearer("UserAuthentication", options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("secreteHRManagerKey.............")),
        ValidateAudience = false,
        ValidateIssuer = false,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddCors(c => {
    c.AddPolicy("AllowOriginPolicy", options => 
    {
        options.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

builder.Services.AddAuthorization(options =>
{
    var userAuthPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .AddAuthenticationSchemes("UserAuthentication")
        .Build();

    options.AddPolicy("UserAuthPolicy", userAuthPolicy);

    options.DefaultPolicy = userAuthPolicy;

    options.AddPolicy("superadmin", policy => policy.Requirements.Add(new RoleRequirement("superadmin", "")));
    options.AddPolicy("superadmin, admin", policy => policy.Requirements.Add(new RoleRequirement("superadmin", "admin")));
});

builder.Services.AddRouting();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowOriginPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
