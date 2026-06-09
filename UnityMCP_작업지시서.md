# 흑백해커 — Unity MCP 작업 지시서
> 기준 프로젝트: Assets/Scripts/BWHacker/ | Unity 6 + URP 17.3.0 + IMGUI(OnGUI)

---

## 0. 공통 원칙
- 모든 UI는 기존 방식과 동일하게 **IMGUI(OnGUI 기반)** 로 구현한다.
- 새 상수·수치는 **`GameConfig`(Models.cs)에 정의**하여 한 곳에서 관리한다.
- 추후 확장이 필요한 데이터(파일 스프라이트 풀, 증강 풀 등)는 **`List<>` 또는 `ScriptableObject` 구조**로 준비한다.
- 기존 파일(`GameManager.cs`, `UIController.cs`, `Models.cs` 등)을 수정할 때는 **기존 로직을 최대한 보존**하고 추가·교체만 한다.

---

## 1. 암호 시스템 — 암호 설정 및 재설정 — 암호 설정 및 재설정

### 목표
- 게임 시작 시 플레이어가 **자신의 폴더 암호를 직접 설정**할 수 있다.
- 내 폴더를 클릭하면 **현재 암호 확인 + 재설정 버튼**이 있는 UI가 열린다.

### 암호 구성 규칙 (기존 `PasswordSystem.cs` 기반)
- 4자리, 중복 없음
- 각 자리는 `흑(B)`, `백(W)`, 또는 `숫자(1~9)` 중 하나

### 재설정 규칙
| 현재 값 | 재설정 후 값 |
|---------|------------|
| 흑 (B)  | 백 (W)     |
| 백 (W)  | 흑 (B)     |
| 숫자    | 변경 없음  |

> 예시: `[B, 3, W, 1]` → 재설정 → `[W, 3, B, 1]`

### 작업 내용

1. **`PasswordSystem.cs`** 에 다음 메서드를 추가한다:
   ```csharp
   // 흑↔백 반전, 숫자는 유지
   public void ResetPassword(PlayerState player) { ... }
   ```

2. **`UIController.cs`** — 내 폴더 클릭 시 열리는 모달 UI 수정:
   - 현재 암호를 `[B][W][3][1]` 형태의 라벨로 표시
   - `"암호 재설정"` 버튼 추가 → 클릭 시 `PasswordSystem.ResetPassword()` 호출
   - 닫기 버튼

3. **게임 시작 시 암호 설정 UI** (`GameManager.cs` 또는 별도 `SetupPhase`):
   - `SampleScene` 로드 직후, 게임 루프 시작 전에 암호 설정 페이즈를 삽입
   - 플레이어가 4자리를 순서대로 선택(흑/백/숫자 선택지 버튼)하고 확정하면 게임 시작

---

## 2. 파일 시스템 — 스프라이트 구조

### 목표
- 파일 오브젝트가 **지정된 스프라이트 에셋 풀에서 랜덤 선택**된 이미지를 사용하도록 구조를 잡는다.
- 현재는 에셋이 없으므로 **임시 파일 스프라이트**를 프로그래밍적으로 생성해 사용한다.

### 작업 내용

1. **`Models.cs`** — `GameFile` 데이터 클래스에 스프라이트 필드 추가:
   ```csharp
   public class GameFile {
       // 기존 필드 유지
       public Texture2D sprite; // 렌더링용 텍스처
   }
   ```

2. **`Assets/Scripts/BWHacker/FileAssetPool.cs`** 를 새로 생성:
   ```csharp
   // 스프라이트 풀 — 추후 에셋 추가 시 List에 Texture2D를 추가하기만 하면 됨
   public class FileAssetPool : MonoBehaviour {
       public List<Texture2D> fileSprites; // Inspector or 코드에서 등록
       public Texture2D GetRandom() { ... } // 랜덤 선택 반환
   }
   ```

3. **임시 파일 스프라이트 생성** (`FileAssetPool.Awake()`):
   - `fileSprites`가 비어 있으면 **흰색 사각형 + 모서리 접힌 문서 모양** 텍스처를 코드로 생성해 추가
   - 생성 코드 예시:
     ```csharp
     Texture2D MakeTempFileSprite() {
         var tex = new Texture2D(32, 40);
         // 흰 배경, 우상단 모서리 꺾임, 하단 줄 3개 표시
         // ... 픽셀 드로잉 ...
         tex.Apply();
         return tex;
     }
     ```

4. **`GameManager.cs`** — `SpawnFile()` 또는 `StartDownload()` 에서 `FileAssetPool.GetRandom()`으로 스프라이트를 할당한다.

5. **`UIController.cs`** — 파일 렌더링 시 `GUI.DrawTexture(rect, file.sprite)` 사용.

---

## 3. 폴더 디자인 — 플레이어 아이콘

### 목표
각 플레이어(본인·AI)의 아이콘을 **폴더 모양**으로 교체한다.

### 작업 내용

1. **임시 폴더 텍스처 코드 생성** (`Assets/Scripts/BWHacker/FolderAsset.cs` 또는 `FileAssetPool.cs` 내부):
   - 노란색(또는 하늘색) 사다리꼴 탭 + 직사각형 본체 형태의 32×32 텍스처를 코드로 생성
   - 플레이어 닉네임 또는 "Player" / "AI" 라벨을 폴더 아이콘 아래에 표시

2. **`UIController.cs`** — 플레이어 컬럼 헤더의 기존 아이콘 렌더링 부분을 폴더 텍스처로 교체:
   ```csharp
   GUI.DrawTexture(folderRect, playerFolderTex);
   GUI.Label(labelRect, player.nickname);
   ```

