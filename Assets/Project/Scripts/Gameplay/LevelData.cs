using UnityEngine;

namespace FoodHunt
{
    [CreateAssetMenu(menuName = "Food Hunt/Level Data", fileName = "Level")]
    public sealed class LevelData : ScriptableObject
    {
        [SerializeField, Min(1)] internal int width = 1;
        [SerializeField, Min(1)] internal int height = 1;
        [SerializeField] internal int[] cells = { 0 };
        [SerializeField] internal QueueColumn[] queues;
    }
}
