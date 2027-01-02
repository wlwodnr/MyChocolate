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
    // 레시피북에 쓰는 작은 그림. 레시피에 들어가는 재료에만 필요하다.
    public string SmallIconAddress;
    public float GrindTime;
    // 한 번 넣을 때마다 드는 재화.
    public int Price;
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
    // 레시피북의 그래프에 보여 주는 맛의 정도. 0부터 5까지다.
    public int Bitterness;
    public int Sweetness;
    // 레시피를 쓸 수 있게 되는 날. 1이면 첫날부터 쓸 수 있다.
    public int UnlockDay;
    public System.Collections.Generic.List<RecipeIngredientData> Recipe;
}

// 하루 영업 설정. OpenTime은 손님을 받는 시간(초)이다.
[System.Serializable]
public class DayData : GameDataBase
{
    public float OpenTime;
}

// 가게에 오는 손님. 표정 그림과 초콜릿을 받았을 때의 대사를 정한다.
[System.Serializable]
public class CustomerData : GameDataBase
{
    public string Name;
    public string IdleAddress;
    public string BlinkAddress;
    public string HappyAddress;
    public string SadAddress;
    public string SulkyAddress;
    public string HappyText;
    public string SadText;
}

// 손님의 주문 하나. Text는 손님이 말하는 모호한 요청이고 ChocolateId가 정답이다.
[System.Serializable]
public class OrderData : GameDataBase
{
    public string CustomerId;
    public string Text;
    // 다시 물었을 때 들려주는 더 정확한 설명.
    public string DetailText;
    public string ChocolateId;
    // 원하는 초콜릿을 주었을 때와 다른 초콜릿을 주었을 때의 보상.
    public int Reward;
    public int FailReward;
}

// 레시피에 들어가는 재료 하나. Amount는 다른 재료와의 비율이다.
[System.Serializable]
public class RecipeIngredientData
{
    public string IngredientId;
    public float Amount;
}

[System.Serializable]
public class SoundData : GameDataBase
{
    public string Address;
    public int Volume;
}
