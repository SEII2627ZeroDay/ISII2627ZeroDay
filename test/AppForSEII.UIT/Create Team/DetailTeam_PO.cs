using AppForSEII.UIT.Shared;
using OpenQA.Selenium;

namespace AppForSEII.UIT.Create_Team
{
    public class DetailTeam_PO : PageObject
    {
        private readonly By _teamTitle = By.CssSelector(".team-title-heading");
        private readonly By _sportBadge = By.CssSelector(".badge-sport");

        public DetailTeam_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public bool CheckTeamDetail(string expectedTeamName, string expectedSport)
        {
            WaitForBeingVisible(_teamTitle);
            string actualTitle = _driver.FindElement(_teamTitle).Text;
            string actualSport = _driver.FindElement(_sportBadge).Text;
            return actualTitle.Contains(expectedTeamName, StringComparison.OrdinalIgnoreCase)
                && actualSport.Contains(expectedSport, StringComparison.OrdinalIgnoreCase);
        }
    }
}
