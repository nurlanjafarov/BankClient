using System.Text;
using System.Collections.Generic;
using System;
namespace BankClient
{
    class AccountCard
    {
        public string AccessCode { get; set; }
        public List<ActivityLog> History { get; set; } = new List<ActivityLog>();
        public string CardNumber { get; set; }
        public decimal TotalBalance { get; set; }

        public AccountCard(string number, string pin, decimal balance)
        {
            CardNumber = number;
            AccessCode = pin;
            TotalBalance = balance;
        }

        public void AddFunds(decimal money)
        {
            TotalBalance += money;
            History.Add(new ActivityLog($"Balansiniza{money} AZN  elave olundu artirildi Balans: {TotalBalance}"));
        }

        public void CashOut(decimal money)
        {
            if (money > TotalBalance)
                throw new Exception("Balansda kifayet qeder vesait yoxdur!");

            TotalBalance -= money;
            History.Add(new ActivityLog($"{money} AZN nagdlasdirildi. Balans: {TotalBalance}"));
        }
    }

    class Client
    {
        public AccountCard Card { get; set; }
        public string Name { get; set; }

        public Client(string name, AccountCard card)
        {
            Name = name;
            Card = card;
        }
    }

    class ActivityLog
    {
        public DateTime Timestamp { get; set; }
        public string Message { get; set; }

        public ActivityLog(string text)
        {
            Message = text;
            Timestamp = DateTime.Now;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            List<Client> userList = new List<Client>
            {
                new Client("Nurlan", new AccountCard("5522099364646464", "2727", 35000)),

            };

            Console.Write("PIN kodu daxil edin: ");
            string code = Console.ReadLine();

            Client activeUser = null;
            foreach (var item in userList)
            {
                if (item.Card.AccessCode == code) activeUser = item;
            }

            if (activeUser == null)
            {
                Console.WriteLine("PIN KODUNUZ YANLISHDIR. 2 YANLIS YOXLAMADAN SONRA KARTINIZ BLOKLANACAQ!");
                return;
            }
            Console.WriteLine($"Salam, {activeUser.Name}!");

            while (true)
            {
                Console.WriteLine("\n--- MENYU ---");
                Console.WriteLine("1. Balans | 2. Pul cixar | 3. Tarixce | 4. Kocurme | 0. Cixis");
                Console.Write("Secim: ");
                string cmd = Console.ReadLine();

                try
                {
                    if (cmd == "3")
                    {
                        foreach (var log in activeUser.Card.History)
                            Console.WriteLine($"{log.Timestamp.ToString("HH:mm:ss")} - {log.Message}");
                    }
                    else if (cmd == "1")
                    {
                        Console.WriteLine($"Cari balans: {activeUser.Card.TotalBalance} AZN");
                    }
                    else if (cmd == "4")
                    {
                        Console.Write("Hedef kart nomresi (PAN): ");
                        string pan = Console.ReadLine();
                        Client target = null;
                        foreach (var u in userList) { if (u.Card.CardNumber == pan) target = u; }

                        if (target != null)
                        {
                            Console.Write("Mebleg: ");
                            decimal m = decimal.Parse(Console.ReadLine());
                            activeUser.Card.CashOut(m);
                            target.Card.AddFunds(m);
                            Console.WriteLine("Kocurme tamamlandi.");
                        }
                        else Console.WriteLine("DUZGUN KART KODU DAXIL EDIN!.");
                    }
                    else if (cmd == "2")
                    {
                        Console.Write("Meblegi yazin: ");
                        decimal amount = decimal.Parse(Console.ReadLine());
                        activeUser.Card.CashOut(amount);
                        Console.WriteLine($"Ugurlu emeliyyat! Balans: ");
                    }
                    else if (cmd == "0") break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"XETA: {ex.Message}");
                }
            }
        }
    }
}