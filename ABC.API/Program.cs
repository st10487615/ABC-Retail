using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Azure.Storage.Queues;
using Azure.Storage.Files.Shares;

var builder = WebApplication.CreateBuilder(args);

string storageConn = builder.Configuration.GetConnectionString("StorageConnection")!;

// Register Azure services
builder.Services.AddSingleton(new TableServiceClient(storageConn));
builder.Services.AddSingleton(new BlobServiceClient(storageConn));
builder.Services.AddSingleton(new QueueClient(storageConn, builder.Configuration["QueueName"]));
builder.Services.AddSingleton(new ShareClient(storageConn, builder.Configuration["FileShareName"]));

// Register repositories & services
builder.Services.AddScoped<ABC.API.Repositories.CustomerRepository>();
builder.Services.AddScoped<ABC.API.Repositories.ProductRepository>();
builder.Services.AddScoped<ABC.API.Services.BlobService>();
builder.Services.AddScoped<ABC.API.Services.QueueService>();
builder.Services.AddScoped<ABC.API.Services.FileLogger>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowWeb", p =>
        p.WithOrigins("https://localhost:5201", "http://localhost:5200")
         .AllowAnyHeader()
         .AllowAnyMethod());
});

var app = builder.Build();

app.UseCors("AllowWeb");


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
