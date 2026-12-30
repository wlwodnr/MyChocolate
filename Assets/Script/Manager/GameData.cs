[System.Serializable]
public class GameDataBase
{
    public string Id;
}

[System.Serializable]
public class Default : GameDataBase
{
    public string aaa;
    public int bbb;
}

[System.Serializable]
public class IngredientData : GameDataBase
{
    public string Name;
    public string IconAddress;
    public float GrindTime;
}
