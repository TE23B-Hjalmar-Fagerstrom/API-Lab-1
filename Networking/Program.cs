using System.Net.Http.Json;
using System.Text.Json;

// string contetn = "Hej";
// File.WriteAllText("grej.txt", contetn);
// string contetn = File.ReadAllText("grej.txt");

// Console.WriteLine(contetn);

// Console.ReadLine();

// Santa nick = new();
// nick.Name = "Martin";
// nick.Beard = 2;
// nick.NumberOfPresents = 4;

// string contetn = JsonSerializer.Serialize(nick);

// File.WriteAllText("santa.json", contetn);

// string contetn = File.ReadAllText("santa.json");

// Santa nick = JsonSerializer.Deserialize<Santa>(contetn);

// Console.WriteLine(nick.Name);

HttpClient client = new();
client.BaseAddress = new Uri("https://pokeapi.co/api/v2/");
var result = client.GetAsync("pokemon/mewtwo").Result;

Pokemon p = result.Content.ReadFromJsonAsync<Pokemon>().Result;

Console.WriteLine(p.weight);

// string contetn = result.Content.ReadAsStringAsync().Result;
// Console.WriteLine(contetn);

Console.ReadLine();