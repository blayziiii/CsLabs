using System.Text;
public static class StringExtensions
{
    public static void AppendGameEvent(
        this StringBuilder builder,
        int step,
        int x,
        int y,
        string message)
    {
        builder.AppendLine($"Ход {step} | ({x}, {y}) | {message}");
    }
}
