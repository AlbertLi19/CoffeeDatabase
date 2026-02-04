namespace HelloWorld.Date;

public class Date
{
    public static bool IsLeap(int year)
    {
        if (year % 100 == 0)
        {
            if (year % 400 == 0)
            {
                return true;
            }

            return false;
        }

        return year % 4 == 0;
    }
}