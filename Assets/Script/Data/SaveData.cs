namespace MyChocolate
{
    // 파일에 저장하는 진행 상태. 처음 시작하는 값은 각 기능의 Model에서 정한다.
    [System.Serializable]
    public class SaveData
    {
        public int Day = DayModel.StartDay;
        public int Money = MoneyModel.StartMoney;
        // 그날 영업을 마쳤는지 여부. true면 영업 종료 화면부터 이어서 시작한다.
        public bool IsClosed;
        // 영업 종료 화면에 다시 보여 줄 오늘의 기록.
        public int StartMoney;
        public int CustomerCount;
        public int SalesMoney;
    }
}
