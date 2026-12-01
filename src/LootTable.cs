using System;
using System.Collections.Generic;

namespace LaserGun
{
    // The game builds the weight table for items lying on room floors (ItemManager.groundItemWeights) in
    // ItemManager.Init, before ModLoader.LoadAll adds the Workshop items. Workshop items are appended to
    // lootItemList_Room after the table is built, so they have no weight and never spawn on floors.
    // Rebuilding the table once the mods are loaded gives them their normal chance.
    internal static class LootTable
    {
        internal static void Refresh(string when, ICollection<string> ourGuids)
        {
            var im = ItemManager.instance;
            if (im == null) { PLog.Debug($"Loot table ({when}): ItemManager not ready."); return; }
            var list = im.lootItemList_Room;
            if (list == null) return;
            var weights = im.groundItemWeights;
            int before = weights == null ? 0 : weights.Length;
            if (before == list.Count) { PLog.Debug($"Loot table ({when}): already covers all {list.Count} floor items."); return; }

            im.InitializeLootTable();

            weights = im.groundItemWeights;
            float total = im.groundItemTotalWeight;
            int mods = 0;
            var ours = new List<string>();
            for (int i = 0; i < list.Count; i++)
            {
                var a = list[i];
                if (a == null) continue;
                if (!string.IsNullOrEmpty(a.modGuid)) mods++;
                if (ourGuids != null && a.modGuid != null && ourGuids.Contains(a.modGuid) && weights != null && i < weights.Length && total > 0f)
                    ours.Add($"{a.name} {weights[i] / total * 100f:0.###}%");
            }
            PLog.Info($"Loot table ({when}): rebuilt floor loot, {before} -> {list.Count} items ({mods} from mods)." +
                      (ours.Count > 0 ? " Our items per floor roll: " + string.Join(", ", ours) : ""));
        }
    }
}
