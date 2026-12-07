using WebApplication1;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Serverer index.html og api.js fra wwwroot.
app.UseDefaultFiles(); // "/" gir index.html
app.UseStaticFiles();  // Serverer filene i wwwroot

var initData = new List<TextObject>
{
    new TextObject { Index = 5, Text = "Råger", BackColor = "blue", ForeColor = "black"},
    new TextObject { Index = 7, Text = "Arne", BackColor = "red", ForeColor = "black"},
};

app.MapGet("/text-objects", () =>
{
    var result = new List<TextObjectDTO>();
    foreach (TextObject data in initData)
        result.Add(new TextObjectDTO(data));
    return result;
});

app.Run();