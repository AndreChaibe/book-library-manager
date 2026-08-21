namespace GerenciadorDeLivraria.Controllers;

using Microsoft.AspNetCore.Mvc;

using GerenciadorDeLivraria.Controllers.Shared;
using GerenciadorDeLivraria.Communication;
using GerenciadorDeLivraria.Validators;

public class BookListController : BaseApiController
{

    private readonly BookValidator _validator;

    public BookListController(BookValidator validator)
    {
        _validator = validator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<BookJson>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseMessageJson), StatusCodes.Status404NotFound)]
    public ActionResult<BookJson> CheckBookList()
    {
        var check = _validator.ValidateListNotEmpty(BookList);
        if (!check.IsValid) return FromValidation(check);
        return Ok(BookList);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(BookJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseMessageJson), StatusCodes.Status404NotFound)]
    public ActionResult<BookJson> SearchBookById(int id)
    {
        var book = BookList.FirstOrDefault(b => b.id == id);
        if (book is null) return NotFound(new ResponseMessageJson("Livro não encontrado."));

        return Ok(book);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ResponseMessageJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseMessageJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseMessageJson), StatusCodes.Status409Conflict)]
    public ActionResult<BookJson> addBook([FromBody] BookJson book)
    {
        var result = _validator.ValidateRegistration(book, BookList);
        if (!result.IsValid) return FromValidation(result);

        BookList.Add(book);
        return CreatedAtAction(nameof(SearchBookById), new { id = book.id }, new ResponseMessageJson($"Livro '{book.title}' adicionado com sucesso!")
  );
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(BookJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseMessageJson), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseMessageJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseMessageJson), StatusCodes.Status409Conflict)]
    public ActionResult<BookJson> UpdateBook(int id, [FromBody] BookJson book)
    {
        var result = _validator.ValidateUpdate(id, book, BookList);
        if (!result.IsValid) return FromValidation(result);

        var index = BookList.FindIndex(b => b.id == id);
        BookList[index] = book;

        return Ok(book);
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseMessageJson), StatusCodes.Status404NotFound)]
    public ActionResult<BookJson> DeleteBook(int id)
    {
        var index = BookList.FindIndex(b => b.id == id);

        if (index == -1) return NotFound(new ResponseMessageJson("Livro não encontrado."));

        BookList.RemoveAt(index);
        return NoContent();
    }
}