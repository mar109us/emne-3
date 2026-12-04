var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Vis først dette endepunktet alene, rett i nettleseren.
app.MapGet("/hei", () => "Hei fra C#");

// Denne listen lever så lenge API-et kjører.
var people = new List<Person>
{
    new Person { Id = 1, FirstName = "Per", LastName = "Hansen", Email = "asd@123.com", Note = "notenote"},
    new Person { Id = 2, FirstName = "Pål", LastName = "Olsen", Email = "12323@fe.com", Note = "notenote" }
};

// Neste ledige ID. Brukes aldri på nytt, selv etter DELETE.
int nextId = 3;

// check om notes er i people
app.MapGet("/notes", () =>
{
    return people;
});

// Svar-DTO: vi bestemmer selv hvilke opplysninger API-et sender ut.
app.MapGet("/personer", () =>
{
    var result = new List<PersonDto>();
    foreach (Person person in people)
        result.Add(new PersonDto(person));
    return result;
});

app.MapGet("/personer/{id:int}", (int id) =>
{
    Person? person = people.Find(person => person.Id == id);
    return person == null ? Results.NotFound() : Results.Ok(new PersonDto(person));
});

// Dataene fra klienten bindes til en DTO med riktig C#-type.
app.MapPost("/personer", (CreatePersonRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.FirstName) ||
        string.IsNullOrWhiteSpace(request.LastName) || string.IsNullOrWhiteSpace(request.Email))
        return Results.BadRequest("Fornavn og etternavn må fylles ut.");
    people.Add(new Person {
            Id = people.Last().Id + 1,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = request.Email.Trim(),
            Note = request.Note.Trim(),
    });
    
    // Ingen data returneres. Klienten gjør en ny GET etterpå.
    return Results.NoContent();
});

// PUT erstatter hele personen. Samme DTO som POST, fordi alle feltene sendes.
app.MapPut("/personer/{id:int}", (int id, CreatePersonRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.FirstName) ||
        string.IsNullOrWhiteSpace(request.LastName) || string.IsNullOrWhiteSpace(request.Email))
        return Results.BadRequest("Fornavn og etternavn må fylles ut.");

    Person? person = people.Find(person => person.Id == id);
    if (person == null) return Results.NotFound();

    person.FirstName = request.FirstName.Trim();
    person.LastName = request.LastName.Trim();
    person.Email = request.Email.Trim();
    person.Note = request.Note.Trim();
    
    return Results.NoContent();
});

// PATCH endrer bare feltene som er sendt med.
app.MapPatch("/personer/{id:int}", (int id, PatchPersonRequest request) =>
{
    Person? person = people.Find(person => person.Id == id);
    if (person == null) return Results.NotFound();

    if (!string.IsNullOrWhiteSpace(request.FirstName))
        person.FirstName = request.FirstName.Trim();
    if (!string.IsNullOrWhiteSpace(request.LastName))
        person.LastName = request.LastName.Trim();
    if (!string.IsNullOrWhiteSpace(request.Email))
        person.Email = request.Email.Trim();
    if (!string.IsNullOrWhiteSpace(request.Note))
        person.Note = request.Note.Trim();
    
    return Results.NoContent();
});

app.MapDelete("/personer/{id:int}", (int id) =>
{
    Person? person = people.Find(person => person.Id == id);
    if (person == null) return Results.NotFound();

    people.Remove(person);
    return Results.NoContent();
});
app.Run();
