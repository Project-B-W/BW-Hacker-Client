# BW Hacker Client

흑백 해커 게임의 Unity 멀티플레이어 클라이언트입니다. C++ UDP 게임 서버([`bw-hacker-server`](../../bw-hacker-server))와 통신하며, 최대 4인 매치에서 파일 수집·해킹·다크웹 업로드를 진행합니다.

> **현재 단계: 프로토타입** — 로그인·매칭·파일 선점·해킹·승패 등 핵심 루프는 서버와 연동되어 있으나, 월드 파일 배치·증강 등은 아직 클라이언트 로컬 동작이거나 미완성입니다.

## 다운로드 & 플레이

Unity 설치 없이 바로 플레이할 수 있는 Windows 빌드입니다. 서버 주소는 빌드에 포함되어 **별도 설정 없이** `3.36.159.29:7777`로 자동 접속됩니다.

1. **[bw-hacker.zip (Google Drive)](https://drive.google.com/file/d/1Nmu-17j8bjArcKgu4Icac_VYFqnkbh69/view)** 다운로드
2. 압축 해제 후 실행 파일(`.exe`) 실행
3. 닉네임 입력 → **접속** → 4인 매칭 대기

> 여러 명이 함께 테스트하려면 각자 빌드를 받아 동시에 접속하면 됩니다.

## 개요

| 항목 | 내용 |
|------|------|
| 엔진 | Unity 6 (6000.3.2f1) |
| 렌더링 | URP (Universal Render Pipeline) |
| 통신 | UDP (`UdpGameClient`) |
| 기본 서버 | `3.36.159.29:7777` |
| 매치 규모 | 최대 4인 (슬롯 1~4) |

## 요구 사항

- [Unity Hub](https://unity.com/download) + Unity **6000.3.2f1**
- Windows (에디터 / Standalone 빌드 기준)
- 실행 중인 게임 서버 (`GameServer.exe` 또는 배포 서버)

## 프로젝트 구조

```
BW-Hacker-Client/
├── Assets/
│   ├── Scenes/
│   │   ├── LoginScene.unity    # 로그인 · 매칭 대기
│   │   └── GameScene.unity     # 인게임
│   ├── Scripts/
│   │   ├── Core/               # GameManager, GameSession, GameState
│   │   ├── Network/            # UDP 클라이언트, 패킷 직렬화, IServerClient
│   │   ├── Systems/            # 다운로드, 해킹, 다크웹, 인벤토리 등
│   │   ├── World/              # 플레이어·파일·시스템 오브젝트
│   │   ├── UI/                 # HUD, 패널, 오버레이
│   │   ├── Data/               # PlayerData, CollectedFile
│   │   └── Augments/           # 증강 시스템
│   ├── Resources/ICON_image/     # 빌드용 아이콘 스프라이트 시트
│   └── Plugins/Demigiant/DOTween
└── ProjectSettings/
```

## 씬 흐름

1. **LoginScene** — 닉네임 입력 후 `C_LOGIN` 전송 → `S_LOGIN_SUCCESS` 수신
2. **대기방** — 4인 매칭까지 `C_CURSOR`(heartbeat, 30ms) 유지
3. **매칭 완료** — `S_MATCH_SUCCESS` 수신 후 카운트다운 → **GameScene** 로드
4. **GameScene** — 초기 암호 설정 → 파일 수집·시스템 이용·승패 판정

씬 간 세션 정보(`닉네임`, `userId`, `roomId`, `playerSlot`, 서버 암호)는 `GameSession` 정적 클래스로 전달됩니다.

## 개발 현황 (프로토타입)

### 서버 연동 완료

| 영역 | 내용 |
|------|------|
| 접속 · 매칭 | `C_LOGIN`, `S_MATCH_SUCCESS`, 대기 중 `C_CURSOR` heartbeat |
| 커서 동기화 | `C_CURSOR` / `S_PLAYER_INFO` |
| 파일 선점 | `C_GET_FILE`, `S_GET_FILE_SUCCESS` / `FAIL`, `S_OTHER_PLAYER_GET_FILE` |
| 해킹 | `C_HACK_PASSWORD`, `C_CHANGE_PASSWORD`, 158~161 응답 처리 |
| 승패 | `C_PLAYER_WIN`, `S_LOSE`, `S_PLAYER_ELIMINATED` |

### 클라이언트 로컬 / 미연동

| 영역 | 현재 상태 | 비고 |
|------|-----------|------|
| **파일 위치** | 클라이언트가 랜덤 스폰 | `FileSpawner`가 주기적으로 로컬 생성. `S_FILE_INFO`(154) 수신 핸들러는 있으나 **좌표 필드가 없고**, 서버와 위치 동기화되지 않음 |
| **증강** | 클라이언트 전용 | 보안·해킹 시스템에 파일 가치 업로드 → 증강 선택 UI. **서버에 전송·동기화 없음**. 다크웹 점수 배율 등 일부 효과만 로컬 적용 |
| **증강 콘텐츠** | 소수만 구현 | 보안·해킹 풀 각 3종 ScriptableObject. 추가 예정 |
| **다크웹 업로드** | 클라이언트 로컬 | 점수 계산·진행 UI만 클라이언트에서 처리 (서버 검증 없음) |

### 향후 작업 (TODO)

- [ ] 서버 권위 파일 스폰 — `S_FILE_INFO`에 좌표(또는 별도 패킷) 추가 및 클라이언트 로컬 자동 스폰 제거
- [ ] 증강 획득·보유 상태 서버 동기화 (패킷 설계 필요)
- [ ] 증강 종류·밸런스 확장
- [ ] 다크웹 점수 서버 검증

## 게임플레이 요약

### 승리 / 패배

| 조건 | 결과 |
|------|------|
| 다크웹 점수 **100점** 이상 | 승리 (`C_PLAYER_WIN` 전송) |
| 개인정보 배지(`PersonalFileCount`) **0** | 패배 |
| 해킹 **3회** 피격 | 탈락 (`S_PLAYER_ELIMINATED`) |
| 상대 전원 탈락 | 마지막 생존자 승리 |
| 타 플레이어 승리 | `S_LOSE` 수신 시 패배 |

### 주요 시스템

- **파일 수집** — 월드의 `FileObject` 클릭 → `C_GET_FILE` → 다운로드 진행 후 인벤토리 추가. 월드에 보이는 파일 **위치는 클라이언트가 임의 배치** (플레이어마다 다를 수 있음)
- **다크웹 업로드** — 하단 다크웹 아이콘 클릭 → 보유 파일 가치만큼 업로드(1~8초) → **클라이언트에서** 점수 반영
- **보안 · 해킹 강화 (증강)** — 하단 아이콘 클릭 → 인벤토리 파일 가치 소비 후 증강 1개 선택. **로컬 전용**, 서버 미연동
- **보안 강화 (암호)** — 암호 5비트 전체 반전 (`C_CHANGE_PASSWORD`, 서버 연동)
- **해킹** — 상대 폴더 클릭 후 5비트 암호 추측 (`C_HACK_PASSWORD`). 성공 시 피해자 개인정보 1개 + 인벤토리 전량 드롭 (서버 연동)

### UI / 월드 오브젝트

- 내 폴더 패널: 인벤토리, 암호, 개인정보 배지, 다크웹 점수
- 원격 플레이어: 슬롯별 `RemotePlayerActor` (커서·파일·해킹 연출)
- 해킹 피격 시 `HackedAlertOverlay` / `HackedVictimOverlay` 표시

## 네트워크 아키텍처

```
[Unity Game Logic]
       ↓ IServerClient
[UdpServerClient] ──→ [UdpGameClient] ──UDP──→ [C++ GameServer]
       ↑
[StubServerClient]   (오프라인 단독 테스트용)
```

- **패킷 헤더** (서버와 동일): `[sessionId:8][sequence:4][id:2][payload...]`
- UDP 수신 스레드 → `NetworkMainThreadDispatcher`로 메인 스레드에 디스패치
- 커서 동기화: `CursorSyncSystem`이 `C_CURSOR` / `S_PLAYER_INFO` 처리

패킷 ID 전체 목록은 서버 README [`bw-hacker-server/README.md`](../../bw-hacker-server/README.md)를 참고하세요. 클라이언트 `PacketType.cs`가 `packetTypes.h`와 동기화되어 있습니다.

### 클라이언트 → 서버 (주요)

| ID | 이름 | 용도 |
|----|------|------|
| 100 | C_LOGIN | 접속 |
| 101 | C_GET_FILE | 파일 획득 요청 |
| 103 | C_HACK_PASSWORD | 암호 해킹 시도 |
| 104 | C_CHANGE_PASSWORD | 암호 반전 |
| 105 | C_CURSOR | 커서 위치 + heartbeat |
| 106 | C_PLAYER_WIN | 승리 알림 |

### 서버 → 클라이언트 (주요)

| ID | 이름 | 용도 |
|----|------|------|
| 151 | S_LOGIN_SUCCESS | 로그인 성공 |
| 152 | S_MATCH_SUCCESS | 매칭 완료 (roomId, slot, password) |
| 154 | S_FILE_INFO | 파일 메타 (id, size, value) — **수신 코드만 준비, 위치 동기화 미완** |
| 155~157 | 파일 획득 성공/실패/타인 획득 | |
| 158~161 | 해킹 성공/실패/경고/피격 | |
| 162 | S_LOSE | 패배 |
| 163 | S_PLAYER_ELIMINATED | 탈락 |

## 실행 방법 (개발용)

### 에디터에서 플레이

1. Unity Hub에서 `BW-Hacker-Client` 폴더를 프로젝트로 추가
2. **LoginScene**을 열거나 Build Settings 순서대로 Play (LoginScene → GameScene)
3. 닉네임 입력 후 **접속** — 서버가 떠 있어야 매칭까지 진행됩니다

### 서버 주소 변경

기본값은 `UdpGameClient.DefaultHost` / `DefaultPort` (`3.36.159.29:7777`)입니다.

- **코드**: `Assets/Scripts/Network/UdpGameClient.cs`
- **씬 직렬화**: `LoginScene`의 `LoginSceneController` 컴포넌트 (`serverHost`, `serverPort`)

로컬 서버 테스트 시 `127.0.0.1:7777`로 변경하면 됩니다.

### Standalone 빌드

1. **File → Build Settings** — `LoginScene`, `GameScene` 포함 확인
2. **Build** 실행
3. 빌드 산출물과 함께 `Assets/Resources/ICON_image/`에 있는 스프라이트 시트가 런타임에 로드됩니다 (하단 시스템 아이콘)

## 로컬 / 멀티 에디터 테스트

### StubServerClient (서버 없이 단독)

`ServerClient.Current`를 `StubServerClient`로 교체하면 네트워크 없이 GameScene UI·흐름을 확인할 수 있습니다. 해킹·파일 획득 등은 로컬 시뮬레이션 분기가 있습니다.

```csharp
ServerClient.Current = new StubServerClient();
```

### ParrelSync (멀티 클라이언트)

`manifest.json`에 [ParrelSync](https://github.com/VeriorPies/ParrelSync)가 포함되어 있습니다. 클론 에디터를 띄워 여러 클라이언트를 동시에 서버에 접속할 수 있습니다.

## 주요 의존성

| 패키지 | 용도 |
|--------|------|
| URP | 2D 렌더링 |
| Input System | 입력 |
| TextMesh Pro | UI 텍스트 |
| DOTween | UI 애니메이션 |
| ParrelSync | 멀티 에디터 테스트 |

## 관련 프로젝트

| 경로 | 설명 |
|------|------|
| `../../bw-hacker-server/` | C++ UDP 게임 서버 (권위 서버) |
| `../../bw-hacker-client/` | 클라이언트 저장소 루트 (ParrelSync 클론 폴더 포함) |

서버 빌드·실행 방법은 [`bw-hacker-server/README.md`](../../bw-hacker-server/README.md)를 참고하세요.
