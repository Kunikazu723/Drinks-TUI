using DrinksInfo.ApiDtos;
using DrinksInfo.Daos;
using DrinksInfo.Models;
using DrinksInfo.ServiceDtos;
using DrinksInfo.Services;
using DrinksInfo.UI.Enums;
using Microsoft.Data.Sqlite;
using Spectre.Console;
using static DrinksInfo.UI.Enums.UserInterfaceEnums;

namespace DrinksInfo.UI;

internal class UserInterface
{
    private readonly Style ErrorStyle = new Style(
        foreground: Color.Red,
        decoration: Decoration.Bold
        );
    private readonly Style SuccessStyle = new Style(
        foreground: Color.Green,
        decoration: Decoration.Bold
        );
    private readonly Style PromptStyle = new Style(
        foreground: Color.Yellow,
        decoration: Decoration.Bold
        );
    private readonly DrinksService _service;
    private readonly FavoriteDrinksDao _favoriteDrinksDao;
    public UserInterface(DrinksService service, FavoriteDrinksDao favoriteDrinksDao)
    {
        _service = service;
        _favoriteDrinksDao = favoriteDrinksDao;
    }

    private MainMenuOptions GetUserOption()
    {
        return AnsiConsole.Prompt(
            new SelectionPrompt<MainMenuOptions>()
            .Title("What do you want to do?")
            .AddChoices(Enum.GetValues<MainMenuOptions>())
            .UseConverter(UserInterfaceEnums.GetLabel));
    }

    internal async Task Run()
    {
        while (true)
        {
            Console.Clear();
            var option = GetUserOption();
            switch (option)
            {
                case MainMenuOptions.FavoriteDrinks:
                    await FavoriteDrinksAsync();
                    break;
                case MainMenuOptions.LookUpDrink:
                    await GetDrinkInfo();
                    break;
                case MainMenuOptions.PopularDrinks:
                    break;
                case MainMenuOptions.PreviouslyViewedDrinks:
                    break;
                case MainMenuOptions.Exit:
                    return;
                default:
                    break;
            }
        }

    }

    private async Task FavoriteDrinksAsync()
    {
        List<FavoriteDrinksModel> favoriteDrinks = _favoriteDrinksDao.GetAllItems();
        if (favoriteDrinks.Count == 0)
        {
            DisplayMessage("Favorite drinks list is empty", ErrorStyle);
            Intermission();
            return;
        }

        FavoriteDrinksModel choice = AnsiConsole.Prompt(
            new SelectionPrompt<FavoriteDrinksModel>()
            .Title("Select Drink")
            .PageSize(20)
            .AddChoices(favoriteDrinks)
            .UseConverter(drink => drink.Name));

        var drinkDetails = await _service.GetDrinkDetailsByIdAsync(choice.ApiId);
        if (drinkDetails is null)
        {
            DisplayMessage($"Sorry, details about drink {choice.Name} could not be found", ErrorStyle);
            return;
        }
        DisplayDrinkDetails(drinkDetails);
        Intermission();
    }

    private async Task GetDrinkInfo()
    {
        var exitOption = "EXIT";
        while (true)
        {
            Console.Clear();
            var categoryChoice = await PromptForCategory(exitOption);
            if (categoryChoice is null)
            {
                continue;
            }
            if (categoryChoice == exitOption)
                return;

            AnsiConsole.MarkupLine($"[yellow]Drinks of the category {categoryChoice}[/]");
            var drinksSummaries = await _service.GetDrinksSummariesByCategoryAsync(categoryChoice);
            if (drinksSummaries.Count == 0)
            {
                DisplayMessage("Drinks names are not available", ErrorStyle);
                return;
            }

            DrinkSummaryDto chosenDrink = PromptForDrink(drinksSummaries);

            DrinkDetailsDto? drinkDetails = await _service.GetDrinkDetailsByIdAsync(chosenDrink.Id);
            if (drinkDetails is null)
            {
                DisplayMessage($"Drink details for {chosenDrink.Name} is not available", ErrorStyle);
                return;
            }

            DisplayDrinkDetails(drinkDetails);
            var addToFavorites = AnsiConsole.Confirm($"[{PromptStyle.ToMarkup()}]Add Drink to favorites?[/]", false);
            if (addToFavorites)
            {
                AddDrinkToFavorites(chosenDrink);
            }

            Intermission();
        }
    }

    private void AddDrinkToFavorites(DrinkSummaryDto drink)
    {
        var drinkModel = new FavoriteDrinksModel()
        {
            ApiId = drink.Id,
            Name = drink.Name,
            CreatedAt = DateTime.Now,
        };

        try
        {
            var affectedRows = _favoriteDrinksDao.InsertItem(drinkModel);
            if (affectedRows == 0)
            {
                DisplayMessage("Something went wrong. Drink was not added to favorites", ErrorStyle);
            }
            else
            {
                DisplayMessage($"Drink {drink.Name} successfully added to Favorites list!", SuccessStyle);
            }

        }
        catch (SqliteException ex)
        {
            var message = "";
            if (ex.SqliteErrorCode == 19)
            {
                message = "Drink is already in Favorites list";
            }
            else
            {
                message = "Database Error";
            }
            DisplayMessage(message, ErrorStyle);
        }
    }

    private void DisplayDrinkDetails(DrinkDetailsDto drink)
    {
        AnsiConsole.MarkupLine($"[bold blue]Drink:[/] {drink.Name}");
        AnsiConsole.MarkupLine($"[bold blue]Category:[/] {drink.Category}");
        AnsiConsole.MarkupLine($"[bold blue]IBA:[/] {drink.IBA}");
        AnsiConsole.MarkupLine($"[bold blue]Alcohol Category:[/] {drink.Alcohol}");
        AnsiConsole.MarkupLine($"[bold blue]Ingredients:[/] ");
        foreach ((string Ingredient, string Measure) in drink.Ingredients)
        {
            AnsiConsole.MarkupLine($"\t{Ingredient}: {Measure}");
        }
        AnsiConsole.MarkupLine($"[bold blue]Instructions:[/] \n\t{drink.Instructions}");
    }

    private DrinkSummaryDto PromptForDrink(List<DrinkSummaryDto> drinkChoices)
    {
        return AnsiConsole.Prompt(
            new SelectionPrompt<DrinkSummaryDto>()
            .Title("Select Drink")
            .PageSize(20)
            .EnableSearch()
            .SearchPlaceholderText("Type to seach Drink")
            .AddChoices(drinkChoices)
            .UseConverter(drink => drink.Name));
    }

    private async Task<string?> PromptForCategory(string exitOption)
    {

        List<string> availableCategories = await _service.GetCategoriesNamesAsync();
        if (availableCategories.Count == 0)
        {
            DisplayMessage("Categories not available", ErrorStyle);
            return null;
        }

        availableCategories.Add(exitOption);
        return AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Select a category")
                .PageSize(20)
                .EnableSearch()
                .SearchPlaceholderText("Type to search categories")
                .AddChoices(availableCategories));
    }

    private void DisplayMessage(string message, Style style)
    {
        AnsiConsole.Write(new Text(message, style));
        Console.WriteLine();
    }

    private void Intermission()
    {
        AnsiConsole.Write(new Text("Press Any Key to Continue", new Style(foreground: Color.Grey)));
        Console.ReadKey();
    }
}
