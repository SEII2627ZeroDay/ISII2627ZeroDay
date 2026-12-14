using AppForSEII.UIT.Shared;
using OpenQA.Selenium;

namespace AppForSEII.UIT.Create_Game
{
    public class DetailGame_PO : PageObject
    {
        private readonly By _gameName = By.Id("GameName");
        private readonly By _gameSport = By.Id("GameSport");
        private readonly By _gamePlace = By.Id("GamePlace");
        private readonly By _gameResponsible = By.Id("GameResponsible");
        private readonly By _gameDescription = By.Id("GameDescription");
        private readonly By _invitedTable = By.Id("TableOfInvitedTeams");

        public DetailGame_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public bool CheckGameDetail(string expectedName, string expectedSport, string expectedPlace, string expectedResponsible, string? expectedDescription = null)
        {
            WaitForBeingVisible(_gameName);

            bool matches = _driver.FindElement(_gameName).Text.Contains(expectedName, StringComparison.OrdinalIgnoreCase)
                        && _driver.FindElement(_gameSport).Text.Contains(expectedSport, StringComparison.OrdinalIgnoreCase)
                        && _driver.FindElement(_gamePlace).Text.Contains(expectedPlace, StringComparison.OrdinalIgnoreCase)
                        && _driver.FindElement(_gameResponsible).Text.Contains(expectedResponsible, StringComparison.OrdinalIgnoreCase);

            if (!string.IsNullOrEmpty(expectedDescription))
            {
                matches &= _driver.FindElement(_gameDescription).Text.Contains(expectedDescription, StringComparison.OrdinalIgnoreCase);
            }

            return matches;
        }

        public bool CheckInvitedTeamInTable(string teamName, string expectedCaptain, string expectedStatus, string expectedMessage)
        {
            WaitForBeingVisible(_invitedTable);
            By rowBy = By.Id($"InvitedTeam_{teamName}");
            WaitForBeingVisible(rowBy);
            string rowText = _driver.FindElement(rowBy).Text;

            return rowText.Contains(teamName, StringComparison.OrdinalIgnoreCase)
                && rowText.Contains(expectedCaptain, StringComparison.OrdinalIgnoreCase)
                && rowText.Contains(expectedStatus, StringComparison.OrdinalIgnoreCase)
                && rowText.Contains(expectedMessage, StringComparison.OrdinalIgnoreCase);
        }
    }
}