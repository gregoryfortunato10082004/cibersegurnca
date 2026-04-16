using System.Net;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;

var builder = WebApplication.CreateBuilder(args);


builder.WebHost.ConfigureKestrel(options => {
    var vpnIp = IPAddress.Parse("100.96.1.2"); 
    options.Listen(vpnIp, 5000);
});

var app = builder.Build();



app.MapGet("/api/v1/status", () => Results.Ok(new { 
    Sistema = "Monitoramento de Telemetria",
    Status = "Operacional"
}));


app.MapGet("/api/v1/gateways/{id:int}", (int id) => {
    return Results.Ok(new { 
        GatewayId = id, 
        Status = "Online", 
        Seguranca = "Input Sanitized" 
    });
});


app.MapPost("/api/v1/auth/register", (RegisterRequest request) => {
    string password = request.Password;
    byte[] salt = RandomNumberGenerator.GetBytes(128 / 8);

    string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
        password: password,
        salt: salt,
        prf: KeyDerivationPrf.HMACSHA256,
        iterationCount: 100000,
        numBytesRequested: 256 / 8));

    return Results.Ok(new { 
        Algoritmo = "PBKDF2 + HMACSHA256",
        Salt = Convert.ToBase64String(salt),
        HashFinal = hashed,
        Defesa = "Imune a Rainbow Tables"
    });
});

Console.WriteLine("====================================================");
Console.WriteLine("  [SISTEMA] ATIVO CRÍTICO ONLINE EM 100.96.1.2:5000 ");
Console.WriteLine("====================================================");

app.Run();


public record RegisterRequest(string Password);