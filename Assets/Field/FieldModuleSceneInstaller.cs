using RPGFramework.DI;
using RPGFramework.Field;

namespace Test2D.Field
{
    /// <summary>The game's own bindings for the field's scene: its opcodes, as the module binds what it needs where a game does not.</summary>
    internal sealed class FieldModuleSceneInstaller : SceneInstallerBase
    {
        public override void InstallBindings(IDIContainer container)
        {
            container.BindSingleton<FishingLine, FishingLine>();
            container.BindSingleton<PartyMp, PartyMp>();
            container.BindSingleton<IFieldGameOpCodeDatabase, GameOpCodeDatabase>();
        }
    }
}
