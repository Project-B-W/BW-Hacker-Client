# 흑백해커 — 작업 인수인계 (uGUI 전환 + 게임플레이 시스템)

> 이 문서는 `feature/ugui-migration` 브랜치에서 진행한 작업을 다음 작업자가 이어받을 수 있도록 정리한 핸드오프 문서다.
> 단계별 구현 기록은 `IMPLEMENTATION_LOG.md`를 함께 참고할 것.

- **브랜치**: `feature/ugui-migration` (dev에서 분기, **아직 dev에 머지 안 됨**)
- **Unity**: 6000.3.16f1 / URP 2D / 새 Input System 전용(`activeInputHandler: 1`)
- **상태**: 컴파일 0에러, 런타임 0에러. 커밋 전(워킹 트리에 변경 남아 있음).

---

## 1. 한눈에 보기 (이번 작업 요약)

1. **UI를 OnGUI(IMGUI) → Canvas(uGUI) + TextMeshPro로 전면 전환** (한글 폰트 포함)
2. **신규 게임플레이 시스템**: 암호 / 증강(롤토체스식) / 런타임 아이콘 / 보안·해킹 업로드
3. **UI 통합**: 좌상단 HUD와 모달들을 우측 상시 패널 「내 폴더」로 통합

> 핵심 원칙: **시스템 로직(Core/Systems 싱글톤)은 유지**하고, UI는 **씬 수작업 배치 대신 컨트롤러가 런타임에 생성**(프로젝트의 런타임 생성 패턴과 일치).

---

## 2. UI 아키텍처 (uGUI)

### 공통 인프라
- `Assets/Scripts/UI/UiRoot.cs` — 런타임에 `Canvas`(Screen Space Overlay, 1920×1080 CanvasScaler) + `EventSystem`(**`InputSystemUIInputModule`** — 새 인풋 전용이라 구 StandaloneInputModule 쓰면 에러) 보장. 모든 뷰는 `UiRoot.Root` 아래에 위젯 생성.
- `Assets/Scripts/UI/UiFactory.cs` — `Panel/Text/Button/Rect/Place/Stretch` 등 위젯 생성 헬퍼. 모든 텍스트는 TMP 기본 폰트(난눔고딕)를 사용 → 한글 자동 렌더.

### 한글 폰트
- `Assets/Fonts/NanumGothic-Regular.ttf` (SIL OFL, 재배포 가능) + `OFL.txt`
- `Assets/Fonts/NanumGothic SDF.asset` — **Dynamic** atlas TMP Font Asset(글리프 런타임 래스터화)
- `Assets/TextMesh Pro/...` — TMP Essential Resources
- **TMP 기본 폰트로 지정됨**(`TMP Settings`) → 새 TMP 텍스트는 폰트 지정 없이도 한글 표시.

### 뷰 목록 (모두 GameManager 오브젝트에 컴포넌트로 부착)
| 스크립트 | 역할 |
|---|---|
| `MyFolderPanelView.cs` | **우측 상시 패널** — 상태/암호/보유파일/증강 통합 (아래 4절) |
| `HudView.cs` | **중앙 승/패 결과 패널만** 담당 (상태 정보는 MyFolder로 이전됨) |
| `DownloadProgressView.cs` | 다운로드 진행 바(Image fill) |
| `HackingPanelView.cs` | 해킹 입력 **모달**(5칸 흑/백 토글 + 제출/닫기). `Instance/IsOpen/Open/Close` |
| `FileTooltipController.cs` | 파일 hover 툴팁(Physics2D로 마우스 아래 파일 감지) |

> 제거됨: 구 `PlayerPasswordPanelView`(암호 모달), `AugmentBarView`(우측 증강 바). MyFolderPanelView로 통합.

---

## 3. 게임플레이 시스템

### 3.1 데이터 / 코어
- `Data/PlayerData.cs` — 개인정보 파일 수, 인벤토리, 다크웹 점수, **암호 `bool[5]`**(흑=true/백=false). `GetPassword/MatchesPassword/ResetPassword(전체 반전)/RandomizePassword`.
- `Data/CollectedFile.cs` — `FileName / Risk / Value / Size`.
- `Core/GameManager.cs` — `PlayerData`, `DummyPlayerData` 싱글톤. **`winDarkWebScore`는 SerializeField(기본 100)** — 인스펙터에서 조정. `EvaluateWinCondition()`.

