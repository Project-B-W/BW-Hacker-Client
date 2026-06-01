# 흑백해커 Unity Prototype Implementation Plan v0.1

이 문서는 `흑백해커 (Black & White Hacker)` 싱글 플레이 프로토타입을 순차적으로 구현하기 위한 작업 명세다.

목표는 아래 핵심 루프가 실제 Unity 씬에서 동작하는 MVP를 완성하는 것이다.

```text
파일 발견 -> 다운로드 -> 파일 획득 -> 다크웹 업로드 -> 점수 획득

파일 발견 -> 다운로드 -> 해킹 시도 -> 개인정보 탈취
```

현재 버전에서는 멀티플레이, 네트워크, 파일 위험도, 암호 유출, AI 행동, 사운드, 애니메이션, 튜토리얼을 구현하지 않는다.

---

## 1. 최종 MVP 완료 기준

아래 항목이 모두 동작하면 MVP 완료로 본다.

- 파일이 3초마다 생성된다.
- 생성된 파일은 최대 10개까지만 유지된다.
- 파일을 클릭하면 다운로드가 시작된다.
- 다운로드 시간은 `파일 크기 * 0.5초`다.
- 다운로드 완료 시 플레이어 보유 파일에 추가된다.
- 다크웹 오브젝트를 클릭하면 보유 파일이 업로드된다.
- 업로드한 파일 가치만큼 다크웹 점수가 오른다.
- 더미 플레이어를 클릭하면 해킹 UI가 열린다.
- 해킹 UI에서 5칸 흑백 암호를 입력할 수 있다.
- 제출 시 위치별 Hit/Miss가 판정된다.
- 5칸 모두 Hit이면 해킹 성공 처리된다.
- 해킹 성공 시 더미 개인정보 파일이 1 감소하고 플레이어 개인정보 파일이 1 증가한다.
- 해킹 실패 시 5초 쿨타임이 적용된다.
- 다크웹 점수가 100 이상이면 승리한다.
- 플레이어 개인정보 파일이 0 이하이면 패배한다.
- 승리/패배는 별도 씬 전환 없이 UI 패널로 표시된다.

---

## 2. 권장 프로젝트 구조

아래 구조로 `Assets` 하위 폴더를 정리한다.

```text
Assets/
├─ Scenes/
│  └─ GameScene.unity
├─ Scripts/
│  ├─ Core/
│  │  ├─ GameManager.cs
│  │  └─ GameState.cs
│  ├─ Data/
│  │  ├─ CollectedFile.cs
│  │  └─ PlayerData.cs
│  ├─ World/
│  │  ├─ GridBackground.cs
│  │  ├─ FileObject.cs
│  │  ├─ FileSpawner.cs
│  │  ├─ PlayerActor.cs
│  │  ├─ DummyPlayerActor.cs
│  │  └─ SystemObject.cs
│  ├─ Systems/
│  │  ├─ DownloadSystem.cs
│  │  ├─ InventorySystem.cs
│  │  ├─ DarkWebSystem.cs
│  │  └─ HackingSystem.cs
│  └─ UI/
│     ├─ HudView.cs
│     ├─ DownloadProgressView.cs
│     ├─ HackingPanelView.cs
│     └─ ResultPanelView.cs
├─ Prefabs/
│  ├─ Player.prefab
│  ├─ DummyPlayer.prefab
│  ├─ FileObject.prefab
│  ├─ SecuritySystem.prefab
│  ├─ HackingSystem.prefab
│  └─ DarkWebSystem.prefab
├─ Materials/
└─ UI/
```

초기 프로토타입에서는 전부 코드로 생성해도 되지만, MVP가 커질수록 `Prefab`으로 분리하는 편이 관리하기 쉽다.

---

## 3. 게임 상수

전역 상수는 `GameManager` 또는 별도 `GameConfig` 클래스로 관리한다.

```text
InitialPlayerPersonalFiles = 5
InitialDummyPersonalFiles = 5
InitialInventoryFiles = 0
InitialDarkWebScore = 0
PasswordLength = 5

FileSpawnInterval = 3.0
MaxWorldFileCount = 10
FileValueMin = 5
FileValueMax = 10
FileSizeMin = 1
FileSizeMax = 3
DownloadSecondsPerSize = 0.5

HackingCooldownSeconds = 5.0
WinScore = 100
LosePersonalFileCount = 0
```

