using DrinksInfo;
using DrinksInfo.Daos;
using DrinksInfo.Services;
using DrinksInfo.UI;
using DrinksInfo.UI.InputOutput;
using DrinksInfo.UI.Workflows;
using Microsoft.Data.Sqlite;

using HttpClient client = new();
client.BaseAddress = new Uri("https://www.thecocktaildb.com/api/json/v1/1/");
var connectionStringBuilder = new SqliteConnectionStringBuilder()
{
    DataSource = Path.Combine(AppContext.BaseDirectory, "app.db")
};

var dbInitializer = new DatabaseInitializer(connectionStringBuilder.ConnectionString);
dbInitializer.Run();

var drinksService = new DrinksApiService(client);

var favoriteDrinksDao = new FavoriteDrinksDao(connectionStringBuilder.ConnectionString);
var favoriteDrinksService = new FavoriteDrinksService(favoriteDrinksDao);

var consolePrompts = new ConsolePrompts();
var consoleDisplay = new ConsoleDisplay();

var browseDrinksFlow = new BrowseDrinksFlow(drinksService, consolePrompts, consoleDisplay, favoriteDrinksService);
var favoriteDrinksFlow = new FavoriteDrinksFlow(consoleDisplay, consolePrompts, favoriteDrinksDao, drinksService);

var userInterface = new UserInterface(browseDrinksFlow, favoriteDrinksFlow, consolePrompts);
await userInterface.Run();
