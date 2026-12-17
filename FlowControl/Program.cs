namespace FlowControl {
    internal class Program {
        static void CheckAge() {
            Console.Write("Skriv ålder: ");
            if (int.TryParse(Console.ReadLine(), out int age)) {
                if (age < 20) {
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
        }

        static void CalculatePrice() {

        }

        static void Main() {
            bool running = true;
            do {
                Console.WriteLine("-- Huvudmeny --\n\n0. Avsluta\n1. Kontrollera åldersgrupp");
                Console.Write("Skriv menyalternativ: ");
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
                    default:
                        Console.WriteLine("Fel! Skriv en siffra som motsvarar menyalternativen.");
                        break;
                }

            } while (running);

        }
    }
}
