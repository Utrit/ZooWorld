using UnityEngine;
using VContainer;

namespace Scope
{
    public class SOInstaller : ScriptableObject
    {
        public virtual void Install(IContainerBuilder builder)
        {
        }
    }
}