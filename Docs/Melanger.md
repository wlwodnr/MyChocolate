# 멜란저 실행과 재사용

Unity 6000.7.1f1에서 **MyChocolate → Open Melanger Demo**를 선택하거나 Assets/Melanger/MelangerDemo.unity를 연 뒤 Play를 누른다. UI는 재생할 때 생성된다. 데모는 빌드 목록에 추가하지 않았다.

## 직접 확인하기

1. 처음 용량은 60%다. 닙스 42와 설탕 18이 들어 있어 카카오 비율이 70%로 나온다.
2. 10% 버튼을 선택한 상태에서 분유를 한 번 넣는다. 1.3초 후 용량 70%, 닙스 60%, 설탕 25.7%, 분유 14.3%가 되며 밀크로 바뀐다.
3. 비우고 카카오버터, 설탕, 분유를 10씩 넣으면 화이트가 된다. 견과류를 더하면 이름에 표시된다.
4. 자동 진행을 켜면 4초마다 다음 단계로 넘어간다. 정제 단계에서 계속 돌아간다. 일시 정지, 한 프레임 진행, 좌우 롤러와 내용물 고정을 각각 시험할 수 있다.

버튼의 1, 5, 10%는 전체 용기 기준이다. 부족하면 남은 용량만 예약한다. 용량 조절은 미반영 투입과 입자를 지우고 배합 비율을 유지한다. 빈 용기에서 용량을 높이면 다크 예시로 채운다. 예시 선택은 현재 배합을 교체한다. 재생을 끝내면 배합은 저장되지 않는다. 배합 판정과 가공 완료는 독립적이다.

## 게임에 연결하기

Assets/Melanger/Melanger.prefab을 씬에 배치한다. 본체에는 데모 UI가 포함되지 않는다. 아래처럼 MelangerMachine 참조를 받아 사용한다.

```csharp
var vm = machine.Model;
vm.Clear();
vm.Add(Ingredient.Nibs, 35);
vm.Add(Ingredient.Sugar, 15);
vm.SetAutomatic(true);
```

MelangerMachine이 매 프레임 시간을 전달한다. VM.Changed 이벤트를 구독해 Batch.Kind, Batch.Tone, Batch.Cocoa, Batch.Ratio(Ingredient.Powder), Batch.Ready, Stage를 읽는다. 화면이 비활성화될 때 구독을 해제한다. 배합 조건은 ChocolateBatch.cs, 타이밍은 MelangerViewModel.cs에 있다. 웹판 recipes.js와 별도 구현이므로 규칙을 수정할 때 둘 다 맞춘다.

## 아트와 검증

- 픽셀 원본은 상위 작업 폴더의 pixel-studio/art/melanger에 있다. 수정 후 상위 작업 폴더에서 `pixel-studio/.venv/Scripts/python.exe pixel-studio/export_unity.py`로 Art/Melanger.bytes 및 Preview.png를 갱신한다. 이 과정은 원본 시트의 픽셀 순서와 번호를 패킹한다. Unity 실행에는 Python과 브라우저가 필요 없다.
- **MyChocolate → Validate Melanger**는 배합, 용량, 시간 처리, 기준 프레임 일치 여부를 검사한다. MelangerPlayCheck.Run은 별도의 Unity 배치 실행 전용이다.
- 데모는 Windows의 맑은 고딕 등 운영체제 글꼴을 사용한다. 다른 플랫폼에 배포할 때 한국어 글꼴 지원을 확인한다.
