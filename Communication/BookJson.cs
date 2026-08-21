namespace GerenciadorDeLivraria.Communication;

using System.ComponentModel.DataAnnotations;

public class BookJson
{
    [Range(1, int.MaxValue, ErrorMessage = "O ID deve ser maior que zero.")]
    public int id { get; set; }

    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "O título deve ter entre 2 e 120 caracteres.")]
    public string title { get; set; } = string.Empty;

    [Required(ErrorMessage = "O autor é obrigatório.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "O autor deve ter entre 2 e 120 caracteres.")]
    public string author { get; set; } = string.Empty;

    [Required(ErrorMessage = "O gênero é obrigatório.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O gênero deve ter entre 2 e 100 caracteres.")]
    public string genre { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero.")]
    public decimal price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "O estoque deve ser maior ou igual a zero.")]
    public int stock { get; set; }
}