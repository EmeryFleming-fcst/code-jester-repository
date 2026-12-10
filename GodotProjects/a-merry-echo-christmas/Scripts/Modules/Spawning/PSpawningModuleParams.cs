namespace Chimera.Modules.Spawning;

/// <summary>
/// A structure of parameters to be used with Spawning Modules.
/// </summary>
/// <see cref="MActorSpawningModule"/>
public readonly record struct PSpawningModuleParams(
    bool IsOneShot,
    bool DestroyOnComplete,
    bool ObjectsPooled,
    bool IsRandomDelay,
    bool DelayOnSpawn)
{
    public static readonly PSpawningModuleParams OneShotSpawn = new(
        true, false, false, false, true);
    public static readonly PSpawningModuleParams RandomOneShotSpawn = new(
        true, false, false, true, true);
    public static readonly PSpawningModuleParams OneShotSpawnDestroyed = new(
        true, true, false, false, true);
    public static readonly PSpawningModuleParams RandomOneShotSpawnDestroyed = new(
        true, true, false, true, true);
    public static readonly PSpawningModuleParams OneShotPooled = new(
        true, false, true, false, true);
    public static readonly PSpawningModuleParams RandomOneShotPooled = new(
        true, false, true, true, true);
    public static readonly PSpawningModuleParams OneShotPooledDestroyed = new(
        true, true, true, false, true);
    public static readonly PSpawningModuleParams RandomOneShotPooledDestroyed = new(
        true, true, true, true, true);
    public static readonly PSpawningModuleParams IndefiniteSpawn = new(
        false, false, false, false, true);
    public static readonly PSpawningModuleParams RandomIndefiniteSpawn = new(
        false, false, false, true, true);
    public static readonly PSpawningModuleParams IndefiniteSpawnDestroyed = new(
        false, true, false, false, true);
    public static readonly PSpawningModuleParams RandomIndefiniteSpawnDestroyed = new(
        false, true, false, true, true);
    public static readonly PSpawningModuleParams IndefinitePooled = new(
        false, false, true, false, true);
    public static readonly PSpawningModuleParams RandomIndefinitePooled = new(
        false, false, true, true, true);
    public static readonly PSpawningModuleParams IndefinitePooledDestroyed = new(
        false, true, true, false, true);
    public static readonly PSpawningModuleParams RandomIndefinitePooledDestroyed = new(
        false, true, true, true, true);

} // end struct