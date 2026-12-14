using System.ComponentModel.DataAnnotations;

namespace ASP26121401.Models
{
    public class UpdateBoardGameDTO
    {
        
            [Required(ErrorMessage = "A cím megadása kötelező")]
            [StringLength(80, ErrorMessage = "a cim legfeljebb 80 karakter lehet")]
            public string Title { get; set; }= string.Empty;
        [Required(ErrorMessage = "A kiadó megadása kötelező")]
            [StringLength(50, ErrorMessage = "a kiadó legfeljebb 50 karakter lehet")]
            public string Publisher { get; set; }= string.Empty;
        [Range(1, 10, ErrorMessage = "A Játékosok legkisebb száma 1 és 10 közöt lehet")]
            public int MinPlayers { get; set; }
            [Range(1, 20, ErrorMessage = "A Játékosok legnagyobb száma 1 és 20 közöt lehet")]
            public int MaxPlayers { get; set; }
            [Range(5, 300, ErrorMessage = "A Játék 5 és 300 közöt lehet")]
            public int PlayingTIme { get; set; }
            [Range(3, 18, ErrorMessage = "A korhatár 3 év és 18 év között lehet")]
            public int MinAge { get; set; }
            public bool IsAvailable { get; set; }
        
    }
}
