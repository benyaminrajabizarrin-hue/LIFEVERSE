#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using TMPro;
using System.IO;

namespace LifeVerse.Editor {
    public class FontSetup : IPreprocessBuildWithReport {
        public int callbackOrder => -100;
        public void OnPreprocessBuild(BuildReport report) { EnsureFontAsset(); }

        [MenuItem("LIFEVERSE/Generate Persian Font Asset")]
        public static void EnsureFontAsset() {
            const string sourcePath="Assets/Fonts/NotoSansArabic-Regular.ttf";
            const string assetPath="Assets/Resources/NotoSansArabic SDF.asset";
            if(!File.Exists(sourcePath)) {
                Debug.LogError("Noto font file is missing: "+sourcePath);
                return;
            }
            if(AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath)!=null)return;
            var font=AssetDatabase.LoadAssetAtPath<Font>(sourcePath);
            if(font==null) { AssetDatabase.ImportAsset(sourcePath,ImportAssetOptions.ForceUpdate); font=AssetDatabase.LoadAssetAtPath<Font>(sourcePath); }
            if(font==null) { Debug.LogError("Could not import Noto Sans Arabic font."); return; }
            var asset=TMP_FontAsset.CreateFontAsset(font, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
            if(asset==null) { Debug.LogError("Could not create TMP font asset."); return; }
            Directory.CreateDirectory("Assets/Resources");
            AssetDatabase.CreateAsset(asset,assetPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Persian TMP font asset generated.");
        }
    }
}
#endif
