using AppForSEII.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AppForSEII.API.Data;

public class SeedData
{
    public static void Initialize(ApplicationDbContext dbContext, IServiceProvider serviceProvider, ILogger logger)
    {
        List<string> rolesNames = new List<string> { "Administrator", "Employee", "Customer" };

        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        try
        {
            SeedRoles(roleManager, rolesNames);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred seeding the roles in the Database.");
        }

        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        try
        {
            SeedUsers(userManager, rolesNames);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred seeding the Users in the Database.");
        }

        try
        {
            SeedSports(dbContext);
            SeedReferees(dbContext);
            SeedInterests(dbContext);
            SeedTeams(dbContext);
            SeedGamesAndInvitations(dbContext);
            SeedRefereeGroupsAndAssignments(dbContext);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred seeding domain data in the Database.");
        }
    }

    public static void SeedRoles(RoleManager<IdentityRole> roleManager, List<string> roles)
    {
        foreach (string roleName in roles)
        {
            if (!roleManager.RoleExistsAsync(roleName).Result)
            {
                IdentityRole role = new IdentityRole
                {
                    Name = roleName,
                    NormalizedName = roleName.ToUpper()
                };
                roleManager.CreateAsync(role).Wait();
            }
        }
    }

    public static void SeedUsers(UserManager<ApplicationUser> userManager, List<string> roles)
    {
        if (userManager.FindByNameAsync("elena@uclm.es").Result == null)
        {
            ApplicationUser user = new ApplicationUser(
                "1",
                "Elena",
                "Navarro Martínez",
                "elena@uclm.es",
                new DateOnly(1985, 5, 20),
                41,
                Gender.Female)
            {
                EmailConfirmed = true
            };

            var result = userManager.CreateAsync(user, "Password1234%").Result;
            if (result.Succeeded)
            {
                userManager.AddToRoleAsync(user, roles[0]).Wait();
            }
        }

        if (userManager.FindByNameAsync("peter@uclm.es").Result == null)
        {
            ApplicationUser user = new ApplicationUser(
                "3",
                "Peter",
                "Jackson",
                "peter@uclm.es",
                new DateOnly(1998, 8, 15),
                28,
                Gender.Male)
            {
                EmailConfirmed = true
            };

            var result = userManager.CreateAsync(user, "OtherPass12$").Result;
            if (result.Succeeded)
            {
                userManager.AddToRoleAsync(user, roles[2]).Wait();
            }
        }

        if (userManager.FindByNameAsync("peter.parker@uclm.es").Result == null)
        {
            ApplicationUser user = new ApplicationUser(
                "99",
                "Peter",
                "Parker",
                "peter.parker@uclm.es",
                new DateOnly(1998, 8, 15),
                28,
                Gender.Male)
            {
                EmailConfirmed = true
            };

            var result = userManager.CreateAsync(user, "Password123!").Result;
            if (result.Succeeded)
            {
                userManager.AddToRoleAsync(user, roles[2]).Wait();
            }
        }

        if (userManager.FindByNameAsync("lucas@uclm.es").Result == null)
        {
            ApplicationUser user = new ApplicationUser(
                "4",
                "Lucas",
                "García López",
                "lucas@uclm.es",
                new DateOnly(2000, 3, 10),
                26,
                Gender.Male)
            {
                EmailConfirmed = true
            };

            var result = userManager.CreateAsync(user, "LucasPass12$").Result;
            if (result.Succeeded)
            {
                userManager.AddToRoleAsync(user, roles[2]).Wait();
            }
        }

        if (userManager.FindByNameAsync("sofia@uclm.es").Result == null)
        {
            ApplicationUser user = new ApplicationUser(
                "5",
                "Sofía",
                "Fernández Ruiz",
                "sofia@uclm.es",
                new DateOnly(2002, 11, 25),
                24,
                Gender.Female)
            {
                EmailConfirmed = true
            };

            var result = userManager.CreateAsync(user, "SofiaPass12$").Result;
            if (result.Succeeded)
            {
                userManager.AddToRoleAsync(user, roles[2]).Wait();
            }
        }

        if (userManager.FindByNameAsync("carlos@uclm.es").Result == null)
        {
            ApplicationUser user = new ApplicationUser(
                "6",
                "Carlos",
                "Gómez Soto",
                "carlos@uclm.es",
                new DateOnly(1992, 4, 12),
                34,
                Gender.Male)
            {
                EmailConfirmed = true
            };

            var result = userManager.CreateAsync(user, "RefereePass12$").Result;
            if (result.Succeeded)
            {
                userManager.AddToRoleAsync(user, roles[1]).Wait();
            }
        }

        if (userManager.FindByNameAsync("ana@uclm.es").Result == null)
        {
            ApplicationUser user = new ApplicationUser(
                "7",
                "Ana",
                "Torres Blanco",
                "ana@uclm.es",
                new DateOnly(1995, 9, 30),
                31,
                Gender.Female)
            {
                EmailConfirmed = true
            };

            var result = userManager.CreateAsync(user, "RefereePass12$").Result;
            if (result.Succeeded)
            {
                userManager.AddToRoleAsync(user, roles[1]).Wait();
            }
        }

        var additionalUsers = new List<(string Id, string Name, string Surname, string Email, DateOnly BirthDate, int Age, Gender Gender)>
        {
            ("10", "Mateo", "Ruiz Cano", "mateo@uclm.es", new DateOnly(2001, 2, 14), 25, Gender.Male),
            ("11", "David", "Sánchez Gil", "david@uclm.es", new DateOnly(1999, 6, 22), 27, Gender.Male),
            ("12", "Laura", "Morales Vega", "laura@uclm.es", new DateOnly(2003, 8, 19), 23, Gender.Female),
            ("13", "Javier", "Ortega Marín", "javier@uclm.es", new DateOnly(2000, 11, 5), 26, Gender.Male),
            ("14", "Sara", "Castillo Rey", "sara@uclm.es", new DateOnly(2002, 4, 17), 24, Gender.Female),
            ("15", "Hugo", "Navas Romero", "hugo@uclm.es", new DateOnly(1998, 1, 30), 28, Gender.Male),
            ("16", "Diego", "Herrera Lozano", "diego@uclm.es", new DateOnly(2001, 7, 8), 25, Gender.Male),
            ("17", "Carmen", "Pardo Serrano", "carmen@uclm.es", new DateOnly(2003, 3, 25), 23, Gender.Female),
            ("18", "Pablo", "Molina Cruz", "pablo@uclm.es", new DateOnly(1997, 10, 12), 29, Gender.Male),
            ("19", "Lucía", "Vidal Ramos", "lucia@uclm.es", new DateOnly(2002, 12, 1), 24, Gender.Female),
            ("20", "Marcos", "Ibáñez Nieto", "marcos@uclm.es", new DateOnly(2000, 5, 18), 26, Gender.Male),
            ("21", "Alba", "Prieto Garrido", "alba@uclm.es", new DateOnly(2004, 9, 9), 22, Gender.Female),
            ("22", "Raúl", "Campos Medina", "raul@uclm.es", new DateOnly(1999, 8, 14), 27, Gender.Male)
        };

        foreach (var (id, name, surname, email, birthDate, age, gender) in additionalUsers)
        {
            if (userManager.FindByNameAsync(email).Result == null)
            {
                ApplicationUser u = new ApplicationUser(id, name, surname, email, birthDate, age, gender)
                {
                    EmailConfirmed = true
                };
                var res = userManager.CreateAsync(u, "PlayerPass12$").Result;
                if (res.Succeeded)
                {
                    userManager.AddToRoleAsync(u, roles[2]).Wait();
                }
            }
        }
    }

