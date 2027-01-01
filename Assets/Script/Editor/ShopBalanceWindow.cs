using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

namespace MyChocolate
{
    // 영업시간과 레시피를 해금하는 날을 고쳐 DayData.json과 ChocolateData.json에 저장하는 창.
    public sealed class ShopBalanceWindow : EditorWindow
    {
        // 창에서 고치는 레시피 하나.
        [Serializable]
        private sealed class RecipeItem
        {
            public string Id;
            public string Name;
            public int UnlockDay;
            public int OrderCount;
        }

        private const string JsonFolder = "Assets/Resources/JsonOutput/";
        private const string DayPath = JsonFolder + "DayData.json";
        private const string ChocolatePath = JsonFolder + "ChocolateData.json";
        private const string OrderPath = JsonFolder + "OrderData.json";
        private const string DayDataId = "Default";

        // 스크립트를 다시 컴파일하거나 재생해도 고치던 값이 남도록 직렬화한다.
        [SerializeField] private List<RecipeItem> _recipes = new List<RecipeItem>();
        [SerializeField] private float _openTime;
        [SerializeField] private bool _isChanged;
        private Vector2 _scroll;

        [MenuItem("MyChocolate/영업시간과 레시피 해금")]
        private static void Open()
        {
            ShopBalanceWindow window = GetWindow<ShopBalanceWindow>("영업·해금 설정");
            window.minSize = new Vector2(420f, 360f);
        }

        private void OnEnable()
        {
            saveChangesMessage = "저장하지 않은 영업·해금 설정이 있습니다.";
            hasUnsavedChanges = _isChanged;
            if (!_isChanged)
            {
                Load();
            }
        }

        // 재생 중에는 남은 시간이 계속 바뀌므로 창을 주기적으로 다시 그린다.
        private void OnInspectorUpdate()
        {
            if (Application.isPlaying)
            {
                Repaint();
            }
        }

        private void OnGUI()
        {
            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            EditorGUI.BeginChangeCheck();
            DrawDay();
            EditorGUILayout.Space();
            DrawRecipes();
            if (EditorGUI.EndChangeCheck())
            {
                SetChanged(true);
            }

            EditorGUILayout.Space();
            DrawSchedule();
            EditorGUILayout.Space();
            bool canSave = DrawWarnings();
            DrawButtons(canSave);
            EditorGUILayout.Space();
            DrawPlayMode();
            EditorGUILayout.EndScrollView();
        }

        private void DrawDay()
        {
            EditorGUILayout.LabelField("영업시간", EditorStyles.boldLabel);
            _openTime = Mathf.Max(1f, EditorGUILayout.FloatField("하루 영업시간(초)", _openTime));
        }

        private void DrawRecipes()
        {
            EditorGUILayout.LabelField("레시피를 해금하는 날", EditorStyles.boldLabel);
            foreach (RecipeItem recipe in _recipes)
            {
                EditorGUILayout.BeginHorizontal();
                recipe.UnlockDay = Mathf.Max(1, EditorGUILayout.IntField(recipe.Name, recipe.UnlockDay));
                EditorGUILayout.LabelField($"일차  (주문 {recipe.OrderCount}개)", GUILayout.Width(120f));
                EditorGUILayout.EndHorizontal();
            }
        }

        // 날짜 순서대로 새로 열리는 레시피를 보여 준다.
        private void DrawSchedule()
        {
            EditorGUILayout.LabelField("해금 순서 미리보기", EditorStyles.boldLabel);
            SortedDictionary<int, string> schedule = new SortedDictionary<int, string>();
            foreach (RecipeItem recipe in _recipes)
            {
                if (schedule.TryGetValue(recipe.UnlockDay, out string names))
                {
                    schedule[recipe.UnlockDay] = names + ", " + recipe.Name;
                }
                else
                {
                    schedule.Add(recipe.UnlockDay, recipe.Name);
                }
            }

            foreach (KeyValuePair<int, string> day in schedule)
            {
                EditorGUILayout.LabelField(day.Key + "일차", day.Value);
            }
        }

        // 저장해도 되는 값이면 true를 반환한다.
        private bool DrawWarnings()
        {
            bool hasFirstOrder = false;
            foreach (RecipeItem recipe in _recipes)
            {
                if (recipe.OrderCount == 0)
                {
                    EditorGUILayout.HelpBox($"{recipe.Name}을(를) 주문하는 손님이 없습니다. OrderData.json에 주문을 추가하세요.", MessageType.Warning);
                }
                else if (recipe.UnlockDay == 1)
                {
                    hasFirstOrder = true;
                }
            }

            if (!hasFirstOrder)
            {
                EditorGUILayout.HelpBox("1일차에 주문을 받을 수 있는 레시피가 하나 이상 있어야 저장할 수 있습니다.", MessageType.Error);
            }
            return hasFirstOrder;
        }

