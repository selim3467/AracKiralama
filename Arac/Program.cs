using Proje_1.Models;
using System.Runtime.Intrinsics.Arm;

namespace Proje_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Menu();
        }

        private static void Menu()
        {
            bool devam = true;
            while (devam)
            {
                Console.WriteLine("Yapmak istediğiniz işlemi seçiniz.");
                Console.WriteLine("[1] Araba Ekle \n[2] Araçları Listele \n[3] " +
                    "Kiralanabilir araçları Listele \n" +
                    "[4] Araç Kiralama \n[5] Araç İade Etme \n[6] Bakım Gerektiren Araçları Listele \n[7] Çıkış");

                Console.Write("Yapmak İstediğiniz İşlemi Seçiniz: ");
                string secim = Console.ReadLine();

                switch (secim)
                {
                    case "1":
                        AracEkle();
                        break;
                    case "2":
                        AraclariListele();
                        break;
                    case "3":
                        KiralanabilirAracListele();
                        break;
                    case "4":
                        AracKirala();
                        break;
                    case "5":
                        AracIadeEt();
                        break;
                    case "6":
                        BakımGerekenAracListele();
                        break;
                    case "7":
                        Console.WriteLine("Çıkış Yapılıyor...");
                        devam = false;
                        break;
                    default:
                        Console.WriteLine("Geçersiz bir seçim yaptınız.");
                        break;
                }
            }

        }

        private static void AracEkle()
        {
            Araba araba = new Araba();

            Console.WriteLine("Bir plaka giriniz: ");
            araba.Plaka = Console.ReadLine();

            Console.WriteLine("Marka giriniz: ");
            araba.Marka = Console.ReadLine();

            Console.WriteLine("Model giriniz: ");
            araba.Model = Console.ReadLine();

            Console.WriteLine("Yıl giriniz: ");
            int.TryParse(Console.ReadLine(), out int yil);
            araba.Yil = yil;

            Console.WriteLine("[1]Benzin [2]Dizel [3]Elektrik [4]LPG:Yakıt türü giriniz: ");
            araba.YakitTuru = Console.ReadLine();

            Console.WriteLine("Km giriniz: ");
            int.TryParse(Console.ReadLine(), out int km);
            araba.Km = km;


            Console.WriteLine("Günlük kiralama ücretini giriniz: ");
            int.TryParse(Console.ReadLine(), out int ucret);
            araba.AracUcret = ucret;

            araba.Kiralık = false;

            Araba.arabalar.Add(araba);
        }

        static void AraclariListele()
        {
            foreach (var araba in Araba.arabalar)
            {
                Console.WriteLine(araba.ArabaBilgi());
            }
        }

        static void KiralanabilirAracListele()
        {
            foreach (var araba in Araba.arabalar)
            {
                if (araba.Kiralık == false)
                    Console.WriteLine(araba.ArabaBilgi());
                else
                    Console.WriteLine("Kiralanabilir araç bulanamadı.");
            }
        }

        static void AracKirala()
        {
            Console.Write("Kiralamak istediğiniz aracın plakasını giriniz: ");
            string plaka = Console.ReadLine();
            foreach (var araba in Araba.arabalar)
            {
                if (araba.Plaka == plaka)
                {
                    araba.Kiralık = true;
                    Console.WriteLine("Araç kiralandı.");
                    return;
                }
            }
            Console.WriteLine("Araç bulunamadı.");
        }
      
        static void AracIadeEt()
        {
            Console.Write("İade etmek istediğiniz aracın plakasını giriniz: ");
            string plaka = Console.ReadLine();
            foreach (var araba in Araba.arabalar)
            {
                if (araba.Plaka == plaka)
                {
                    Console.Write("Kaç km yapıldığını giriniz: ");
                    int.TryParse(Console.ReadLine(), out int km);
                    araba.Km += km;

                    Console.Write("Kaç gün boyunca kullandığınızı giriniz: ");
                    int.TryParse(Console.ReadLine(), out int gun);
                    araba.Gun += gun;

                    Console.WriteLine();
                    araba.Kiralık = false;
                    Console.WriteLine("Araç iade edildi.");
                    Console.WriteLine(araba.ArabaBilgi());

                    araba.Gun = 0;
                    return;
                }
            }
            Console.WriteLine("Araç bulunamadı.");
        }

        static void BakımGerekenAracListele()
        {
            foreach (var araba in Araba.arabalar)
            {
                if (araba.Km % 10000 == 0)
                {
                    Console.WriteLine(araba.ArabaBilgi());
                }
                else
                {
                    Console.WriteLine("Bakım gereken araç bulunamadı.");
                }
            }

        }

    }
}
