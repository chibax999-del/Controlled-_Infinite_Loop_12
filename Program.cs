using System;

namespace ControlledInfiniteLoop
{
    class Program
    {
        static void Main(string[] args)
        {
            Menu menu = new Menu();
            menu.ShowMenu();
        }
    }

    class Menu
    {
        public void ShowMenu()
        {
            while (true) // Infinite Loop
            {
                Console.WriteLine("===== MENU =====");
                Console.WriteLine("1. แสดงข้อความ");
                Console.WriteLine("2. แสดงวันที่ปัจจุบัน");
                Console.WriteLine("0. ออกจากโปรแกรม");
                Console.Write("กรุณาเลือกเมนู: ");

                string input = Console.ReadLine();

                if (input == "0")
                {
                    Console.WriteLine("จบการทำงานของโปรแกรม");
                    break; // ออกจาก loop
                }
                else if (input == "1")
                {
                    Console.WriteLine("คุณเลือกเมนูที่ 1");
                }
                else if (input == "2")
                {
                    Console.WriteLine("วันที่ปัจจุบันคือ: " + DateTime.Now.ToShortDateString());
                }
                else
                {
                    Console.WriteLine("กรุณาเลือกเมนูให้ถูกต้อง");
                }

                Console.WriteLine(); // เว้นบรรทัด
            }
        }
    }
}
