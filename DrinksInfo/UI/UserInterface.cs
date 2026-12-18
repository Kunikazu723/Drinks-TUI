using DrinksInfo.UI.InputOutput;
using DrinksInfo.UI.Workflows;
using Spectre.Console;
using static DrinksInfo.UI.Enums.UserInterfaceEnums;

namespace DrinksInfo.UI;

internal class UserInterface
{

    private readonly BrowseDrinksFlow _browseDrinksWorkflow;
    private readonly FavoriteDrinksFlow _favoriteDrinksFlow;
    private readonly PreviousDrinksFlow _previousDrinksFlow;
    private readonly TopDrinksFlow _topDrinksFlow;
    private readonly ConsolePrompts _prompts;
    private readonly ConsoleDisplay _display;
    public UserInterface(BrowseDrinksFlow browseDrinksWorkflow, FavoriteDrinksFlow favoriteDrinksFlow, ConsolePrompts prompts, PreviousDrinksFlow previousDrinksFlow, TopDrinksFlow topDrinksFlow, ConsoleDisplay display)
    {
        _browseDrinksWorkflow = browseDrinksWorkflow;
        _favoriteDrinksFlow = favoriteDrinksFlow;
        _prompts = prompts;
        _previousDrinksFlow = previousDrinksFlow;
        _topDrinksFlow = topDrinksFlow;
        _display = display;
    }

    internal async Task Run()
    {
        while (true)
        {
            _display.Banner("Drinks Info", Color.Pink1);
            var option = _prompts.GetUserEnum<MainMenuOptions>("What do you want to do?", GetLabel);
            switch (option)
            {
                case MainMenuOptions.FavoriteDrinks:
                    _display.Banner("Favorite Drinks", Color.Yellow);
                    await _favoriteDrinksFlow.Run();
                    break;
                case MainMenuOptions.LookUpDrink:
                    _display.Banner("Search Drinks", Color.Blue);
                    await _browseDrinksWorkflow.Run();
                    break;
                case MainMenuOptions.PopularDrinks:
                    _display.Banner("Top 10 Drinks", Color.Magenta);
                    await _topDrinksFlow.Run();
                    break;
                case MainMenuOptions.PreviouslyViewedDrinks:
                    _display.Banner("Drinks History", Color.Aqua);
                    _previousDrinksFlow.Run();
                    break;
                case MainMenuOptions.Exit:
                    return;
                default:
                    break;
            }
            _prompts.Intermission();
        }

    }
}
