namespace sem_1_lab_08_map_editor_tests;
using sem_1_lab_08_map_editor;
using NUnit.Framework;

public class MapTests
{
    [Test]
    public void Restore_ReturnsSavedPlayerPosition()
    {
        var map = new Map("map.txt");
        Position originalPosition = map.Player.Position;
        map.CreateSnapshot();
        map.MovePlayer(new Position(2, 2));
        map.RestoreSnapshot();
        Assert.That(map.Player.Position, Is.EqualTo(originalPosition));
    }
} 