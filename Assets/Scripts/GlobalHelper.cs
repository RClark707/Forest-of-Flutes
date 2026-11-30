using UnityEngine;

public static class GlobalHelper
{
    // these functions can be used generically

    public static string GenerateUniqueID(GameObject obj)
    {
        return $"{obj.scene.name}_{obj.transform.position.x}_{obj.transform.position.y}"; //Chest_3_4
    }
}
