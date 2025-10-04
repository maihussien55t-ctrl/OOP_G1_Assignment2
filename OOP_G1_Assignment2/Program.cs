namespace OOP_G1_Assignment2
{
    internal class Program
    {

        //Part 01


        //1)b) To define a blueprint for a class.
        //2)a) private
        //3)b) No
        //4)b) Yes, interfaces can inherit from multiple interfaces
        //5) ولا واحدة لان الاجابة هي ال colon (:) وهي مش موجودة
        //6)a) Yes
        //7)b) No, all members are implicitly public
        //8)a) To hide the interface members from outside access
        //9)b) No, interfaces cannot have constructors
        //10)c) By separating interface names with commas

        //Part 02


        interface IShape
        {
            double Area { get; }           // خاصية لعرض المساحة (قراءة فقط)
            void DisplayShapeInfo();       // دالة لعرض معلومات الشكل
        }

        interface ICircle : IShape { }     // يرث من IShape
        interface IRectangle : IShape { }  // يرث من IShape

        class Circle : ICircle
        {
            public double Radius { get; set; }

            public Circle(double radius)
            {
                Radius = radius;
            }

            // حساب المساحة
            public double Area => Math.PI * Radius * Radius;

            // طباعة معلومات الدائرة
            public void DisplayShapeInfo()
            {
                Console.WriteLine($"Circle: Radius = {Radius}, Area = {Area:F2}");
            }
        }

        class Rectangle : IRectangle
        {
            public double Width { get; set; }
            public double Height { get; set; }

            public Rectangle(double width, double height)
            {
                Width = width;
                Height = height;
            }

            // حساب المساحة
            public double Area => Width * Height;

            // طباعة معلومات المستطيل
            public void DisplayShapeInfo()
            {
                Console.WriteLine($"Rectangle: Width = {Width}, Height = {Height}, Area = {Area:F2}");
            }
        }
        //part 2 السؤال الثاني
        interface IAuthenticationService
        {
            bool AuthenticateUser(string username, string password);
            bool AuthorizeUser(string username, string role);
        }

        class BasicAuthenticationService : IAuthenticationService
        {
            // بيانات افتراضية مخزنة
            private string storedUsername = "admin";
            private string storedPassword = "1234";
            private string storedRole = "Admin";

            public bool AuthenticateUser(string username, string password)
            {
                return username == storedUsername && password == storedPassword;
            }

            public bool AuthorizeUser(string username, string role)
            {
                return username == storedUsername && role == storedRole;
            }
        }

        static void Main(string[] args)
        {

            ICircle circle = new Circle(5);              // دائرة بنصف قطر 5
            IRectangle rectangle = new Rectangle(4, 6);  // مستطيل عرض 4 وارتفاع 6

            circle.DisplayShapeInfo();      // يعرض معلومات الدائرة
            rectangle.DisplayShapeInfo();   // يعرض معلومات المستطيل
                                            /////////////////////////////////////////////////////////////////////

            IAuthenticationService authService = new BasicAuthenticationService();

            // تجربة الدخول
            if (authService.AuthenticateUser("admin", "1234"))
            {
                Console.WriteLine("User authenticated successfully!");

                if (authService.AuthorizeUser("admin", "Admin"))
                    Console.WriteLine("User authorized as Admin.");
                else
                    Console.WriteLine("User not authorized.");
            }
            else
            {
                Console.WriteLine("Authentication failed.");
            }


        }
    }
}
