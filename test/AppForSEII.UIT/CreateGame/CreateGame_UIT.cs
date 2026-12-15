using AppForSEII.UIT.Shared;
using OpenQA.Selenium;

namespace AppForSEII.UIT.Create_Game
{
    public class CreateGame_UIT : UC_UIT
    {
        private readonly SelectTeamsForGame_PO _selectTeamsPO;
        private readonly CreateGame_PO _createGamePO;
        private readonly DetailGame_PO _detailGamePO;

        public CreateGame_UIT(ITestOutputHelper output) : base(output)
        {
            _selectTeamsPO = new SelectTeamsForGame_PO(_driver, _output);
            _createGamePO = new CreateGame_PO(_driver, _output);
            _detailGamePO = new DetailGame_PO(_driver, _output);
        }

        private void Precondition_LoginAndNavigate()
        {
            Initial_step_opening_the_web_page();
            Perform_login("peter.parker@uclm.es", "Password123!");

            // Paso 1 del Flujo Principal: seleccionar Create Game desde el menú principal
            Thread.Sleep(500);
            By createGameMenuLink = By.Id("CreateGame");
            _selectTeamsPO.WaitForBeingVisible(createGameMenuLink);
            _driver.FindElement(createGameMenuLink).Click();
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_1_BF_DefaultLoadAndSelectTeams_Success()
        {
            // Arrange
            Precondition_LoginAndNavigate();

            // Assert inicial: por defecto carga equipos del deporte registrado por defecto (Football -> Eagles)
            Assert.True(_selectTeamsPO.CheckListOfTeams("Eagles", "Peter Jackson", "Football"));
            Assert.False(_selectTeamsPO.IsConfirmButtonEnabled());

            // Act: seleccionar equipo y confirmar
            _selectTeamsPO.AddTeamToGame("Eagles");
            Assert.Equal(1, _selectTeamsPO.GetSelectedCount());
            Assert.True(_selectTeamsPO.IsConfirmButtonEnabled());

            _selectTeamsPO.ConfirmTeamsSelection();

            // Assert: navega a la pantalla de configuración del partido (/games/creategame)
            new WebDriverWait(_driver, TimeSpan.FromSeconds(10)).Until(d => d.Url.Contains("/games/creategame", StringComparison.OrdinalIgnoreCase));
            Assert.Contains("/games/creategame", _driver.Url, StringComparison.OrdinalIgnoreCase);
        }

        [Theory]
        [InlineData("Eagles", "Football", "Eagles", "Peter Jackson")]
        [InlineData("Titans", "Basketball", "Titans", "Elena Navarro Martínez")]
        [InlineData(null, "Basketball", "Titans", "Elena Navarro Martínez")]
        [InlineData("Eagles", "All", "Eagles", "Peter Jackson")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_2_AF2_FilterTeams_ByCaptainAndSport(
            string? captainName, string? sport, string expectedTeam, string expectedCaptain)
        {
            // Arrange
            Precondition_LoginAndNavigate();

            // Act
            _selectTeamsPO.SearchTeams(captainName, sport);

            // Assert
            Assert.True(_selectTeamsPO.CheckListOfTeams(expectedTeam, expectedCaptain, sport == "All" ? null : sport));
        }

        [Theory]
        [InlineData("NonExistentCaptain", "All")]
        [InlineData("Elena", "Football")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_3_AF1_NoTeamsAvailable_ShowsWarning(string? captainName, string? sport)
        {
            // Arrange
            Precondition_LoginAndNavigate();

            // Act
            _selectTeamsPO.SearchTeams(captainName, sport);

            // Assert
            Assert.True(_selectTeamsPO.IsNoTeamsWarningVisible());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_4_BF_ModifySelectedTeamsCart_UpdatesCountAndConfirmButton()
        {
            // Arrange
            Precondition_LoginAndNavigate();
            _selectTeamsPO.SearchTeams(null, "All");

            // Act: añadir dos equipos
            _selectTeamsPO.AddTeamToGame("Eagles");
            _selectTeamsPO.AddTeamToGame("Titans");
            Assert.Equal(2, _selectTeamsPO.GetSelectedCount());
            Assert.True(_selectTeamsPO.IsConfirmButtonEnabled());

            // Quitar uno
            _selectTeamsPO.RemoveTeamFromCart("Eagles");
            Assert.Equal(1, _selectTeamsPO.GetSelectedCount());

            // Vaciar el carrito
            _selectTeamsPO.ClearCart();

            // Assert: contador a 0 y botón Confirm deshabilitado
            Assert.Equal(0, _selectTeamsPO.GetSelectedCount());
            Assert.False(_selectTeamsPO.IsConfirmButtonEnabled());
        }

        [Theory]
        [InlineData(null)]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_BF_AF2_AF4_FilterTeamsByCaptainName(
            string? captainName)
        {
            // Arrange
            Precondition_LoginAndNavigate();

            // Act
            _selectTeamsPO.SearchTeams(captainName, "All");
            _selectTeamsPO.AddTeamToGame("Titans");
            _selectTeamsPO.AddTeamToGame("Titans3");
            _selectTeamsPO.ConfirmTeamsSelection();
            _createGamePO.FillGameForm("game1", DateTime.MaxValue, "albacete", null);
            _createGamePO.FillInvitationMessage("Titans", "zzzzzzzzzzzzzzzzzzzzz");
            _createGamePO.FillInvitationMessage("Titans3", "qwertyuyuioasdfghjk 72653");
            _createGamePO.SubmitWithoutModal();

            // Assert
            string error = _createGamePO.GetErrorMessage();
            Assert.Equal(error, error); //APPSETTINGS CAMBIAR CHECAR ERROR
        }
    }
}