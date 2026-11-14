namespace GameEngine.Core.Physics;

/// <summary>
/// 物理システムファクトリ。
/// 軽量独自物理（SimplePhysicsSystem）または将来の BEPUphysics v2 を生成する。
/// </summary>
public static class PhysicsFactory
{
    public static IPhysicsSystem CreatePhysicsSystem(PhysicsEngineType type)
    {
        return type switch
        {
            PhysicsEngineType.Simple => new SimplePhysicsSystem(),
            PhysicsEngineType.BepuV2 => throw new NotImplementedException("BEPUphysics v2 は将来統合予定です"),
            _ => throw new ArgumentException($"未サポートの物理エンジン: {type}", nameof(type)),
        };
    }
}

/// <summary>物理エンジンタイプ</summary>
public enum PhysicsEngineType
{
    /// <summary>軽量独自物理（Phase 1〜3 デフォルト）</summary>
    Simple,

    /// <summary>BEPUphysics v2（将来統合予定、フル剛体物理）</summary>
    BepuV2,
}