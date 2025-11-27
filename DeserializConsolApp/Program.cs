using ClassLib;

namespace DeserializConsolApp
{
    class Program
    {
        static void Main(string[] args)
        {
            string fileName = @"C:\Users\iliny\listSerial.txt";

            if (!File.Exists(fileName))
            {
                Console.WriteLine("Файл для десериализации не найден.");
                Console.ReadKey();
                return;
            }

            using (FileStream fs = new FileStream(fileName, FileMode.Open, FileAccess.Read))
            {
                byte[] countBuffer = new byte[sizeof(int)];
                fs.Read(countBuffer, 0, sizeof(int));
                int count = BitConverter.ToInt32(countBuffer, 0);

                Console.WriteLine($"Ожидается {count} объектов. Начинаем десериализацию...");
                Console.WriteLine("----------------------------------------");

                List<PC> deserializedList = new List<PC>();

                for (int i = 0; i < count; i++)
                {
                    PC pc = PC.ReadFromStream(fs);
                    deserializedList.Add(pc);

                    Console.WriteLine($"Прочитан объект {i + 1}: {pc}");
                }

                Console.WriteLine("----------------------------------------");
                Console.WriteLine("Десериализация завершена. Выводим данные:");
                Console.WriteLine("----------------------------------------");

                foreach (PC pc in deserializedList)
                {
                    Console.WriteLine(pc.ToString());
                }
            }

            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Данные успешно выведены.");
            Console.ReadKey();
        }
    }
}