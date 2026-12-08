using System;

class Program
{
    static void Main(string[] args)
    {
        string?[] testValues = { null, "", " ", " AB ", " A " };

        //IsNullOrWhiteSpace
        foreach (string? label in testValues)
        {
            if(string.IsNullOrWhiteSpace(label))
            {
                Console.WriteLine($"'{label}' е празно или");
            }
            else
            {
                Console.WriteLine($"'{label}' -> Length = {label.Length}");
            } 


        }

        //IsValidLabel
       



        bool IsValidLabel(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }
            string trimmed = value.Trim();
            return trimmed.Length >= 2;
        }

        //??
        foreach (string? label in testValues)
        {
            bool IsValid = IsValidLabel(label);
            string? validValue = null;

            if (IsValid)
            {
                validValue = label!.Trim();

            }
            string show = validValue ?? "Липсва етикет";
            // ?? проверява само дали validValue е null и тогава връща "Липсва етикет"
            // не заменя проверката за минимална дължина, защото "", " " или " A "
            // не са null u без IsValidLabel те щяха да минат през ?? като валидни стойности

            Console.WriteLine($"Вход: \"{label}\" | IsValidLabel: {IsValid} | Показано: {show}");
        }
        

    }       
            
        
}
