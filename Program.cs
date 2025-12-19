
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using RagChatApi.Data;
using RagChatApi.Services;
using RagChatApi.TextExtractors;
using System.Text;

namespace RagChatApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddMemoryCache();
            builder.Services.AddHttpClient();

            builder.Services.AddScoped<IDocxTextExtractor, DocxTextExtractor>();
            builder.Services.AddScoped<IPdfTextExtractor, PdfTextExtractor>();
            builder.Services.AddScoped<IEmbeddingService, BgeEmbeddingService>();
            builder.Services.AddScoped<ILlmService, GroqLlmService>();


            builder.Services.AddScoped<IRagRepository, RagRepository>();

            var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new Exception("jwt:Key missing");
            var issuer = builder.Configuration["Jwt:Issuer"] ?? "RagChatApi";
            var audience = builder.Configuration["Jwt:Audience"] ?? "RagChatUsers";

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(o =>
                {
                    o.TokenValidationParameters=new TokenValidationParameters
                    { 
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = issuer,
                    ValidAudience = audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                    ClockSkew = TimeSpan.FromMinutes(2)
                    };
                });


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
