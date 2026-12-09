
class Book:
    def __init__(self, title: str, author: str):
        self.title = title
        self.author = author
        self.is_available = True

    def display_info(self):
        status = "Available" if self.is_available else "Borrowed"
        print(f"Title: {self.title}")
        print(f"Author: {self.author}")
        print(f"Status: {status}")

    def borrow(self):
        if self.is_available:
            self.is_available = False
            return True
        return False

    def return_book(self):
        self.is_available = True


class Member:
    def __init__(self, name: str, member_id: int):
        self.name = name
        self.member_id = member_id
        self.borrowed_books = []

    def borrow_book(self, book: Book):
        if book.borrow():
            self.borrowed_books.append(book)
            print(f"{self.name} borrowed '{book.title}'.")
            return True
        else:
            print(f"'{book.title}' is not available.")
            return False

    def return_book(self, book: Book):
        if book in self.borrowed_books:
            book.return_book()
            self.borrowed_books.remove(book)
            print(f"{self.name} returned '{book.title}'.")
            return True
        else:
            print(f"{self.name} has not borrowed this book.")
            return False


class Loan:
    def __init__(self, book: Book, member: Member):
        self.book = book
        self.member = member
        self.is_returned = False

    def complete_return(self):
        if not self.is_returned:
            if self.member.return_book(self.book):
                self.is_returned = True
                return True
        else:
            print("This book has already been returned.")
        return False

    def display_loan_info(self):
        status = "Returned" if self.is_returned else "Active"
        print(f"Member: {self.member.name}")
        print(f"Book: {self.book.title}")
        print(f"Loan Status: {status}")




if __name__ == "__main__":

  
    book1 = Book("the fault in our stars", "John Green")
    book2 = Book("thinking fast and slow", "Daniel Kahneman")
    book3 = Book("the stranger", "Albert Camus")

    member1 = Member("abdou chebil", 111)
    member2 = Member("soundous benabbes", 112)

    if member1.borrow_book(book1):

        loan1 = Loan(book1, member1)

        print("\n--- Loan Information ---")
        loan1.display_loan_info()

        print("\n--- Returning Book ---")
        loan1.complete_return()

        print("\n--- Updated Loan Information ---")
        loan1.display_loan_info()

        print("\n--- Updated Book Information ---")
        book1.display_info()
