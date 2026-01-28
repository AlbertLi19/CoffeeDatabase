namespace HelloWorld;
using System;

{
    public class BasicMessageClass
    {
        // Field
        private string message;

        // Property
        public string Message
        {
            get { return message; }
            set { message = value; }
        }

        // Default constructor
        public BasicMessageClass()
        {
            message = "Default message";
        }

        // Constructor with parameter
        public BasicMessageClass(string message)
        {
            this.message = message;
        }

        // ShowMessage method
        public void ShowMessage()
        {
            Console.WriteLine(message);
        }
    }

    // Example usage (optional - for testing)
    class Program
    {
        static void Main(string[] args)
        {
            // Using default constructor
            BasicMessageClass msg1 = new BasicMessageClass();
            msg1.ShowMessage();

            // Using parameterized constructor
            BasicMessageClass msg2 = new BasicMessageClass("Hello, C#!");
            msg2.ShowMessage();

            // Using property to set message
            BasicMessageClass msg3 = new BasicMessageClass();
            msg3.Message = "Message set via property";
            msg3.ShowMessage();
        }
    }
}