using UnityEngine;

namespace FoodHunt
{
    [CreateAssetMenu(menuName = "Food Hunt/Level Progress", fileName = "LevelProgress")]
    public sealed class LevelProgress : ScriptableObject
    {
        private const string Key = "FoodHunt.CurrentLevel";

        [Tooltip("Level files in play order, starting with level 1.")]
        [SerializeField] private LevelData[] levels;

        internal int LevelCount => levels?.Length ?? 0;
        internal LevelData this[int level] => levels[level - 1];

        public int Apply(int level)
        {
            int selected = Mathf.Clamp(level, 1, Mathf.Max(1, LevelCount));
            PlayerPrefs.SetInt(Key, selected);
            PlayerPrefs.Save();
            return selected;
        }

        public int Reload()
        {
            return Mathf.Clamp(PlayerPrefs.GetInt(Key, 1), 1, Mathf.Max(1, LevelCount));
        }

        public void DeleteSave()
        {
            PlayerPrefs.DeleteKey(Key);
            PlayerPrefs.Save();
        }
    }
}
