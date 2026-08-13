Console.Write("Enter the flowerbed using 0s and 1s: ");

string input = Console.ReadLine() ?? "";
string[] values = input
    .Trim('[', ']')
    .Split(',', StringSplitOptions.RemoveEmptyEntries);

int[] flowerbed = new int[values.Length];

for (int i = 0; i < values.Length; i++)
{
    flowerbed[i] = int.Parse(values[i]);
}

Console.Write("Enter the number of new flowers: ");
int n = int.Parse(Console.ReadLine()!);

int flowersPlanted = 0;

for (int i = 0; i < flowerbed.Length; i++)
{
    if (flowerbed[i] == 0)
    {
        bool leftPlotIsEmpty = i == 0 || flowerbed[i - 1] == 0;
        bool rightPlotIsEmpty = i == flowerbed.Length - 1 || flowerbed[i + 1] == 0;

        if (leftPlotIsEmpty && rightPlotIsEmpty)
        {
            flowerbed[i] = 1;
            flowersPlanted++;
        }
    }
}

bool canPlantFlowers = flowersPlanted >= n;

Console.WriteLine(canPlantFlowers.ToString().ToLower());
