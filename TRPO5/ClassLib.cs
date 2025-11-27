using System.Text; 

namespace ClassLib
{
    
    public class PC
    {
        
        private string _brand;
        private string _serialNumber;
        private string _processor;
        private int _ramSizeGB;

        
        public PC()
        {
            Brand = "Unknown";
            SerialNumber = "00000000";
            Processor = "Unknown";
            RamSizeGB = 4;
        }

        public PC(string brand, string serialNumber, string processor, int ramSize)
        {
            Brand = brand;
            SerialNumber = serialNumber;
            Processor = processor;
            RamSizeGB = ramSize;
        }

        public string Brand
        {
            get { return _brand; }
            set { _brand = value; }
        }

        public string SerialNumber
        {
            get { return _serialNumber; }
            set { _serialNumber = value; }
        }

        public string Processor
        {
            get { return _processor; }
            set { _processor = value; }
        }

        public int RamSizeGB
        {
            get { return _ramSizeGB; }
            set { _ramSizeGB = value; }
        }


        public void TurnOn()
        {
            Console.WriteLine($"Компьютер {Brand} (SN: {SerialNumber}) включается...");
        }

        public void TurnOff()
        {
            Console.WriteLine($"Компьютер {Brand} (SN: {SerialNumber}) выключается...");
        }

        public void Reboot()
        {
            Console.WriteLine($"Компьютер {Brand} (SN: {SerialNumber}) перезагружается...");
        }


        public override string ToString()
        {
            return $"Марка: {Brand}, С/Н: {SerialNumber}, Процессор: {Processor}, ОЗУ: {RamSizeGB} ГБ";
        }

        public void WriteToStream(Stream stream)
        {

            byte[] brandBytes = Encoding.UTF8.GetBytes(_brand);
            byte[] lengthBytes = BitConverter.GetBytes(brandBytes.Length);
            stream.Write(lengthBytes, 0, sizeof(int));


            stream.Write(brandBytes, 0, brandBytes.Length);


            byte[] serialBytes = Encoding.UTF8.GetBytes(_serialNumber);
            lengthBytes = BitConverter.GetBytes(serialBytes.Length);
            stream.Write(lengthBytes, 0, sizeof(int));


            stream.Write(serialBytes, 0, serialBytes.Length);

            byte[] procBytes = Encoding.UTF8.GetBytes(_processor);
            lengthBytes = BitConverter.GetBytes(procBytes.Length);
            stream.Write(lengthBytes, 0, sizeof(int));


            stream.Write(procBytes, 0, procBytes.Length);


            byte[] ramBytes = BitConverter.GetBytes(_ramSizeGB);
            stream.Write(ramBytes, 0, sizeof(int));
        }

  
        public static PC ReadFromStream(Stream stream)
        {
            PC pc = new PC();


            byte[] lengthBuffer = new byte[sizeof(int)];
            stream.Read(lengthBuffer, 0, sizeof(int));
            int brandLength = BitConverter.ToInt32(lengthBuffer, 0);


            byte[] brandBuffer = new byte[brandLength];
            stream.Read(brandBuffer, 0, brandLength);
            pc.Brand = Encoding.UTF8.GetString(brandBuffer);

            stream.Read(lengthBuffer, 0, sizeof(int));
            int serialLength = BitConverter.ToInt32(lengthBuffer, 0);


            byte[] serialBuffer = new byte[serialLength];
            stream.Read(serialBuffer, 0, serialLength);
            pc.SerialNumber = Encoding.UTF8.GetString(serialBuffer);

            stream.Read(lengthBuffer, 0, sizeof(int));
            int procLength = BitConverter.ToInt32(lengthBuffer, 0);


            byte[] procBuffer = new byte[procLength];
            stream.Read(procBuffer, 0, procLength);
            pc.Processor = Encoding.UTF8.GetString(procBuffer);


            byte[] ramBuffer = new byte[sizeof(int)];
            stream.Read(ramBuffer, 0, sizeof(int));
            pc.RamSizeGB = BitConverter.ToInt32(ramBuffer, 0);

            return pc;
        }
    }
}