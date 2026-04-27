using System.ComponentModel.DataAnnotations;

namespace BooksRegister.Communication;

public class BooksRquestJson
{
    [Required(ErrorMessage = "O nome do livro deve ser informado")]
    [MaxLength(120, ErrorMessage = "Titulo deve conter no máximo 120 letras.")]
    public string title { get; set; }
    
    [Required(ErrorMessage = "O autor deve ser informado")]
    [MaxLength(120, ErrorMessage = "Autor deve conter no máximo 120 letras.")]
    public string author { get; set; }
    
    [Required(ErrorMessage = "O gênero deve ser informado")]
    [EnumDataType(typeof(BooksEnum), ErrorMessage = "Gênero inválido.")]
    public BooksEnum genre { get; set; }
    
    [Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que 0")]
    public decimal price { get; set; }
    
    [Range(1, int.MaxValue, ErrorMessage = "A quantidade deve ser maior que 0")]
    public int stock { get; set; }
}