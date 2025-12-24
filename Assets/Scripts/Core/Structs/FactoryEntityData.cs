using System;
using System.Collections.Generic;
using System.Linq;
using Core.Model;
using Core.ScriptableObjects;
using TriInspector;
using UnityEngine;
using Utils;

namespace Core.Structs
{
    [Serializable]
    public struct FactoryEntityData
    {
        [Dropdown(nameof(GetModelTypes))] public string EnityModel;
        [SerializeField] public MonoEntity EntityPrefab;
        [SerializeField] public string EntityId;
        [SerializeField] public BaseEntityConfig EntityConfig;

        private IEnumerable<string> GetModelTypes()
        {
            return TypeUtils.GetImplementingTypes<IModel>().Select(x => x.FullName);
        } 
    }
}