using DrinksInfo.ApiDtos;
using DrinksInfo.Models;
using Spectre.Console;

namespace DrinksInfo.UI.InputOutput;

internal class ConsolePrompts
{
    internal readonly string ExitOption = "EXIT";
    internal string? PromptForCategory(List<string> availableCategories)
    {

        if (availableCategories.Count == 0)
        {
            return null;
        }
        List<string> choices = [.. availableCategories, ExitOption];
        return AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Select a category")
                .PageSize(20)
                .EnableSearch()
                .SearchPlaceholderText("Type to search categories")
                .AddChoices(availableCategories));
    }
    internal DrinkSummaryDto PromptForDrink(List<DrinkSummaryDto> drinkChoices)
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
    internal FavoriteDrinksModel PromptForFavoriteDrink(List<FavoriteDrinksModel> drinkChoices)
    {
        return AnsiConsole.Prompt(
            new SelectionPrompt<FavoriteDrinksModel>()
            .Title("Select Drink")
            .PageSize(20)
            .EnableSearch()
            .SearchPlaceholderText("Type to seach Drink")
            .AddChoices(drinkChoices)
            .UseConverter(drink => drink.Name));
    }

    internal bool ConfirmationPrompt(string prompt, Style promptStyle, bool defaultValue = false)
    {
        return AnsiConsole.Confirm($"[{promptStyle.ToMarkup()}]" + prompt + "[/]", defaultValue);
    }
    internal void Intermission()
    {
        AnsiConsole.Write(new Text("Press Any Key to Continue", new Style(foreground: Color.Grey)));
        Console.ReadKey();
    }
}
