# MyChocolate Unity 프로젝트

Unity 프로젝트 폴더가 Git 저장소 루트다.

- ProjectSettings/ProjectVersion.txt에서 6000.7.1f1 확인. QualitySettings.asset의 파이프라인 GUID가 Assets/Settings/UniversalRP.asset과 일치한다. 2D 렌더러와 기본 카메라 및 Global Light 2D가 있다.
- Packages/manifest.json과 packages-lock.json에 URP 17.7.0, uGUI 2.7.0, Input System 6.7.0, Test Framework 1.9.0이 있다. ProjectSettings.asset의 activeInputHandler는 1이다.
- EditorBuildSettings.asset에는 Assets/Scenes/SampleScene.unity만 등록돼 있다. 시작 시점에 템플릿과 TutorialInfo 외 게임 코드, 자체 asmdef, 테스트, 네트워크 사용은 발견되지 않았다.
- Unity MCP 도구는 연결되지 않았다. 설치된 에디터의 배치 실행으로 컴파일 및 검증한다. 배포 대상 플랫폼은 미정이다.
- 멜란저 기능은 Assets/Melanger의 C# 모델과 상태 패턴, ViewModel, SpriteRenderer 및 별도 uGUI 데모를 사용한다. Editor 하위 도구는 에디터 전용 어셈블리에 포함된다. 빌드 목록은 자동 변경하지 않는다.
