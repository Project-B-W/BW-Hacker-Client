# 흑백해커 구현 작업 로그

이 문서는 `BLACK_WHITE_HACKER_IMPLEMENTATION_PLAN.md`의 단계별 구현 결과를 기록한다.

---

## Step 1. GameScene 생성

완료일: 2026-06-01

구현 내용:

- `Assets/Scenes/GameScene.unity`를 생성했다.
- `Assets/Scenes/GameScene.unity.meta`를 생성했다.
- `ProjectSettings/EditorBuildSettings.asset`의 빌드 씬을 `Assets/Scenes/GameScene.unity`로 변경했다.
- `GameScene` 루트에 `Main Camera`, `Global Light 2D`, `GameManager`를 배치했다.
- `Main Camera`는 orthographic 상태를 유지했다.
- `Main Camera` 배경색을 흰색으로 설정했다.

검증 내용:

- `EditorBuildSettings.asset`에서 `GameScene` 경로와 GUID 등록을 확인했다.
- `GameScene.unity` 안에 `Main Camera`, `Global Light 2D`, `GameManager`가 존재하는지 확인했다.
- `Main Camera`의 배경색이 흰색인지 확인했다.
- Unity `6000.3.16f1` 배치 모드로 프로젝트를 열어 `GameScene.unity` 임포트가 성공하는지 확인했다.

비고:

- Unity 배치 모드 로그에 Licensing 관련 메시지는 있었지만, 프로젝트 임포트와 종료는 정상 처리됐다.

---

## Step 2. 격자 배경 구현

완료일: 2026-06-01

구현 내용:

- `Assets/Scripts` 폴더를 생성했다.
- `Assets/Scripts/World` 폴더를 생성했다.
- `Assets/Scripts/World/GridBackground.cs`를 추가했다.
- `GridBackground`는 런타임 `Awake()`에서 `LineRenderer` 기반 격자를 생성한다.
- 격자 기본값은 가로 20칸, 세로 12칸, 칸 크기 1, 선 두께 0.015다.
- 격자 선 색상은 연한 회색 `{r: 0.86, g: 0.86, b: 0.86, a: 1}`로 설정했다.
- 격자 선 머티리얼은 하나만 생성하고 모든 `LineRenderer`가 공유하도록 했다.
- `GameScene` 루트에 `GridBackground` 오브젝트를 추가했다.
- `GridBackground` 오브젝트에 `GridBackground` 컴포넌트를 연결했다.

검증 내용:

- `GridBackground.cs`에 `LineRenderer` 생성 로직이 있는지 확인했다.
- `GameScene.unity`에 `GridBackground` 오브젝트가 존재하는지 확인했다.
- `GameScene.unity`의 `GridBackground` 컴포넌트가 `GridBackground.cs` GUID를 참조하는지 확인했다.
- Unity `6000.3.16f1` 배치 모드로 프로젝트를 열어 스크립트 컴파일을 확인했다.
- `Assembly-CSharp.dll` 컴파일 성공과 Unity 배치 모드 종료 코드 `0`을 확인했다.

비고:

- 현재 격자는 Play 실행 시 생성되는 런타임 오브젝트다.
- 에디터 Scene 뷰에 저장된 자식 라인 오브젝트를 두지 않아 씬 파일 변경량을 줄였다.

---

## Step 3. 플레이어 생성

완료일: 2026-06-01

구현 내용:

- `Assets/Scripts/Core` 폴더를 생성했다.
- `Assets/Scripts/Data` 폴더를 생성했다.
- `Assets/Scripts/UI` 폴더를 생성했다.
- `Assets/Scripts/Data/PlayerData.cs`를 추가했다.
- `PlayerData`에 개인정보 파일 수, 보유 파일 수, 다크웹 점수를 저장하도록 했다.
- `Assets/Scripts/Core/GameManager.cs`를 추가했다.
- `GameManager`가 게임 시작 시 플레이어 데이터를 초기화하도록 했다.
- 플레이어 초기값은 개인정보 파일 5개, 보유 파일 0개, 다크웹 점수 0점이다.
- 기존 `GameScene`의 `GameManager` 오브젝트에 `GameManager` 컴포넌트를 연결했다.
- `Assets/Scripts/World/PlayerActor.cs`를 추가했다.
- `PlayerActor`는 런타임에 원형 Sprite를 생성해 플레이어를 원형으로 표시한다.
- `GameScene` 루트에 `Player` 오브젝트를 추가했다.
- `Player` 오브젝트에 `SpriteRenderer`와 `PlayerActor` 컴포넌트를 연결했다.
- `Assets/Scripts/UI/HudView.cs`를 추가했다.
- `HudView`는 상단에 `개인정보 파일`, `보유 파일`, `다크웹 점수`를 한국어로 표시한다.
- 기존 `GameScene`의 `GameManager` 오브젝트에 `HudView` 컴포넌트를 연결했다.

검증 내용:

