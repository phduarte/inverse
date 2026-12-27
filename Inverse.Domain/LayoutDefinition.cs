using System.Collections.Generic;

namespace Inverse.Domain;

public static class LayoutDefinition
{
    public static class Chars
    {
        public const int WIDTH = 9;
    }

    public static List<(int X, int Y)> GetRightSideRelationship(IColumn source, IColumn target)
    {
        var selfReference = source.Table == target.Table;
        var endX = selfReference ? target.Right : target.Left;
        var bendX = selfReference
            ? source.Right + Column.HEIGHT
            : source.Right + (endX - source.Right) / 2;

        // A column can even reference itself. Keep its two endpoints distinct.
        var offset = selfReference && source.Middle == target.Middle ? Column.HEIGHT / 4 : 0;
        var startY = source.Middle + offset;
        var endY = target.Middle - offset;

        return new()
        {
            (source.Right, startY), (bendX, startY),
            (bendX, startY), (bendX, endY),
            (bendX, endY), (endX, endY)
        };
    }
}