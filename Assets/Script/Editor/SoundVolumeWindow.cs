using Newtonsoft.Json.Linq;
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace MyChocolate
{
    public sealed class SoundVolumeWindow : EditorWindow
    {
        private const string JsonPath = "Assets/Resources/JsonOutput/SoundData.json";

        [SerializeField] private string _savedJson;
        [SerializeField] private bool _isChanged;
        private JArray _sounds;
        private string _error;
        private Vector2 _scroll;

        [MenuItem("MyChocolate/사운드 볼륨")]
        private static void Open()
        {
            GetWindow<SoundVolumeWindow>("사운드 볼륨");
        }

        private void OnEnable()
        {
            Load();
            EditorApplication.playModeStateChanged += OnChangePlayMode;
        }

        private void OnDisable()
        {
            EditorApplication.playModeStateChanged -= OnChangePlayMode;
        }

        private void OnChangePlayMode(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredPlayMode)
            {
                Load();
            }
        }

        private void Load()
        {
            try
            {
                string json = File.ReadAllText(JsonPath);
                JArray sounds = JArray.Parse(json);
                foreach (JToken sound in sounds)
                {
                    if (string.IsNullOrWhiteSpace((string)sound["Id"]) ||
                        sound["Volume"]?.Type != JTokenType.Integer)
                    {
                        throw new InvalidDataException("Id와 정수 Volume을 확인하세요.");
                    }
                }

                _sounds = sounds;
                _savedJson = json;
                _isChanged = false;
                _error = null;
                ApplyPreview();
            }
            catch (Exception error)
            {
                _sounds = null;
                _error = error.Message;
            }
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("사운드 볼륨", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("재생 중에는 바로 반영됩니다. 다음 실행에도 적용하려면 저장하세요.", MessageType.Info);
            if (_error != null)
            {
                EditorGUILayout.HelpBox(_error, MessageType.Error);
            }

            if (_sounds != null)
            {
                _scroll = EditorGUILayout.BeginScrollView(_scroll);
                foreach (JToken sound in _sounds)
                {
                    string id = (string)sound["Id"];
                    int volume = (int)sound["Volume"];
                    EditorGUI.BeginChangeCheck();
                    int value = EditorGUILayout.IntSlider(id, volume, 0, 100);
                    if (EditorGUI.EndChangeCheck())
                    {
                        sound["Volume"] = value;
                        _isChanged = true;
                        ApplyPreview();
                    }
                }
                EditorGUILayout.EndScrollView();
            }

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("다시 불러오기"))
            {
                Load();
            }
            using (new EditorGUI.DisabledScope(!_isChanged || _sounds == null))
            {
                if (GUILayout.Button("JSON 저장"))
                {
                    Save();
                }
            }
            EditorGUILayout.EndHorizontal();
        }

        private void ApplyPreview()
        {
            if (!Application.isPlaying || SoundManager.Instance == null)
                return;

            SoundManager manager = SoundManager.Instance;
            foreach (JToken sound in _sounds)
            {
                manager.SetVolume((string)sound["Id"], (int)sound["Volume"]);
            }
        }

        private void Save()
        {
            try
            {
                if (File.ReadAllText(JsonPath) != _savedJson)
                {
                    _error = "외부에서 JSON이 바뀌었습니다. 다시 불러온 뒤 조절하세요.";
                    return;
                }

                File.WriteAllText(JsonPath, _sounds.ToString());
                AssetDatabase.ImportAsset(JsonPath);
                Load();
            }
            catch (Exception error)
            {
                _error = error.Message;
            }
        }
    }
}
