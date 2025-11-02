using ItemsSystem;
using UnityEditor;
using UnityEngine;

public class ItemEditorWindow : EditorWindow
{
    private ItemDatabase database;
    private Vector2 scrollPos;
    private string path = "Assets/SMAT Assets/Project/Data/items.json";

    [MenuItem("Tools/Item Editor")]
    public static void ShowWindow()
    {
        GetWindow<ItemEditorWindow>("Item Editor");
    }

    private void OnEnable()
    {
        database = JsonUtils.LoadFromJson<ItemDatabase>(path);
        if (database == null) database = new ItemDatabase();
    }

    private void OnGUI()
    {
        if (GUILayout.Button("Save JSON"))
        {
            JsonUtils.SaveToJson(database, path);
        }

        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

        for (int i = 0; i < database.items.Count; i++)
        {
            var item = database.items[i];
            EditorGUILayout.BeginVertical("box");
            item.id = EditorGUILayout.TextField("ID", item.id);
            item.title = EditorGUILayout.TextField("Title", item.title);
            item.description = EditorGUILayout.TextField("Description", item.description);
            item.category = EditorGUILayout.TextField("Category", item.category);
            item.basePrice = EditorGUILayout.IntField("Base Price", item.basePrice);
            item.isConsumable = EditorGUILayout.Toggle("Is Consumable", item.isConsumable);
            item.isStackable = EditorGUILayout.Toggle("Is Stackable", item.isStackable);
            item.isUpgradeable = EditorGUILayout.Toggle("Is Upgradeable", item.isUpgradeable);

            // item.price = EditorGUILayout.IntField("Price", item.price);

            if (GUILayout.Button("Delete Item"))
            {
                database.items.RemoveAt(i);
            }
            EditorGUILayout.EndVertical();
        }

        EditorGUILayout.EndScrollView();

        if (GUILayout.Button("Add New Item"))
        {
            database.items.Add(new ItemData() { id = System.Guid.NewGuid().ToString() });
        }
    }
}

