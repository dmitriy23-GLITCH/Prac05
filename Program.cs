int elementCount = 8_000_000;
int stepCount = 4;
int bytesPerElemet = 1;
double bytesPerMiB = 1024.0 * 1024;
List<byte[]> blocks = new List<byte[]>();
long startMemory = Environment.WorkingSet;
Console.WriteLine($"Шаг 0. Рабочий набор: {startMemory / bytesPerMiB:F2} MiB");