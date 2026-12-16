using DrinksInfo.ServiceDtos;
using Spectre.Console;

namespace DrinksInfo.UI.InputOutput;

internal class ConsoleDisplay
{
    public readonly Style ErrorStyle = new Style(
    foreground: Color.Red,
    decoration: Decoration.Bold
    );
    public readonly Style SuccessStyle = new Style(
        foreground: Color.Green,
        decoration: Decoration.Bold
        );
    public readonly Style PromptStyle = new Style(
        foreground: Color.Yellow,
        decoration: Decoration.Bold
        );
    internal void DisplayDrinkDetails(DrinkDetailsDto drink)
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

    internal void Message(string message, Style style)
    {
        AnsiConsole.Write(new Text(message, style));
        Console.WriteLine();
    }
}
