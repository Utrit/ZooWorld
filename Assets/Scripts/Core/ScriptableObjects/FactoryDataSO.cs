using Core.Structs;
using UnityEngine;

namespace Core.ScriptableObjects
{
    [CreateAssetMenu(fileName = "FactoryData",menuName = "ScriptableObjects/FactoryDataSO")]
    public class FactoryDataSO : ScriptableObject
    {
        [SerializeField] public FactoryEntityData[] EntityDatas;
    }
}