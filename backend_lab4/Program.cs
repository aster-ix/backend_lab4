var builder = WebApplication.CreateBuilder(args);

// добавление контроллеров (для api)
builder.Services.AddControllers();

// добавление swagger (api док)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// влключение swagger (json+ui)
app.UseSwagger().UseSwaggerUI();
// подключение контроллера
app.MapControllers();

app.UseHttpsRedirection();


// базовый эндпоинт с быстрым переходом в swagger
app.Map("/", () =>
{
    var response = "swagger test \n<h3>Василенко Наталия 241-333</h3><br><a href=\"/swagger\">swagger</a>\n ";
    return Results.Content(response, "text/html; charset=utf-8");
});

app.Run();

