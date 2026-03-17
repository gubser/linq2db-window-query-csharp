using System;
using System.Linq;
using LinqToDB;
using LinqToDB.Data;
using LinqToDB.DataProvider.PostgreSQL;
using LinqToDB.Mapping;
using NodaTime;
using Npgsql;
using NUnit.Framework;

namespace LinqToDBQueryTests;

public class MyDataConnection : DataConnection
{
    public MyDataConnection(DataOptions dataOptions)
        : base(dataOptions) { }
}

public class MyEntity
{
    [Column("id")]
    public int TemplateId { get; set; }

    [Column("parent_id")]
    public int ParentId { get; set; }

    [Column("date", DataType = DataType.Date)]
    public LocalDate ValidFrom { get; set; }
}

public static class DateIntervalSql
{
    [Sql.Expression("{0} @> {1}", PreferServerSide = true)]
    public static bool Contains(DateInterval d, LocalDate e)
    {
        return d.Contains(e);
    }
}

[TestFixture]
public class Tests
{
    private DataOptions dataOptions;

    [SetUp]
    public void Setup()
    {
        // Setup expression mappings
        LinqToDB.Linq.Expressions.MapMember<DateInterval, LocalDate, bool>(
            (dateInterval, date) => dateInterval.Contains(date),
            (dateInterval, date) => DateIntervalSql.Contains(dateInterval, date)
        );

        // Setup data options
        string connectionString =
            "Host=postgres;Port=5432;Username=postgres;Password=postgres;Database=postgres;Include Error Detail=true";

        var dataSource = new NpgsqlDataSourceBuilder(connectionString).UseNodaTime().Build();

        var dataProvider = PostgreSQLTools.GetDataProvider(connectionString: connectionString);

        var mappingSchema = new MappingSchema();
        mappingSchema.AddScalarType(typeof(LocalDate));
        mappingSchema.AddScalarType(typeof(DateInterval));

        dataOptions = new DataOptions()
            .UseConnectionFactory(dataProvider, _ => dataSource.CreateConnection())
            .UseMappingSchema(mappingSchema);
    }

    [Test]
    public void TestSimple()
    {
        using var conn = new MyDataConnection(dataOptions);
        var table = conn.CreateTempTable(
            "my_entities",
            [
                new MyEntity
                {
                    TemplateId = 1,
                    ParentId = 1,
                    ValidFrom = new LocalDate(2026, 3, 15),
                },
                new MyEntity
                {
                    TemplateId = 2,
                    ParentId = 1,
                    ValidFrom = new LocalDate(2026, 3, 16),
                },
                new MyEntity
                {
                    TemplateId = 3,
                    ParentId = 1,
                    ValidFrom = new LocalDate(2026, 4, 17),
                },
            ]
        );

        var dateInterval = new DateInterval(new LocalDate(2026, 3, 1), new LocalDate(2026, 3, 31));

        int count = table.Where(d => Sql.Parameter(dateInterval).Contains(d.ValidFrom)).Count();

        Assert.That(count, Is.EqualTo(2));
    }

    [Test]
    public void TestWindow()
    {
        using var conn = new MyDataConnection(dataOptions);
        var table = conn.CreateTempTable(
            "my_entities",
            [
                new MyEntity
                {
                    TemplateId = 1,
                    ParentId = 1,
                    ValidFrom = new LocalDate(2026, 3, 15),
                },
                new MyEntity
                {
                    TemplateId = 2,
                    ParentId = 1,
                    ValidFrom = new LocalDate(2026, 3, 16),
                },
                new MyEntity
                {
                    TemplateId = 3,
                    ParentId = 1,
                    ValidFrom = new LocalDate(2026, 4, 17),
                },
            ]
        );

        var dateInterval = new DateInterval(new LocalDate(2026, 3, 1), new LocalDate(2026, 3, 31));

        var cte = table
            .Select(d => new
            {
                ValidUntilExcludingEnd = Sql
                    .Ext.Lead<LocalDate?>(d.ValidFrom)
                    .Over()
                    .PartitionBy(d.ParentId)
                    .OrderBy(d.ValidFrom)
                    .ToValue(),
                Template = d,
            })
            .AsCte("activity_templates_with_valid_until");

        var count = cte.Where(d => Sql.Parameter(dateInterval).Contains(d.Template.ValidFrom))
            .Count();

        Assert.That(count, Is.EqualTo(2));
    }
}
