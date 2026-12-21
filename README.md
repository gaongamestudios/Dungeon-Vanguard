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