        private void DrawButtons(bool canSave)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUI.BeginDisabledGroup(!_isChanged || !canSave);
            if (GUILayout.Button("저장", GUILayout.Height(28f)))
            {
                SaveChanges();
            }
            EditorGUI.EndDisabledGroup();

            if (GUILayout.Button("파일에서 다시 불러오기", GUILayout.Height(28f)))
            {
                GUI.FocusControl(null);
                Load();
            }
            EditorGUILayout.EndHorizontal();
        }

        private void DrawPlayMode()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            EditorGUILayout.LabelField("재생 중 확인", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("저장한 값은 게임을 다시 재생하면 적용됩니다.", MessageType.Info);
            GameServiceManager services = GameServiceManager.Instance;
            if (!services || services.DayService == null)
            {
                return;
            }

            DayViewModel viewModel = services.DayService.ViewModel;
            EditorGUILayout.LabelField("현재", $"{viewModel.Day}일차  {viewModel.State}  남은 시간 {viewModel.RemainSeconds}초");
            EditorGUI.BeginDisabledGroup(viewModel.State != DayState.Open);
            if (GUILayout.Button("영업시간 바로 끝내기"))
            {
                services.DayService.EndTime();
            }
            EditorGUI.EndDisabledGroup();
        }

        public override void SaveChanges()
        {
            JArray days = ReadJson(DayPath);
            FindData(days, DayDataId)["OpenTime"] = _openTime;
            WriteJson(DayPath, days);

            JArray chocolates = ReadJson(ChocolatePath);
            foreach (RecipeItem recipe in _recipes)
            {
                JObject data = FindData(chocolates, recipe.Id);
                if (data == null)
                {
                    Debug.LogError($"[ShopBalanceWindow] 초콜릿 데이터를 찾지 못했습니다: {recipe.Id}");
                    continue;
                }

                data["UnlockDay"] = recipe.UnlockDay;
            }
            WriteJson(ChocolatePath, chocolates);

            SetChanged(false);
            base.SaveChanges();
        }

        public override void DiscardChanges()
        {
            SetChanged(false);
            base.DiscardChanges();
        }

        private void Load()
        {
            _openTime = (float)FindData(ReadJson(DayPath), DayDataId)["OpenTime"];
            _recipes.Clear();
            JArray orders = ReadJson(OrderPath);
            foreach (JToken token in ReadJson(ChocolatePath))
            {
                // 레시피가 비어 있는 실험작은 해금하지 않는다.
                if (!(token["Recipe"] is JArray recipe) || recipe.Count == 0)
                {
                    continue;
                }

                RecipeItem item = new RecipeItem();
                item.Id = (string)token["Id"];
                item.Name = (string)token["Name"];
                item.UnlockDay = Mathf.Max(1, (int?)token["UnlockDay"] ?? 1);
                item.OrderCount = CountOrders(orders, item.Id);
                _recipes.Add(item);
            }

            SetChanged(false);
        }

        private void SetChanged(bool isChanged)
        {
            _isChanged = isChanged;
            hasUnsavedChanges = isChanged;
        }

        private static int CountOrders(JArray orders, string chocolateId)
        {
            int count = 0;
            foreach (JToken order in orders)
            {
                if ((string)order["ChocolateId"] == chocolateId)
                {
                    count++;
                }
            }

            return count;
        }

        private static JObject FindData(JArray items, string id)
        {
            foreach (JToken item in items)
            {
                if ((string)item["Id"] == id)
                {
                    return (JObject)item;
                }
            }

            return null;
        }

        private static JArray ReadJson(string path)
        {
            return JArray.Parse(File.ReadAllText(path));
        }

        // 기존 파일과 같은 공백 4칸 들여쓰기로 저장하고, 이 창에서 다루지 않는 값은 그대로 둔다.
        private static void WriteJson(string path, JArray items)
        {
            using (StringWriter text = new StringWriter())
            {
                text.NewLine = "\n";
                using (JsonTextWriter writer = new JsonTextWriter(text))
                {
                    writer.Formatting = Formatting.Indented;
                    writer.Indentation = 4;
                    items.WriteTo(writer);
                }

                File.WriteAllText(path, text + "\n");
            }

            AssetDatabase.ImportAsset(path);
        }
    }
}
