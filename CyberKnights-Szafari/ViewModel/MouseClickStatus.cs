namespace CyberKnights_Szafari.ViewModel
{
    /// <summary>
    /// Leírja, hogy a következő kattintáskor milyen műveletet kell végrehajtani.
    /// </summary>
    public enum MouseClickStatus
    {
        None,
        AddBush,
        AddFlower1,
        AddFlower2,
        AddFlower3,
        AddGrass,
        AddTree,
        AddWater,
        RoadStart, //Kiválaszottuk, hogy utat szeretnénk rajzolni, és készen állunk arra, hogy elkezdjük a rajzolást
        RoadMove //Éppen rajzoljuk az utat
    }
}
