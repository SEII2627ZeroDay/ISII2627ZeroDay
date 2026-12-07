using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.Create_Team
{
    public class SelectUsersForTeam_PO : PageObject
    {
        private readonly By _sportFilter = By.Id("selectSport");
        private readonly By _skillFilter = By.Id("selectSkill");
        private readonly By _searchButton = By.Id("searchUsers");
        private readonly By _usersContainer = By.Id("TableOfUsers");
        private readonly By _selectedCount = By.Id("SelectedCount");
        private readonly By _noUsersWarning = By.Id("NoUsersWarning");
        private readonly By _errorAlert = By.Id("MessageError");
        private readonly By _proceedButton = By.Id("ConfirmTeammates");

        public SelectUsersForTeam_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void SearchUsers(string? sport, string? skill)
        {
            for (int i = 0; i < 3; i++)
            {
                try
                {
                    WaitForBeingVisible(_sportFilter);
                    WaitForBeingVisible(By.CssSelector("[id^='userToInvite_']"));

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
                    return;
                }
                catch (StaleElementReferenceException)
                {
                    Thread.Sleep(400);
                }
            }
        }

        public bool CheckListOfUsers(string expectedText)
        {
            for (int i = 0; i < 3; i++)
            {
                try
                {
                    WaitForBeingVisible(_usersContainer);
                    return _driver.FindElement(_usersContainer).Text.Contains(expectedText, StringComparison.OrdinalIgnoreCase);
                }
                catch (Exception ex) when (ex is StaleElementReferenceException || ex is NoSuchElementException)
                {
                    Thread.Sleep(400);
                }
            }
            return false;
        }

        public bool IsNoUsersWarningVisible()
        {
            WaitForBeingVisible(_noUsersWarning);
            return _driver.FindElement(_noUsersWarning).Displayed;
        }

        public void AddUserToSquad(string userId)
        {
            By btn = By.Id($"userToInvite_{userId}");
            for (int i = 0; i < 3; i++)
            {
                try
                {
                    WaitForBeingVisible(btn);
                    var el = _driver.FindElement(btn);
                    ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'}); arguments[0].click();", el);
                    return;
                }
                catch (StaleElementReferenceException)
                {
                    Thread.Sleep(400);
                }
            }
        }

        public int GetSelectedCount()
        {
            WaitForBeingVisible(_selectedCount);
            return int.TryParse(_driver.FindElement(_selectedCount).Text, out int count) ? count : 0;
        }

        public void ProceedToCreateTeam()
        {
            WaitForBeingVisible(By.Id("SelectedPlayersCart"));
            WaitForBeingClickable(_proceedButton);
            var el = _driver.FindElement(_proceedButton);
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", el);
            Thread.Sleep(200);
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", el);
        }

        public string GetErrorMessage()
        {
            WaitForBeingVisible(_errorAlert);
            return _driver.FindElement(_errorAlert).Text;
        }
    }
}