---

## 4. 데이터 모델

### 4.1 CollectedFile

파일의 기본 데이터다.

```csharp
public sealed class CollectedFile
{
    public int Value { get; }
    public int Size { get; }
}
```

필드 의미:

- `Value`: 다크웹 업로드 시 획득 점수, 5~10
- `Size`: 다운로드 시간 계산에 사용, 1~3

현재 버전에서는 위험도, 확장자, 파일명, 등급을 구현하지 않는다.

### 4.2 PlayerData

플레이어와 더미 플레이어의 상태 데이터다.

```csharp
public sealed class PlayerData
{
    public int PersonalFileCount { get; private set; }
    public int DarkWebScore { get; private set; }
    public List<CollectedFile> Inventory { get; }
}
```

플레이어 초기값:

- 개인정보 파일: 5
- 보유 파일: 0
- 다크웹 점수: 0

더미 플레이어 초기값:

- 개인정보 파일: 5
- 보유 파일 없음
- 점수 없음

---

## 5. 씬 구성

### 5.1 GameScene

현재 버전은 하나의 씬만 사용한다.

```text
Assets/Scenes/GameScene.unity
```

씬 오브젝트 구성:

```text
GameScene
├─ Main Camera
├─ Global Light 2D
├─ GameManager
├─ World
│  ├─ GridBackground
│  ├─ Player
│  ├─ DummyPlayer
│  ├─ FileSpawnArea
│  └─ SystemObjects
│     ├─ SecuritySystem
│     ├─ HackingSystem
│     └─ DarkWebSystem
└─ Canvas
   ├─ HudPanel
   ├─ DownloadProgressPanel
   ├─ HackingPanel
   └─ ResultPanel
```

### 5.2 화면 배치

월드 배경:

- 배경색: 흰색
- 격자색: 연한 회색

오브젝트:

- 플레이어: 원형
- 더미 플레이어: 원형, 플레이어와 구분되는 색
- 파일: 사각형
- 보안 시스템: 파란색 사각형
- 해킹 시스템: 빨간색 사각형
- 다크웹: 검은색 사각형

하단 시스템 오브젝트 배치:

```text
[보안]     [해킹]     [다크웹]
```

---

## 6. 구현 순서

## Step 1. GameScene 생성

목표:

- `SampleScene` 대신 `GameScene`을 만든다.
- Build Settings에 `GameScene`을 등록한다.

작업:

- `Assets/Scenes/GameScene.unity` 생성
- `Main Camera`를 orthographic으로 설정
- 카메라 배경색을 흰색으로 설정
- `GameManager` 빈 오브젝트 생성

완료 조건:

- Unity 실행 시 `GameScene`이 열린다.
- 흰 배경 화면이 보인다.

---

## Step 2. 격자 배경 구현

목표:

- 게임 공간에 연한 회색 격자를 표시한다.

구현 파일:

```text
Assets/Scripts/World/GridBackground.cs
```

역할:

- 카메라 화면 범위에 맞춰 가로/세로 라인을 그린다.
- 프로토타입에서는 `LineRenderer` 또는 `Gizmos` 중 하나를 사용한다.
- 런타임에서 항상 보이게 하려면 `LineRenderer`를 사용한다.

완료 조건:

- 실행 화면에서 흰 배경 위에 연한 회색 격자가 보인다.

---

## Step 3. 플레이어 생성

목표:

- 플레이어를 원형 오브젝트로 표시한다.

구현 파일:

```text
Assets/Scripts/World/PlayerActor.cs
Assets/Scripts/Data/PlayerData.cs
```

작업:

- 원형 Sprite 또는 코드 생성 원형 오브젝트 사용
- 플레이어 위치를 중앙 근처에 배치
- `PlayerData`를 초기화한다.

초기값:

```text
PersonalFileCount = 5
Inventory.Count = 0
DarkWebScore = 0
```

완료 조건:

- 화면 중앙 근처에 플레이어 원형이 보인다.
- HUD에 개인정보 파일 5, 보유 파일 0, 다크웹 점수 0이 표시된다.

---

## Step 4. 더미 플레이어 생성

목표:

- 해킹 대상 더미 플레이어를 만든다.

구현 파일:

```text
Assets/Scripts/World/DummyPlayerActor.cs
```

