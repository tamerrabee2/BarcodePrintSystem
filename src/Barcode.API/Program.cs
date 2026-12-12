using System.Text;
using Barcode.Application;
using Barcode.Domain;
using Barcode.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.IdentityModel.Tokens;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog((ctx, cfg) => cfg.ReadFrom.Configuration(ctx.Configuration).WriteTo.Console());

builder.Services.AddApplication().AddPersistence(builder.Configuration);

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Jwt:Key is not configured. Use user-secrets or environment variables.");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Audience"],
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ValidateLifetime = true
    };
});
builder.Services.AddAuthorization();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseExceptionHandler(h => h.Run(async ctx =>
{
    var ex = ctx.Features.Get<IExceptionHandlerFeature>()?.Error;
    if (ex is AppException ae)
    {
        ctx.Response.StatusCode = ae.Kind switch
        {
            AppErrorKind.Validation => StatusCodes.Status400BadRequest,
            AppErrorKind.NotFound => StatusCodes.Status404NotFound,
            _ => StatusCodes.Status409Conflict
        };
        await ctx.Response.WriteAsJsonAsync(new { error = ae.Message });
    }
    else
    {
        Log.Error(ex, "Unhandled error");
        ctx.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await ctx.Response.WriteAsJsonAsync(new { error = "Unexpected server error." });
    }
}));

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

var api = app.MapGroup("/api/v1").RequireAuthorization();

api.MapGet("/products", (IProductService s, string? q, int? page, int? pageSize, CancellationToken ct) =>
    s.SearchAsync(q, page ?? 1, pageSize ?? 50, ct));
api.MapGet("/products/by-barcode/{barcode}", (IProductService s, string barcode, CancellationToken ct) =>
    s.GetByBarcodeAsync(barcode, ct));
api.MapPost("/products", async (IProductService s, ProductCreateRequest r, CancellationToken ct) =>
    Results.Ok(await s.CreateAsync(r, ct)));

api.MapGet("/printers", (IPrintJobService s, CancellationToken ct) => s.ListPrintersAsync(ct));
api.MapGet("/label-templates", (IPrintJobService s, CancellationToken ct) => s.ListTemplatesAsync(ct));

api.MapPost("/print-jobs", async (IPrintJobService s, HttpContext ctx, PrintJobCreateRequest r, CancellationToken ct) =>
    Results.Ok(await s.CreateAsync(r, ctx.User.Identity?.Name ?? "unknown", ct)));
api.MapGet("/print-jobs/pending/{printerId:int}", (IPrintJobService s, int printerId, CancellationToken ct) =>
    s.GetPendingAsync(printerId, ct));
api.MapPut("/print-jobs/{id:long}/status", async (IPrintJobService s, long id, PrintJobStatusUpdate u, CancellationToken ct) =>
{
    await s.UpdateStatusAsync(id, u, ct);
    return Results.NoContent();
});

app.Run();
