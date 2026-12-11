using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.Create_Game
{
    public class SelectTeamsForGame_PO : PageObject
    {
        private readonly By _captainInput = By.Id("inputCaptainName");
        private readonly By _sportFilter = By.Id("selectSport");
        private readonly By _searchButton = By.Id("searchTeams");
        private readonly By _teamsContainer = By.Id("TableOfTeams");
        private readonly By _selectedCount = By.Id("SelectedCount");
        private readonly By _noTeamsWarning = By.Id("NoTeamsWarning");
        private readonly By _errorAlert = By.Id("MessageError");
        private readonly By _confirmButton = By.Id("ConfirmTeams");
        private readonly By _clearCartButton = By.Id("ClearCart");

        public SelectTeamsForGame_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void SearchTeams(string? captainName, string? sport)
        {
            for (int i = 0; i < 3; i++)
            {
                try
                {
                    WaitForBeingVisible(_sportFilter);

                    var captainEl = _driver.FindElement(_captainInput);
                    captainEl.Clear();
                    if (!string.IsNullOrEmpty(captainName))
                    {
                        captainEl.SendKeys(captainName);
                    }

                    if (!string.IsNullOrEmpty(sport))
                    {
                        var selectSport = new SelectElement(_driver.FindElement(_sportFilter));
                        selectSport.SelectByValue(sport);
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

        public bool CheckListOfTeams(string expectedTeamName, string? expectedCaptain = null, string? expectedSport = null)
        {
            for (int i = 0; i < 3; i++)
            {
                try
                {
                    WaitForBeingVisible(_teamsContainer);
                    By cardBy = By.Id($"TeamData_{expectedTeamName}");
                    WaitForBeingVisible(cardBy);
                    string cardText = _driver.FindElement(cardBy).Text;

                    bool matches = cardText.Contains(expectedTeamName, StringComparison.OrdinalIgnoreCase);
                    if (!string.IsNullOrEmpty(expectedCaptain))
                    {
                        matches &= cardText.Contains(expectedCaptain, StringComparison.OrdinalIgnoreCase);
                    }
                    if (!string.IsNullOrEmpty(expectedSport))
                    {
                        matches &= cardText.Contains(expectedSport, StringComparison.OrdinalIgnoreCase);
                    }
                    return matches;
                }
                catch (Exception ex) when (ex is StaleElementReferenceException || ex is NoSuchElementException)
                {
                    Thread.Sleep(400);
                }
            }
            return false;
        }

        public bool IsNoTeamsWarningVisible()
        {
            WaitForBeingVisible(_noTeamsWarning);
            return _driver.FindElement(_noTeamsWarning).Displayed;
        }

        public void AddTeamToGame(string teamName)
        {
            By btn = By.Id($"teamToInvite_{teamName}");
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

        public void RemoveTeamFromCart(string teamName)
        {
            By tagBtn = By.Id($"TeamSelected_{teamName}");
            WaitForBeingVisible(tagBtn);
            var el = _driver.FindElement(tagBtn);
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'}); arguments[0].click();", el);
        }

        public void ClearCart()
        {
            WaitForBeingVisible(_clearCartButton);
            var el = _driver.FindElement(_clearCartButton);
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'}); arguments[0].click();", el);
        }

        public int GetSelectedCount()
        {
            WaitForBeingVisible(_selectedCount);
            return int.TryParse(_driver.FindElement(_selectedCount).Text, out int count) ? count : 0;
        }

        public bool IsConfirmButtonEnabled()
        {
            WaitForBeingVisible(_confirmButton);
            return _driver.FindElement(_confirmButton).Enabled;
        }

        public void ConfirmTeamsSelection()
        {
            WaitForBeingVisible(By.Id("SelectedTeamsCart"));
            WaitForBeingClickable(_confirmButton);
            var el = _driver.FindElement(_confirmButton);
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