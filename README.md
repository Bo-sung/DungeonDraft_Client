# DungeonDraft Client

Unity 2D 프로토타입 프로젝트

## 프로젝트 구조

```
DungeonDraft/
├── Assets/
│   ├── Scripts/
│   │   ├── Core/         ← 게임 로직 (서버 로직 분리 대비)
│   │   ├── Player/       ← 공략자 관련 스크립트
│   │   ├── Enemy/        ← 몬스터/함정 관련 스크립트
│   │   ├── Card/         ← 카드 시스템 스크립트
│   │   └── UI/           ← UI 로직 스크립트
│   ├── Prefabs/          ← 프리팹 모음
│   ├── Scenes/           ← 씬 파일
│   ├── Art/              ← 아트 에셋 (이미지, 스프라이트 등)
│   └── Settings/         ← 게임 설정 (ScriptableObject 등)
├── Packages/             ← Unity 패키지 매니페스트
├── ProjectSettings/      ← Unity 프로젝트 설정
└── DungeonDraft.sln      ← C# 솔루션 파일
```

## 개발 규칙

- **네이밍**: PascalCase (클래스), camelCase (변수/메서드)
- **폴더 정리**: 각 폴더의 책임 범위를 벗어나면 안 됨
- **네트워크 분리**: 클라이언트 로직을 처음부터 서버와 분리하여 구현
- **프리팹 배치**: Prefabs/ 폴더에 통일하여 관리

## 개발 환경

- **Unity 버전**: (ProjectSettings/ProjectVersion.txt 참고)
- **스크립트 런타임**: .NET 4.x
- **렌더 파이프라인**: URP (Universal Render Pipeline)

## Git 커밋 메시지 규칙

```
feat: 새로운 기능 추가
fix: 버그 수정
refactor: 코드 리팩토링
docs: 문서 수정
style: 포맷팅 변경 (기능 변화 없음)
test: 테스트 추가/수정
chore: 빌드, 의존성 등 변경
```

## 로컬 개발 실행

1. Unity Hub에서 프로젝트 열기: `Client/DungeonDraft`
2. 씬 열기: `Assets/Scenes/` 폴더의 씬 파일 선택
3. Play 버튼으로 테스트

## 보류 항목 (프로토타입 단계)

- 네트워크 / 리슨 서버
- 정식 아트 및 음향
- 다인 협력 모드
