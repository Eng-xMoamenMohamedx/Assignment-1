namespace Assignment_1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //q1
            object book = new Book();

            Console.WriteLine(book);


            //q2

            Console.WriteLine(book.ToString());
            Console.WriteLine(book.Equals(book));
            Console.WriteLine(book.GetHashCode());
            Console.WriteLine(book.GetType());

            //q3

            //Compile - time error — you can't put a string into an int variable.

            //Fixed:
            int pages01 = 464;

            Console.WriteLine(pages01);

            //q4

            int x = 10;
            int y = 0;

            try
            {
                int result = x / y;
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Cannot divide by zero");
            }
            finally
            {
                Console.WriteLine("Done");
            }

            //q5

           //Implicit

            int pages02 = 300;
            double pageCount = pages02;

            Console.WriteLine(pageCount);



            //q6

            //Explicit

            double price = 49.99;
            int offer = (int)price;

            Console.WriteLine(offer);


            //q7
            string pageText = "464";
            int pageInt = Convert.ToInt32(pageText);

            Console.WriteLine(pageInt);

            //q8

            string yearText = "2023";
            string badText = "abc";
            



            int yearInt = int.Parse(yearText);

            Console.WriteLine(yearInt);

            bool badYearText = int.TryParse(badText, out int badResult);


            if (badYearText == true)
            {
                Console.WriteLine(badResult);

            }
            else{


                string textRes = "Invalid number";
                Console.WriteLine(textRes);

            
            }


            //q9

            int pages03 = 464;

            string pagesText = Convert.ToString(pages03);

             Console.WriteLine(pagesText.GetType());



            //q10
            int copies = 100;

            object objCopies = copies;

            int reCopies = (int)objCopies;

            Console.WriteLine(reCopies);
            Console.WriteLine(objCopies);


            //q11

            int? year = null;

            Console.WriteLine(year.HasValue);

            year = 2023;

            Console.WriteLine(year.Value);

            //q12
            string? reviewer = null;

            Console.WriteLine(reviewer == null);

            //q13

            Book? books = null;

            Console.WriteLine(books?.title);

            //q14

            string? Title = books?.title;

            Console.WriteLine(Title ?? "Untitled");

            Title ??= "Untitled";

            Console.WriteLine(Title);


            //q15
            string? name = "Ahmed";

            string confirmedName = name!;

        }
    }
}