- `GameManager.cs`에서 `PlayerData`가 초기값 5, 0, 0으로 생성되는지 확인했다.
- `PlayerData.cs`에 개인정보 파일 수, 보유 파일 수, 다크웹 점수 속성이 있는지 확인했다.
- `PlayerActor.cs`에 원형 Sprite 생성 로직과 `SpriteRenderer` 설정 로직이 있는지 확인했다.
- `HudView.cs`가 `GameManager.Instance.PlayerData`를 읽어 상단 HUD 문자열을 표시하는지 확인했다.
- `GameScene.unity`에 `Player` 오브젝트가 존재하는지 확인했다.
- `GameScene.unity`의 `GameManager` 오브젝트가 `GameManager`와 `HudView` 컴포넌트를 참조하는지 확인했다.
- `GameScene.unity`의 `Player` 오브젝트가 `PlayerActor` 컴포넌트를 참조하는지 확인했다.
- Unity `6000.3.16f1` 배치 모드로 프로젝트를 열어 스크립트 컴파일을 확인했다.
- `Assembly-CSharp.dll` 컴파일 성공과 Unity 배치 모드 종료 코드 `0`을 확인했다.

비고:

- HUD는 v0.1 프로토타입 속도를 위해 Unity `OnGUI`로 구현했다.
- 이후 Step 11에서 정식 Canvas 기반 HUD가 필요하면 `HudView` 내부만 교체하면 된다.
- 플레이어 원형은 별도 이미지 에셋 없이 런타임 생성 Sprite로 처리했다.

---

## Step 4. 더미 플레이어 생성

완료일: 2026-06-01

구현 내용:

- `Assets/Scripts/World/DummyPlayerActor.cs`를 추가했다.
- `DummyPlayerActor`는 런타임에 원형 Sprite를 생성해 더미 플레이어를 원형으로 표시한다.
- 더미 플레이어 색상은 플레이어와 구분되도록 파란색 계열로 설정했다.
- `DummyPlayerActor`에는 이동, 수집, 공격, 업그레이드 같은 행동 로직을 넣지 않았다.
- `GameManager`에 `DummyPlayerData`를 추가했다.
- 더미 플레이어 초기 개인정보 파일 수를 5개로 초기화했다.
- `GameScene` 루트에 `DummyPlayer` 오브젝트를 추가했다.
- `DummyPlayer` 오브젝트에 `SpriteRenderer`와 `DummyPlayerActor` 컴포넌트를 연결했다.
- `DummyPlayer` 위치는 플레이어와 구분되도록 `{x: 3, y: 0, z: 0}`에 배치했다.

검증 내용:

- `GameManager.cs`에서 `DummyPlayerData`가 개인정보 파일 5개로 생성되는지 확인했다.
- `DummyPlayerActor.cs`에 시각 표시용 `Awake()`와 원형 Sprite 생성 로직만 있는지 확인했다.
- `DummyPlayerActor.cs`에 `Update()` 같은 행동 루프가 없는지 확인했다.
- `GameScene.unity`에 `DummyPlayer` 오브젝트가 존재하는지 확인했다.
- `GameScene.unity`의 `DummyPlayer` 오브젝트가 `DummyPlayerActor` 컴포넌트를 참조하는지 확인했다.
- `DummyPlayer` 위치와 루트 순서를 확인했다.
- Unity `6000.3.16f1` 배치 모드로 프로젝트를 열어 스크립트 컴파일을 확인했다.
- `Assembly-CSharp.dll` 컴파일 성공과 Unity 배치 모드 종료 코드 `0`을 확인했다.

비고:

- 현재 더미 플레이어는 해킹 대상 역할을 위한 표시와 데이터만 가진다.
- 실제 클릭 처리와 해킹 UI 연결은 Step 9~10에서 구현한다.

## Step 5. 파일 생성 시스템 구현

완료일: 2026-06-01

구현 내용:

- `Assets/Scripts/Data/CollectedFile.cs`를 추가했다.
- `CollectedFile`은 파일 가치 `Value`와 파일 크기 `Size`를 가진다.
- `Assets/Scripts/World/FileObject.cs`를 추가했다.
- `FileObject`는 런타임에 사각형 Sprite를 생성해 파일을 사각형으로 표시한다.
- `FileObject`는 이후 다운로드 클릭 처리를 위해 `BoxCollider2D`를 요구하도록 했다.
- `FileObject.Initialize()`에서 생성된 파일 데이터를 연결하고 오브젝트 이름에 가치와 크기를 반영하도록 했다.
- `Assets/Scripts/World/FileSpawner.cs`를 추가했다.
- `FileSpawner`는 3초마다 파일 생성을 시도한다.
- `FileSpawner`는 월드에 존재하는 파일이 10개 이상이면 새 파일을 생성하지 않는다.
- 생성되는 파일의 가치는 5~10 범위에서 랜덤 지정한다.
- 생성되는 파일의 크기는 1~3 범위에서 랜덤 지정한다.
- 파일 생성 위치는 화면 중앙 영역 안에서 랜덤 지정한다.
- `GameScene` 루트에 `FileSpawner` 오브젝트를 추가했다.
- `FileSpawner` 오브젝트에 `FileSpawner` 컴포넌트를 연결했다.

검증 내용:

