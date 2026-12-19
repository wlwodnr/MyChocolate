using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace MyChocolate.Editor
{
    // Only armed by an explicit batchmode invocation.
    public static class MelangerPlayCheck
    {
        const string Key="MyChocolate.MelangerPlayCheck";
        public static void Run()
        {
            if(!Application.isBatchMode) throw new InvalidOperationException("Batch mode only");
            MelangerSetup.Validate();
            EditorSceneManager.OpenScene(MelangerSetup.ScenePath);
            SessionState.SetBool(Key,true);
            Watch();
            EditorApplication.EnterPlaymode();
        }

        [InitializeOnLoadMethod]
        static void Watch()
        {
            if(!Application.isBatchMode || !SessionState.GetBool(Key,false))return;
            EditorApplication.update-=Check;
            EditorApplication.update+=Check;
        }

        static void Check()
        {
            if(!EditorApplication.isPlaying || Time.frameCount<6)return;
            try
            {
                var mill=UnityEngine.Object.FindAnyObjectByType<MelangerMachine>();
                if(!mill || !mill.Display || !GameObject.Find("Melanger Input"))
                    throw new Exception("Missing machine, display or input");
                if(!SessionState.GetBool(Key+".clicked",false))
                {
                    void Press(string name) => GameObject.Find(name).GetComponent<Button>().onClick.Invoke();
                    Press("비우기");Press("다크");Press("분유");
                    mill.Model.Advance(1.3);
                    if(mill.Model.Batch.Kind!=ChocolateKind.Milk)throw new Exception("Milk transition");
                    Press("화이트");
                    if(mill.Model.Batch.Kind!=ChocolateKind.White)throw new Exception("White transition");
                    Press("다크");Press("정제");
                    if(mill.Model.Stage!=ProcessStage.Silky)throw new Exception("Stage");
                    SessionState.SetBool(Key+".clicked",true);
                    SessionState.SetInt(Key+".frame",Time.frameCount);
                    Debug.Log("MELANGER_PLAY_OK buttons, sprite, stages, input");
                    Capture();
                    return;
                }
                if(Time.frameCount<SessionState.GetInt(Key+".frame",0)+25)return;
                Finish(0);
            }
            catch(Exception e){ Debug.LogException(e); Finish(1); }
        }

        static void Capture()
        {
            var camera=Camera.main;
            var canvas=UnityEngine.Object.FindAnyObjectByType<MelangerDemo>().GetComponent<Canvas>();
            var target=RenderTexture.GetTemporary(1080,720,24);
            var previous=RenderTexture.active;
            var image=new Texture2D(1080,720,TextureFormat.RGB24,false);
            try
            {
                camera.targetTexture=target;
                canvas.renderMode=RenderMode.ScreenSpaceCamera;
                canvas.worldCamera=camera;
                Canvas.ForceUpdateCanvases();
                camera.Render();
                RenderTexture.active=target;
                image.ReadPixels(new Rect(0,0,1080,720),0,0);
                image.Apply();
                File.WriteAllBytes(Path.GetFullPath("../outputs/unity-melanger.png"),image.EncodeToPNG());
            }
            finally
            {
                canvas.renderMode=RenderMode.ScreenSpaceOverlay;
                camera.targetTexture=null;
                RenderTexture.active=previous;
                RenderTexture.ReleaseTemporary(target);
                UnityEngine.Object.Destroy(image);
            }
        }

        static void Finish(int result)
        {
            SessionState.EraseBool(Key);
            SessionState.EraseBool(Key+".clicked");
            EditorApplication.update-=Check;
            EditorApplication.Exit(result);
        }
    }
}
