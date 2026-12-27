using Inverse.Domain;
using Xunit;

namespace Inverse.Tests;

public class LayoutDefinitionTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SelfReferenceLoopsOutsideTheTable(bool sourceFirst)
    {
        var table = new Table { Name = "Employee", Left = 70, Top = 40 };
        var target = new PrimaryKey { Name = "id" };
        var source = new ForeignKey { Name = "manager_id", RelatedTable = table.Name, RelatedColumn = target.Name };
        if (sourceFirst)
            table.AddColumns(source, target);
        else
            table.AddColumns(target, new Column { Name = "name" }, source);

        var line = LayoutDefinition.GetRightSideRelationship(source, target);

        var bendX = line[1].X;
        Assert.InRange(bendX, table.Right + 1, table.Right + Table.MARGIN - 1);
        Assert.Equal(new[]
        {
            (table.Right, source.Middle), (bendX, source.Middle),
            (bendX, source.Middle), (bendX, target.Middle),
            (bendX, target.Middle), (table.Right, target.Middle)
        }, line);
    }

    [Fact]
    public void SameColumnReferenceHasTwoDistinctEndpoints()
    {
        var key = new ForeignPrimaryKey { Name = "id" };
        new Table { Name = "Employee" }.AddColumn(key);

        var line = LayoutDefinition.GetRightSideRelationship(key, key);

        Assert.NotEqual(line[0].Y, line[^1].Y);
        Assert.All(line, point => Assert.InRange(point.Y, key.Top, key.Bottom));
    }

    [Fact]
    public void SeparateTablesStillConnectAtTheMidpointOfTheGap()
    {
        var source = new ForeignKey { Name = "department_id" };
        var target = new PrimaryKey { Name = "id" };
        new Table { Name = "Employee" }.AddColumn(source);
        new Table { Name = "Department", Left = source.Right + 60 }.AddColumn(target);

        var line = LayoutDefinition.GetRightSideRelationship(source, target);

        Assert.Equal((source.Right, source.Middle), line[0]);
        Assert.Equal(source.Right + 30, line[1].X);
        Assert.Equal((target.Left, target.Middle), line[^1]);
    }
}