    public static void SeedSports(ApplicationDbContext dbContext)
    {
        if (!dbContext.Sports.Any())
        {
            var sports = new List<Sport>
            {
                new Sport("Football", 11, 3, "11 vs 11 association football", "Rules for the game"),
                new Sport("Basketball", 5, 2, "5 vs 5 basketball on standard court", "Rules for the game"),
                new Sport("Tennis", 2, 1, "Singles or doubles tennis match", "Rules for the game"),
                new Sport("Padel", 4, 1, "Doubles padel tournament match", "Rules for the game")
            };

            dbContext.Sports.AddRange(sports);
            dbContext.SaveChanges();
        }
    }

      public static void SeedReferees(ApplicationDbContext dbContext)
{
    var football = dbContext.Sports.FirstOrDefault(s => s.Name == "Football");
    var basketball = dbContext.Sports.FirstOrDefault(s => s.Name == "Basketball");
    if (football == null || basketball == null) return;

    // referees created by the first version of the seed: they have no name, so they are replaced
    var oldReferees = dbContext.Referee
        .Where(r => r.Name == null && !dbContext.RefereeAssignedTo.Any(a => a.RefereeId == r.Id))
        .ToList();
    dbContext.Referee.RemoveRange(oldReferees);

    // we look at all the users, not only at the referees, so no id is repeated
    if (!dbContext.Users.Any(u => u.Id == "ref8"))
    {
        dbContext.Referee.AddRange(
            new Referee("ref8", "Marta", "Ruiz", "marta@uclm.es", 5, 8, football.Id),
            new Referee("ref9", "Jorge", "Mora", "jorge@uclm.es", 4, 4, football.Id),
            new Referee("ref10", "Laura", "Gil", "laura@uclm.es", 3, 2, football.Id),
            new Referee("ref11", "Pablo", "Sanz", "pablo@uclm.es", 4, 3, basketball.Id),
            new Referee("ref12", "Irene", "Vega", "irene@uclm.es", 5, 6, basketball.Id));
    }
    dbContext.SaveChanges();
}

