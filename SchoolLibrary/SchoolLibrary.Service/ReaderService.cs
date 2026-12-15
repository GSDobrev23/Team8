using System.Net.Mail;
using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.Services;

public class ReaderService(IReaderRepository readers)
{
    public IReadOnlyList<Reader> GetAll() => readers.GetAll();

    public Reader? GetById(int id) => readers.GetById(id);

    public OperationResult Create(string firstName, string lastName, string grade, string? email = null)
    {
        var reader = new Reader();
        var result = SetDetails(reader, firstName, lastName, grade, email);
        if (!result.Success)
            return result;

        readers.Add(reader);
        return OperationResult.Ok("Читателят е добавен успешно.");
    }

    public OperationResult Update(int id, string firstName, string lastName, string grade, string? email = null)
    {
        var reader = readers.GetById(id);
        if (reader == null)
            return OperationResult.Fail("Читателят не е намерен.");

        var result = SetDetails(reader, firstName, lastName, grade, email);
        if (!result.Success)
            return result;

        readers.Update(reader);
        return OperationResult.Ok("Читателят е редактиран успешно.");
    }

    public OperationResult Delete(int id)
    {
        var reader = readers.GetById(id);
        if (reader == null)
            return OperationResult.Fail("Читателят не е намерен.");

        int active = reader.Loans.Count(l => l.ReturnDate == null);
        if (active > 0)
            return OperationResult.Fail($"Читателят има {active} невърнати книги.");

        readers.Delete(reader);
        return OperationResult.Ok("Читателят е изтрит успешно.");
    }

    private static OperationResult SetDetails(Reader reader, string firstName, string lastName,
        string grade, string? email)
    {
        email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
        var validation = Validate(firstName, lastName, grade, email);
        if (!validation.Success)
            return validation;

        reader.FirstName = firstName.Trim();
        reader.LastName = lastName.Trim();
        reader.Grade = grade.Trim().ToUpperInvariant();
        reader.Email = email;
        return validation;
    }

    private static OperationResult Validate(string firstName, string lastName, string grade, string? email)
    {
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            return OperationResult.Fail("Името и фамилията са задължителни.");
        if (firstName.Trim().Length > 50 || lastName.Trim().Length > 50)
            return OperationResult.Fail("Името и фамилията могат да са до 50 символа всяко.");
        if (string.IsNullOrWhiteSpace(grade) || grade.Trim().Length > 5)
            return OperationResult.Fail("Класът е задължителен и може да е до 5 символа.");
        if (email != null && (email.Length > 256 || !MailAddress.TryCreate(email, out var address)
            || address.Address != email))
            return OperationResult.Fail("Невалиден имейл адрес.");

        return OperationResult.Ok(string.Empty);
    }
}
