# HolyPolyMoly
HolyPolyMoly 프로젝트에서 작업했던 작업물입니다.

> 이 저장소는 팀 프로젝트에서 **제가 담당한 파트의 코드**를 모아둔 것입니다.
> (전체 Unity 프로젝트가 아니므로 단독 실행은 불가합니다)

## 📌 담당 파트

- **보드 게임 로직** — 주사위, 이동, 타일 구매/인수, 통행료, 트로피, 턴 시스템
- **노드(칸) 시스템** — 상속과 인터페이스 기반의 확장 가능한 보드 칸 구조
- **미니게임 (폭탄 돌리기)** — 실시간 위치 동기화 기반 술래잡기형 미니게임
- **네트워크 패킷 처리** — TCP 소켓 + Protobuf 기반 서버 통신 핸들러
- **커스텀 보드 에디터** — 에디터 확장으로 보드 맵을 제작하는 개발 도구

## 🗂 폴더 구조

```
├── BoardEditor/   # 유니티 커스텀 에디터 - 보드 맵 제작 툴
│   ├── BoardCreator.cs        # 에디터 입력(WASD/Enter/Tab 등) 중계 및 상태 관리
│   ├── CustomCreate.cs        # 인스펙터/씬 GUI (툴바, 프리팹 그리드, Handles 시각화)
│   ├── BaseInputCreator.cs    # 입력 모드 공통 베이스
│   ├── CreateInput.cs         # [Create 모드] 노드 배치
│   ├── ConnectInput.cs        # [Connect 모드] 노드 간 연결 + Undo(Stack)
│   ├── MoveInput.cs           # [Move 모드] 배치된 노드 이동
│   └── ViewNextNode.cs
│
├── Node/          # 보드 칸(노드) 시스템
│   ├── MapInterface.cs        # IBoardNode / IAction / IPurchase / IToggle 인터페이스
│   ├── BaseNode.cs            # 노드 공통 로직 (다음 칸 탐색, 분기점 화살표 생성)
│   ├── AreaNode.cs            # 구매/인수/통행료가 발생하는 땅 칸
│   ├── TrophyNode.cs          # 트로피 구매 칸
│   └── MiniGameNode.cs        # 도착 시 미니게임 시작 칸
│
├── MiniGame/      # 미니게임 - 폭탄 돌리기
│   ├── GameBombDelivery.cs    # 미니게임 생명주기 (Init → GameStart → GameOver)
│   └── Bomb.cs                # 폭탄 추적/전달 판정, 폭발 처리
│
├── Network/       # 서버 패킷 수신 핸들러 (partial class)
│   ├── SocketManager_Board.cs         # 주사위, 이동, 구매, 패널티, 턴, 게임 종료
│   └── SocketManager_BombDelivery.cs  # 미니게임 준비/시작, 위치 동기화, 사망, 랭킹
│
└── UI/            # 보드 관련 UI
    ├── BoardUI.cs / BoardTokenUI.cs   # 플레이어 골드/상태 표시
    ├── PurchaseNodeUI.cs              # 타일 구매 확인 팝업 (IPurchase 의존성 주입)
    ├── PenaltyUI.cs                   # 통행료 팝업
    └── BoardResultUI.cs / BoardResultRankUI.cs  # 게임 결과 랭킹
```

## 🎮 핵심 구현 내용

### 1. 노드(칸) 시스템 — 상속 + 인터페이스 설계

모든 보드 칸은 `BaseNode`를 상속하고, 역할별 동작은 인터페이스(`IAction`, `IPurchase`, `IToggle`)로 분리했습니다.

- `BaseNode` — 다음 칸 탐색(`TryGetNode`), 분기점에서 방향 선택 화살표 자동 생성
- `AreaNode` — 빈 땅 구매 / 남의 땅 통행료 지불 / 1.5배 가격으로 인수
- `TrophyNode` — 트로피 활성화 시에만 정지(`IsStopCondition` 오버라이드)
- `MiniGameNode` — 도착 시 미니게임 트리거

UI(`PurchaseNodeUI`)는 `IPurchase` 인터페이스만 주입받아 동작하므로, 새로운 구매형 칸이 추가되어도 UI 수정이 필요 없습니다.

### 2. 서버 권한(Server-Authoritative) 방식 네트워크 처리

TCP 소켓 + **Google Protobuf** 패킷(`GamePacket`)을 사용하며, `Request → Response(요청자) / Notification(전체 브로드캐스트)` 구조로 처리합니다.

- 주사위 결과, 골드 증감, 타일 소유권 등 모든 판정은 서버 값으로 동기화
- `SocketManager`를 partial class로 나눠 보드/미니게임 핸들러를 분리
- 골드 변화량을 이전 값과 비교해 UI 이벤트(증감 연출)로 변환

### 3. 미니게임 — 폭탄 돌리기

- 폭탄을 가진 플레이어가 다른 플레이어와 **일정 거리 이내로 접근하면 폭탄 전달을 서버에 요청**
- 서버 판정으로 폭탄 이동/폭발(탈락)이 전체 클라이언트에 동기화
- 폭탄 보유자는 이동속도 1.2배 버프, 전달받은 직후에는 잠시 스턴 처리
- 서버가 보내주는 위치를 코루틴 보간(`ServerMove`)으로 부드럽게 이동

### 4. 커스텀 보드 에디터 (Unity Editor 확장)

보드 맵을 씬에서 직접 제작할 수 있는 개발 도구입니다.

- **Tab 키로 3가지 모드 전환**: Create(배치) / Connect(연결) / Move(이동)
- Addressables에서 노드 프리팹을 불러와 인스펙터에 **프리팹 선택 그리드** 표시
- `Handles` API로 씬 뷰에 노드 연결 상태를 실시간 시각화 (연결됨=초록, 연결 예정=빨강)
- `Stack<Action>` 기반 **Undo** 지원

## 🛠 기술 스택

| 구분 | 내용 |
|---|---|
| 엔진 | Unity (C#) |
| 네트워크 | TCP Socket, Google Protobuf |
| 리소스 | Addressables (비동기 로드) |
| 입력 | Unity Input System |
| UI | UGUI |
