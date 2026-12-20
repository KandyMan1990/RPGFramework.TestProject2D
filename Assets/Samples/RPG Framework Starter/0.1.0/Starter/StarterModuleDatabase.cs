#if UNITY_EDITOR
using System;
#endif
using RPGFramework.Battle.SharedTypes;
using RPGFramework.Battle.SharedTypes.Constants;
using RPGFramework.Core.Databases;
#if ENABLE_RPG_FRAMEWORK_DEBUG
using RPGFramework.DebugRoom.SharedTypes;
using RPGFramework.DebugRoom.SharedTypes.Constants;
#endif
using RPGFramework.Field.SharedTypes;
using RPGFramework.Field.SharedTypes.Constants;
using RPGFramework.Menu.SharedTypes;
using RPGFramework.Menu.SharedTypes.Constants;
using StarterSample.SplashScreen;

namespace StarterSample
{
    /// <summary>
    /// Each module's id to the interface its scene binds it as, and the scene's name. The scenes are the module samples';
    /// every one must be in the build's scene list, which a player build checks. Add a module of your own here, above
    /// the splash screen's, the last case: an id the game has no module for is refused in the editor and starts the
    /// game again in a player.
    /// </summary>
    internal sealed class StarterModuleDatabase : IModuleDatabase
    {
        ModuleDefinition IModuleDatabase.GetModule(byte moduleId)
        {
            switch (moduleId)
            {
                case FieldConstants.MODULE_ID:
                    return new ModuleDefinition(typeof(IFieldModule), "FieldModule");
                case MenuConstants.MODULE_ID:
                    return new ModuleDefinition(typeof(IMenuModule), "MenuModule");
                case BattleConstants.MODULE_ID:
                    return new ModuleDefinition(typeof(IBattleModule), "BattleModule");
#if ENABLE_RPG_FRAMEWORK_DEBUG
                case DebugRoomConstants.MODULE_ID:
                    return new ModuleDefinition(typeof(IDebugRoomModule), "DebugRoomModule");
#endif
                case SplashScreenConstants.MODULE_ID:
#if !UNITY_EDITOR
                default:
#endif
                    return new ModuleDefinition(typeof(ISplashScreenModule), "SplashScreenModule");
#if UNITY_EDITOR
                default:
                    throw new ArgumentOutOfRangeException(nameof(moduleId), moduleId, null);
#endif
            }
        }
    }
}
