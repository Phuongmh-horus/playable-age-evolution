using GamePlay.ComponentSystems;
using GamePlay.Items;

public class TowerZone : ItemUnit
{
    protected override void HandleWheelCollision()
    {
        // TowerZone holds the platform mesh, so it should not despawn
        // when the wheel touches it after the towers above are destroyed.
    }

    protected override void HandleNonWheelCollision(IAttacker source)
    {
        // Ignore combat hits; only the spawned content on top is meant to be destroyable.
    }
}
