using System.Diagnostics;
using SchoolLibrary.Data;
using SchoolLibrary.Data.Repositories;
using SchoolLibrary.Services;
using Xunit;

public class BookServiceTests
{
    [Fact]
    public void BorrowBook()
    {
        //Arrange
        var repository = new InMemoryBookRepository();
        var service = new BookService(repository);
        //Act
        var result = service.BorrowBook(1);
        var book = repository.GetById(1);
        //Assert
        Assert.Equal("Книгата е заета успешно",result);
        Assert.True(book.IsBorrowed);
    }
    [Fact]
    public void ReBorrowBook()
    {
        //Arrange
        var repository = new InMemoryBookRepository();
        var service = new BookService(repository);
        service.BorrowBook(1);
        //Act
        var result = service.BorrowBook(1);
        var book = repository.GetById(1);
        //Assert
        Assert.Equal("Книгата  вече е заета ", result);
        Assert.True(book.IsBorrowed);
    }
    [Fact]
    public void WrongBook()
    {
        //Arrange
        var repository = new InMemoryBookRepository();
        var service = new BookService(repository);
        //Act
        var result = service.BorrowBook(999); 
        //Assert
        Assert.Equal("Книгата не е намерена.", result);
      
    }
    [Fact]
    public void ReturnBook()
    {
        //Arrange
        var repository = new InMemoryBookRepository();
        var service = new BookService(repository);
        service.BorrowBook(1);
        //Act
        var result = service.BorrowBook(1); 
        var book = repository.GetById(1);
        //Assert
        Assert.Equal("Книгата е върната успешно",result);
        Assert.False(book.IsBorrowed);
    }
}