    public static void SeedGamesAndInvitations(ApplicationDbContext dbContext)
    {
        if (!dbContext.Games.Any())
        {
            var football = dbContext.Sports.FirstOrDefault(s => s.Name == "Football");
            var basketball = dbContext.Sports.FirstOrDefault(s => s.Name == "Basketball");

            var elena = dbContext.Users.FirstOrDefault(u => u.Email == "elena@uclm.es");
            var peter = dbContext.Users.FirstOrDefault(u => u.Email == "peter@uclm.es");

            var games = new List<Game>();

            if (football != null && elena != null)
            {
                games.Add(new Game(
                    "Final Cup 2026",
                    DateTime.UtcNow.AddDays(7),
                    "Campus Central Stadium",
                    "University Championship Final Match",
                    football,
                    elena));
            }

            if (basketball != null && peter != null)
            {
                games.Add(new Game(
                    "Spring Derby",
                    DateTime.UtcNow.AddDays(14),
                    "Sports Complex Arena A",
                    "Spring Derby Basketball Game",
                    basketball,
                    peter));
            }

            dbContext.Games.AddRange(games);
            dbContext.SaveChanges();
        }

        if (!dbContext.GameInvitations.Any())
        {
            var eagles = dbContext.Teams.FirstOrDefault(t => t.Name == "Eagles");
            var finalCup = dbContext.Games.FirstOrDefault(g => g.Name == "Final Cup 2026");
            var titans = dbContext.Teams.FirstOrDefault(t => t.Name == "Titans");
            var springDerby = dbContext.Games.FirstOrDefault(g => g.Name == "Spring Derby");

            if (eagles != null && finalCup != null)
            {
                var invitation = new GameInvitation(
                    eagles,
                    finalCup,
                    true,
                    "Invitation to participate in the Final Cup 2026 match.");

                dbContext.GameInvitations.Add(invitation);
                dbContext.SaveChanges();
            }

            if (titans != null && springDerby != null)
            {
                var invitation = new GameInvitation(
                    titans,
                    springDerby,
                    true,
                    "Invitation to participate in the Spring Derby match.");

                dbContext.GameInvitations.Add(invitation);
                dbContext.SaveChanges();
            }
        }
    }

    public static void SeedRefereeGroupsAndAssignments(ApplicationDbContext dbContext)
    {
        if (!dbContext.RefereeGroup.Any())
        {
            var firstGame = dbContext.Games.FirstOrDefault();
            if (firstGame != null)
            {
                var refereeGroup = new RefereeGroup("Main Ref Group", "Lead referees for championship", "Rules for the game", firstGame.Id);

                dbContext.RefereeGroup.Add(refereeGroup);
                dbContext.SaveChanges();
            }
        }

        if (!dbContext.RefereeAssignedTo.Any())
        {
            var refGroup = dbContext.RefereeGroup.FirstOrDefault(rg => rg.Name == "Main Ref Group");
            if (refGroup != null)
            {
                var assignments = new List<RefereeAssignedTo>
                {
                    new RefereeAssignedTo(refGroup.Id, "6", true, "Head Referee", "Chief referee supervising the game"),
                    new RefereeAssignedTo(refGroup.Id, "7", false, "Assistant Referee", "Assistant referee on the touchline")
                };

                dbContext.RefereeAssignedTo.AddRange(assignments);
                dbContext.SaveChanges();
            }
        }
    }

