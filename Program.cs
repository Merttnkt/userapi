var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
int nextId = 1;
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

List<User> users = new List<User>();

app.MapGet("/hello", () =>
{
    return "Hello World!";
});

app.MapGet("/users", () =>
{
    return users;
});

app.MapPost("/users", (User user) =>
{
    user.Id = nextId++;
    users.Add(user); 
    return user;
});

app.MapDelete("/users/{id}", (int id) =>
{
    var userToDelete = users.SingleOrDefault(u => u.Id == id);
    if (userToDelete == null)
    {
        return  Results.NotFound("User not found");
    }
    users.Remove(userToDelete);
    return Results.Ok(userToDelete);
});

app.MapPut("/users/{id}", (int id, User user) =>
{
    var userToUpdate = users.FirstOrDefault(x => x.Id == id);
    if (userToUpdate == null)
    {
        return Results.NotFound("User not found");
    }
    userToUpdate.Name = user.Name;
    userToUpdate.LastName = user.LastName;
    userToUpdate.Age = user.Age;
    
    return Results.Ok(userToUpdate);

});

app.Run();

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string LastName { get; set; } = "";
    public int Age { get; set; }
}