- `CollectedFile.cs`에 `Value`, `Size` 속성이 있는지 확인했다.
- `FileObject.cs`가 `SpriteRenderer`와 `BoxCollider2D`를 요구하는지 확인했다.
- `FileObject.cs`가 공유 사각형 Sprite를 생성해 파일 오브젝트에 적용하는지 확인했다.
- `FileSpawner.cs`의 생성 간격이 3초인지 확인했다.
- `FileSpawner.cs`의 최대 파일 수가 10개인지 확인했다.
- `FileSpawner.cs`의 파일 가치 범위가 5~10인지 확인했다.
- `FileSpawner.cs`의 파일 크기 범위가 1~3인지 확인했다.
- `GameScene.unity`에 `FileSpawner` 오브젝트가 존재하는지 확인했다.
- `GameScene.unity`의 `FileSpawner` 오브젝트가 `FileSpawner` 컴포넌트를 참조하는지 확인했다.
- Unity `6000.3.16f1` 배치 모드로 프로젝트를 열어 스크립트 컴파일을 확인했다.
- `Assembly-CSharp.dll` 컴파일 성공과 Unity 배치 모드 종료 코드 `0`을 확인했다.

비고:

- 현재 파일은 생성만 되며 클릭/다운로드 처리는 Step 6에서 구현한다.
- 파일 오브젝트에는 Step 6을 위해 `BoxCollider2D`를 미리 붙였다.
- 파일 Sprite는 별도 이미지 에셋 없이 런타임 생성 Sprite로 처리했다.

---

## Step 6. 다운로드 시스템 구현

완료일: 2026-06-01

구현 내용:

- `Assets/Scripts/Systems` 폴더를 생성했다.
- `Assets/Scripts/Systems/DownloadSystem.cs`를 추가했다.
- `DownloadSystem`은 한 번에 하나의 파일만 다운로드하도록 했다.
- 다운로드 시간은 `파일 크기 * 0.5초`로 계산하도록 했다.
- 다운로드 진행률은 `0~1` 범위의 `Progress`로 노출하도록 했다.
- 다운로드 완료 시 플레이어 데이터에 파일을 추가하도록 했다.
- 다운로드 완료된 월드 파일 오브젝트는 제거하도록 했다.
- `Assets/Scripts/UI/DownloadProgressView.cs`를 추가했다.
- `DownloadProgressView`는 다운로드 중일 때 파일 크기와 진행 바를 표시한다.
- `PlayerData`에 실제 보유 파일 목록 `Inventory`를 추가했다.
- `PlayerData.InventoryFileCount`가 보유 파일 목록 개수를 반환하도록 변경했다.
- `PlayerData.AddFile()`을 추가했다.
- `FileObject.OnMouseDown()`을 추가해 파일 클릭 시 다운로드를 시작하도록 했다.
- 기존 `GameScene`의 `GameManager` 오브젝트에 `DownloadSystem` 컴포넌트를 연결했다.
- 기존 `GameScene`의 `GameManager` 오브젝트에 `DownloadProgressView` 컴포넌트를 연결했다.

검증 내용:

- `PlayerData`가 내부 파일 목록을 가지고 `AddFile()`로 파일을 추가하는지 확인했다.
- `InventoryFileCount`가 파일 목록 개수를 반환하는지 확인했다.
- `FileObject.OnMouseDown()`이 `DownloadSystem.TryStartDownload()`를 호출하는지 확인했다.
- `DownloadSystem`이 중복 다운로드를 막는지 확인했다.
- `DownloadSystem`의 다운로드 시간이 `CurrentFile.Size * 0.5초`인지 확인했다.
- `DownloadSystem`이 다운로드 완료 시 `GameManager.Instance.PlayerData.AddFile()`을 호출하는지 확인했다.
- `DownloadSystem`이 다운로드 완료된 파일 오브젝트를 제거하는지 확인했다.
- `DownloadProgressView`가 다운로드 중일 때만 진행 UI를 표시하는지 확인했다.
- `GameScene.unity`의 `GameManager` 오브젝트가 `DownloadSystem`과 `DownloadProgressView` 컴포넌트를 참조하는지 확인했다.
- Unity `6000.3.16f1` 배치 모드로 프로젝트를 열어 스크립트 컴파일을 확인했다.
- `Assembly-CSharp.dll` 컴파일 성공과 Unity 배치 모드 종료 코드 `0`을 확인했다.

비고:

- 현재 인벤토리는 `PlayerData` 내부 목록으로 먼저 구현했다.
- Step 7에서 `InventorySystem`을 추가하면서 이 책임을 시스템 클래스로 분리할 수 있다.
- 다운로드 UI는 v0.1 프로토타입 속도를 위해 Unity `OnGUI`로 구현했다.

---

## Step 7. 인벤토리 구현

완료일: 2026-06-01

구현 내용:

- `Assets/Scripts/Systems/InventorySystem.cs`를 추가했다.
- `InventorySystem`은 플레이어 보유 파일 추가를 담당한다.
- `InventorySystem.GetFileCount()`를 추가했다.
- `InventorySystem.UploadAllFiles()`를 추가했다.
- `UploadAllFiles()`는 보유 파일 가치 합계를 반환하고 인벤토리를 비운다.
- `PlayerData.ClearInventory()`를 추가했다.
- `DownloadSystem`이 다운로드 완료 시 `PlayerData`를 직접 수정하지 않고 `InventorySystem.AddFile()`을 호출하도록 변경했다.
- 기존 `GameScene`의 `GameManager` 오브젝트에 `InventorySystem` 컴포넌트를 연결했다.

