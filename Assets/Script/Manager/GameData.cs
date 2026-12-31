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

// 비율로 정하는 초콜릿 레시피. Recipe가 비어 있으면 맞는 레시피가 없을 때의 결과물이다.
[System.Serializable]
public class ChocolateData : GameDataBase
{
    public string Name;
    public string BarAddress;
    public string MoldAddress;
    public string DropAddress;
    // 레시피와 어긋나도 허용하는 비율. 0.15면 전체의 15%까지 달라도 된다.
    public float Tolerance;
    public System.Collections.Generic.List<RecipeIngredientData> Recipe;
}

// 레시피에 들어가는 재료 하나. Amount는 다른 재료와의 비율이다.
[System.Serializable]
public class RecipeIngredientData
{
    public string IngredientId;
    public float Amount;
}
