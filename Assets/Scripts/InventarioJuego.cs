using UnityEngine;

public static class InventarioJuego
{
    public static void AgregarItem(string nombreItem)
    {
        PlayerPrefs.SetInt("Item_" + nombreItem, 1);
    }

    public static bool TieneItem(string nombreItem)
    {
        return PlayerPrefs.GetInt("Item_" + nombreItem, 0) == 1;
    }
}