검증 내용:

- `InventorySystem.cs`에 `AddFile()`, `GetFileCount()`, `UploadAllFiles()`가 있는지 확인했다.
- `UploadAllFiles()`가 `PlayerData.Inventory`를 순회해 파일 가치 합계를 계산하는지 확인했다.
- `UploadAllFiles()`가 계산 후 `PlayerData.ClearInventory()`를 호출하는지 확인했다.
- `PlayerData.InventoryFileCount`가 내부 인벤토리 개수를 반환하는지 확인했다.
- `DownloadSystem`이 다운로드 완료 시 `InventorySystem.Instance.AddFile()`을 호출하는지 확인했다.
- `GameScene.unity`의 `GameManager` 오브젝트가 `InventorySystem` 컴포넌트를 참조하는지 확인했다.
- Unity `6000.3.16f1` 배치 모드로 프로젝트를 열어 스크립트 컴파일을 확인했다.
- `Assembly-CSharp.dll` 컴파일 성공과 Unity 배치 모드 종료 코드 `0`을 확인했다.

비고:

- Step 8의 다크웹 업로드는 `InventorySystem.UploadAllFiles()`를 호출하면 된다.
- 인벤토리 실제 저장소는 여전히 `PlayerData` 내부 목록이며, 외부 접근은 `InventorySystem`을 통하도록 정리했다.

---

## Step 8. 다크웹 업로드 구현

완료일: 2026-06-01

구현 내용:

- `Assets/Scripts/Systems/DarkWebSystem.cs`를 추가했다.
- `DarkWebSystem.UploadHeldFiles()`를 추가했다.
- `UploadHeldFiles()`는 `InventorySystem.UploadAllFiles()`를 호출해 보유 파일 전체를 업로드한다.
- 업로드 점수가 0보다 크면 `PlayerData.AddDarkWebScore()`로 다크웹 점수를 증가시킨다.
- `PlayerData.AddDarkWebScore()`를 추가했다.
- `Assets/Scripts/World/SystemObject.cs`를 추가했다.
- `SystemObjectType`에 `Security`, `Hacking`, `DarkWeb` 타입을 정의했다.
- `SystemObject`는 사각형 Sprite와 `BoxCollider2D`를 가진 클릭 가능한 시스템 오브젝트다.
- `SystemObject` 타입이 `DarkWeb`이면 클릭 시 `DarkWebSystem.UploadHeldFiles()`를 호출한다.
- 기존 `GameScene`의 `GameManager` 오브젝트에 `DarkWebSystem` 컴포넌트를 연결했다.
- `GameScene` 루트에 검은색 사각형 `DarkWeb` 오브젝트를 추가했다.
- `DarkWeb` 오브젝트는 하단 영역 `{x: 0, y: -4, z: 0}`에 배치했다.

검증 내용:

- `PlayerData`에 다크웹 점수 증가 메서드가 있는지 확인했다.
- `DarkWebSystem`이 `InventorySystem.UploadAllFiles()`를 호출하는지 확인했다.
- `DarkWebSystem`이 업로드 점수만큼 `PlayerData.AddDarkWebScore()`를 호출하는지 확인했다.
- `SystemObject.OnMouseDown()`이 `DarkWeb` 타입에서만 다크웹 업로드를 호출하는지 확인했다.
- `SystemObject`가 `SpriteRenderer`와 `BoxCollider2D`를 요구하는지 확인했다.
- `GameScene.unity`의 `GameManager` 오브젝트가 `DarkWebSystem` 컴포넌트를 참조하는지 확인했다.
- `GameScene.unity`에 `DarkWeb` 오브젝트가 존재하는지 확인했다.
- `DarkWeb` 오브젝트가 검은색 사각형이며 `SystemObject` 컴포넌트를 참조하는지 확인했다.
- Unity `6000.3.16f1` 배치 모드로 프로젝트를 열어 스크립트 컴파일을 확인했다.
- `Assembly-CSharp.dll` 컴파일 성공과 Unity 배치 모드 종료 코드 `0`을 확인했다.

비고:

- 현재 승리 조건 검사는 Step 12에서 구현한다.
- 보유 파일이 없는 상태에서 다크웹을 클릭하면 업로드 점수 0을 반환하고 점수는 변하지 않는다.

---

## Maintenance. Step 9 전 구조 정리

완료일: 2026-06-01

정리 내용:

- `Assets/Scripts/Core/GameState.cs`를 추가했다.
- `GameManager`에 `State`와 `IsPlaying`을 추가했다.
- 파일 생성, 파일 클릭, 다운로드 시작, 다크웹 업로드, 시스템 오브젝트 클릭이 `Playing` 상태에서만 동작하도록 정리했다.
- `DownloadSystem.CompleteDownload()`에서 `InventorySystem.Instance`가 없을 때 NullReference가 나지 않도록 방어 코드를 추가했다.
- `Assets/Scripts/World/RuntimeSpriteFactory.cs`를 추가해 원형/사각형 런타임 Sprite 생성 중복을 제거했다.
- `DummyPlayerActor`에 `CircleCollider2D`를 추가해 Step 9의 더미 플레이어 클릭 진입을 준비했다.
- 프로젝트가 새 Input System을 사용하므로 `Assets/Scripts/Systems/WorldClickInput.cs`를 추가했다.
- `WorldClickInput`은 마우스 클릭 위치에서 `Physics2D.OverlapCircleAll()`을 수행하고, `FileObject`를 우선 처리한 뒤 `SystemObject`를 처리한다.
- 파일 클릭 판정을 안정화하기 위해 `FileObject`의 `BoxCollider2D` 크기를 명시했다.
- 클릭 대상 콜라이더들은 non-trigger로 정리했다.
- 명세상 해킹 UI는 더미 플레이어 클릭으로 열리므로, 혼란을 주던 하단 `SecuritySystem`, `HackingSystem` 사각형은 제거했다.
- 하단에는 실제 기능이 있는 `DarkWeb` 사각형만 유지했다.

검증 내용:

- `GameManager`에 `GameState.Playing`과 `IsPlaying`이 있는지 확인했다.
- 클릭 입력이 `WorldClickInput`을 통해 새 Input System 기반으로 처리되는지 확인했다.
- 파일 클릭, 다크웹 클릭이 실제 Unity Play 모드에서 동작하는 것을 확인했다.
- `GameScene.unity`에서 `SecuritySystem`, `HackingSystem` 오브젝트가 제거됐는지 확인했다.

비고:

- `WorldClickInput.logClicks`는 현재 켜져 있어 Unity Console에 클릭 좌표와 hit 개수가 출력된다.
- Step 9에서는 `DummyPlayer` 클릭 시 해킹 UI를 여는 흐름을 구현한다.

---

## Step 9~10. 해킹 UI 및 해킹 시스템 구현

완료일: 2026-06-01

구현 내용:

- `Assets/Scripts/Systems/HackingSystem.cs`를 추가했다.
- `HackingSystem`은 게임 시작 시 5칸 흑백 암호를 랜덤 생성한다.
- `HackingSystem.SubmitAttempt()`는 입력과 정답을 위치별로 비교해 `Hit` 또는 `Miss`를 만든다.
- 5칸 모두 `Hit`이면 해킹 성공으로 처리한다.
- 해킹 성공 시 더미 플레이어 개인정보 파일을 1 감소시키고 플레이어 개인정보 파일을 1 증가시킨다.
- 해킹 성공 후 다음 해킹을 위해 암호를 새로 생성한다.
- `Miss`가 하나라도 있으면 해킹 실패로 처리한다.
- 해킹 실패 시 5초 쿨타임을 적용한다.
- `PlayerData.AddPersonalFiles()`를 추가했다.
- `Assets/Scripts/UI/HackingPanelView.cs`를 추가했다.
- `HackingPanelView`는 5칸 흑백 입력 버튼, Submit 버튼, Close 버튼, Hit/Miss 결과 표시를 제공한다.
- `DummyPlayerActor` 클릭 시 `HackingSystem.OpenHackingPanel()`을 호출하도록 했다.
- `WorldClickInput`이 `DummyPlayerActor` 클릭을 처리하도록 했다.
- 해킹 패널이 열려 있을 때는 `WorldClickInput`이 월드 클릭을 처리하지 않도록 했다.
- 기존 `GameScene`의 `GameManager` 오브젝트에 `HackingSystem`과 `HackingPanelView` 컴포넌트를 연결했다.

검증 내용:

- `HackingSystem`에 암호 생성, 제출 판정, 성공 보상, 실패 쿨타임 로직이 있는지 확인했다.
- `HackingPanelView`에 5칸 토글 입력, Submit, Close UI가 있는지 확인했다.
- `DummyPlayerActor` 클릭 경로가 `HackingSystem.OpenHackingPanel()`로 연결되는지 확인했다.
- `WorldClickInput`이 더미 플레이어 클릭을 처리하는지 확인했다.
- `GameScene.unity`의 `GameManager` 오브젝트가 `HackingSystem`과 `HackingPanelView` 컴포넌트를 참조하는지 확인했다.
- Unity 배치 모드 검증은 프로젝트가 이미 Unity 에디터에서 열려 있어 실행하지 못했다.
- `Logs` 폴더에서 컴파일 오류 패턴을 검색했으며 `error CS`, `Scripts have compiler errors`, `Exception` 패턴은 발견되지 않았다.

비고:

- Step 9와 Step 10은 서로 의존하므로 함께 구현했다.
- 현재 암호 정답은 화면에 표시하지 않는다.
- Unity 에디터를 닫은 뒤 배치 모드 검증을 다시 실행할 수 있다.

---

## Step 11. HUD 구현

완료일: 2026-06-01

구현 내용:

