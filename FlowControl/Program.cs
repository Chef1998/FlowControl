
namespace FlowControl {
    internal class Program {

        // Uppgift 1 med extra funktionalitet för extrauppgift nr 2.
        // Jag har medvetet behållt "age" logiken på två ställen(CheckAge() och CheckPrice())
        // då uppgiften angav att man skulle använda sig av två nästlade if-satser.
        static void CheckAge() {
            Console.Write("Skriv ålder: ");
            if (uint.TryParse(Console.ReadLine(), out uint age)) {
                if (age < 5 || age > 100) {
                    Console.WriteLine("Specialpris: 0kr");
                }
                else if (age < 20) {
                    Console.WriteLine("Ungdomspris: 80kr");
                }
                else if (age > 64) {
                    Console.WriteLine("Pensionärspris: 90kr");
                }

                else {
                    Console.WriteLine("Standardpris: 120kr");
                }
            }
            else {
                Console.WriteLine("Ogiltig ålder");
            }
            Console.WriteLine();
        }

        static int CheckPrice(uint age) { // Hjälp funktion för uppgift 2.
            int price = 0;
            if (age < 5 || age > 100) {
                price = 0;
            }
            else if (age < 20) {
                price = 80;
            }
            else if (age > 64) {
                price = 90;
            }
            else {
                price = 120;
            }
            return price;
        }

        static void CalculatePrice() { // Uppgift 2 med felhantering.
            int totalPrice = 0;
            Console.Write("Antal i sällskapet: ");
            if (uint.TryParse(Console.ReadLine(), out uint amount)) {
                for (int i = 0; i < amount; i++) {
                    Console.Write($"Ålder Person {i + 1}: ");
                    if (uint.TryParse(Console.ReadLine(), out uint age)) {
                        totalPrice += CheckPrice(age);
                    }
                    else {
                        Console.WriteLine("Ogiltig ålder");
                        break;
                    }
                }
                Console.WriteLine($"Totalkostnad för {amount} personer: {totalPrice}");
            }
            else {
                Console.WriteLine("Ogiltigt antal");
            }
            Console.WriteLine();
        }

        static void RepeatInput() { // Uppgift 3
            Console.Write("Skriv ett ord eller en mening att repetera: ");
            string input = Console.ReadLine() ?? string.Empty;
            for (int i = 0; i < 10; i++) {
                Console.Write($"{i + 1}. {input}, ");
            }
            Console.WriteLine();
        }

        static void FindThirdWord() { // Uppgift 4
            Console.Write("Skriv en mening där 3:e ordet skall skrivas ut: ");
            string input = Console.ReadLine() ?? string.Empty;
            string[] split = input.Split(' ', StringSplitOptions.RemoveEmptyEntries); // Tar bort om fler en ett mellanslag hittas.

            if (split.Length >= 3) {
                Console.WriteLine($"Detta är tredje ordet: {split[2]}");
            }
            else {
                Console.WriteLine("Fel! Du angav ej minst 3 ord i meningen.");
            }
            Console.WriteLine();
        }

        static void Main() {
            bool running = true;
            do {
                Console.WriteLine("-- Huvudmeny --\n0. Avsluta\n1. Kontrollera åldersgrupp\n2. Räkna ut totalkostnad för sällskap\n3. Repetera ordet eller meningen 10 gånger\n4. Repetera tredje ordet");
                Console.WriteLine("---------------");
                Console.Write("Ange menyalternativ: ");
                string input = Console.ReadLine() ?? string.Empty;

                switch (input) {
                    case "0":
                        running = false;
                        break;
                    case "1":
                        CheckAge();
                        break;
                    case "2":
                        CalculatePrice();
                        break;
                    case "3":
                        RepeatInput();
                        break;
                    case "4":
                        FindThirdWord();
                        break;
                    default:
                        Console.WriteLine("Fel! Skriv en siffra som motsvarar menyalternativen.");
                        break;
                }

            } while (running);

        }
    }
}
