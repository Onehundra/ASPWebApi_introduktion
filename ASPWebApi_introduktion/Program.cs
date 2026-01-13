//Program.cs är startpunkten för en ASP.NET Web API applikation mycket VIKTIGT


//detta kallas för service container. här sätter man upp olika tjänster som applikationen ska använda
//och konfigurerar även hur dessa skall fungera
var builder = WebApplication.CreateBuilder(args);

//här anger vi att det är ett ASP.NET Web API med controllers som vi skall skapa
builder.Services.AddControllers();

//detta är andra delen som vi kallar för en request pipeline. Se det som ett stort rör som requesten
//måste gå igenom innan den hamnar i controllern och på rätt endpoint. i detta rör läggs olika
//typer av funktionalitet på som påverkar web api:et. tex hantering av inloggning och behörighet
var app = builder.Build();

//en central sak som måste läggas i pipelinen är routing. Handlar om hur man mappar en url
//med rätt endpoint

app.UseRouting();
app.UseEndpoints(endpoints => { endpoints.MapControllers(); });
    
    app.Run();
