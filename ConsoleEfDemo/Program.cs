using ConsoleEfDemo.Data;
using ConsoleEfDemo.Models;

// ejemplo code first
Console.WriteLine("=== code first demo ===");

using (var db = new AppDbContext())
{
    // crear base de datos si no existe
    db.Database.EnsureCreated();

    // agregar registro
    db.Personas.Add(new Persona { Nombre = "edwin", Edad = 25 });
    db.SaveChanges();

    // consultar registros
    foreach (var persona in db.Personas)
    {
        Console.WriteLine($"{persona.Id} - {persona.Nombre} ({persona.Edad})");
    }
}
