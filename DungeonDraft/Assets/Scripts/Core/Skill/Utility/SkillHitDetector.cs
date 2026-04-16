using System.Collections.Generic;
using UnityEngine;

namespace DungeonDraft.Skill
{
    /// <summary>
    /// 스킬 범위 판정 유틸리티 (Static)
    ///
    /// 설명:
    /// - 즉발형 스킬의 범위 판정을 담당
    /// - 타겟 탐색 및 필터링 (LayerMask 기반)
    /// - 중복 히트 방지 (이미 히트한 타겟 제외)
    ///
    /// 사용 예시:
    /// var targets = SkillHitDetector.DetectDamageablesInSphere(center, radius, targetLayer);
    /// foreach (var target in targets)
    /// {
    ///     target.TakeDamage(damage);
    /// }
    /// </summary>
    public static class SkillHitDetector
    {
        /// <summary>구 범위 내 Collider 검색</summary>
        /// <param name="center">검색 중심점</param>
        /// <param name="radius">검색 반경</param>
        /// <param name="targetLayer">대상 레이어</param>
        /// <returns>충돌한 Collider 배열</returns>
        public static Collider[] DetectCollidersInSphere(Vector3 center, float radius, LayerMask targetLayer)
        {
            return Physics.OverlapSphere(center, radius, targetLayer);
        }

        /// <summary>박스 범위 내 Collider 검색</summary>
        /// <param name="center">검색 중심점</param>
        /// <param name="halfExtents">박스 반길이 (width/2, height/2, depth/2)</param>
        /// <param name="targetLayer">대상 레이어</param>
        /// <returns>충돌한 Collider 배열</returns>
        public static Collider[] DetectCollidersInBox(Vector3 center, Vector3 halfExtents, LayerMask targetLayer)
        {
            return Physics.OverlapBox(center, halfExtents, Quaternion.identity, targetLayer);
        }

        /// <summary>캡슐 범위 내 Collider 검색</summary>
        /// <param name="point1">캡슐 끝점 1</param>
        /// <param name="point2">캡슐 끝점 2</param>
        /// <param name="radius">캡슐 반경</param>
        /// <param name="targetLayer">대상 레이어</param>
        /// <returns>충돌한 Collider 배열</returns>
        public static Collider[] DetectCollidersInCapsule(Vector3 point1, Vector3 point2, float radius, LayerMask targetLayer)
        {
            return Physics.OverlapCapsule(point1, point2, radius, targetLayer);
        }

        /// <summary>구 범위 내 IDamageable 검색</summary>
        /// <param name="center">검색 중심점</param>
        /// <param name="radius">검색 반경</param>
        /// <param name="targetLayer">대상 레이어</param>
        /// <returns>IDamageable 배열</returns>
        public static IDamageable[] DetectDamageablesInSphere(Vector3 center, float radius, LayerMask targetLayer)
        {
            var colliders = DetectCollidersInSphere(center, radius, targetLayer);
            return ExtractDamageables(colliders);
        }

        /// <summary>박스 범위 내 IDamageable 검색</summary>
        /// <param name="center">검색 중심점</param>
        /// <param name="halfExtents">박스 반길이</param>
        /// <param name="targetLayer">대상 레이어</param>
        /// <returns>IDamageable 배열</returns>
        public static IDamageable[] DetectDamageablesInBox(Vector3 center, Vector3 halfExtents, LayerMask targetLayer)
        {
            var colliders = DetectCollidersInBox(center, halfExtents, targetLayer);
            return ExtractDamageables(colliders);
        }

        /// <summary>캡슐 범위 내 IDamageable 검색</summary>
        /// <param name="point1">캡슐 끝점 1</param>
        /// <param name="point2">캡슐 끝점 2</param>
        /// <param name="radius">캡슐 반경</param>
        /// <param name="targetLayer">대상 레이어</param>
        /// <returns>IDamageable 배열</returns>
        public static IDamageable[] DetectDamageablesInCapsule(Vector3 point1, Vector3 point2, float radius, LayerMask targetLayer)
        {
            var colliders = DetectCollidersInCapsule(point1, point2, radius, targetLayer);
            return ExtractDamageables(colliders);
        }

        /// <summary>
        /// 구 범위 내 IDamageable 검색 (중복 제외)
        /// 같은 스킬 실행 내에서 같은 타겟을 여러 번 히트하지 않도록 함
        /// </summary>
        /// <param name="center">검색 중심점</param>
        /// <param name="radius">검색 반경</param>
        /// <param name="targetLayer">대상 레이어</param>
        /// <param name="alreadyHit">이미 히트한 타겟 HashSet (ref)</param>
        /// <returns>새로 히트한 IDamageable 배열</returns>
        public static IDamageable[] DetectDamageablesInSphere(Vector3 center, float radius, LayerMask targetLayer, ref HashSet<IDamageable> alreadyHit)
        {
            var damageables = DetectDamageablesInSphere(center, radius, targetLayer);
            return FilterNewTargets(damageables, ref alreadyHit);
        }

        /// <summary>
        /// 박스 범위 내 IDamageable 검색 (중복 제외)
        /// </summary>
        /// <param name="center">검색 중심점</param>
        /// <param name="halfExtents">박스 반길이</param>
        /// <param name="targetLayer">대상 레이어</param>
        /// <param name="alreadyHit">이미 히트한 타겟 HashSet (ref)</param>
        /// <returns>새로 히트한 IDamageable 배열</returns>
        public static IDamageable[] DetectDamageablesInBox(Vector3 center, Vector3 halfExtents, LayerMask targetLayer, ref HashSet<IDamageable> alreadyHit)
        {
            var damageables = DetectDamageablesInBox(center, halfExtents, targetLayer);
            return FilterNewTargets(damageables, ref alreadyHit);
        }

