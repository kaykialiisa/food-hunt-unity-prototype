using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace FoodHunt
{
    public sealed class SaveEditorWindow : EditorWindow
    {
        [SerializeField] private LevelProgress progress;

        [MenuItem("Tools/Food Hunt/Save Editor")]
        private static void Open() => GetWindow<SaveEditorWindow>("Save Editor");

        public void CreateGUI()
        {
            if (!progress)
            {
                var assets = AssetDatabase.FindAssets("t:LevelProgress");
                if (assets.Length == 1)
                    progress = AssetDatabase.LoadAssetAtPath<LevelProgress>(AssetDatabase.GUIDToAssetPath(assets[0]));
            }

            var source = new ObjectField("Level Progress") { objectType = typeof(LevelProgress), allowSceneObjects = false, value = progress };
            rootVisualElement.Add(source);
            var controls = new VisualElement();
            rootVisualElement.Add(controls);
            var level = new IntegerField("Current Level");
            controls.Add(level);
            controls.Add(new Button(() => level.value = progress.Apply(level.value)) { text = "Apply" });
            controls.Add(new Button(() => level.value = progress.Reload()) { text = "Reload" });
            controls.Add(new Button(() =>
            {
                progress.DeleteSave();
                level.value = progress.Reload();
            }) { text = "Delete Save" });
            void Refresh()
            {
                controls.SetEnabled(progress != null);
                level.value = progress ? progress.Reload() : 1;
            }
            source.RegisterValueChangedCallback(change =>
            {
                progress = (LevelProgress)change.newValue;
                Refresh();
            });
            Refresh();
        }
    }
}
