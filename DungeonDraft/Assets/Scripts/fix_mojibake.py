import os

def replace_lines(filepath, replacements):
    with open(filepath, 'r', encoding='utf-8') as f:
        lines = f.readlines()
    for line_num, new_text in replacements.items():
        if 1 <= line_num <= len(lines):
            lines[line_num - 1] = new_text + '\n'
    with open(filepath, 'w', encoding='utf-8') as f:
        f.writelines(lines)

base_dir = r'H:\Git\Portpolio\DungeonDraft\Client\DungeonDraft\Assets\Scripts\Core'

replace_lines(os.path.join(base_dir, 'Weapon', 'WeaponBase.cs'), {
    7: '    // 소유 엔티티 참조',
    13: '    // 공격 상태 확인 (자식 클래스에서 오버라이드 가능)',
    42: '    /// <summary>초기화 시 데이터 설정 (프리팹 로드 시 null일 경우 대비)</summary>',
    56: '                DLog.Warning($"[WeaponBase] {gameObject.name} IWeaponAnimator 없음");',
    70: '    // -- 공격 --',
    80: '    // -- 대시 --'
})

replace_lines(os.path.join(base_dir, 'Manager', 'BaseSubGameManager.cs'), {
    4: '/// <summary>',
    5: '/// GameManager에 종속되는 하위 매니저의 추상 기반 클래스',
    6: '///',
    7: '/// 초기화 계약:',
    8: '/// - Unity Awake() 순서는 비결정적이므로 외부 의존성 접근 금지',
    9: '/// - GameManager.Initialize()에서 명시적으로 Initialize(GameManager)를 호출',
    10: '/// - ResourceManager 접근 및 다른 매니저 참조는 OnInitialize() 이후에 수행',
    11: '///',
    12: '/// 게임 상태 수명주기:',
    13: '/// - OnGameStart(): 게임 시작 (무기 선택 완료, 첫 방 시작)',
    14: '/// - OnRoomClear(): 방 클리어 (모든 미니언 사망)',
    15: '/// - OnNextRound(): 스탯 선택 완료 후 다음 방 진행',
    16: '/// - OnGameOver(): 플레이어 사망 시 게임 오버',
    17: '/// </summary>',
    22: '    // -- Unity 수명주기 --',
    24: '    /// <summary>Unity Awake: 자신의 컴포넌트만 접근. 외부 의존성 접근 금지.</summary>',
    27: '    // -- 초기화 계약 --',
    30: '    /// <summary>',
    31: '    /// GameManager가 Awake 완료 후 명시적으로 호출.',
    32: '    /// 이 시점에서 GameManager 참조와 ResourceManager 접근을 보장함',
    33: '    /// </summary>',
    37: '            DLog.Warning($"[{GetType().Name}] 이미 초기화됨. 중복 호출 무시.");',
    46: '    /// <summary>초기화 로직 구현 지점. ResourceManager 접근 가능</summary>',
    49: '    // -- 게임 상태 수명주기 --',
    51: '    /// <summary>게임 시작 (무기 선택 완료, 첫 방 시작)</summary>',
    54: '    /// <summary>방 클리어 (모든 미니언 사망)</summary>',
    57: '    /// <summary>스탯 선택 완료 후 다음 방 진행</summary>',
    60: '    /// <summary>플레이어 사망 시 게임 오버</summary>',
    63: '    // -- 상태 조회 --',
    65: '    /// <summary>초기화 완료 여부</summary>'
})

replace_lines(os.path.join(base_dir, 'Controller', 'AIController.cs'), {
    6: '    // 입력 상태',
    20: '    // 외부 참조',
    23: '    // Target 세팅',
    34: '    // -- IStateMachine --',
    43: '        DLog.Info($"[AIController] {gameObject.name} -> {currentStateName}");',
    46: '    // -- IController --',
    93: '    // -- 명령 메서드 (State에서 호출) --'
})

replace_lines(os.path.join(base_dir, 'Weapon', 'MeleeWeaponBase.cs'), {
    12: '    protected Vector3 primaryAttackDirection;  // 공격 시작 방향',
    13: '    protected Vector3 secondaryAttackDirection;  // 공격2 시작 방향',
    15: '    // 공격2 중 이동/회전 가능 여부 (무기별 설정)',
    19: '    // 대시 상태',
    37: '        // 소유자의 레이어에 따라 타겟 레이어 자동 설정',
    54: '        // 공격 타이머 갱신',
    78: '    // -- 공격 상태 관리 --',
    91: '        primaryAttackDirection = transform.forward;  // weapon 자신의 forward 사용 (owner가 회전하지 않으므로)',
    104: '    // -- 근접 공격 판정 --',
    126: '        // Gizmo에 저장',
    133: '    // -- 대시 공통 --',
    186: '            // 플레이: 공격 중일 때 저장된 방향으로 시각화',
    206: '        // 부채꼴 (각도 범위)',
    233: '    // -- 대시 --',
    237: '        // 대시 시 진행 중인 공격 취소'
})

print('Done')
