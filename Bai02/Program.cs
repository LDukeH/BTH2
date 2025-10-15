namespace DocFile
{
    internal class Programm
    {
        private static void Main(string[] args)
        {
            string str;
            do
            {
                Console.Write("Nhap duong dan thu muc: ");
                str = Console.ReadLine();
            } while (string.IsNullOrEmpty(str));

            if (Directory.Exists(str))
            {
                string[] files = Directory.GetFiles(str);
                string[] folders = Directory.GetDirectories(str);

                Console.WriteLine("Thu muc con:");
                foreach (string folder in folders)
                {
                    Console.WriteLine(Path.GetFileName(folder));
                }

                Console.WriteLine("--------------");
                Console.WriteLine("\nTep tin:");
                foreach (string file in files)
                {
                    Console.WriteLine(Path.GetFileName(file));
                }
            }
            else
            {
                Console.WriteLine("Khong ton tai thu muc");
            }
        }
    }
}