### 3.2 암호 / 해킹
- 각 플레이어가 자기 암호를 가짐. **더미 해킹** = `HackingSystem.SubmitAttempt`가 `DummyPlayerData`의 암호와 비교(맞히면 파일 탈취 + 더미 암호 랜덤 재생성, 틀리면 쿨타임).
- 내 암호는 **MyFolder 패널에서 상시 확인 + 재설정(반전)**.
- `HackingSystem`은 증강용 튜닝 훅 보유: `ReduceCooldown`, `AddStealBonus`.
- 더미 클릭 → `HackingSystem.OpenHackingPanel()` → `HackingPanelView` 모달.

### 3.3 파일 / 아이콘 (런타임 스프라이트)
- `World/RuntimeSpriteFactory.cs` — 런타임 생성 스프라이트: `Circle/Square/Folder/File(페이지)/DarkWeb(해골)/Security(방패)/Hacking(번개)`. point-in-polygon 헬퍼 포함. **모두 임시 placeholder** — 실제 에셋 들어오면 교체.
- Player/Dummy 아이콘 = **폴더** 스프라이트.
- 파일 = `File` 스프라이트. **`World/FileSpritePool.cs`(ScriptableObject)** 에서 랜덤 선택, 비어 있으면 임시 파일로 폴백.
- `World/FileObject.cs` — `Initialize(file, sprite)`로 스프라이트 주입. 파일명은 월드 스페이스 `TextMeshPro` 자식 라벨(드래그 따라감).
- `World/FileSpawner.cs` — `spritePool` 참조(인스펙터). 3초마다 생성, 최대 10개.

### 3.4 다크웹 / 시스템 오브젝트 / 업로드
- `Systems/DarkWebSystem.cs` — 보유 파일 전체 업로드 → 점수 가산(승리 판정). 증강 훅 `AddScoreBonus`(배수).
- `World/SystemObject.cs` — `SystemObjectType { Security, Hacking, DarkWeb }`. 클릭 시 업로드 분기 + 월드 라벨.
  - **씬 배치**: `DarkWeb`(0,-4), `SecuritySystem`(-4,-4, Security), `HackingSystem_Upload`(4,-4, Hacking)
  - **아이콘/색/스케일은 에디터에서 직접 지정**한다. `Awake`는 스프라이트를 자동 주입하지 않고 강제 스케일도 없음(인스펙터 `SpriteRenderer.sprite`/`Transform.localScale`가 그대로 유지됨). 새 아이콘 적용 = 해당 오브젝트의 SpriteRenderer 슬롯에 스프라이트 드래그.
  - 현재 아이콘 에셋: `Assets/ICON_image/`의 `DarkWeb_Anonymous`(후드), `Security_Encrypted`(열쇠+자물쇠), `Hacking_DataBreach`(서버+방패) — 시트(`icon_list.png` / 투명본 `icon_design_2.png`)에서 크롭, PPU 360 Sprite.
  - ⚠️ **콜라이더**: `Awake`에서 `boxCollider.size = Vector2.one` 명시(런타임 생성 시 0,0 되는 것 방지 — 과거 클릭 안 되던 버그). 콜라이더는 transform 스케일을 따라가므로 시각 크기와 맞음.

### 3.5 증강 시스템 (롤토체스식) — `Assets/Scripts/Augments/`
- `AugmentTypes.cs` — `AugmentCategory{Security,Hacking}`, `AugmentEffectType{HackingCooldownReduction, HackingStealBonus, DownloadSpeedUp, DarkWebScoreBonus}`, `AugmentEffects.Apply(type, magnitude)` 디스패처.
- `AugmentDefinition.cs` (SO) — 이름/설명/아이콘/카테고리/효과타입/수치. `Apply()`가 효과 적용.
- `AugmentPool.cs` (SO) — 카테고리별 증강 목록, `GetRandom()`.
- `AugmentSystem.cs` — 보안/해킹 업로드 누적, **`upgradeCost`(기본 50)마다 랜덤 증강 1개 부여 + 효과 적용**. `Owned`, `AugmentGained` 이벤트, `GetProgress`.
- 효과 훅: `HackingSystem.ReduceCooldown/AddStealBonus`, `DownloadSystem.ApplySpeedMultiplier`, `DarkWebSystem.AddScoreBonus`.
- **에셋**(`Assets/Data/`): `SecurityAugmentPool.asset`, `HackingAugmentPool.asset`, `Augments/`(샘플 4종).
  - 해킹: `방화벽 우회`(쿨타임 -1.5초), `데이터 흡입기`(탈취 +1)
  - 보안: `캐시 가속`(다운로드 20%↑), `익명 라우팅`(다크웹 점수 +25%)

