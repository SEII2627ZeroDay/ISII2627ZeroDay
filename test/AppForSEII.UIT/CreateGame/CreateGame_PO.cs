using AppForSEII.UIT.Shared;
using OpenQA.Selenium;

namespace AppForSEII.UIT.Create_Game
{
    public class CreateGame_PO : PageObject
    {
        private readonly By _nameInput = By.Id("Name");
        private readonly By _gameDateInput = By.Id("GameDate");
        private readonly By _placeInput = By.Id("Place");
        private readonly By _descriptionInput = By.Id("Description");
        private readonly By _submitButton = By.Id("SubmitGame");
        private readonly By _confirmModalButton = By.Id("ConfirmCreateModal");
        private readonly By _modifyTeamsButton = By.Id("ModifyTeams");
        private readonly By _errorAlert = By.Id("MessageError");

        public CreateGame_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void FillGameForm(string name, DateTime date, string place, string? description = null)
        {
            WaitForBeingVisible(_nameInput);

            var nameEl = _driver.FindElement(_nameInput);
            nameEl.Clear();
            if (!string.IsNullOrEmpty(name))
                nameEl.SendKeys(name);

            // Para input type="datetime-local" en Selenium con JS es 100% fiable
            var dateEl = _driver.FindElement(_gameDateInput);
            string formattedDate = date.ToString("yyyy-MM-ddTHH:mm");
            ((IJavaScriptExecutor)_driver).ExecuteScript(
                "arguments[0].value = arguments[1]; arguments[0].dispatchEvent(new Event('change'));",
                dateEl, formattedDate);

            var placeEl = _driver.FindElement(_placeInput);
            placeEl.Clear();
            if (!string.IsNullOrEmpty(place))
                placeEl.SendKeys(place);

            var descEl = _driver.FindElement(_descriptionInput);
            descEl.Clear();
            if (!string.IsNullOrEmpty(description))
                descEl.SendKeys(description);
        }

        public void FillInvitationMessage(string teamName, string message)
        {
            By msgInput = By.Id($"Message_{teamName}");
            WaitForBeingVisible(msgInput);
            var el = _driver.FindElement(msgInput);
            el.Clear();
            if (!string.IsNullOrEmpty(message))
                el.SendKeys(message);
        }

        public void SubmitAndConfirmGame()
        {
            WaitForBeingClickable(_submitButton);
            var submitEl = _driver.FindElement(_submitButton);
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'}); arguments[0].click();", submitEl);

            WaitForBeingClickable(_confirmModalButton);
            var confirmEl = _driver.FindElement(_confirmModalButton);
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", confirmEl);
        }

        public void SubmitWithoutModal()
        {
            WaitForBeingClickable(_submitButton);
            var submitEl = _driver.FindElement(_submitButton);
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'}); arguments[0].click();", submitEl);
        }

        public void GoBackToSelectTeams()
        {
            WaitForBeingClickable(_modifyTeamsButton);
            var el = _driver.FindElement(_modifyTeamsButton);
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'}); arguments[0].click();", el);
        }

        public string GetErrorMessage()
        {
            WaitForBeingVisible(_errorAlert);
            return _driver.FindElement(_errorAlert).Text;
        }
    }
}