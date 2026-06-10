using HBYS.Business.Abstracts;
using HBYS.Business.Concretes;
using HBYS.DataAccess;
using HBYS.DataAccess.Abstracts;
using HBYS.DataAccess.Concretes;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// OpenAPI ve Swagger Servisleri
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext Kaydı
builder.Services.AddDbContext<HbysDbContext>();

// DataAccess Katmanı Kayıtları
builder.Services.AddScoped<IPatientRepository, PatientRepository>();
builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();

// Business Katmanı Kayıtları
builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<IDoctorService, DoctorService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Görsel Swagger arayüzünü aktifleştiren kısım
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseStaticFiles(); // HTML, CSS, JS dosyalarını dışarı açar

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<HbysDbContext>();
    dbContext.Database.EnsureCreated(); // Veritabanı veya tablolar yoksa otomatik oluşturur!
}

app.Run();