---

## 4. 「내 폴더」 우측 상시 패널 (`MyFolderPanelView`)

위에서 아래로:
1. **상태** — 개인정보/보유 파일, 다크웹 점수(/목표), 더미 개인정보, 해킹 상태 *(구 좌상단 HUD에서 이전)*
2. **현재 암호** — 흑/백 5칸 + `암호 재설정` 버튼(전체 반전)
3. **보유 파일** — `ScrollRect` 스크롤 리스트(파일명·가치·용량) + **총 가치/용량/개수 합계**
4. **보유 증강** — 아이콘 + 이름 + 효과 리스트(스크롤)

> 매 프레임 폴링, 파일/증강은 시그니처(개수+가치+용량)가 바뀔 때만 리빌드.

---

## 5. 조작 흐름 (현재)

0. **게임 접속(로그인)**: 게임 시작 → `LoginScene`(빌드 index 0)에서 닉네임 입력 후 **접속** → 서버(스텁)에 닉네임 전송·성공 시 `GameScene` 이동. 인게임 진입 시 **초기 암호 설정 모달**이 1회 떠서 플레이어가 5칸 흑/백 암호를 직접 지정(또는 랜덤). ⚠️ 에디터에서 Play는 **열린 씬**을 실행 → 로그인부터 보려면 LoginScene을 열어둘 것(빌드는 index 0이라 자동).
1. **파일 수집**: 월드의 파일을 **플레이어 폴더로 드래그 앤 드랍** → 다운로드(크기×속도초) 후 *보유 파일(인벤토리)* 로 들어감.
2. **업로드(클릭)**: 보유 파일을 모은 뒤 시스템 오브젝트 **클릭** → 보유 파일 **전체** 업로드.
   - `DarkWeb` → 점수(승리), `Security` → 보안 증강 누적, `Hacking` → 해킹 증강 누적.
   - ⚠️ **보유 파일이 없으면 무반응**(피드백 없음 — UX 개선 여지).
3. **해킹**: 더미 클릭 → 해킹 모달 → 5칸 흑/백으로 더미 암호 추측 → 성공 시 개인정보 탈취.

`Systems/WorldClickInput.cs`가 드래그/클릭을 모두 처리(파일 드래그 → 더미 클릭 → 시스템 클릭 순). 해킹 모달 열려 있으면 월드 입력 차단.

---

## 6. 확장 방법 (자주 할 작업)

- **증강 추가**: `Assets/Data/Augments/`에 `AugmentDefinition` 에셋 생성(우클릭 → Create → BWHacker/Augment), 이름/설명/카테고리/효과타입/수치 입력 → 해당 `AugmentPool`의 리스트에 추가. **새 효과 종류**가 필요하면 `AugmentEffectType` enum + `AugmentEffects.Apply` 케이스 + 대상 시스템 훅 추가.
- **실제 파일 스프라이트**: `Assets/Data/FileSpritePool.asset`의 sprites 리스트에 에셋을 채우면 랜덤 선택됨(임시 스프라이트 자동 대체).
- **시스템 오브젝트 아이콘(다크웹/보안/해킹)**: 해당 씬 오브젝트의 **SpriteRenderer.sprite 슬롯에 스프라이트를 직접 드래그**(코드 수정 불필요). 크기는 Transform 스케일로 조정 — 런타임에 유지됨.
- **그 외 아이콘(파일/폴더/플레이어 등)**: 아직 `RuntimeSpriteFactory` 런타임 생성 placeholder. 실제 에셋으로 교체하려면 해당 메서드 반환을 바꾸거나 Actor에서 스프라이트 주입.
- **밸런스 수치**: 승리 점수 = `GameManager.winDarkWebScore`, 증강 비용 = `AugmentSystem.upgradeCost`, 해킹 쿨타임/탈취 = `HackingSystem`, 다운로드 속도 = `DownloadSystem`, 파일 생성 = `FileSpawner` (모두 인스펙터 SerializeField).
- **증강 아이콘**: `AugmentDefinition.icon`이 비면 UI가 카테고리 기본(방패/번개)로 폴백.

