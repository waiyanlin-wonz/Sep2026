 //See https://aka.ms/new-console-template for more information
using LibraryManagement.Database.AppDbContextModels;
AppDbContext db=new AppDbContext();
var list = db.Books.ToList();

//read
foreach (var item in list)
{
    Console.WriteLine($"Id: {item.BookId} | No: {item.BookNo} | BookTitle: {item.BookTitle}| Author: {item.Author}| BookTitle: {item.BookTitle}| Author: {item.Author}| Quantity: {item.Quantity}| AvailableQuantity: {item.AvailableQuantity}");
}

//db.Books.Add(new Book
//{
//    BookNo = "B-0001",
//    BookTitle = "C# Programming",
//    Author = "John Doe",
//    Quantity = 10,
//    AvailableQuantity = 10
//});
//db.Books.Add(new Book
//{
//    BookNo = "B-0002",
//    BookTitle = "ASP.NET Core",
//    Author = "Jane Smith",
//    Quantity = 5,
//    AvailableQuantity = 5
//});
//db.Books.Add(new Book
//{
//    BookNo = "B-0003",
//    BookTitle = "Python",
//    Author = "Jane Smith",
//    Quantity = 5,
//    AvailableQuantity = 5
//});
//db.Books.Add(new Book
//{
//    BookNo = "B-0004",
//    BookTitle = "Python Backend",
//    Author = "Jane Smith",
//    Quantity = 5,
//    AvailableQuantity = 5
//});
int result = db.SaveChanges();
var books= db.Books.FirstOrDefault(x=>x.BookId == 10);
if(books is null)
{
    Console.WriteLine("Book not found to update.");

}
else
{
    books.BookTitle = "C# Programming";
    db.SaveChanges();
}

var deleteBook = db.Books.FirstOrDefault(x => x.BookId == 10);
if (deleteBook is null)
{
    Console.WriteLine("Book not found to delete.");
}
else
{
    db.Books.Remove(deleteBook);
    db.SaveChanges();
}