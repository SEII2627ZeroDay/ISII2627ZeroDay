using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.Create_Team
{
    public class SelectUsersForTeam_PO : PageObject
    {
        private readonly By _sportFilter = By.Id("inputSport");
        private readonly By _skillFilter = By.Id("inputSkill");
        private readonly By _searchButton = By.Id("searchUsers");
        private readonly By _usersContainer = By.Id("TableOfUsers");
        private readonly By _selectedCount = By.Id("SelectedCount");
        private readonly By _noUsersWarning = By.Id("NoUsersWarning");
        private readonly By _errorAlert = By.Id("MessageError");
        private readonly By _proceedButton = By.CssSelector("#SelectedPlayersCart .btn-tactical-primary");

        public SelectUsersForTeam_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void SearchUsers(string? sport, string? skill)
        {
            WaitForBeingVisible(_sportFilter);

            if (!string.IsNullOrEmpty(sport))
            {
                var selectSport = new SelectElement(_driver.FindElement(_sportFilter));
                selectSport.SelectByText(sport);
            }

            if (!string.IsNullOrEmpty(skill))
            {
                var selectSkill = new SelectElement(_driver.FindElement(_skillFilter));
                selectSkill.SelectByValue(skill);
            }

            _driver.FindElement(_searchButton).Click();
        }

        public bool CheckListOfUsers(string expectedText)
        {
            WaitForBeingVisible(_usersContainer);
            return _driver.FindElement(_usersContainer).Text.Contains(expectedText, StringComparison.OrdinalIgnoreCase);
        }

        public bool IsNoUsersWarningVisible()
        {
            WaitForBeingVisible(_noUsersWarning);
            return _driver.FindElement(_noUsersWarning).Displayed;
        }

        public void AddUserToSquad(string userId)
        {
            By btn = By.Id($"userToInvite_{userId}");
            WaitForBeingClickable(btn);
            _driver.FindElement(btn).Click();
        }

        public int GetSelectedCount()
        {
            WaitForBeingVisible(_selectedCount);
            return int.TryParse(_driver.FindElement(_selectedCount).Text, out int count) ? count : 0;
        }

        public void ProceedToCreateTeam()
        {
            WaitForBeingClickable(_proceedButton);
            _driver.FindElement(_proceedButton).Click();
        }

        public string GetErrorMessage()
        {
            WaitForBeingVisible(_errorAlert);
            return _driver.FindElement(_errorAlert).Text;
        }
    }
}
