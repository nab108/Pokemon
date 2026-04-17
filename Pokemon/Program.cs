using System.Net.Http.Json;

HttpClient client = new();
client.BaseAddress = new Uri("https://pokeapi.co/api/v2/");

var result = client.GetAsync("pokemon/squirtle").Result;

Pokemon p = result.Content.ReadFromJsonAsync<Pokemon>().Result;

Console.WriteLine(p.weight);

// string content = result.Content.ReadAsStringAsync().Result;

// Console.WriteLine(content);
Console.ReadLine(); 
