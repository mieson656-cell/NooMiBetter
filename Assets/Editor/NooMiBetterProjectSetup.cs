#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace NooMiBetter.Editor
{
    [InitializeOnLoad]
    public static class NooMiBetterProjectSetup
    {
        static NooMiBetterProjectSetup() { EditorApplication.delayCall += EnsureBuildSettings; }
        public static void EnsureBuildSettings()
        {
            Directory.CreateDirectory("Assets/Scenes");
            const string scenePath = "Assets/Scenes/Main.unity";
            if (!File.Exists(scenePath)) {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                new GameObject("NooMiBetterRoot").AddComponent<NooMiBetter.NooMiBetterApp>();
                EditorSceneManager.SaveScene(scene, scenePath);
            }
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
            PlayerSettings.productName = "NooMiBetter";
            PlayerSettings.companyName = "NooMiBetter Studio";
            PlayerSettings.applicationIdentifier = "com.noomibetter.game";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            EnsureIcon();
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Branding/noomibetter-icon.png");
            if (icon != null) {
                int[] sizes = PlayerSettings.GetIconSizesForTargetGroup(BuildTargetGroup.Android);
                var icons = new Texture2D[sizes.Length];
                for (int i=0;i<icons.Length;i++) icons[i]=icon;
                if (icons.Length>0) PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Android,icons);
            }
        }

        private static void EnsureIcon()
        {
            const string iconPath = "Assets/Branding/noomibetter-icon.png";
            if (File.Exists(iconPath)) return;
            Directory.CreateDirectory("Assets/Branding");
            const int size = 512;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];
            for (int y=0;y<size;y++) {
                float t = y / (float)(size - 1);
                Color row = Color.Lerp(new Color(.018f,.035f,.09f), new Color(.12f,.045f,.22f), t);
                for (int x=0;x<size;x++) {
                    float glow = Mathf.Clamp01(1f - Vector2.Distance(new Vector2(x,y),new Vector2(256,280))/330f);
                    pixels[y*size+x] = Color.Lerp(row,new Color(.035f,.19f,.32f),glow*.42f);
                }
            }
            texture.SetPixels(pixels);
            Color cyan = new Color(.15f,.88f,1f);
            Color violet = new Color(.68f,.42f,1f);
            DrawRing(texture,256,256,218,5,new Color(.15f,.58f,.9f,.8f));
            DrawLine(texture,256,345,226,228,19,cyan);
            DrawLine(texture,226,228,146,112,17,violet);
            DrawLine(texture,226,228,365,104,17,cyan);
            DrawLine(texture,256,328,128,288,16,violet);
            DrawLine(texture,256,328,390,286,16,cyan);
            DrawCircle(texture,256,390,34,new Color(.82f,.95f,1f));
            DrawCircle(texture,256,390,20,new Color(.18f,.48f,.76f));
            DrawCircle(texture,146,112,10,violet);
            DrawCircle(texture,365,104,10,cyan);
            texture.Apply(false,false);
            File.WriteAllBytes(iconPath,texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(iconPath,ImportAssetOptions.ForceSynchronousImport);
            var importer = AssetImporter.GetAtPath(iconPath) as TextureImporter;
            if (importer != null) {
                importer.mipmapEnabled = false;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }
        }

        private static void DrawCircle(Texture2D texture,int cx,int cy,int radius,Color color)
        {
            int minX=Mathf.Max(0,cx-radius),maxX=Mathf.Min(texture.width-1,cx+radius);
            int minY=Mathf.Max(0,cy-radius),maxY=Mathf.Min(texture.height-1,cy+radius);
            int r2=radius*radius;
            for(int y=minY;y<=maxY;y++)for(int x=minX;x<=maxX;x++)
                if((x-cx)*(x-cx)+(y-cy)*(y-cy)<=r2)texture.SetPixel(x,y,color);
        }

        private static void DrawRing(Texture2D texture,int cx,int cy,int radius,int thickness,Color color)
        {
            int outer=radius*radius,inner=(radius-thickness)*(radius-thickness);
            int minX=Mathf.Max(0,cx-radius),maxX=Mathf.Min(texture.width-1,cx+radius);
            int minY=Mathf.Max(0,cy-radius),maxY=Mathf.Min(texture.height-1,cy+radius);
            for(int y=minY;y<=maxY;y++)for(int x=minX;x<=maxX;x++){
                int d=(x-cx)*(x-cx)+(y-cy)*(y-cy);
                if(d<=outer&&d>=inner)texture.SetPixel(x,y,color);
            }
        }

        private static void DrawLine(Texture2D texture,float x0,float y0,float x1,float y1,int thickness,Color color)
        {
            float distance=Vector2.Distance(new Vector2(x0,y0),new Vector2(x1,y1));
            int steps=Mathf.Max(1,Mathf.CeilToInt(distance*1.5f));
            for(int i=0;i<=steps;i++){
                float t=i/(float)steps;
                DrawCircle(texture,Mathf.RoundToInt(Mathf.Lerp(x0,x1,t)),Mathf.RoundToInt(Mathf.Lerp(y0,y1,t)),thickness,color);
            }
        }

    }
}
#endif