작업:

- 플레이어와 다른 색의 원형 오브젝트 생성
- 개인정보 파일 수 5로 초기화
- 이동, 수집, 공격, 업그레이드 로직은 구현하지 않는다.

완료 조건:

- 화면에 더미 플레이어가 보인다.
- 더미 플레이어가 아무 행동도 하지 않는다.

---

## Step 5. 파일 생성 시스템 구현

목표:

- 파일 오브젝트가 주기적으로 월드에 생성된다.

구현 파일:

```text
Assets/Scripts/Data/CollectedFile.cs
Assets/Scripts/World/FileObject.cs
Assets/Scripts/World/FileSpawner.cs
```

규칙:

```text
SpawnInterval = 3초
MaxFileCount = 10개
Value = 5~10
Size = 1~3
```

작업:

- `FileSpawner`가 3초마다 파일 생성 시도
- 현재 월드 파일 수가 10개 이상이면 생성하지 않음
- 파일 위치는 화면 중앙 영역 안에서 랜덤 배치
- 파일은 사각형으로 표시

완료 조건:

- 3초마다 파일 사각형이 생성된다.
- 파일은 최대 10개까지만 존재한다.

---

## Step 6. 다운로드 시스템 구현

목표:

- 파일 클릭 시 다운로드가 진행되고 완료되면 인벤토리에 추가된다.

구현 파일:

```text
Assets/Scripts/Systems/DownloadSystem.cs
Assets/Scripts/UI/DownloadProgressView.cs
```

흐름:

```text
파일 클릭 -> 다운로드 시작 -> 진행률 표시 -> 다운로드 완료 -> 인벤토리 추가 -> 월드 파일 제거
```

다운로드 시간:

```text
DownloadTime = File.Size * 0.5초
```

작업:

- `FileObject` 클릭 감지
- 이미 다운로드 중이면 새 다운로드를 막거나 무시
- 진행률을 하단 또는 파일 위에 표시
- 완료 시 `InventorySystem.AddFile(file)` 호출
- 완료된 `FileObject` 제거

완료 조건:

- Size 1 파일은 약 0.5초 뒤 획득된다.
- Size 2 파일은 약 1초 뒤 획득된다.
- Size 3 파일은 약 1.5초 뒤 획득된다.
- HUD의 보유 파일 수가 증가한다.

---

## Step 7. 인벤토리 구현

목표:

- 획득한 파일 목록을 플레이어 데이터에 저장한다.

구현 파일:

```text
Assets/Scripts/Systems/InventorySystem.cs
```

역할:

- 파일 추가
- 파일 전체 업로드
- 파일 수 조회
- 총 가치 계산

필수 메서드:

```csharp
public void AddFile(CollectedFile file);
public int GetFileCount();
public int UploadAllFiles();
```

`UploadAllFiles`:

- 보유 파일들의 `Value` 합계를 반환
- 업로드 후 인벤토리를 비운다.

완료 조건:

- 다운로드 완료마다 인벤토리 개수가 증가한다.
- 업로드 후 인벤토리 개수가 0이 된다.

---

## Step 8. 다크웹 업로드 구현

목표:

- 다크웹 오브젝트 클릭 시 보유 파일을 점수로 전환한다.

구현 파일:

```text
Assets/Scripts/Systems/DarkWebSystem.cs
Assets/Scripts/World/SystemObject.cs
```

흐름:

```text
다크웹 클릭 -> 보유 파일 전체 업로드 -> 점수 증가 -> HUD 갱신
```

점수 계산:

```text
획득 점수 = 업로드한 파일 Value 합계
```

작업:

- 검은색 사각형 다크웹 오브젝트 생성
- 클릭 시 `InventorySystem.UploadAllFiles()` 호출
- 반환된 점수만큼 `PlayerData.DarkWebScore` 증가
- 승리 조건 검사

완료 조건:

- 파일을 가진 상태에서 다크웹 클릭 시 보유 파일 수가 0이 된다.
- 다크웹 점수가 업로드한 파일 가치만큼 증가한다.

---

## Step 9. 암호 UI 구현

목표:

- 5칸 흑백 암호 입력 UI를 만든다.

구현 파일:

```text
Assets/Scripts/UI/HackingPanelView.cs
```

UI 구성:

