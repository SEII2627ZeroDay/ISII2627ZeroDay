using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace AppForSEII.UIT.AddRefereeGroup
{
    // The data used by the tests are the ones created by SeedData.cs:
    // football (sport id 1) has the referees ref8 (Marta), ref9 (Jorge) and ref10 (Laura),
    // basketball (sport id 2) has the referees ref11 and ref12 and tennis (sport id 3) has no referees.
    public class UCAddRefereeGroup_UIT : UC_UIT
    {
        private SelectRefereesForRefereeGroup_PO selectReferees_PO;

        private const string sportFootball = "1";
        private const string sportTennis = "3";
        private const string sportNotExisting = "99";

        private const string refereeId1 = "ref8";
        private const string refereeName1 = "Marta";
        private const string refereeSurname1 = "Ruiz";
        private const string refereeYears1 = "8";
        private const string refereeRating1 = "5";

        private const string refereeId2 = "ref9";
        private const string refereeName2 = "Jorge";
        private const string refereeSurname2 = "Mora";
        private const string refereeYears2 = "4";
        private const string refereeRating2 = "4";

        private const string refereeId3 = "ref10";
        private const string refereeName3 = "Laura";
        private const string refereeSurname3 = "Gil";
        private const string refereeYears3 = "2";
        private const string refereeRating3 = "3";

        private const string errorNoReferees = "There are no referees available for this sport";

        public UCAddRefereeGroup_UIT(ITestOutputHelper output) : base(output)
        {
            selectReferees_PO = new SelectRefereesForRefereeGroup_PO(_driver, _output);
        }

        private void Precondition_perform_login()
        {
            Perform_login("peter.parker@uclm.es", "Password123!");
            // we wait until the login has finished: the user is redirected out of the login page
            new WebDriverWait(_driver, TimeSpan.FromSeconds(30)).Until(d => !d.Url.Contains("Account/Login"));
        }

        // If a step fails, it shows in the test output where the browser was and what the page said
        private void RunStep(string stepName, Action step)
        {
            try
            {
                step();
            }
            catch (Exception)
            {
                _output.WriteLine($"STEP FAILED: {stepName}");
                try
                {
                    _output.WriteLine($"URL: {_driver.Url}");
                    string text = _driver.FindElement(By.TagName("body")).Text;
                    _output.WriteLine(text.Length > 800 ? text.Substring(0, 800) : text);
                }
                catch (Exception)
                {
                    _output.WriteLine("The page could not be read.");
                }
                throw;
            }
        }

        // step 1 of the basic flow: the user selects "Add Referees" from the main menu
        private void InitialStepsForAddReferees()
        {
            RunStep("login", Precondition_perform_login);

            RunStep("click on the menu option Add Referees", () =>
            {
                // we wait for the option of the menu to be visible
                selectReferees_PO.WaitForVisibleElement(By.Id("AddReferees"));
                // we click on the menu (it is retried if the page is still being refreshed)
                selectReferees_PO.ClickElement(By.Id("AddReferees"));
            });

            RunStep("show the select referees page", () =>
            {
                // we wait for the select page to be shown and ready to receive actions
                selectReferees_PO.WaitForVisibleElement(By.Id("inputSportId"));
                selectReferees_PO.WaitForPageToBeInteractive();
            });
        }

        // The referees are shown sorted by name: Jorge, Laura, Marta
        private static string[] Referee1 => new string[] { refereeName1, refereeSurname1, refereeYears1, refereeRating1 };
        private static string[] Referee2 => new string[] { refereeName2, refereeSurname2, refereeYears2, refereeRating2 };
        private static string[] Referee3 => new string[] { refereeName3, refereeSurname3, refereeYears3, refereeRating3 };

        // Basic flow: the available referees of the sport are shown and the user selects the preferred ones
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_AF0_basicflow_selectingreferees()
        {
            //Arrange
            InitialStepsForAddReferees();
            var expectedReferees = new List<string[]> { Referee2, Referee3, Referee1 };

            //Act
            selectReferees_PO.SearchReferees(sportFootball, "");
            selectReferees_PO.SelectReferee(refereeId1);
            selectReferees_PO.SelectReferee(refereeId2);

            //Assert
            Assert.True(selectReferees_PO.CheckListOfReferees(expectedReferees));
            Assert.True(selectReferees_PO.CheckRefereeIsSelected(refereeId1));
            Assert.True(selectReferees_PO.CheckRefereeIsSelected(refereeId2));
            Assert.True(selectReferees_PO.CheckSelectedCount("2"));
            Assert.True(selectReferees_PO.CheckNextButtonEnabled(true));
        }

        // Alternative flow 3: the user filters the referees by years refereeing (higher or equal)
        public static IEnumerable<object[]> TestCasesFor_UC_AF3_filteringbyyears()
        {
            var allTests = new List<object[]>
            {
                // without filter, all the referees of the sport
                new object[] { sportFootball, "", new List<string[]> { Referee2, Referee3, Referee1 } },
                // boundary: Laura has exactly 2 years
                new object[] { sportFootball, "2", new List<string[]> { Referee2, Referee3, Referee1 } },
                new object[] { sportFootball, "4", new List<string[]> { Referee2, Referee1 } },
                // boundary: Marta has exactly 8 years
                new object[] { sportFootball, "8", new List<string[]> { Referee1 } },
            };

            return allTests;
        }

        [Theory]
        [MemberData(nameof(TestCasesFor_UC_AF3_filteringbyyears))]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_AF3_filteringbyyears(string sportId, string minYears, List<string[]> expectedReferees)
        {
            //Arrange
            InitialStepsForAddReferees();

            //Act
            selectReferees_PO.SearchReferees(sportId, minYears);

            //Assert
            Assert.True(selectReferees_PO.CheckListOfReferees(expectedReferees));
        }

        // Alternative flow 2: there are no referees available (and other errors of the search)
        public static IEnumerable<object[]> TestCasesFor_UC_AF2_errorinsearch()
        {
            var allTests = new List<object[]>
            {
                // tennis has no referees
                new object[] { sportTennis, "", errorNoReferees },
                // no football referee has 9 or more years
                new object[] { sportFootball, "9", errorNoReferees },
                new object[] { sportNotExisting, "", "The sport does not exist" },
                // the sport is not filled in
                new object[] { "", "", "Enter the id of the sport of the game." },
                new object[] { sportFootball, "0", "Years refereeing must be higher than 0." },
            };

            return allTests;
        }

        [Theory]
        [MemberData(nameof(TestCasesFor_UC_AF2_errorinsearch))]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_AF2_errorinsearch(string sportId, string minYears, string error)
        {
            //Arrange
            InitialStepsForAddReferees();

            //Act
            selectReferees_PO.SearchReferees(sportId, minYears);

            //Assert
            // this message will be shown if assert fails
            Assert.True(selectReferees_PO.CheckMessageError(error), $"Error in the message box for test {sportId} - {minYears}");
        }

        // The user changes the selection: removes a referee and clears the rest
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_AF0_removingandclearingreferees()
        {
            //Arrange
            InitialStepsForAddReferees();
            selectReferees_PO.SearchReferees(sportFootball, "");
            selectReferees_PO.SelectReferee(refereeId1);
            selectReferees_PO.SelectReferee(refereeId2);

            //Act
            selectReferees_PO.RemoveSelectedReferee(refereeId1);

            //Assert
            Assert.True(selectReferees_PO.CheckSelectedCount("1"));

            //Act
            selectReferees_PO.ClearSelection();

            //Assert
            Assert.True(selectReferees_PO.CheckSelectedCount("0"));
            Assert.True(selectReferees_PO.CheckNextButtonEnabled(false));
        }
    }
}