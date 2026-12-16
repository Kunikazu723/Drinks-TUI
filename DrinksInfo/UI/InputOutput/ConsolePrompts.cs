using DrinksInfo.Daos.Models;
using DrinksInfo.Services.ApiDtos;
using Spectre.Console;
using System.Collections.ObjectModel;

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

    internal T? PromptForItem<T>(IEnumerable<T> choices, string promptTitle, Func<T, string> converter) where T : notnull
    {
        if (choices.Count() == 0)
        {
            return default;
        }
        return AnsiConsole.Prompt(
            new SelectionPrompt<T>()
                .Title(promptTitle)
                .PageSize(20)
                .EnableSearch()
                .SearchPlaceholderText("Type to seach")
                .AddChoices(choices)
                .UseConverter(converter));
    }
    internal string? PromptForItem(IEnumerable<string> choices, string promptTitle) 
    {
        return PromptForItem(choices, promptTitle, (name) => name);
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

    internal bool ConfirmationPrompt(string prompt, bool defaultValue = false)
    {
        return AnsiConsole.Confirm($"[{Styles.Prompt.ToMarkup()}]" + prompt + "[/]", defaultValue);
    }
    internal void Intermission()
    {
        AnsiConsole.Write(new Text("Press Any Key to Continue", Styles.Hint));
        Console.ReadKey();
    }
}
