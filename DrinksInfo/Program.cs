using DrinksInfo;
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
var userInterface = new UserInterface(drinksService);
await userInterface.Run();
