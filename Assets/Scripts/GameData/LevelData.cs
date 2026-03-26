using System;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;

namespace GameData
{
    [CreateAssetMenu(menuName = "LevelData/Level")]
    public class LevelData : SerializedScriptableObject
    {
        [Serializable]
        public class LevelCellData
        {
            public OrbData orb;
        }

        [Serializable]
        public class LevelRopeData
        {
            public RopeData ropeData;
            public int requiredOrbId;
        }

        [BoxGroup("Palette")]
        public OrbData selectedOrb;

        [BoxGroup("Palette")]
        [LabelText("Erase Mode")]
        public bool isEraseMode;

        [MinValue(1), OnValueChanged(nameof(ResizeMatrix))]
        public int width = 6;

        [MinValue(1), OnValueChanged(nameof(ResizeMatrix))]
        public int height = 6;

        [Title("Ropes")]
        [ListDrawerSettings(Expanded = true)]
        public LevelRopeData[] ropes;

        [TableMatrix(
            HorizontalTitle = "X axis",
            VerticalTitle = "Y axis",
            SquareCells = true,
            DrawElementMethod = nameof(DrawCell))]
        public LevelCellData[,] labeledMatrix = new LevelCellData[6, 6];

        private void ResizeMatrix()
        {
            width = Mathf.Max(1, width);
            height = Mathf.Max(1, height);

            LevelCellData[,] newMatrix = new LevelCellData[width, height];

            if (labeledMatrix != null)
            {
                int copyWidth = Mathf.Min(width, labeledMatrix.GetLength(0));
                int copyHeight = Mathf.Min(height, labeledMatrix.GetLength(1));

                for (int x = 0; x < copyWidth; x++)
                {
                    for (int y = 0; y < copyHeight; y++)
                    {
                        newMatrix[x, y] = labeledMatrix[x, y];
                    }
                }
            }

            labeledMatrix = newMatrix;
        }

#if UNITY_EDITOR
        private LevelCellData DrawCell(Rect rect, LevelCellData[,] matrix, int x, int y)
        {
            LevelCellData cell = matrix[x, y];

            if (cell == null)
            {
                cell = new LevelCellData();
                matrix[x, y] = cell;
            }

            rect.x += 2;
            rect.y += 2;
            rect.width -= 4;
            rect.height -= 4;

            EditorGUI.DrawRect(rect, new Color(0.18f, 0.18f, 0.18f, 1f));

            if (cell.orb != null)
            {
                DrawCircle(rect, cell.orb.color);

                var style = new GUIStyle(EditorStyles.boldLabel)
                {
                    alignment = TextAnchor.MiddleCenter,
                    fontSize = 18
                };

                style.normal.textColor = GetContrastColor(cell.orb.color);
                EditorGUI.LabelField(rect, cell.orb.id.ToString(), style);
            }

            Event e = Event.current;

            if (rect.Contains(e.mousePosition))
            {
                if (e.type == EventType.MouseDown && e.button == 0)
                {
                    if (isEraseMode)
                    {
                        if (cell.orb != null)
                        {
                            cell.orb = null;
                            GUI.changed = true;
                        }
                    }
                    else
                    {
                        cell.orb = selectedOrb;
                        GUI.changed = true;
                    }

                    e.Use();
                }
            }

            return cell;
        }

        private static void DrawCircle(Rect rect, Color color)
        {
            Vector2 center = rect.center;
            float radius = Mathf.Min(rect.width, rect.height) * 0.32f;

            Handles.color = color;
            Handles.DrawSolidDisc(center, Vector3.forward, radius);

            Handles.color = Color.black;
            Handles.DrawWireDisc(center, Vector3.forward, radius);
        }

        private static Color GetContrastColor(Color color)
        {
            float luminance = 0.299f * color.r + 0.587f * color.g + 0.114f * color.b;
            return luminance > 0.5f ? Color.black : Color.white;
        }
#endif
    }
}