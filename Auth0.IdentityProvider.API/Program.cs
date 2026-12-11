using Scalar.AspNetCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication().AddJwtBearer(options =>
{
    options.Audience = "my-test-api"; // https://manage.auth0.com/ üzerinden API oluşturup(ona application access yetkisi de verip) audience kısmını buraya yazıyoruz.
    options.MetadataAddress = "https://dev-b7s02c4hls7pc302.us.auth0.com/.well-known/openid-configuration"; // Auth0 domain adresi
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = "https://dev-b7s02c4hls7pc302.us.auth0.com/" // Auth0 domain adresi
    };
});


builder.Services.AddAuthorization();

builder.Services.AddHttpClient(); // IHttpClientFactory kullanma ihtiyacı duyduğumuz için inject ettik
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin();
        policy.AllowAnyMethod();
        policy.AllowAnyHeader();
    });
});


var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapOpenApi();
app.UseCors("AllowAll");
app.MapScalarApiReference();

app.UseSwagger();
app.UseSwaggerUI(opt =>
{
    opt.SwaggerEndpoint("/swagger/v1/swagger.json", "Auth0 Identity Provider API v1");
    opt.RoutePrefix = "swagger";
});


app.MapGet("/register", async (IHttpClientFactory httpClientFactory, CancellationToken cancellationToken) =>
{
    var client = httpClientFactory.CreateClient("Auth0-Register");

    var registerPayload = new Dictionary<string, object>
    {
        ["client_id"] = "Z0KCsihozKHhhFzVgUd58aLbMylXa3tt",
        ["username"] = "ahmetdilli",
        ["email"] = "ahmetdilliblgsyr@gmail.com",
        ["password"] = "Password12!",
        ["connection"] = "Username-Password-Authentication"  // Auth0.com daki DB name bilgisi
    };

    var request = new HttpRequestMessage(HttpMethod.Post,
            "https://dev-b7s02c4hls7pc302.us.auth0.com/dbconnections/signup")
    {
        Content = JsonContent.Create(registerPayload)
    };


    var message = await client.SendAsync(request, cancellationToken);

    var responseContent = await message.Content.ReadAsStringAsync(cancellationToken);

    return Results.Content(content: responseContent,
        contentType: "application/json",
        contentEncoding: Encoding.UTF8,
        statusCode: (int)message.StatusCode);
});


app.MapGet("/login", async (IHttpClientFactory httpClientFactory, CancellationToken cancellationToken) =>
{
    var client = httpClientFactory.CreateClient("Auth0-Login");

    var loginPayload = new Dictionary<string, string>
    {
        ["client_id"] = "Z0KCsihozKHhhFzVgUd58aLbMylXa3tt",
        ["client_secret"] = "bfBFjb3t_poH4LOOO14tElgO22571K9qlG1FjdiCzp0VtBU5RnZZxrgMJNsQC1sN",
        ["username"] = "ahmetdilliblgsyr@gmail.com", // kullanıcı adı bilgisine email eklenmeli. Yoksa login işlemi başarısız olur. Auth0.com tarafında boyle ekliyor
        ["password"] = "Password12!",
        ["audience"] = "my-test-api",  //https://manage.auth0.com/ üzerinden API oluşturup(ona application access yetkisi de verip) audience kısmını buraya yazıyoruz.
        ["realm"] = "Username-Password-Authentication",
        ["grant_type"] = "http://auth0.com/oauth/grant-type/password-realm",
        ["scope"] = "openid profile email"
    };

    var request = new HttpRequestMessage(HttpMethod.Post,
            "https://dev-b7s02c4hls7pc302.us.auth0.com/oauth/token")
    {
        Content = new FormUrlEncodedContent(loginPayload)
    };

    var message = await client.SendAsync(request, cancellationToken);

    var responseContent = await message.Content.ReadAsStringAsync(cancellationToken);


    return Results.Content(content: responseContent,
        contentType: "application/json",
        contentEncoding: Encoding.UTF8,
        statusCode: (int)message.StatusCode);
});


// Test endpoint to verify that the API is working correctly
app.MapGet("/auth-test", async () =>
{
    return Results.Ok(new
    {
        Message = "Auth0 Identity Provider API is working correctly."
    });

}).RequireAuthorization();



app.Run();
