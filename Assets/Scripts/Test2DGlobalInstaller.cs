using System.Threading.Tasks;
using RPGFramework.Core.Dialogue;
using RPGFramework.DI;
using UnityEngine;

namespace Test2D
{
    /// <summary>
    /// The project's global installer: the Starter's bindings, and those the project adds for its use cases, which the
    /// Starter a user copies does not want.
    /// </summary>
    internal sealed class Test2DGlobalInstaller : GlobalInstallerBase
    {
        [SerializeField]
        [Tooltip("The Starter's installer, holding this project's audio")]
        private GlobalInstallerBase m_Starter;

        public override void InstallBindings(IDIContainer container)
        {
            m_Starter.InstallBindings(container);

            container.BindSingleton<IDialogueCommandDatabase, Test2DDialogueCommandDatabase>();
        }

        public override Task Bootstrap(IDIResolver resolver) => m_Starter.Bootstrap(resolver);
    }
}
