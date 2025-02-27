namespace CyberKnights_Szafari.ViewModel
{
    /// <summary>
    /// Leírja, hogy a következő kattintáskor milyen műveletet kell végrehajtani.
    /// </summary>
    public enum MouseClickStatus
    {
        None,
        PlaceEntity,
        Panning,
        RoadStart, //Kiválaszottuk, hogy utat szeretnénk rajzolni, és készen állunk arra, hogy elkezdjük a rajzolást
        RoadMove //Éppen rajzoljuk az utat
    }
}