- `Assets/Scripts/UI/HudView.cs`의 상단 HUD 표시를 확장했다.
- 플레이어 개인정보 파일 수, 보유 파일 수, 다크웹 점수를 한 줄로 표시하도록 유지했다.
- 더미 플레이어 개인정보 파일 수를 별도 줄로 표시하도록 추가했다.
- 해킹 시스템 상태를 표시하도록 추가했다.
- 해킹 가능 상태는 `해킹 상태: 준비됨`으로 표시한다.
- 해킹 실패 후 쿨타임 중이면 남은 시간을 `해킹 상태: 쿨타임 N.N초` 형식으로 표시한다.
- `HackingSystem`이 아직 준비되지 않은 경우 `해킹 상태: 준비 안 됨`으로 표시한다.
- HUD 가독성을 위해 반투명 흰색 배경 패널을 추가했다.

검증 내용:

- `HudView.cs`가 `GameManager.Instance.PlayerData`에서 플레이어 정보를 읽는지 확인했다.
- `HudView.cs`가 `GameManager.Instance.DummyPlayerData`에서 더미 플레이어 개인정보 파일 수를 읽는지 확인했다.
- `HudView.cs`가 `HackingSystem.Instance.IsOnCooldown`과 `CooldownRemaining`을 읽어 해킹 상태를 표시하는지 확인했다.
- Unity `6000.3.16f1` 배치 모드로 프로젝트를 열어 스크립트 컴파일을 확인했다.
- `Assembly-CSharp.dll` 컴파일 성공과 Unity 배치 모드 종료 코드 `0`을 확인했다.

비고:

- 현재 HUD는 기존 프로토타입 흐름에 맞춰 `OnGUI` 기반으로 유지했다.
- Step 12 승리 조건과 Step 13 패배 조건 구현 시 게임 종료 상태 표시를 이 HUD 또는 별도 결과 패널에 연결하면 된다.

---

## Step 12. 승리 조건 구현

완료일: 2026-06-01

구현 내용:

- `GameManager`에 승리 목표 점수 `100`을 추가했다.
- `GameManager.EvaluateWinCondition()`을 추가했다.
- 플레이어 다크웹 점수가 `100` 이상이면 `GameState.Win`으로 전환하도록 했다.
- `DarkWebSystem.UploadHeldFiles()`가 업로드 점수 반영 직후 승리 조건을 검사하도록 연결했다.
- 게임 종료 후 해킹 UI가 새로 열리거나 해킹 제출이 처리되지 않도록 `HackingSystem`에 상태 검사를 추가했다.
- `HudView`에 중앙 결과 패널을 추가했다.
- 승리 상태가 되면 중앙 패널에 `승리`와 현재 다크웹 점수/목표 점수를 표시하도록 했다.

검증 내용:

- `GameManager`에 `WinDarkWebScore = 100`과 `EvaluateWinCondition()`이 있는지 확인했다.
- `DarkWebSystem`이 다크웹 점수 증가 후 `EvaluateWinCondition()`을 호출하는지 확인했다.
- `HudView`가 `GameState.Win` 상태에서 결과 패널을 표시하는지 확인했다.
- `HackingSystem`이 게임 종료 상태에서 해킹 패널 오픈과 제출을 막는지 확인했다.
- Unity `6000.3.16f1` 배치 모드로 프로젝트를 열어 스크립트 컴파일을 확인했다.
- `Assembly-CSharp.dll` 컴파일 성공과 `Tundra build success`를 확인했다.
- Unity 배치 모드 종료 코드 `0`을 확인했다.

비고:

- 승리 이후 파일 생성, 파일 다운로드, 다크웹 업로드는 기존 `IsPlaying` 검사로 중단된다.
- 패배 조건은 Step 13에서 `GameState.Lose` 전환으로 같은 결과 패널을 재사용할 수 있다.

---

## Maintenance. UI 가독성 및 해킹 패널 정리

완료일: 2026-06-01

수정 내용:

- `HudView`의 HUD 글자 크기를 키웠다.
- HUD 패널 크기를 키워 개인정보 파일, 보유 파일, 다크웹 점수, 더미 개인정보 파일, 해킹 상태가 더 잘 보이도록 했다.
- 승리/패배 결과 패널의 크기와 글자 크기를 키웠다.
- `DownloadProgressView`의 다운로드 문구와 진행 바 크기를 키웠다.
- 다운로드 UI 위치를 커진 HUD 아래로 내려 겹침을 줄였다.
- `HackingPanelView`의 패널, 제목, 안내 문구, 결과 문구, 버튼 크기를 키웠다.
- 해킹 패널에 `GUI.depth = -100`을 적용해 다른 `OnGUI` UI보다 위에 그려지도록 했다.
- 해킹 암호 입력 칸에서 `■/□` 문자를 제거했다.
- 해킹 암호 입력 칸은 칸 자체의 배경색이 검정/흰색으로 전환되도록 변경했다.
- 해킹 패널 버튼 텍스트를 `Submit`, `Close`에서 `제출`, `닫기`로 변경했다.

검증 내용:

- `HudView`, `DownloadProgressView`, `HackingPanelView`의 폰트 크기와 UI 크기 변경을 확인했다.
- `HackingPanelView`가 `GUI.depth = -100`을 사용해 가장 위 레이어로 그려지는지 확인했다.
- 해킹 암호 입력 버튼이 `GUIContent.none`과 검정/흰색 배경 스타일을 사용해 중첩 네모 없이 표시되는지 확인했다.
- Unity `6000.3.16f1` 배치 모드로 프로젝트를 열어 스크립트 컴파일을 확인했다.
- `Assembly-CSharp.dll` 컴파일 성공과 `Tundra build success`를 확인했다.
- Unity 배치 모드 종료 코드 `0`을 확인했다.

비고:

- 이번 수정은 UI 표시와 입력 패널 표현만 변경했으며, 파일 다운로드/업로드/해킹 판정 로직은 변경하지 않았다.

---

## Maintenance. 파일 획득 방식 드래그 앤 드랍 변경

완료일: 2026-06-04

수정 내용:

- 파일 클릭 즉시 다운로드가 시작되던 흐름을 제거했다.
- `FileObject`의 `OnMouseDown()` 기반 다운로드 호출을 제거했다.
- `FileObject`에는 드래그 중 표시 순서를 올리는 `SetDragging()`만 남겼다.
- `WorldClickInput`이 파일 드래그 시작, 드래그 이동, 드랍 판정을 처리하도록 변경했다.
- 파일을 클릭한 채 이동하면 파일 오브젝트가 마우스 월드 좌표를 따라오도록 했다.
- 마우스를 놓은 위치가 플레이어 위이면 `DownloadSystem.TryStartDownload()`를 호출하도록 했다.
- 플레이어 위가 아닌 곳에 놓으면 파일이 현재 드랍 위치에 그대로 남도록 했다.
- 다운로드 중에는 새 파일 드래그를 시작하지 못하도록 했다.
- `PlayerActor`에 드랍 판정을 위한 `CircleCollider2D`를 보장하도록 했다.
- 기존 씬에 이미 배치된 `Player`에도 런타임에서 콜라이더가 없으면 추가하도록 방어 코드를 넣었다.
- `DummyPlayerActor`와 `SystemObject`의 `OnMouseDown()`을 제거해 월드 입력 경로를 `WorldClickInput`으로 통합했다.

검증 내용:

- `FileObject`에 `OnMouseDown()`과 직접 다운로드 호출이 남아 있지 않은지 확인했다.
- `DownloadSystem.TryStartDownload()`가 `WorldClickInput.HandlePointerUp()`의 드랍 성공 경로에서만 호출되는지 확인했다.
- `WorldClickInput`에 `BeginDrag()`, `HandlePointerUp()`, `IsOverPlayer()`, `CancelDrag()` 흐름이 있는지 확인했다.
- `PlayerActor`가 `CircleCollider2D`를 요구하고 런타임에서 콜라이더를 보장하는지 확인했다.
- `DummyPlayerActor`와 `SystemObject`의 직접 `OnMouseDown()` 입력 경로가 제거됐는지 확인했다.
- Unity 배치 모드 컴파일 검증을 시도했지만, 같은 프로젝트가 이미 Unity 에디터에서 열려 있어 batchmode가 중단됐다.

비고:

- Unity 에디터를 닫은 뒤 `Logs/DragDropDownloadValidation.log` 경로로 배치 모드 검증을 다시 실행할 수 있다.
- 이번 변경 후 파일은 클릭만으로 다운로드되지 않고, 플레이어에게 드래그 앤 드랍했을 때만 다운로드가 시작된다.

---

## Maintenance. 파일 드랍 실패 위치 유지

완료일: 2026-06-04

수정 내용:

- 파일을 플레이어 위가 아닌 곳에 놓았을 때 원래 위치로 되돌아가던 처리를 제거했다.
- 이제 파일은 플레이어 위에 드랍하면 다운로드가 시작되고, 다른 곳에 드랍하면 그 위치에 그대로 놓인다.
- 해킹 패널이 열리는 등 드래그가 강제로 취소되는 상황에서는 기존처럼 드래그 시작 위치로 되돌리는 방어 처리를 유지했다.

검증 내용:

- `WorldClickInput.HandlePointerUp()`에서 드랍 실패 시 `draggedFileStartPosition`으로 되돌리는 코드가 제거됐는지 확인했다.
- 플레이어 위 드랍 성공 경로의 `DownloadSystem.TryStartDownload()` 호출은 유지됐는지 확인했다.

---

## Maintenance. 파일명 및 메타데이터 표시

완료일: 2026-06-04

수정 내용:

- `CollectedFile` 자료구조에 `FileName`과 `Risk`를 추가했다.
- 기존 `Value`, `Size`는 유지했다.
- `FileSpawner`가 파일 생성 시 파일명, 위험도, 가치, 크기를 랜덤으로 지정하도록 변경했다.
- 랜덤 파일명 후보를 `personal_data.zip`, `password_note.txt`, `client_list.csv` 등으로 추가했다.
- 랜덤 위험도 후보를 `낮음`, `보통`, `높음`, `치명적`으로 추가했다.
- `FileObject`가 파일 아래에 파일명을 항상 표시하도록 했다.
- 파일 아이콘 또는 파일명 위에 마우스를 올리면 툴팁이 표시되도록 했다.
- 툴팁에는 파일명, 크기, 가치, 위험도를 표시한다.
- 툴팁이 화면 밖으로 나가지 않도록 화면 경계 근처에서는 위치를 보정하도록 했다.

