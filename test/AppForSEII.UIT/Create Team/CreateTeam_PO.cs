using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.Create_Team
{
    public class CreateTeam_PO : PageObject
    {
        private readonly By _nameInput = By.Id("TeamName");
        private readonly By _maxMembersInput = By.Id("TeamMaxMembers");
        private readonly By _minAgeInput = By.Id("TeamMinAge");
        private readonly By _maxAgeInput = By.Id("TeamMaxAge");
        private readonly By _sportSelect = By.Id("TeamSport");
        private readonly By _descriptionInput = By.Id("TeamDescription");
        private readonly By _submitButton = By.Id("CreateTeamButton");
        private readonly By _errorAlert = By.Id("MessageError");

        public CreateTeam_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void FillTeamForm(string name, int maxMembers, int minAge, int maxAge, string sport, string? description = null)
        {
            WaitForBeingVisible(_nameInput);

            var nameEl = _driver.FindElement(_nameInput);
            nameEl.Clear();
            nameEl.SendKeys(name);

            var maxEl = _driver.FindElement(_maxMembersInput);
            maxEl.Clear();
            maxEl.SendKeys(maxMembers.ToString());

            var minAgeEl = _driver.FindElement(_minAgeInput);
            minAgeEl.Clear();
            minAgeEl.SendKeys(minAge.ToString());

            var maxAgeEl = _driver.FindElement(_maxAgeInput);
            maxAgeEl.Clear();
            maxAgeEl.SendKeys(maxAge.ToString());

            var sportEl = new SelectElement(_driver.FindElement(_sportSelect));
            sportEl.SelectByText(sport);

            if (description != null)
            {
                var descEl = _driver.FindElement(_descriptionInput);
                descEl.Clear();
                descEl.SendKeys(description);
            }
        }

        public void FillInvitationMessage(string userId, string message)
        {
            By msgBy = By.Id($"InvitationMessage_{userId}");
            WaitForBeingVisible(msgBy);
            var el = _driver.FindElement(msgBy);
            el.Clear();
            el.SendKeys(message);
            el.SendKeys(Keys.Tab);
        }

        public void SubmitTeam()
        {
            Thread.Sleep(200);
            WaitForBeingVisible(_submitButton);
            var btn = _driver.FindElement(_submitButton);
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'}); arguments[0].click();", btn);
        }

        public string GetErrorMessage()
        {
            WaitForBeingVisible(_errorAlert);
            return _driver.FindElement(_errorAlert).Text;
        }
    }
}
