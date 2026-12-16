using DrinksInfo.Daos.Models;
using DrinksInfo.Services.ApiDtos;
using Spectre.Console;
using System.Collections.ObjectModel;

namespace DrinksInfo.UI.InputOutput;

internal class ConsolePrompts
{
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
