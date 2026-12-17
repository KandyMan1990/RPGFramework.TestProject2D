using System;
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
    /// every one must be in the build's scene list. Add a module of your own here.
    /// </summary>
    internal sealed class StarterModuleDatabase : IModuleDatabase
    {
        ModuleDefinition IModuleDatabase.GetModule(byte moduleId)
        {
            return moduleId switch
                   {
                       FieldConstants.MODULE_ID        => new ModuleDefinition(typeof(IFieldModule), "FieldModule"),
                       MenuConstants.MODULE_ID         => new ModuleDefinition(typeof(IMenuModule), "MenuModule"),
                       BattleConstants.MODULE_ID       => new ModuleDefinition(typeof(IBattleModule), "BattleModule"),
                       SplashScreenConstants.MODULE_ID => new ModuleDefinition(typeof(ISplashScreenModule), "SplashScreenModule"),
#if ENABLE_RPG_FRAMEWORK_DEBUG
                       DebugRoomConstants.MODULE_ID    => new ModuleDefinition(typeof(IDebugRoomModule), "DebugRoomModule"),
#endif
                       _                               => throw new ArgumentOutOfRangeException(nameof(moduleId), moduleId, null)
                   };
        }
    }
}
