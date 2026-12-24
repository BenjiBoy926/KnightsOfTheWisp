using UnityEditor;
using UnityEngine;

[CanEditMultipleObjects]
[CustomEditor(typeof(Character))]
public class CharacterEditor : Editor
{
    private Character _character;
    private bool _showStatuses = true;

    private void OnEnable()
    {
        _character = target as Character;
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EditorGUILayout.Space();

        if (targets.Length > 1)
        {
            EditorGUILayout.HelpBox("Select a single Character to view its statuses.", MessageType.Info);
            return;
        }

        CharacterStatuses statuses = _character.Statuses;
        int count = statuses?.All.Count ?? 0;

        _showStatuses = EditorGUILayout.Foldout(_showStatuses, $"Statuses ({count})", true);
        if (!_showStatuses)
        {
            return;
        }

        using (new EditorGUI.IndentLevelScope())
        using (new EditorGUI.DisabledScope(true))
        {
            if (statuses == null)
            {
                EditorGUILayout.LabelField("Not initialized (Play Mode only)");
            }
            else if (count == 0)
            {
                EditorGUILayout.LabelField("None");
            }
            else
            {
                foreach (CharacterStatus status in statuses.All)
                {
                    if (status == null)
                    {
                        continue;
                    }

                    EditorGUILayout.BeginHorizontal();
                    EditorGUILayout.LabelField(status.GetType().Name, GUILayout.ExpandWidth(true));
                    int previousIndent = EditorGUI.indentLevel;
                    EditorGUI.indentLevel = 0;
                    EditorGUILayout.IntField(status.Value, GUILayout.Width(60f));
                    EditorGUI.indentLevel = previousIndent;
                    EditorGUILayout.EndHorizontal();
                }
            }
        }
    }
}