3. 폴더 클릭 영역 = 기존 플레이어 폴더 클릭 영역과 동일하게 유지.

---

## 4. 다크웹 시스템

### 목표
- 다크웹 아이콘을 디자인해 UI에 추가한다.
- 승리 조건 수치(`darkWebWinThreshold`)를 `GameConfig`에서 관리해 쉽게 변경 가능하게 한다.

### 다크웹 아이콘 디자인 (코드 생성)
- 배경: 진한 보라색/검정 원형
- 내부: 거미줄 패턴 (선 드로잉으로 표현)
- 텍스트 라벨: `"DARK WEB"` (빨간색 소형 폰트)
- 크기: 48×48 텍스처

### 작업 내용

1. **`Models.cs` — `GameConfig`** 에 수치 추가:
   ```csharp
   public static class GameConfig {
       // 기존 상수 유지
       public const int DarkWebWinThreshold = 100; // ← 이 값만 바꾸면 승리 조건 변경
   }
   ```

2. **`GameManager.cs`** — `CheckOutcome()`의 다크웹 승리 판정을 `GameConfig.DarkWebWinThreshold` 참조로 교체 (하드코딩 제거).

3. **다크웹 아이콘 텍스처**를 `FolderAsset.cs` 또는 별도 `DarkWebAsset.cs` 에서 코드로 생성.

4. **`UIController.cs`** — 다크웹 UI 영역에 아이콘 텍스처를 `GUI.DrawTexture`로 표시.

---

## 5. 증강 시스템 (Augmentation System)

### 목표
롤토체스 증강처럼, 특정 시스템에 **가치 50짜리 파일을 업로드하면** 해당 계열의 증강 풀에서 **랜덤 1개**를 획득한다.

### 트리거 조건
| 업로드 대상 | 비용 | 증강 풀 |
|------------|------|---------|
| 보안 시스템 (Cloudflare) | 가치 50 | 보안(Security) 증강 풀 |
| 해킹 시스템 | 가치 50 | 해킹(Hacking) 증강 풀 |

### 증강 데이터 구조

**`Models.cs`** 에 추가:
```csharp
[System.Serializable]
public class AugmentData {
    public string id;           // 고유 식별자 (예: "sec_firewall")
    public string displayName;  // 표시 이름 (예: "방화벽 강화")
    public string description;  // 효과 설명 (예: "해킹 시도 실패 시 쿨다운 +2초")
    public Texture2D icon;      // 아이콘 텍스처
    public AugmentType type;    // Security / Hacking
}

public enum AugmentType { Security, Hacking }
```

### 증강 풀 관리

**`Assets/Scripts/BWHacker/AugmentPool.cs`** 를 새로 생성:
```csharp
public class AugmentPool {
    // 풀에 증강 추가는 이 리스트에만 추가하면 됨
    private List<AugmentData> securityPool = new List<AugmentData>();
    private List<AugmentData> hackingPool  = new List<AugmentData>();

    public void RegisterAugment(AugmentData augment) { ... }  // 외부에서 추가 가능
    public AugmentData DrawRandom(AugmentType type)  { ... }  // 랜덤 추출
}
```

### 초기 증강 데이터 (임시, 각 계열 2개씩 등록)

| 계열 | ID | 이름 | 효과 |
|------|----|------|------|
| Security | `sec_firewall` | 방화벽 강화 | 해킹 실패 시 상대 쿨다운 +2초 |
| Security | `sec_encrypt` | 암호화 강화 | 내 암호 자릿수 힌트 1개 가림 |
| Hacking | `hack_bruteforce` | 무차별 대입 | 해킹 시도 횟수 1회 추가 |
| Hacking | `hack_phishing` | 피싱 | 상대 파일 1개 랜덤 다운로드 |

> 추후 증강 추가 시 `AugmentPool`에 `AugmentData` 항목만 추가하면 자동으로 풀에 반영된다.

### 증강 아이콘 (임시 코드 생성)
- 아이콘이 없는 증강은 `AugmentData.icon == null` 체크 후 기본 아이콘(파란 방패 / 빨간 번개 텍스처)을 코드로 생성해 표시.

### UI 흐름

1. 플레이어가 보안/해킹 시스템에 **가치 50 이상 파일**을 업로드 시도
2. `GameManager.TryUpload()` 에서 비용 50 소모 후 `AugmentPool.DrawRandom(type)` 호출
3. **`UIController.cs`** — 증강 선택 모달 표시:
   - 획득한 증강의 아이콘 + 이름 + 효과 표시
   - `"획득"` 버튼 클릭 시 `PlayerState.augments` 리스트에 추가, 모달 닫기
4. 획득된 증강 효과는 해당 시스템(`PasswordSystem`, `GameManager`)에서 `PlayerState.augments` 를 확인해 적용.

---

## 체크리스트 (작업 순서 권장)

- [ ] `PasswordSystem.ResetPassword()` 추가 + 폴더 클릭 UI 수정
- [ ] `FileAssetPool.cs` 생성 + 임시 파일 스프라이트 코드 생성
- [ ] 플레이어 아이콘 → 폴더 텍스처로 교체
- [ ] `GameConfig.DarkWebWinThreshold` 추가 + 다크웹 아이콘 생성
- [ ] `AugmentData` / `AugmentPool` 구조 추가 + 임시 증강 4개 등록 + 증강 모달 UI

---

*흑백해커 · 해킹위험하조 · 게임개발방법론 26-1*
