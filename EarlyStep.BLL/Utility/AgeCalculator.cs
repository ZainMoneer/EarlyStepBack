namespace EarlyStep.BLL.Utility;

public static class AgeCalculator
    {
    public static int CalculateAge(DateTime birthDate)
        {
        var today = DateTime.UtcNow.Date;
        var age = today.Year - birthDate.Year;

        if (birthDate.Date > today.AddYears(-age))
            age--;

        return age;
        }
    }
