var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

app.UseSwagger();
app.UseSwaggerUI();
}


app.MapGet("/", () => "Hello World!");

app.Run();
