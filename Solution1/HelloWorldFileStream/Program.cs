class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            var fileName = GetInput("Enter the file name: ");
            var fs = GetFileStream(fileName);
            if (fs != null)
            {
                var text = GetInput("Enter the message: ");
                if (WriteToFile(fs, text) == true)
                {
                    return;
                }
                else
                {
                    Console.WriteLine("Not Written");
                }
            }
        }
    }

    public static string GetInput(string text)
    {
        Console.Write(text);
        string returnVal = Console.ReadLine();
        return returnVal;
    }
    
    public static FileStream? GetFileStream(string fileName)
    {
        try
        {
            var fs = new FileStream(fileName, FileMode.Open, FileAccess.Write);
            return fs;
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("File not found");
            return null;
        }
    }

    public static bool WriteToFile(FileStream? fs, string text)
    {
        if (fs == null)
        {
            return false;
        }

        using StreamWriter sw = new StreamWriter(fs);
        sw.Write(text);
        return true;
    }
}