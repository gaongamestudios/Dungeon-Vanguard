# 던전 뱅가드 (Dungeon Vanguard)

Unity로 만드는 던전 게임 프로젝트입니다.

## 개발 환경

| 항목 | 버전 |
| --- | --- |
| Unity 에디터 | **7000.0.0b2** (Unity 7 베타) |
| Git LFS | 필수 |

> 베타 버전은 자주 업데이트됩니다. 에디터 버전을 올리면 `ProjectSettings/ProjectVersion.txt`가 바뀌니, 그 변경도 같이 커밋해 주세요.

## 처음 세팅하는 방법 (최초 1회)

이 저장소에는 아직 Unity가 만드는 `ProjectSettings/`, `Packages/` 폴더가 없습니다. 에디터에서 한 번 생성해서 넣어 주어야 합니다.

1. Git LFS 설치 후 한 번 실행: `git lfs install`
2. 저장소 클론: `git clone https://github.com/gaongamestudios/Dungeon-Vanguard.git`
3. Unity Hub에서 **7000.0.0b2** 설치 (Installs → Install Editor → Pre-releases 탭)
4. Unity Hub에서 새 프로젝트를 **클론한 폴더가 아닌 다른 곳**에 만들기 (템플릿은 원하는 것으로, 예: Universal 2D / Universal 3D)
5. 만든 프로젝트에서 `Assets/`, `Packages/`, `ProjectSettings/` 세 폴더를 클론한 `Dungeon-Vanguard` 폴더로 복사 (Assets는 합치기)
6. Unity Hub → Add → Add project from disk 로 `Dungeon-Vanguard` 폴더 열기
7. 에디터가 `.meta` 파일을 만들면 전부 커밋하고 푸시

에디터 설정 권장값 (Edit → Project Settings → Editor):
- Version Control Mode: **Visible Meta Files**
- Asset Serialization Mode: **Force Text**

## 폴더 구조

직접 만든 에셋은 모두 `Assets/_Project/` 아래에 둡니다. 스토어나 외부 패키지 에셋은 `Assets/` 바로 아래에 두어 섞이지 않게 합니다.

```
Assets/_Project/
├── Art/            # Sprites, Models, Materials, Animations
├── Audio/          # BGM, SFX
├── Prefabs/
├── Scenes/
├── Scripts/
│   ├── Runtime/    # 게임 코드
│   └── Editor/     # 에디터 확장 코드
├── ScriptableObjects/
├── Settings/       # 렌더 파이프라인, 입력 설정 등
└── UI/
```

## Git 규칙

- 이미지, 3D 모델, 오디오, 영상, 폰트 같은 바이너리는 `.gitattributes`에 따라 Git LFS로 올라갑니다.
- `.meta` 파일은 항상 원본 파일과 함께 커밋합니다.
- `Library/`, `Temp/`, `Logs/`, `UserSettings/` 등은 `.gitignore`로 제외됩니다.

## 타일 규격

| 항목 | 값 | 이유 |
| --- | --- | --- |
| 타일 한 칸 (월드) | **1 유닛** (1m로 취급) | 좌표·길찾기·ECS `int2` 변환이 가장 단순 |
| 타일 아트 | **32×32 px, PPU 32** | 16px는 정착민·아이템 구분이 어렵고, 64px는 아트 작업량이 4배 |
| 청크 | **32×32 타일** | 청크 하나 = 메시 하나(정점 4096개, 16비트 인덱스), 저장·네트워크 동기화·ECS 엔티티 단위 |
| 기본 맵 | 8×8 청크 = 256×256 타일 | `TileMapBootstrap`에서 변경 |

- 기준값은 `Scripts/Runtime/World/Tiles/TileGrid.cs` 한 곳에만 있습니다.
- 타일 이미지는 `Assets/_Project/Art/Sprites/Tiles/`에 넣으면 PPU 32, Point 필터, 무압축으로 자동 임포트됩니다.
- 카메라 줌은 0.25 / 0.5 / 1 / 2 / 3 / 4배 단계입니다. 1배 이상의 정수 배율에서 픽셀이 선명합니다.

### 타일맵 테스트

1. 메뉴 **Dungeon Vanguard → 타일맵 테스트 씬 만들기** 실행 (`Scenes/TileMapTest.unity` 생성)
2. Play
3. WASD/방향키 이동(Shift 빠르게), 휠 줌, 가운데 버튼 드래그 이동
4. 숫자키 1~7로 타일 선택, 왼쪽 클릭으로 칠하기
