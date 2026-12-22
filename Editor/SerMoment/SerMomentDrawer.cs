using System;
using System.Globalization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
using UnityEditor;
using UnityEngine;

namespace RiseOn.Serialization.Editor {
    /// <summary>
    /// Folded: the time in UTC+0, as text that can be selected and copied.<br/>
    /// Unfolded: editable UTC time as HH:mm, then precision and calendar parts.<br/>
    /// Right-click for Now and Reset; Odin adds its own Copy and Paste, which move the value between fields.
    /// </summary>
    public class SerMomentDrawer : OdinValueDrawer<SerMoment>, IDefinesGenericMenuItems {
        private const string HeaderFormat = "HH:mm:ss dd/MM/yyyy";
        private const float  FoldoutWidth = 14f;

        private static readonly GUIContent timeLabel        = new("Time (UTC)", "Enter HH:mm in 24-hour UTC. Date, seconds and milliseconds are preserved for each selected value.");
        private static readonly GUIContent secondLabel      = new("Second");
        private static readonly GUIContent millisecondLabel = new("Millisecond");
        private static readonly GUIContent dayLabel         = new("Day");
        private static readonly GUIContent monthLabel       = new("Month");
        private static readonly GUIContent yearLabel        = new("Year");

        // The Unity property behind the field, so the prefab override bar, the bold label and Revert keep working.
        private SerializedProperty unityProperty;

        protected override void Initialize() {
            var serializedObject = Property.Tree.UnitySerializedObject;
            var propertyPath     = Property.UnityPropertyPath;
            if (serializedObject != null && !string.IsNullOrEmpty(propertyPath)) {
                unityProperty = serializedObject.FindProperty(propertyPath);
            }
        }

