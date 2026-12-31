namespace MyChocolate
{
    // 멜란저의 완성된 내용물을 초콜릿으로 바꾸고 만든 초콜릿을 관리한다.
    public sealed class ChocolateService
    {
        private readonly MelangerService _melangerService;

        public ChocolateViewModel ViewModel { get; }

        public ChocolateService(ChocolateViewModel viewModel, MelangerService melangerService)
        {
            ViewModel = viewModel;
            _melangerService = melangerService;
        }

        /// <summary>멜란저의 내용물 1로 초콜릿 하나를 만든다. 만들 수 없으면 false를 반환한다.</summary>
        public bool MakeChocolate()
        {
            // 마지막 하나를 퍼내면 멜란저가 비므로 바탕 재료를 먼저 확인한다.
            string mainIngredientId = _melangerService.ViewModel.MainIngredientId;
            if (!_melangerService.PourChocolate())
                return false;

            return ViewModel.AddChocolate(mainIngredientId);
        }
    }
}
