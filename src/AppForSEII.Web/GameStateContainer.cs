using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    public class GameStateContainer
    {
        // Objeto que se enviará en el POST CreateGame
        public GameForCreateDTO Game { get; private set; } = new GameForCreateDTO()
        {
            GameInvitations = new List<GameInvitationDTO>()
        };

        public event Action? OnChange;

        private void NotifyStateChanged() => OnChange?.Invoke();

        // Añade un equipo seleccionado a la lista de invitaciones del partido
        public void AddTeamToGame(TeamDetailDTO team)
        {
            if (Game.GameInvitations == null)
            {
                Game.GameInvitations = new List<GameInvitationDTO>();
            }

            if (!Game.GameInvitations.Any(gi => gi.TeamName == team.Name))
            {
                Game.GameInvitations.Add(new GameInvitationDTO
                {
                    TeamName = team.Name,
                    Captain = $"{team.CaptainName} {team.CaptainSurname}".Trim(),
                    MaxMembers = team.MaxMembers,
                    MinAge = team.MinAge,
                    MaxAge = team.MaxAge,
                    SportName = team.Sport,
                    InvitationAccepted = false,
                    InvitationMessage = string.Empty
                });

                NotifyStateChanged();
            }
        }

        // Elimina un equipo de la selección
        public void RemoveTeamFromGame(GameInvitationDTO invitation)
        {
            if (Game.GameInvitations != null && Game.GameInvitations.Remove(invitation))
            {
                NotifyStateChanged();
            }
        }

        // Vacía la lista de equipos seleccionados
        public void ClearGameCart()
        {
            Game.GameInvitations?.Clear();
            NotifyStateChanged();
        }

        // Reinicia todo el estado tras completar la creación del partido
        public void GameProcessed()
        {
            Game = new GameForCreateDTO()
            {
                GameInvitations = new List<GameInvitationDTO>()
            };
            NotifyStateChanged();
        }
    }
}