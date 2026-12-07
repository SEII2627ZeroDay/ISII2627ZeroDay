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
            try
            {
                WaitForBeingVisible(_teamTitle);
            }
            catch (WebDriverTimeoutException ex)
            {
                string err = "";
                try { err = _driver.FindElement(By.Id("MessageError")).Text; } catch { }
                throw new WebDriverTimeoutException($"Timed out waiting for DetailTeam. Current URL: {_driver.Url}. MessageError: '{err}'", ex);
            }
            string actualTitle = _driver.FindElement(_teamTitle).Text;
            string actualSport = _driver.FindElement(_sportBadge).Text;
            return actualTitle.Contains(expectedTeamName, StringComparison.OrdinalIgnoreCase)
                && actualSport.Contains(expectedSport, StringComparison.OrdinalIgnoreCase);
        }
    }
}
