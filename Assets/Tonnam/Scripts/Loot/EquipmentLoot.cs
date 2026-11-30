public class EquipmentLoot : Loot
{
    protected override void OnCollect(Player player)
    {
        // TODO: implement equipment collection logic
        EquipmentManager.EquipmentSelectPopup();
    }
}