검증 내용:

- `CollectedFile`에 `FileName`, `Risk`, `Value`, `Size` 속성이 모두 있는지 확인했다.
- `FileSpawner`에서 새 `CollectedFile(fileName, risk, value, size)` 생성자를 사용하고 있는지 확인했다.
- `FileObject.OnGUI()`가 월드 좌표를 화면 좌표로 변환해 파일명을 표시하는지 확인했다.
- `FileObject`가 마우스 hover 시 `크기`, `가치`, `위험도` 툴팁을 그리는지 확인했다.
- Unity 배치 모드 컴파일 검증을 시도했지만, 같은 프로젝트가 이미 Unity 에디터에서 열려 있어 batchmode가 중단됐다.

비고:

- 현재 위험도는 표시 전용 메타데이터이며 게임 로직에는 영향을 주지 않는다.
- Unity 에디터를 닫은 뒤 `Logs/FileMetadataUiValidation.log` 경로로 배치 모드 검증을 다시 실행할 수 있다.

---

## Maintenance. 파일 아이콘 폴더 형태 변경

완료일: 2026-06-04

수정 내용:

- 기존 사각형 파일 아이콘 대신 간단한 폴더 형태의 런타임 Sprite를 추가했다.
- `RuntimeSpriteFactory.GetFolderSprite()`를 추가했다.
- 폴더 Sprite는 상단 탭과 본체가 있는 단순 실루엣으로 생성된다.
- `FileObject`가 `RuntimeSpriteFactory.GetSquareSprite()` 대신 `GetFolderSprite()`를 사용하도록 변경했다.

검증 내용:

- `FileObject`가 폴더 Sprite를 참조하는지 확인했다.
- `RuntimeSpriteFactory`에 폴더 Sprite 생성 로직과 캐시가 있는지 확인했다.

---

## Maintenance. 해킹 패널 불투명 배경 적용

완료일: 2026-06-04

수정 내용:

- `HackingPanelView`에 전용 `panelStyle`을 추가했다.
- 해킹 패널 배경에 완전 흰색 불투명 텍스처를 적용했다.
- 기존 기본 `GUI.Box` 대신 불투명 패널 스타일을 사용하도록 변경했다.

검증 내용:

- `HackingPanelView`가 `Color.white` 기반 패널 텍스처를 생성하는지 확인했다.
- 해킹 패널 `GUI.Box`가 전용 `panelStyle`을 사용하는지 확인했다.

---

## Feature. 위험도 기반 I'm not a robot 검증

완료일: 2026-06-20

구현 내용:

- `Assets/Scripts/UI/NotARobotChallengeView.cs`를 추가했다.
- 파일을 플레이어에게 드랍했을 때 파일 위험도에 따라 검증 창이 확률적으로 열리도록 했다.
- 기본 출현 확률은 `낮음 10%`, `보통 30%`, `높음 60%`, `치명적 90%`다.
- 검증 창은 매번 혼동하기 쉬운 문자를 제외한 영문 대소문자와 숫자로 8자리 문자열을 생성한다.
- 문자열 비교는 대소문자를 구분한다.
- 오답이면 오류 문구를 표시하고 입력만 초기화하며 검증 창을 유지한다.
- 정답이면 기존 파일 획득 흐름을 계속 진행한다.
- 취소하면 파일을 다시 활성화하고 점유 상태를 해제한다.
- `DownloadSystem.IsAwaitingVerification`과 `IsBusy`를 추가해 검증 중 중복 다운로드를 막았다.
- 서버 연동 모드에서는 검증 성공 전까지 `C_GET_FILE`을 전송하지 않도록 했다.
- 검증 중 파일이 다른 플레이어에게 선점되어 사라지면 검증 창을 닫고 대기 상태를 초기화하도록 했다.
- `WorldClickInput`이 검증 모달을 월드 입력 차단 대상으로 인식하도록 했다.

검증 내용:

- 위험도 문자열이 각 확률 필드에 매핑되는지 확인했다.
- 검증 성공 후에만 스텁 다운로드 또는 서버 `C_GET_FILE` 요청으로 이어지는지 확인했다.
- 검증 취소 시 파일 활성화와 `SetClaimed(false)`가 호출되는지 확인했다.
- 검증 모달이 열려 있을 때 파일 드래그와 월드 클릭이 차단되는지 확인했다.
- Unity `6000.3.16f1` 배치 모드로 스크립트 컴파일을 실행했다.
- `Assembly-CSharp.dll` 컴파일과 `Tundra build success`를 확인했다.
- Unity 배치 모드 종료 코드 `0`을 확인했다.

비고:

- 위험도별 확률은 `DownloadSystem`의 직렬화 필드로 선언되어 인스펙터에서 조정할 수 있다.
- 이번 기능은 기존 서버 패킷 규격을 변경하지 않고, 파일 획득 요청 전 클라이언트 검증 단계로 동작한다.
