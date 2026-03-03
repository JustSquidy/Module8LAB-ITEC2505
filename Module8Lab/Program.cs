using System;
using System.Collections.Generic;
using System.Linq;

public class Pokemon // all pokemon attributes
{
    public int ID {get; set;}
    public string? Name {get; set;}
    public string? type {get; set;}
    public int Level {get; set;}


    
} // end pokemon class

// pokemon linq class contains main method

class PokemonLINQLab
{
    static void Main()
    {
        // Sample data: list of Pokemon
        var pokemons = new List<Pokemon>
        {
            new Pokemon { ID = 1, Name = "Bulbasaur", type = "Grass", Level = 15 },
            new Pokemon { ID = 2, Name = "Charmander", type = "Fire", Level = 36 },
            new Pokemon { ID = 3, Name = "Squirtle", type = "Water", Level = 10 },
            new Pokemon { ID = 4, Name = "Pikachu", type = "Electric", Level = 22 },
            new Pokemon { ID = 5, Name = "Eevee", type = "Normal", Level = 25 }
        };

        // LINQ Query: find Pokemon ready to evolve (level 16 for first evolution)
        var readyToEvolve = from p in pokemons
                            where p.Level >= 16
                            orderby p.Level
                            select p;

        // Execute the query and display the results
        Console.WriteLine("Pokemon Ready to Evolve:");
        foreach (var p in readyToEvolve)
        {
            Console.WriteLine($"Name: {p.Name}, Type: {p.type}, Level: {p.Level}");
        }
    }
}