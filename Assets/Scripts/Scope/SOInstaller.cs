using System.Collections.Generic;
using UnityEngine;
using VContainer;

namespace Scope
{
    [CreateAssetMenu(fileName = "New SO Installer", menuName = "SO Installer")]
    public class SOInstaller : ScriptableObject
    {
        [SerializeField] private List<ScriptableObject> _serializedObjects;
        
        public virtual void Install(IContainerBuilder builder)
        {
            foreach (var serializedObject in _serializedObjects)
            {
                builder.RegisterInstance(serializedObject).AsSelf();
            }
        }
    }
}