        /// <summary>
        /// 캡슐 범위 내 IDamageable 검색 (중복 제외)
        /// </summary>
        public static IDamageable[] DetectDamageablesInCapsule(Vector3 point1, Vector3 point2, float radius, LayerMask targetLayer, ref HashSet<IDamageable> alreadyHit)
        {
            var damageables = DetectDamageablesInCapsule(point1, point2, radius, targetLayer);
            return FilterNewTargets(damageables, ref alreadyHit);
        }

        /// <summary>
        /// 중복 제외 필터링
        /// alreadyHit에 없는 타겟만 반환하고, 반환한 타겟들을 alreadyHit에 추가
        /// </summary>
        private static IDamageable[] FilterNewTargets(IDamageable[] candidates, ref HashSet<IDamageable> alreadyHit)
        {
            var newTargets = new List<IDamageable>();

            foreach (var target in candidates)
            {
                if (!alreadyHit.Contains(target))
                {
                    newTargets.Add(target);
                    alreadyHit.Add(target);
                }
            }

            return newTargets.ToArray();
        }

        /// <summary>
        /// Collider 배열에서 IDamageable을 추출
        /// BaseEntity를 찾아 IDamageable 인터페이스 반환
        /// </summary>
        private static IDamageable[] ExtractDamageables(Collider[] colliders)
        {
            var damageables = new List<IDamageable>();

            foreach (var collider in colliders)
            {
                // Collider가 부착된 GameObject부터 시작해서 부모까지 탐색
                var entity = collider.GetComponent<BaseEntity>();

                if (entity != null && entity is IDamageable damageable)
                {
                    // 중복 추가 방지
                    if (!damageables.Contains(damageable))
                    {
                        damageables.Add(damageable);
                    }
                }
            }

            return damageables.ToArray();
        }

        /// <summary>
        /// LayerMask를 이름으로 생성하는 헬퍼 메서드
        /// 스킬 실행 시 Enemy 레이어만 대상으로 할 때 사용
        ///
        /// 예: var enemyLayer = SkillHitDetector.GetLayerMask("Enemy");
        /// </summary>
        public static LayerMask GetLayerMask(string layerName)
        {
            return LayerMask.GetMask(layerName);
        }

        /// <summary>
        /// 여러 레이어를 포함한 LayerMask 생성
        ///
        /// 예: var multiLayer = SkillHitDetector.GetLayerMasks("Enemy", "Boss");
        /// </summary>
        public static LayerMask GetLayerMasks(params string[] layerNames)
        {
            LayerMask mask = 0;
            foreach (var layerName in layerNames)
            {
                mask |= LayerMask.GetMask(layerName);
            }
            return mask;
        }

        // ===== DEBUG / VISUALIZATION =====

        /// <summary>
        /// 구 범위를 에디터에서 시각화 (Gizmo)
        /// SkillExecutor에서 OnPressed 시작 시 호출하면 유용
        /// </summary>
        public static void DrawSphere(Vector3 center, float radius, Color color, float duration = 0.5f)
        {
            Debug.DrawLine(center + Vector3.right * radius, center - Vector3.right * radius, color, duration);
            Debug.DrawLine(center + Vector3.up * radius, center - Vector3.up * radius, color, duration);
            Debug.DrawLine(center + Vector3.forward * radius, center - Vector3.forward * radius, color, duration);
        }

        /// <summary>
        /// 박스 범위를 에디터에서 시각화 (Gizmo)
        /// </summary>
        public static void DrawBox(Vector3 center, Vector3 halfExtents, Color color, float duration = 0.5f)
        {
            var corners = new Vector3[8]
            {
                center + new Vector3(halfExtents.x, halfExtents.y, halfExtents.z),
                center + new Vector3(-halfExtents.x, halfExtents.y, halfExtents.z),
                center + new Vector3(-halfExtents.x, -halfExtents.y, halfExtents.z),
                center + new Vector3(halfExtents.x, -halfExtents.y, halfExtents.z),
                center + new Vector3(halfExtents.x, halfExtents.y, -halfExtents.z),
                center + new Vector3(-halfExtents.x, halfExtents.y, -halfExtents.z),
                center + new Vector3(-halfExtents.x, -halfExtents.y, -halfExtents.z),
                center + new Vector3(halfExtents.x, -halfExtents.y, -halfExtents.z),
            };

            // 앞면
            Debug.DrawLine(corners[0], corners[1], color, duration);
            Debug.DrawLine(corners[1], corners[2], color, duration);
            Debug.DrawLine(corners[2], corners[3], color, duration);
            Debug.DrawLine(corners[3], corners[0], color, duration);

            // 뒷면
            Debug.DrawLine(corners[4], corners[5], color, duration);
            Debug.DrawLine(corners[5], corners[6], color, duration);
            Debug.DrawLine(corners[6], corners[7], color, duration);
            Debug.DrawLine(corners[7], corners[4], color, duration);

            // 좌우 연결
            Debug.DrawLine(corners[0], corners[4], color, duration);
            Debug.DrawLine(corners[1], corners[5], color, duration);
            Debug.DrawLine(corners[2], corners[6], color, duration);
            Debug.DrawLine(corners[3], corners[7], color, duration);
        }
    }
}
