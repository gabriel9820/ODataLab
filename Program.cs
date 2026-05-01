using Microsoft.AspNetCore.OData;
using Microsoft.OData.ModelBuilder;
using ODataLab.Models;

var builder = WebApplication.CreateBuilder(args);

// Configurar o modelo OData
var modelBuilder = new ODataConventionModelBuilder();
modelBuilder.EntitySet<Pdi>("Pdis");
modelBuilder.EntitySet<Acao>("Acoes");

// Adicionar serviços OData
builder.Services.AddControllers()
    .AddOData(options => options
        .Select()
        .Filter()
        .OrderBy()
        .Expand()
        .Count()
        .SetMaxTop(100)        
        .AddRouteComponents("odata", modelBuilder.GetEdmModel()));

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseRouting();

app.MapControllers();

app.Run();
