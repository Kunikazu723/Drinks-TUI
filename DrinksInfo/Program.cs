using DrinksInfo.Services;
using DrinksInfo.UI;

using HttpClient client = new();
//client.BaseAddress =
var drinksService = new DrinksService(client);
var userInterface = new UserInterface(drinksService);
await userInterface.Run();