        protected override void DrawPropertyLayout(GUIContent label) {
            var moment   = ValueEntry.SmartValue;
            var isValid  = IsValid(moment);
            var hasMixed = HasMixedValues(this);

            // The whole block, header plus editable fields, so the prefab override bar covers all of it.
            var blockRect  = EditorGUILayout.BeginVertical();
            var fieldLabel = label ?? GUIContent.none;
            if (unityProperty != null) fieldLabel = EditorGUI.BeginProperty(blockRect, fieldLabel, unityProperty);

            var rowRect     = EditorGUILayout.GetControlRect();
            var labelWidth  = Mathf.Clamp(label == null ? FoldoutWidth : EditorGUIUtility.labelWidth, 0f, rowRect.width);
            var foldoutRect = InspectorRects.Draw(new Rect(rowRect.x, rowRect.y, labelWidth, rowRect.height));
            var valueRect = InspectorRects.Draw(new Rect(rowRect.x + labelWidth, rowRect.y, rowRect.width - labelWidth, rowRect.height));

            Property.State.Expanded = SirenixEditorGUI.Foldout(foldoutRect, Property.State.Expanded, fieldLabel);

            var headerText = hasMixed ? "—" : isValid ? moment.ToString(HeaderFormat) : $"Invalid ({moment.UnixMs})";
            EditorGUI.SelectableLabel(valueRect, headerText, EditorStyles.label);

            if (SirenixEditorGUI.BeginFadeGroup(this, Property.State.Expanded)) {
                DrawFields(this, isValid ? moment : SerMoment.UnixEpoch, hasMixed);
            }

            SirenixEditorGUI.EndFadeGroup();

            if (unityProperty != null) EditorGUI.EndProperty();
            EditorGUILayout.EndVertical();

            static void DrawFields(SerMomentDrawer context, SerMoment moment, bool hasMixed) {
                var utc = moment.Utc;

                var previousMixed = EditorGUI.showMixedValue;
                try {
                    EditorGUI.showMixedValue = HasMixedTimes(context);
                    EditorGUI.BeginChangeCheck();
                    var time = EditorGUILayout.DelayedTextField(timeLabel, utc.ToString("HH:mm", CultureInfo.InvariantCulture));
                    if (EditorGUI.EndChangeCheck() && GUI.enabled) {
                        for (var i = 0; i < context.ValueEntry.ValueCount; i++) {
                            if (TrySetTime(context.ValueEntry.Values[i], time, out var updated)) context.ValueEntry.Values[i] = updated;
                        }
                    }
                } finally { EditorGUI.showMixedValue = previousMixed; }

                // The remaining controls start a fresh change check; typing HH:mm must not copy the first date to other selections.
                var current = context.ValueEntry.SmartValue;
                utc = (IsValid(current) ? current : SerMoment.UnixEpoch).Utc;
                EditorGUI.showMixedValue = hasMixed;
                try {
                    EditorGUI.BeginChangeCheck();
                    var hour        = utc.Hour;
                    var minute      = utc.Minute;
                    var second      = EditorGUILayout.IntSlider(secondLabel, utc.Second, 0, 59);
                    var millisecond = EditorGUILayout.IntSlider(millisecondLabel, utc.Millisecond, 0, 999);

                    var day   = EditorGUILayout.IntSlider(dayLabel, utc.Day, 1, DateTime.DaysInMonth(utc.Year, utc.Month));
                    var month = EditorGUILayout.IntSlider(monthLabel, utc.Month, 1, 12);
                    var year  = EditorGUILayout.IntSlider(yearLabel, utc.Year, 1, 9999);

                    var changed = EditorGUI.EndChangeCheck();
                    if (changed && GUI.enabled) context.ValueEntry.SmartValue = Compose(year, month, day, hour, minute, second, millisecond);
                } finally { EditorGUI.showMixedValue = previousMixed; }

                // Clamp the day when the selected month has fewer days.
                static SerMoment Compose(int year, int month, int day, int hour, int minute, int second, int millisecond) {
                    year  = Mathf.Clamp(year, 1, 9999);
                    month = Mathf.Clamp(month, 1, 12);

                    return new SerMoment(new DateTime(
                        year,
                        month,
                        Mathf.Clamp(day, 1, DateTime.DaysInMonth(year, month)),
                        Mathf.Clamp(hour, 0, 23),
                        Mathf.Clamp(minute, 0, 59),
                        Mathf.Clamp(second, 0, 59),
                        Mathf.Clamp(millisecond, 0, 999),
                        DateTimeKind.Utc));
                }

                // Strict, culture-independent input; invalid text never normalizes or overwrites the stored value.
                static bool TrySetTime(SerMoment original, string text, out SerMoment result) {
                    result = original;
                    if (text == null || text.Length != 5 || text[2] != ':') return false;
                    if (!Digit(text[0]) || !Digit(text[1]) || !Digit(text[3]) || !Digit(text[4])) return false;
                    var hour = (text[0] - '0') * 10 + text[1] - '0';
                    var minute = (text[3] - '0') * 10 + text[4] - '0';
                    if (hour > 23 || minute > 59) return false;
                    var utc = (original >= SerMoment.MinValue && original <= SerMoment.MaxValue ? original : SerMoment.UnixEpoch).Utc;
                    result = new SerMoment(new DateTime(utc.Year, utc.Month, utc.Day, hour, minute, utc.Second, utc.Millisecond, DateTimeKind.Utc));
                    return true;
                    static bool Digit(char value) => value >= '0' && value <= '9';
                }

                static bool HasMixedTimes(SerMomentDrawer context) {
                    var values = context.ValueEntry.Values;
                    string first = null;
                    for (var i = 0; i < values.Count; i++) {
                        var value = values[i];
                        var time = value >= SerMoment.MinValue && value <= SerMoment.MaxValue ? value.ToString("HH:mm") : "Invalid";
                        if (i == 0) first = time;
                        else if (time != first) return true;
                    }
                    return false;
                }
            }

            static bool IsValid(SerMoment moment) {
                return moment >= SerMoment.MinValue && moment <= SerMoment.MaxValue;
            }

            static bool HasMixedValues(SerMomentDrawer context) {
                var values = context.ValueEntry.Values;
                for (var i = 1; i < values.Count; i++) {
                    if (values[i] != values[0]) return true;
                }

                return false;
            }
        }

        void IDefinesGenericMenuItems.PopulateGenericMenu(InspectorProperty property, GenericMenu genericMenu) {
            // Odin's own Copy and Paste come first, and they move the value between fields.
            if (genericMenu.GetItemCount() > 0) genericMenu.AddSeparator(string.Empty);

            genericMenu.AddItem(new GUIContent("Now"), false, () => SetValue(this, SerMoment.Now));
            genericMenu.AddItem(new GUIContent("Reset"), false, () => SetValue(this, SerMoment.UnixEpoch));

            static void SetValue(SerMomentDrawer context, SerMoment moment) {
                context.Property.Tree.DelayActionUntilRepaint(() => {
                    for (var i = 0; i < context.ValueEntry.ValueCount; i++) context.ValueEntry.Values[i] = moment;
                });
            }
        }
    }
}