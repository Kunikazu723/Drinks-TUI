using DrinksInfo;
using DrinksInfo.Daos;
using DrinksInfo.Services;
using DrinksInfo.UI;
using Microsoft.Data.Sqlite;

using HttpClient client = new();
var connectionStringBuilder = new SqliteConnectionStringBuilder()
{
    DataSource = Path.Combine(AppContext.BaseDirectory, "app.db")
};

var dbInitializer = new DatabaseInitializer(connectionStringBuilder.ConnectionString);
dbInitializer.Run();

client.BaseAddress = new Uri("https://www.thecocktaildb.com/api/json/v1/1/");
var drinksService = new DrinksService(client);
var favoriteDrinksDao = new FavoriteDrinksDao(connectionStringBuilder.ConnectionString);
var userInterface = new UserInterface(drinksService, favoriteDrinksDao);
await userInterface.Run();
