using RPGFramework.DI;

namespace Test2D.Field
{
    /// <summary>The game's own bindings for the field's scene: none, as the module binds what it needs where a game does not.</summary>
    internal sealed class FieldModuleSceneInstaller : SceneInstallerBase
    {
        public override void InstallBindings(IDIContainer container)
        {
        }
    }
}
