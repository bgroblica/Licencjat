using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(CutsceneAction), true)]
public class CutsceneActionDrawer : PropertyDrawer
{
    private static readonly Type[] actionTypes = TypeCache.GetTypesDerivedFrom<CutsceneAction>().Where(type => !type.IsAbstract && !type.IsGenericType && type.IsSerializable && type.GetConstructor(Type.EmptyTypes) != null).OrderBy(type => type.Name).ToArray();

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        float lineHeight = EditorGUIUtility.singleLineHeight;
        float spacing = EditorGUIUtility.standardVerticalSpacing;

        Rect headerRect = new Rect(position.x, position.y, position.width, lineHeight);

        object currentAction = property.managedReferenceValue;

        string actionName = currentAction == null ? "Select Action" : GetActionName(currentAction.GetType());

        if (EditorGUI.DropdownButton(headerRect, new GUIContent(label.text + ": " + actionName), FocusType.Keyboard))
        {
            ShowActionMenu(property);
        }

        if (currentAction != null)
        {
            EditorGUI.indentLevel++;

            float y = position.y + lineHeight + spacing;

            SerializedProperty child = property.Copy();
            SerializedProperty end = child.GetEndProperty();

            bool enterChildren = true;

            while (child.NextVisible(enterChildren) && !SerializedProperty.EqualContents(child, end))
            {
                enterChildren = false;

                if (!ShouldDrawProperty(property, child))
                    continue;

                float height = EditorGUI.GetPropertyHeight(child, true);

                Rect fieldRect = new Rect(position.x, y, position.width, height);

                EditorGUI.PropertyField(fieldRect, child, true);

                y += height + spacing;
            }

            EditorGUI.indentLevel--;
        }

        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        float height = EditorGUIUtility.singleLineHeight;
        float spacing = EditorGUIUtility.standardVerticalSpacing;

        if (property.managedReferenceValue == null)
            return height;

        SerializedProperty child = property.Copy();
        SerializedProperty end = child.GetEndProperty();

        bool enterChildren = true;

        while (child.NextVisible(enterChildren) && !SerializedProperty.EqualContents(child, end))
        {
            enterChildren = false;

            if (!ShouldDrawProperty(property, child))
                continue;

            height += EditorGUI.GetPropertyHeight(child, true) + spacing;
        }

        return height;
    }

    private bool ShouldDrawProperty(SerializedProperty actionProperty, SerializedProperty fieldProperty)
    {
        if (fieldProperty.name == "waitForCompletion")
        {
            SerializedProperty runWithNextAction = actionProperty.FindPropertyRelative("runWithNextAction");

            return runWithNextAction != null && runWithNextAction.boolValue;
        }

        return true;
    }

    private void ShowActionMenu(SerializedProperty property)
    {
        GenericMenu menu = new GenericMenu();

        SerializedObject serializedObject = property.serializedObject;

        string propertyPath = property.propertyPath;

        Type currentType = property.managedReferenceValue?.GetType();

        menu.AddItem(new GUIContent("None"), currentType == null, () => SetAction(serializedObject, propertyPath, null));

        menu.AddSeparator("");

        foreach (Type type in actionTypes)
        {
            Type selectedType = type;

            menu.AddItem(new GUIContent(GetActionName(selectedType)), currentType == selectedType, () => SetAction(serializedObject, propertyPath, selectedType));
        }

        menu.ShowAsContext();
    }

    private static void SetAction(SerializedObject serializedObject, string propertyPath, Type type)
    {
        serializedObject.Update();

        SerializedProperty property = serializedObject.FindProperty(propertyPath);

        if (property == null)
            return;

        property.managedReferenceValue = type == null ? null : Activator.CreateInstance(type);

        serializedObject.ApplyModifiedProperties();
    }

    private static string GetActionName(Type type)
    {
        string name = type.Name;

        if (name.EndsWith("Action"))
            name = name.Substring(0, name.Length - 6);

        return ObjectNames.NicifyVariableName(name);
    }
}