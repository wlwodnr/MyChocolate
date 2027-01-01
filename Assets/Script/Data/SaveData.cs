namespace MyChocolate
{
    // 파일에 저장하는 진행 상태. 처음 시작하는 값은 각 기능의 Model에서 정한다.
    [System.Serializable]
    public class SaveData
    {
        public int Day = DayModel.StartDay;
        public int Money = MoneyModel.StartMoney;
    }
}
