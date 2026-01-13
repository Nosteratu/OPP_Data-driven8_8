using System;

class Program
{
    static void Main(string[] args)
    {
        int total = CalculateSum();

        Console.WriteLine("ผลรวมของตัวเลขทั้งหมด = " + total);
    }

    // Method สำหรับคำนวณผลรวม
    static int CalculateSum()
    {
        int number = 0;
        int sum = 0;

        // Data-driven loop
        while (number >= 0)
        {
            Console.Write("กรุณาป้อนตัวเลข (เลขติดลบเพื่อหยุด): ");
            number = int.Parse(Console.ReadLine());

            if (number >= 0)
            {
                sum += number;
            }
        }

        return sum;
    }
}