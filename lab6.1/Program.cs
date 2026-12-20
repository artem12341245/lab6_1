namespace lab6_1
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            StreamWriter noFile;
            StreamWriter badData;
            StreamWriter overflow;

            try
            {
                noFile = new StreamWriter("no_file.txt", false);
                badData = new StreamWriter("bad_data.txt", false);
                overflow = new StreamWriter("overflow.txt", false);
            }
            catch
            {
                Console.WriteLine("Не вдалося створити один із файлів результатів");
                return;
            }

            decimal sum = 0;
            int count = 0;

            try
            {
                for (int i = 10; i <= 29; i++)
                {
                    string fileName = i + ".txt";

                    try
                    {
                        string[] lines = File.ReadAllLines(fileName);

                        int a;
                        int b;

                        try
                        {
                            a = int.Parse(lines[0]);
                            b = int.Parse(lines[1]);
                        }
                        catch (OverflowException)
                        {
                            badData.WriteLine(fileName);
                            continue;
                        }

                        int product = checked(a * b);
                        sum += product;
                        count++;
                    }
                    catch (FileNotFoundException)
                    {
                        noFile.WriteLine(fileName);
                    }
                    catch (DirectoryNotFoundException)
                    {
                        noFile.WriteLine(fileName);
                    }
                    catch (FormatException)
                    {
                        badData.WriteLine(fileName);
                    }
                    catch (IndexOutOfRangeException)
                    {
                        badData.WriteLine(fileName);
                    }
                    catch (ArgumentNullException)
                    {
                        badData.WriteLine(fileName);
                    }
                    catch (OverflowException)
                    {
                        overflow.WriteLine(fileName);
                    }
                }

                try
                {
                    Console.WriteLine(sum / count);
                }
                catch (DivideByZeroException)
                {
                    Console.WriteLine("Немає жодного коректного добутку");
                }
            }
            finally
            {
                try { noFile.Dispose(); } catch { }
                try { badData.Dispose(); } catch { }
                try { overflow.Dispose(); } catch { }
            }
        }
    }
}
