using System.Windows.Controls;

namespace H.Tools.Wpf;

public static class DataExtend
{
    public static string[] GetColumns(this DataGrid dg)
    {
        var result = new string[dg.Columns.Count];
        for (var i = 0; i < dg.Columns.Count; i++)
        {
            result[i] = (dg.Columns[i].Header as string) ?? "";
        }
        return result;
    }
}
