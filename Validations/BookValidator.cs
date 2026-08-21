namespace GerenciadorDeLivraria.Validators;

using GerenciadorDeLivraria.Communication;

public class BookValidator
{
    public ValidationResult ValidateRegistration(BookJson book, List<BookJson> listBooks)
    {
        var duplicateCheck = ValidateUniqueIdAndAuthor(book, listBooks, "Não é possível adicionar livros do mesmo autor.");
        if (!duplicateCheck.IsValid) return duplicateCheck;

        var genreCheck = ValidateGenres(book);
        if (!genreCheck.IsValid) return genreCheck;

        return ValidationResult.Success();
    }

    public ValidationResult ValidateUpdate(int originalId, BookJson book, List<BookJson> listBooks)
    {
        var bookExists = listBooks.Any(b => b.id == originalId);
        if (!bookExists)
            return ValidationResult.Fail(new ResponseMessageJson("Livro não encontrado."), 404);

        var genreCheck = ValidateGenres(book);
        if (!genreCheck.IsValid) return genreCheck;

        var otherBooks = listBooks.Where(b => b.id != originalId);

        var duplicateCheck = ValidateUniqueIdAndAuthor(book, otherBooks, "Autor já possui um livro cadastrado. Só é permitido um autor por livro.");
        if (!duplicateCheck.IsValid) return duplicateCheck;

        return ValidationResult.Success();
    }

    public ValidationResult ValidateListNotEmpty(List<BookJson> listBooks)
    {
        if (listBooks.Count == 0) return ValidationResult.Fail(new ResponseMessageJson("A lista de livros está vazia."), 404);
        return ValidationResult.Success();
    }

    private ValidationResult ValidateGenres(BookJson book)
    {
        var generosDoLivro = book.genre.Split(',').Select(g => g.Trim()).Where(g => !string.IsNullOrEmpty(g)).Select(g =>char.ToUpper(g[0]) + g.Substring(1).ToLower()).ToList();
        var generosValidos = Enum.GetNames<ListGenres>();

        foreach (var genero in generosDoLivro)
        {
            if (!generosValidos.Contains(genero))
                return ValidationResult.Fail(new ResponseMessageJson($"O gênero '{genero}' não é válido. Livros só podem ter os seguintes gêneros: {string.Join(", ", generosValidos)}"), 400);
        }

        book.genre = string.Join(", ", generosDoLivro);

        return ValidationResult.Success();
    }

    private ValidationResult ValidateUniqueIdAndAuthor(BookJson book, IEnumerable<BookJson> booksToCompare, string authorErrorMessage)
    {
        foreach (var item in booksToCompare)
        {
            if (item.id == book.id)
                return ValidationResult.Fail(new ResponseMessageJson("Cadastro rejeitado! ID já existente."), 409);

            if (item.author == book.author)
                return ValidationResult.Fail(new ResponseMessageJson(authorErrorMessage), 409);
        }

        return ValidationResult.Success();
    }
}