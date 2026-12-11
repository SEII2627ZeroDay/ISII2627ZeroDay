using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.AddRefereeGroup
{
    // PageObject of the razor page /referees/selectrefereesforrefereegroup
    // A PageObject finds the web elements of the page and holds the methods that operate on them.
    // It cannot have any assert: the asserts are written in the test cases.
    public class SelectRefereesForRefereeGroup_PO : PageObject
    {
        // locators of the web elements (the ids are defined in the razor page)
        private By inputSportId = By.Id("inputSportId");
        private By inputMinYears = By.Id("inputMinYears");
        private By buttonSearchReferees = By.Id("searchReferees");
        private By tableOfReferees = By.Id("TableOfReferees");
        private By messageError = By.Id("MessageError");
        private By selectedCount = By.Id("SelectedCount");
        private By buttonNext = By.Id("ConfirmReferees");
        private By buttonClearCart = By.Id("ClearCart");

        public SelectRefereesForRefereeGroup_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        // A Blazor page is first shown as plain html and, a moment later, it becomes interactive.
        // Whatever is typed or clicked before that moment can be lost, so we wait for the page to be ready.
        public void WaitForPageToBeInteractive()
        {
            new WebDriverWait(_driver, TimeSpan.FromSeconds(30)).Until(d =>
                ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState").ToString() == "complete");
            System.Threading.Thread.Sleep(1500);
        }

        // Like WaitForBeingVisible of PageObject, but it also tolerates the page being refreshed while it waits
        public void WaitForVisibleElement(By locator)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            wait.Until(d => d.FindElement(locator).Displayed);
        }

        // It clicks the element and, while the page is being refreshed, it tries again
        public void ClickElement(By locator)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException),
                typeof(ElementNotInteractableException), typeof(ElementClickInterceptedException), typeof(UnknownErrorException));
            wait.Until(d =>
            {
                d.FindElement(locator).Click();
                return true;
            });
        }

        // It writes in a text field and, while the page is being refreshed, it tries again
        private void WriteInto(By locator, string text)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException),
                typeof(ElementNotInteractableException), typeof(UnknownErrorException));
            wait.Until(d =>
            {
                var element = d.FindElement(locator);
                element.Clear();
                element.SendKeys(text);
                // the tab key leaves the field, so the page receives the value typed
                element.SendKeys(Keys.Tab);
                return true;
            });
        }

        // The user enters the sport of the game and, optionally, the minimum years refereeing
        // and then clicks on "Search available referees". An empty string means "do not fill that field".
        public void SearchReferees(string sportId, string minYears)
        {
            WaitForVisibleElement(inputSportId);

            if (sportId != "")
            {
                WriteInto(inputSportId, sportId);
            }

            if (minYears != "")
            {
                WriteInto(inputMinYears, minYears);
            }

            ClickElement(buttonSearchReferees);
        }

        // Each expected referee is: name, surname, years refereeing and rating
        public bool CheckListOfReferees(List<string[]> expectedReferees)
        {
            WaitForVisibleElement(tableOfReferees);
            var rows = _driver.FindElement(tableOfReferees).FindElements(By.CssSelector("tbody tr"));
            if (rows.Count != expectedReferees.Count) return false;
            for (int i = 0; i < expectedReferees.Count; i++)
            {
                string rowText = rows[i].Text;
                foreach (var cell in expectedReferees[i])
                {
                    if (!rowText.Contains(cell, StringComparison.OrdinalIgnoreCase))
                        return false;
                }
            }
            return true;
        }

        public bool CheckMessageError(string error)
        {
            WaitForVisibleElement(messageError);
            return _driver.FindElement(messageError).Text.Contains(error);
        }

        // The id of the button is created dynamically with the id of the referee: refereeToSelect_<id>
        public void SelectReferee(string refereeId)
        {
            By addButton = By.Id("refereeToSelect_" + refereeId);
            WaitForVisibleElement(addButton);
            ClickElement(addButton);
        }

        // After selecting a referee, its button is shown as "Selected" and it is disabled
        public bool CheckRefereeIsSelected(string refereeId)
        {
            By addButton = By.Id("refereeToSelect_" + refereeId);
            return WaitUntil(driver => !driver.FindElement(addButton).Enabled);
        }

        // The panel of selected referees shows one button per referee: RefereeSelected_<id>
        public void RemoveSelectedReferee(string refereeId)
        {
            By selectedReferee = By.Id("RefereeSelected_" + refereeId);
            WaitForVisibleElement(selectedReferee);
            ClickElement(selectedReferee);
        }

        public void ClearSelection()
        {
            WaitForVisibleElement(buttonClearCart);
            ClickElement(buttonClearCart);
        }

        public bool CheckSelectedCount(string expectedCount)
        {
            return WaitUntil(driver => driver.FindElement(selectedCount).Text == expectedCount);
        }

        public bool CheckNextButtonEnabled(bool expectedEnabled)
        {
            return WaitUntil(driver => driver.FindElement(buttonNext).Enabled == expectedEnabled);
        }

        // it waits until the condition is true (the page is updated asynchronously)
        private bool WaitUntil(Func<IWebDriver, bool> condition)
        {
            try
            {
                return new WebDriverWait(_driver, TimeSpan.FromSeconds(10)).Until(condition);
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }
    }
}