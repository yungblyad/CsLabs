using System;

public class Monitor
{
    const int Columns = 20;
    int seconds;
    int count;
    int used;
    int[,] history = new int[3, Columns];
    int[] sums = new int[3];

    public Monitor(int secondsPerColumn)
    {
        if (secondsPerColumn < 1) throw new ArgumentException("Масштаб должен быть положительным.");
        seconds = secondsPerColumn;
    }

    public void Add(int cpu, int ram, int temp)
    {
        sums[0] += cpu;
        sums[1] += ram;
        sums[2] += temp;
        count++;
        if (count < seconds) return;
        for (int row = 0; row < sums.Length; row++)
        {
            for (int column = 0; column < Columns - 1; column++)
                history[row, column] = history[row, column + 1];
            int average = (int)Math.Round((double)sums[row] / count);
            history[row, Columns - 1] = average;
            sums[row] = 0;
        }
        count = 0;
        if (used < Columns) used++;
    }

    public string GetGraph(int row)
    {
        int first = Columns - used;
        string graph = new string('.', first);
        for (int column = first; column < Columns; column++)
            graph += HeightSymbol(history[row, column]);
        return graph;
    }

    public static string RenderGraph(int[] values)
    {
        int shown = Math.Min(Columns, values.Length);
        string text = new string('.', Columns - shown);
        for (int i = values.Length - shown; i < values.Length; i++)
            text += HeightSymbol(values[i]);
        return text;
    }

    static char HeightSymbol(int value)
    {
        string heights = "▁▂▃▄▅▆▇█";
        value = Math.Clamp(value, 0, 100);
        return heights[value * 7 / 100];
    }

    public static string RenderCurrent(int value)
    {
        int filled = (int)Math.Round(Math.Clamp(value, 0, 100) / 5.0);
        return new string('#', filled) + new string('.', Columns - filled);
    }
}
