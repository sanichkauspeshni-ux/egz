namespace ConsoleApp2 

{ 

    internal class Program 

    { 

                /*
        ******************************************************
        nazwa funkcji: Main
        argumenty:
        args – brak
        informacje:
        Pobiera liczbę od użytkownika, tworzy obiekt Search,
        wyświetla tablicę i sprawdza czy element został znaleziony.
        ******************************************************
        */

        static void Main() 

        { 

            int numtosearch; 

            Console.WriteLine("Wpisz wartość do wyszukania: "); 

            int.TryParse(Console.ReadLine(), out numtosearch); 

 
            Search search = new Search(numtosearch); 

            Console.WriteLine("Zawartość tablicy: ");

            for (int i = 0; i < 50; i++)
            {
                Console.Write($"{search.Nums[i]},");
            }
            Console.WriteLine();


            int idx = search.FindElement();

            if (idx < 50)
            {
                Console.WriteLine($"Element jest znaleziony pod indexem: {idx}");
            }
            else
            {
                Console.WriteLine("Tablica nie zawiera tego elemntu");
            }
        } 

    } 

 

 

    public class Search 

    { 
        public int[] Nums = new int[51]; 
        public int NumToSearch; 

        /*
        ******************************************************
        nazwa funkcji: Search (konstruktor)
        argumenty:
        numtosearch – liczba do wyszukania
        typ zwracany: brak
        informacje:
        Tworzy tablicę 51 elementów, zapisuje szukaną liczbę
        na indeksie 50 i wypełnia pozostałe pola losowymi liczbami.
        ******************************************************
        */

        public Search(int numtosearch) 
        { 

            Nums[50] = numtosearch; 

            Random random = new Random(); 

            for (int i = 0; i < 50; i++) 
            { 
                Nums[i] = 1 + (random.Next() % 100); 
            } 

             

        } 

 
        /*
        ******************************************************
        nazwa funkcji: FindElement
        argumenty:
        brak
        typ zwracany: int – indeks elementu lub 50 gdy nie znaleziono
        informacje:
        Przeszukuje pierwsze 50 elementów tablicy
        i zwraca indeks znalezionej liczby.
        ******************************************************
        */
        public int FindElement() 

        { 
            for (int i = 0; i < 50; i++) 
            { 
                if (Nums[i] == Nums[50]) 
                { 

                    return i; 

                } 

            } 

            return 50; 

        } 

    } 

} 

 