```text
[□] [□] [□] [□] [□]

[Submit] [Close]

결과:
Hit / Miss / ...
```

규칙:

- 초기 입력은 모두 White
- 각 칸 클릭 시 White와 Black이 토글된다.
- Black은 `true`, White는 `false`로 표현한다.

완료 조건:

- 더미 플레이어 클릭 시 해킹 패널이 열린다.
- 5개 칸을 클릭해서 흑백 상태를 바꿀 수 있다.
- 닫기 버튼으로 패널을 닫을 수 있다.

---

## Step 10. 해킹 시스템 구현

목표:

- 랜덤 암호 생성, 입력 판정, 성공/실패 처리를 구현한다.

구현 파일:

```text
Assets/Scripts/Systems/HackingSystem.cs
```

게임 시작 시:

```text
PasswordLength = 5
각 칸 랜덤 Black 또는 White
```

판정 규칙:

```text
입력[i] == 정답[i] -> Hit
입력[i] != 정답[i] -> Miss
```

성공 조건:

```text
모든 칸이 Hit
```

성공 보상:

```text
Dummy.PersonalFileCount -= 1
Player.PersonalFileCount += 1
```

실패 패널티:

```text
HackingCooldown = 5초
```

작업:

- 더미 플레이어 클릭 시 해킹 UI 열기
- 쿨타임 중이면 해킹 UI를 열지 않거나 제출을 막음
- Submit 시 Hit/Miss 결과를 UI에 표시
- 성공 시 개인정보 파일 이동
- 실패 시 쿨타임 시작
- 승리/패배 조건 검사

완료 조건:

- 정답과 같은 입력을 제출하면 성공한다.
- 성공 시 플레이어 개인정보 파일이 1 증가한다.
- 성공 시 더미 개인정보 파일이 1 감소한다.
- 틀린 입력을 제출하면 Hit/Miss 결과가 보인다.
- 실패 후 5초 동안 재시도가 제한된다.

---

## Step 11. HUD 구현

목표:

- 플레이어 상태를 항상 상단에 표시한다.

구현 파일:

```text
Assets/Scripts/UI/HudView.cs
```

표시 항목:

```text
개인정보 파일: 5
보유 파일: 0
다크웹 점수: 0
```

갱신 타이밍:

- 게임 시작
- 다운로드 완료
- 다크웹 업로드 완료
- 해킹 성공
- 패배 조건 발생

완료 조건:

- 데이터가 변할 때 HUD가 즉시 갱신된다.

---

## Step 12. 승리 조건 구현

목표:

- 다크웹 점수가 100 이상이면 승리한다.

구현 파일:

```text
Assets/Scripts/Core/GameManager.cs
Assets/Scripts/UI/ResultPanelView.cs
```

조건:

```text
DarkWebScore >= 100
```

동작:

- 게임 상태를 `Win`으로 변경
- 파일 생성 중지
- 다운로드/해킹/업로드 입력 제한
- 결과 패널에 승리 메시지 표시

완료 조건:

- 다크웹 점수가 100 이상이 되는 즉시 승리 패널이 표시된다.

---

## Step 13. 패배 조건 구현

목표:

- 플레이어 개인정보 파일이 0 이하이면 패배한다.

구현 파일:

```text
Assets/Scripts/Core/GameManager.cs
Assets/Scripts/UI/ResultPanelView.cs
```

조건:

```text
PersonalFileCount <= 0
```

동작:

- 게임 상태를 `Lose`로 변경
- 파일 생성 중지
- 다운로드/해킹/업로드 입력 제한
- 결과 패널에 패배 메시지 표시

완료 조건:

- 플레이어 개인정보 파일이 0 이하가 되는 즉시 패배 패널이 표시된다.

주의:

- v0.1 명세에는 플레이어 개인정보 파일이 감소하는 시스템이 없다.
- MVP에서 패배 조건을 실제로 검증하려면 디버그 버튼 또는 테스트용 감소 로직이 필요하다.
- 정식 규칙이 추가되기 전까지는 `GameManager`의 디버그 메서드로 검증한다.

---

## 7. GameManager 책임

`GameManager`는 씬 전체 진행을 조율한다.

책임:

- 게임 상태 관리
- 플레이어 데이터 생성
- 더미 데이터 생성
- 파일 생성 시스템 시작/중지
- 승리/패배 조건 검사
- HUD 갱신 요청
- 결과 패널 표시 요청

