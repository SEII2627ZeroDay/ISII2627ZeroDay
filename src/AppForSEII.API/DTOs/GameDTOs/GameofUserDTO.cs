namespace AppForSEII.API.DTOs.GameDTOs;

public class GameofUserDTO
{
    public GameofUserDTO(int id, string name, string sport)
    {
        Id = id;
        Name = name;
        Sport = sport;
    }

    public int Id { get; set; }
    public string Name { get; set; }
    public string Sport { get; set; }
}
