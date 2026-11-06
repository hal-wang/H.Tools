using H.Tools.Data;
using Microsoft.Data.Sqlite;

namespace H.Tools.UnitTest;

[TestClass]
public class DbQueryTest
{
    [TestMethod]
    public async System.Threading.Tasks.Task ExecuteNonQueryAsync()
    {
        using var con = new SqliteConnection($"Data Source=./test.db;Cache=2");
        await con.OpenAsync();
        await con.ExecuteNonQueryAsync("SELECT * FROM sqlite_master");
    }

    [TestMethod]
    public async System.Threading.Tasks.Task ExecuteQueryAsync()
    {
        using var con = new SqliteConnection($"Data Source=./test.db;Cache=2");
        await con.OpenAsync();
        var dt = await con.ExecuteQueryAsync("SELECT * FROM sqlite_master");
        Assert.IsNotNull(dt);
    }

    [TestMethod]
    public async System.Threading.Tasks.Task ExecuteScalarAsync()
    {
        using var con = new SqliteConnection($"Data Source=./test.db;Cache=2");
        await con.OpenAsync();

        var str = await con.ExecuteScalarAsync<string?>("SELECT 'abc'");
        Assert.AreEqual("abc", str);

        str = await con.ExecuteScalarAsync<string?>("SELECT '1' as T");
        Assert.AreEqual("1", str);

        str = await con.ExecuteScalarAsync<string?>("SELECT NULL");
        Assert.IsNull(str);
    }

    [TestMethod]
    public async System.Threading.Tasks.Task ExecuteScalarWithArgsAsync()
    {
        using var con = new SqliteConnection($"Data Source=./test.db;Cache=2");
        await con.OpenAsync();

        var count = await con.ExecuteScalarAsync<int>("SELECT @TestCount", new
        {
            @TestCount = 2
        });
        Assert.AreEqual(2, count);
    }

    [TestMethod]
    public async System.Threading.Tasks.Task ExecuteMultiQueryAsync()
    {
        using var con = new SqliteConnection($"Data Source=./test.db;Cache=2");
        await con.OpenAsync();
        var dts = await con.ExecuteMultiQueryAsync("""
            SELECT 1 as T;
            SELECT 1 as T union all select 2;
            SELECT 1 as T union all select 2 union all select 3;
            """);
        Assert.IsNotNull(dts);
        Assert.AreEqual(3, dts.Count);
        Assert.AreEqual(1, dts[0].Rows.Count);
        Assert.AreEqual(2, dts[1].Rows.Count);
        Assert.AreEqual(3, dts[2].Rows.Count);
    }
}
