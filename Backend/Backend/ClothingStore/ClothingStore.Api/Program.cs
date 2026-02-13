var builder = WebApplication.CreateBuilder(args);

// ✅ فعل CORS لأي localhost
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllLocalhost", policy =>
    {
        policy
            .SetIsOriginAllowed(origin =>
            {
                try
                {
                    return new Uri(origin).Host == "localhost";
                }
                catch
                {
                    return false;
                }
            })
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials(); // ✅ مفيدة لو هتتعامل مع Cookies لاحقًا
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ✅ فعل CORS قبل أي ميدل وير تاني
app.UseCors("AllowAllLocalhost");

// ✅ فعل استضافة ملفات الستاتيك (عشان الصور من wwwroot تشتغل)
app.UseStaticFiles(); // ⚠️ مهم جدًا لو الصور في wwwroot/images

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ❌ مؤقتًا، بلاش HTTPS لو بتشتغل كله على HTTP
// app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();
app.Run();