---

## 7. 미해결 / TODO / 주의

- [ ] **패배 조건(Step 13) 미구현** — `GameState.Lose` 전환 로직 없음. 결과 패널은 재사용 가능.
- [ ] **플레이어를 공격하는 주체(AI 해킹) 없음** → 보안 증강이 방어할 대상이 아직 없어 샘플 효과는 경제/유틸 위주.
- [ ] **업로드 피드백 UX** — 보유 파일 0일 때 클릭하면 무반응. 토스트/사운드 등 피드백 권장.
- [ ] **임시 스프라이트 → 실제 에셋** 교체. 시스템 오브젝트(다크웹/보안/해킹)는 실제 아이콘 적용 완료. 남은 placeholder: 파일/폴더/플레이어, 증강 아이콘.
- [ ] **암호 소유 구조**: "플레이어/더미 각자 암호" 권장안으로 구현함(미확정 결정). 다르면 `HackingSystem`/`PlayerData` 조정 필요.
- [ ] **서버 연동**: 현재 `StubServerClient`(로컬 스텁). 실제 서버 생기면 `IServerClient` 구현 후 `ServerClient.Current`에 주입. `ConnectRequest`에 필드 추가해 전송.
- [ ] **dev로 PR**: `feature/ugui-migration` 푸시됨, PR은 미생성.

### 검증 시 주의 (MCP/에디터)
- Unity 에디터가 **백그라운드(비포커스)면 Play 모드 프레임이 멈춤**(`Time.frameCount` 고정) → `Update` 폴링 UI가 갱신 안 된 것처럼 보임. 코드 버그 아님. 유저가 Game 뷰 포커스하고 플레이하면 정상. (검증은 동기 호출/수동 `Update` invoke로 했음.)
- UI는 `UiRoot.Root`(UICanvas) 아래 생성되므로, 컴포넌트의 `GetComponentsInChildren`가 아니라 해당 패널 GameObject 기준으로 탐색해야 함.

---

## 8. 주요 파일 맵

```
Assets/
  Fonts/                         NanumGothic ttf + SDF asset + OFL
  TextMesh Pro/                  TMP essentials
  ICON_image/                    아이콘 시트(icon_list / icon_design_2) + 크롭본(다크웹/보안/해킹)
  Data/
    FileSpritePool.asset
    SecurityAugmentPool.asset / HackingAugmentPool.asset
    Augments/                    샘플 증강 4종
  Scenes/
    LoginScene.unity             빌드 index 0 — 닉네임 입력 + 접속 (LoginController)
    GameScene.unity              빌드 index 1 — GameManager에 모든 시스템/뷰 컴포넌트
  Scripts/
    Core/        GameManager, GameState, GameSession(닉네임 세션)
    Data/        PlayerData, CollectedFile
    Network/     ServerTypes(ConnectRequest/Result/IServerClient), StubServerClient, ServerClient(제공자)
    Systems/     WorldClickInput, DownloadSystem, InventorySystem, DarkWebSystem, HackingSystem
    World/       PlayerActor, DummyPlayerActor, FileObject, FileSpawner, FileSpritePool,
                 SystemObject, RuntimeSpriteFactory, GridBackground
    UI/          UiRoot, UiFactory, MyFolderPanelView, HudView, DownloadProgressView,
                 HackingPanelView, FileTooltipController,
                 LoginSceneController, InitialPasswordSetupView
    Augments/    AugmentTypes, AugmentDefinition, AugmentPool, AugmentSystem
```

### 빌드 씬 순서 (중요)
`File > Build Settings`(또는 `EditorBuildSettings.scenes`)에 **[0] LoginScene, [1] GameScene** 등록됨. 빌드/런타임 `SceneManager`는 이 순서를 따름. 에디터 Play는 열린 씬을 실행하는 점에 유의.

### GameScene 주요 오브젝트
- `GameManager` (컴포넌트 다수: 위 Systems/UI 전부)
- `Player`, `DummyPlayer` (폴더 아이콘 + 콜라이더)
- `FileSpawner`, `GridBackground`
- `DarkWeb`(0,-4) / `SecuritySystem`(-4,-4) / `HackingSystem_Upload`(4,-4)
- `Main Camera`(ortho, 흰 배경), `Global Light 2D`
- 런타임 생성: `UICanvas`, `EventSystem`