    public static void SeedTeams(ApplicationDbContext dbContext)
    {
        if (!dbContext.Teams.Any())
        {
            var football = dbContext.Sports.FirstOrDefault(s => s.Name == "Football");
            var basketball = dbContext.Sports.FirstOrDefault(s => s.Name == "Basketball");
            var peter = dbContext.Users.FirstOrDefault(u => u.UserName == "peter@uclm.es");
            var elena = dbContext.Users.FirstOrDefault(u => u.UserName == "elena@uclm.es");

            var teams = new List<Team>();

            if (football != null && peter != null)
            {
                teams.Add(new Team("Eagles", "University football team", 15, 18, 35, peter, football));
            }

            if (basketball != null && elena != null)
            {
                teams.Add(new Team("Titans", "Basketball squad", 10, 18, 30, elena, basketball));
            }

            if (basketball != null && elena != null)
            {
                teams.Add(new Team("Titans2", "Basketball squad", 10, 18, 30, elena, basketball));
            }

            dbContext.Teams.AddRange(teams);
            dbContext.SaveChanges();
        }
    }

    public static void SeedInterests(ApplicationDbContext dbContext)
    {
        if (!dbContext.InterestedIns.Any())
        {
            var football = dbContext.Sports.FirstOrDefault(s => s.Name == "Football");
            var basketball = dbContext.Sports.FirstOrDefault(s => s.Name == "Basketball");
            var tennis = dbContext.Sports.FirstOrDefault(s => s.Name == "Tennis");

            var peter = dbContext.Users.FirstOrDefault(u => u.UserName == "peter@uclm.es");
            var lucas = dbContext.Users.FirstOrDefault(u => u.UserName == "lucas@uclm.es");
            var elena = dbContext.Users.FirstOrDefault(u => u.UserName == "elena@uclm.es");
            var sofia = dbContext.Users.FirstOrDefault(u => u.UserName == "sofia@uclm.es");

            var interests = new List<InterestedIn>();

            if (football != null)
            {
                if (peter != null) interests.Add(new InterestedIn(football, peter, 4));
                if (lucas != null) interests.Add(new InterestedIn(football, lucas, 5));
            }

            if (basketball != null)
            {
                if (peter != null) interests.Add(new InterestedIn(basketball, peter, 3));
                if (elena != null) interests.Add(new InterestedIn(basketball, elena, 4));
            }

            if (tennis != null && sofia != null)
            {
                interests.Add(new InterestedIn(tennis, sofia, 4));
            }

            var padel = dbContext.Sports.FirstOrDefault(s => s.Name == "Padel");

            var extraInterests = new List<(string Email, string SportName, int Skill)>
            {
                ("peter.parker@uclm.es", "Football", 4),
                ("peter.parker@uclm.es", "Basketball", 4),
                ("mateo@uclm.es", "Football", 4),
                ("david@uclm.es", "Football", 5),
                ("laura@uclm.es", "Football", 3),
                ("javier@uclm.es", "Football", 4),
                ("sara@uclm.es", "Football", 5),
                ("hugo@uclm.es", "Football", 3),
                ("diego@uclm.es", "Football", 4),
                ("carmen@uclm.es", "Football", 4),
                ("pablo@uclm.es", "Football", 5),
                ("lucia@uclm.es", "Football", 4),
                ("marcos@uclm.es", "Basketball", 4),
                ("diego@uclm.es", "Basketball", 4),
                ("carmen@uclm.es", "Basketball", 5),
                ("pablo@uclm.es", "Basketball", 3),
                ("lucia@uclm.es", "Basketball", 4),
                ("alba@uclm.es", "Tennis", 5),
                ("raul@uclm.es", "Padel", 4),
                ("marcos@uclm.es", "Tennis", 4),
                ("diego@uclm.es", "Tennis", 3),
                ("carmen@uclm.es", "Tennis", 4),
                ("pablo@uclm.es", "Padel", 4),
                ("lucia@uclm.es", "Padel", 5),
                ("alba@uclm.es", "Padel", 4),
                ("sofia@uclm.es", "Padel", 3)
            };

            foreach (var (userEmail, sportName, skill) in extraInterests)
            {
                var user = dbContext.Users.FirstOrDefault(u => u.UserName == userEmail);
                var sport = sportName == "Football" ? football :
                            sportName == "Basketball" ? basketball :
                            sportName == "Tennis" ? tennis : padel;

                if (user != null && sport != null)
                {
                    interests.Add(new InterestedIn(sport, user, skill));
                }
            }

            dbContext.InterestedIns.AddRange(interests);
            dbContext.SaveChanges();
        }
    }
}
