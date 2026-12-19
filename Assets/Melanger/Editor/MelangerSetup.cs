using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MyChocolate.Editor
{
    public static class MelangerSetup
    {
        const string Root = "Assets/Melanger/";
        const string Prefab = Root+"Melanger.prefab";
        public const string ScenePath = Root+"MelangerDemo.unity";

        [MenuItem("MyChocolate/Open Melanger Demo")]
        static void Open()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(ScenePath);
        }

        static void Assign(UnityEngine.Object component,string key,UnityEngine.Object value)
        {
            if (!value) throw new InvalidOperationException(key);
            var obj=new SerializedObject(component);
            obj.FindProperty(key).objectReferenceValue=value;
            obj.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void BuildDemo()
        {
            if(File.Exists(Prefab)||File.Exists(ScenePath)) throw new InvalidOperationException("Demo already exists");
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            const string png=Root+"Art/Preview.png";
            var importer=(TextureImporter)AssetImporter.GetAtPath(png);
            importer.textureType=TextureImporterType.Sprite;
            importer.spriteImportMode=SpriteImportMode.Single;
            importer.filterMode=FilterMode.Point;
            importer.mipmapEnabled=false;
            importer.spritePixelsPerUnit=32;
            importer.textureCompression=TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            var go=new GameObject("Melanger",typeof(SpriteRenderer),typeof(MelangerMachine));
            var sr=go.GetComponent<SpriteRenderer>();
            sr.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(png);
            sr.sharedMaterial=AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");
            if(!sr.sprite || !sr.sharedMaterial)throw new Exception("Missing preview sprite or material");
            Assign(go.GetComponent<MelangerMachine>(),"sheets",AssetDatabase.LoadAssetAtPath<TextAsset>(Root+"Art/Melanger.bytes"));
            var prefab=PrefabUtility.SaveAsPrefabAsset(go,Prefab);
            UnityEngine.Object.DestroyImmediate(go);
            var instance=(GameObject)PrefabUtility.InstantiatePrefab(prefab);
            var camera=new GameObject("Main Camera",typeof(Camera)).GetComponent<Camera>();
            camera.tag="MainCamera";
            camera.orthographic=true;
            camera.orthographicSize=3;
            camera.transform.position=new Vector3(0,0,-10);
            camera.clearFlags=CameraClearFlags.SolidColor;
            camera.backgroundColor=new Color32(249,245,233,255);
            var panel=new GameObject("Melanger Workshop",typeof(RectTransform),typeof(MelangerDemo));
            Assign(panel.GetComponent<MelangerDemo>(),"machine",instance.GetComponent<MelangerMachine>());
            if(!EditorSceneManager.SaveScene(scene,ScenePath))throw new Exception("Scene save failed");
            AssetDatabase.SaveAssets();
            Validate();
        }

        static void Check(bool value,string test)
        {
            if(!value)throw new InvalidOperationException(test);
        }

        [MenuItem("MyChocolate/Validate Melanger")]
        public static void Validate()
        {
            var machine=AssetDatabase.LoadAssetAtPath<GameObject>(Prefab).GetComponent<MelangerMachine>();
            var bytes=(TextAsset)new SerializedObject(machine).FindProperty("sheets").objectReferenceValue;
            var pixels=new MelangerPixels(bytes.bytes);
            var vm=new MelangerViewModel();
            Check(vm.Batch.Kind==ChocolateKind.Dark && vm.Batch.Cocoa==70,"initial");
            vm.SetLevel(100);vm.SelectStage(ProcessStage.Silky);
            var reference=new Texture2D(2,2);
            reference.LoadImage(File.ReadAllBytes(Root+"Art/Preview.png"));
            var target=reference.GetPixels32();
            UnityEngine.Object.DestroyImmediate(reference);
            var actual=pixels.Draw(vm);
            for(int i=0;i<target.Length;i++)Check(target[i].Equals(actual[i]),"pixel mismatch");
            vm.Clear();vm.SetAutomatic(true);
            vm.Add(Ingredient.Nibs,70);vm.Add(Ingredient.Sugar,30);
            Check(!vm.Add(Ingredient.Butter) && vm.Reserved==100,"reservation");
            vm.Advance(1.25);vm.Toggle();vm.Advance(5);
            Check(vm.Batch.Level==0,"pause");
            vm.Toggle();vm.Advance(.05);Check(vm.Batch.Kind==ChocolateKind.Dark,"land");
            vm.Advance(16);Check(vm.Stage==ProcessStage.Silky,"automatic stages");
            vm.LoadExample(ChocolateKind.White);
            Check(vm.Batch.Kind==ChocolateKind.White,"white");
            vm.Add(Ingredient.Nibs,1);vm.Advance(1.3);
            Check(vm.Batch.Kind==ChocolateKind.Incomplete,"insufficient nibs");
            vm.LoadExample(ChocolateKind.Dark);
            vm.Add(Ingredient.Powder);
            vm.Advance(1.3);
            Check(vm.Batch.Kind==ChocolateKind.Milk && vm.Batch.Cocoa==60,"milk");
            vm.SetLevel(1);vm.SetLevel(80);
            Check(vm.Batch.Kind==ChocolateKind.Milk,"resize");
            vm.Add(Ingredient.Nuts);vm.Advance(1.3);
            Check(vm.Batch.WithNuts,"nuts");
            vm.Clear();vm.Add(Ingredient.Butter);vm.Clear();vm.Advance(4);
            Check(vm.Batch.Level==0 && vm.Reserved==0,"cancel");
            Debug.Log("MELANGER_VALIDATED recipe, timing, capacity and 16384 pixels");
        }
    }
}