권장 상태:

```csharp
public enum GameState
{
    Playing,
    Win,
    Lose
}
```

금지:

- `GameManager`에 다운로드 세부 로직을 직접 넣지 않는다.
- `GameManager`에 해킹 UI 세부 로직을 직접 넣지 않는다.
- 각 시스템은 자기 책임을 갖고, 결과만 `GameManager`에 알린다.

---

## 8. 클릭 처리 정책

프로토타입에서는 가장 단순한 방식으로 처리한다.

월드 오브젝트:

- `Collider2D`를 붙인다.
- `OnMouseDown()` 또는 카메라 Raycast로 클릭을 감지한다.

UI:

- Unity UI Button을 사용한다.

선택 기준:

- 빠른 구현은 `OnMouseDown()`
- 추후 모바일/터치 확장까지 고려하면 중앙 입력 관리자 + Raycast

v0.1에서는 `OnMouseDown()`을 사용해도 충분하다.

---

## 9. 테스트 체크리스트

### 파일 루프

- [ ] 게임 시작 후 파일이 3초마다 생성된다.
- [ ] 파일은 10개를 초과하지 않는다.
- [ ] 파일 클릭 시 다운로드 진행 표시가 나온다.
- [ ] 다운로드 완료 시 보유 파일 수가 증가한다.
- [ ] 다운로드 완료된 파일은 월드에서 사라진다.

### 다크웹 루프

- [ ] 보유 파일이 없는 상태에서 다크웹 클릭 시 점수가 변하지 않는다.
- [ ] 보유 파일이 있는 상태에서 다크웹 클릭 시 점수가 증가한다.
- [ ] 점수 증가량은 업로드한 파일 가치 합계와 같다.
- [ ] 업로드 후 보유 파일 수가 0이 된다.
- [ ] 점수가 100 이상이면 승리한다.

### 해킹 루프

- [ ] 더미 플레이어 클릭 시 해킹 UI가 열린다.
- [ ] 암호 입력 칸 5개가 표시된다.
- [ ] 각 칸 클릭 시 흑백 상태가 토글된다.
- [ ] 제출 시 Hit/Miss 결과가 표시된다.
- [ ] 5칸 모두 맞으면 해킹 성공 처리된다.
- [ ] 성공 시 더미 개인정보 파일이 1 감소한다.
- [ ] 성공 시 플레이어 개인정보 파일이 1 증가한다.
- [ ] 실패 시 5초 쿨타임이 적용된다.

### 종료 조건

- [ ] 다크웹 점수 100 이상이면 승리 패널이 표시된다.
- [ ] 플레이어 개인정보 파일 0 이하이면 패배 패널이 표시된다.
- [ ] 승리/패배 후 입력이 제한된다.

---

## 10. 구현 우선순위

가장 먼저 완성해야 할 순서:

1. `GameScene`
2. `GameManager`
3. `PlayerData`, `CollectedFile`
4. `HudView`
5. `FileSpawner`, `FileObject`
6. `DownloadSystem`, `InventorySystem`
7. `DarkWebSystem`
8. `HackingPanelView`
9. `HackingSystem`
10. `ResultPanelView`

이 순서대로 구현하면 매 단계마다 실행 가능한 상태를 유지할 수 있다.

---

## 11. v0.1에서 의도적으로 단순화하는 부분

- 파일은 모두 같은 등급이다.
- 파일 이름, 확장자, 위험도는 없다.
- 해킹 대상은 더미 플레이어 하나만 둔다.
- 더미 플레이어는 행동하지 않는다.
- 보안 시스템 오브젝트는 화면에 배치만 하고 기능은 구현하지 않는다.
- 시작 화면과 결과 화면은 별도 씬이 아니라 UI 패널로 처리한다.
- 애니메이션과 사운드는 넣지 않는다.

---

## 12. 이후 확장 후보

MVP가 완성된 뒤 검토한다.

- 파일 위험도
- 다운로드 중 취소
- 다크웹 업로드 선택 UI
- 암호 힌트 시스템
- 보안 시스템 강화
- 개인정보 파일 손실 이벤트
- 더미 플레이어 여러 명
- AI 행동
- 멀티플레이
- 네트워크 동기화
- 사운드와 애니메이션
