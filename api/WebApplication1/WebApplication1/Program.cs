using WebApplication1;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Serverer index.html og api.js fra wwwroot.
app.UseDefaultFiles(); // "/" gir index.html
app.UseStaticFiles();  // Serverer filene i wwwroot

var data = new List<TextObject>
{
    new TextObject { Index = 5, Text = "Råger", BackColor = "blue", ForeColor = "black"},
    new TextObject { Index = 7, Text = "Arne", BackColor = "red", ForeColor = "black"},
};

app.MapGet("/text-objects", () =>
{
    var result = new List<TextObjectDTO>();
    foreach (TextObject dataResult in data)
        result.Add(new TextObjectDTO(dataResult));
    return result;
});

app.MapPost("/text-objects", (ClaimSquareRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.Text) || string.IsNullOrWhiteSpace(request.BackColor) || string.IsNullOrWhiteSpace(request.ForeColor)) {
        return Results.BadRequest("Navn og farge må velges.");
    }

    foreach (var dataResult in data) {
        if (dataResult.Index == request.Index) {
            return Results.Conflict("Denne square er claimet allerede");
        }
    }

    data.Add(new TextObject {
        Index = request.Index,
        Text = request.Text.Trim(), 
        BackColor = request.BackColor.Trim(), 
        ForeColor = request.ForeColor.Trim()
    });

    // Ingen data returneres. Klienten gjør en ny GET etterpå.
    return Results.NoContent();
});

app.Run();