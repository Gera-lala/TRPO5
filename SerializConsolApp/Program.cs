using ClassLib;

namespace SerializConsolApp
{
    class Program
    {
        static void Main(string[] args)
        {
            List<PC> pcList = new List<PC>();

            pcList.Add(new PC("Dell", "D123456", "Intel Core i5", 8));
            pcList.Add(new PC("HP", "H987654", "AMD Ryzen 5", 16));
            pcList.Add(new PC("Lenovo", "L112233", "Intel Core i7", 32));
            pcList.Add(new PC("Asus", "A556677", "AMD Ryzen 7", 16));

            string fileName = @"C:\Users\iliny\listSerial.txt";

            if (File.Exists(fileName))
            {
                Console.WriteLine($"Файл {fileName} уже существует. Он будет перезаписан.");
            }

            using (FileStream fs = new FileStream(fileName, FileMode.Create, FileAccess.Write))
            {
                byte[] countBytes = BitConverter.GetBytes(pcList.Count);
                fs.Write(countBytes, 0, sizeof(int));

                foreach (PC pc in pcList)
                {
                    pc.WriteToStream(fs);
                }
            }

            Console.WriteLine("Сериализация завершена. Объекты сохранены в файл.");
            Console.ReadKey();
        }
    }
}