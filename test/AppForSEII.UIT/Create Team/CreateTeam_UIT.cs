using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.Create_Team
{
    public class CreateTeam_UIT : UC_UIT
    {
        private readonly SelectUsersForTeam_PO _selectUsersPO;
        private readonly CreateTeam_PO _createTeamPO;
        private readonly DetailTeam_PO _detailTeamPO;

        public CreateTeam_UIT(ITestOutputHelper output) : base(output)
        {
            _selectUsersPO = new SelectUsersForTeam_PO(_driver, _output);
            _createTeamPO = new CreateTeam_PO(_driver, _output);
            _detailTeamPO = new DetailTeam_PO(_driver, _output);
        }

        private void Precondition_LoginAndNavigate()
        {
            Initial_step_opening_the_web_page();
            Perform_login("peter.parker@uclm.es", "Password123!");
            _driver.Navigate().GoToUrl(_URI + "teams/selectusersforteam");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_1_BF_CreateTeam_Padel_Success()
        {
            // Arrange
            Precondition_LoginAndNavigate();
            string teamName = "Wolf" + DateTime.Now.Ticks.ToString()[^4..];

            // Act
            _selectUsersPO.AddUserToSquad("5");
            _selectUsersPO.ProceedToCreateTeam();

            _createTeamPO.FillTeamForm(teamName, 5, 18, 45, "Tennis", "Friendly match");
            _createTeamPO.FillInvitationMessage("5", "Join us!");
            _createTeamPO.SubmitTeam();

            // Assert
            Assert.Equal(true, _detailTeamPO.CheckTeamDetail(teamName, "Tennis"));
        }

        [Theory]
        [InlineData("Tennis", null, "Sofía")]
        [InlineData("Football", "5", "Lucas")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_2_AF2_FilterPlayers_BySportAndSkill(string? sport, string? skill, string expectedPlayer)
        {
            // Arrange
            Precondition_LoginAndNavigate();

            // Act
            _selectUsersPO.SearchUsers(sport, skill);

            // Assert
            Assert.Equal(true, _selectUsersPO.CheckListOfUsers(expectedPlayer));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_3_AF3_InvalidTeamName_ShowsError()
        {
            // Arrange
            Precondition_LoginAndNavigate();

            // Act
            _selectUsersPO.AddUserToSquad("5");
            _selectUsersPO.ProceedToCreateTeam();

            _createTeamPO.FillTeamForm("Red", 5, 18, 45, "Tennis", "Short name test");
            _createTeamPO.FillInvitationMessage("5", "Join us!");
            _createTeamPO.SubmitTeam();

            // Assert
            string error = _createTeamPO.GetErrorMessage();
            Assert.Equal(false, string.IsNullOrWhiteSpace(error));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_4_AF4_TooFewPlayers_ShowsError()
        {
            // Arrange
            Precondition_LoginAndNavigate();

            // Act
            _selectUsersPO.AddUserToSquad("5");
            _selectUsersPO.ProceedToCreateTeam();

            _createTeamPO.FillTeamForm("Hoops", 10, 15, 30, "Basketball", "Basketball squad");
            _createTeamPO.FillInvitationMessage("5", "Join us!");
            _createTeamPO.SubmitTeam();

            // Assert
            string error = _createTeamPO.GetErrorMessage();
            Assert.Equal(false, string.IsNullOrWhiteSpace(error));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_5_AF5_DuplicateTeamName_ShowsError()
        {
            // Arrange
            Precondition_LoginAndNavigate();
            string teamName = "Tigr" + DateTime.Now.Ticks.ToString()[^4..];

            _selectUsersPO.AddUserToSquad("5");
            _selectUsersPO.ProceedToCreateTeam();
            _createTeamPO.FillTeamForm(teamName, 5, 18, 45, "Tennis", "First team");
            _createTeamPO.FillInvitationMessage("5", "Join us!");
            _createTeamPO.SubmitTeam();
            Assert.Equal(true, _detailTeamPO.CheckTeamDetail(teamName, "Tennis"));

            // Act: try creating another team with the same name
            _driver.Navigate().GoToUrl(_URI + "teams/selectusersforteam");
            _selectUsersPO.AddUserToSquad("5");
            _selectUsersPO.ProceedToCreateTeam();
            _createTeamPO.FillTeamForm(teamName, 5, 18, 45, "Tennis", "Duplicate team");
            _createTeamPO.FillInvitationMessage("5", "Join us!");
            _createTeamPO.SubmitTeam();

            // Assert
            string error = _createTeamPO.GetErrorMessage();
            Assert.Equal(false, string.IsNullOrWhiteSpace(error));
        }
    }
}
