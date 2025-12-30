using UnityEngine;
using UnityEditor;
using TMPro;

public class FontSetup : EditorWindow
{
    [MenuItem("TowerDefense/2. Apply Japanese Font to All Text")]
    public static void SetupJapaneseFont()
    {
        // Find ALL TMP_FontAsset in entire project
        string[] fontGuids = AssetDatabase.FindAssets("t:TMP_FontAsset NotoSans");
        
        if (fontGuids.Length == 0)
        {
            // Try broader search
            fontGuids = AssetDatabase.FindAssets("NotoSansJP SDF");
        }
        
        if (fontGuids.Length == 0)
        {
            Debug.LogError("No Japanese font asset found!");
            EditorUtility.DisplayDialog("Font Not Found", 
                "No TMP Font Asset with 'NotoSans' found.\n\n" +
                "Please create one using:\n" +
                "Window > TextMeshPro > Font Asset Creator", 
                "OK");
            return;
        }

        string fontPath = AssetDatabase.GUIDToAssetPath(fontGuids[0]);
        TMP_FontAsset japaneseFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(fontPath);
        
        Debug.Log("Found font: " + fontPath);

        if (japaneseFont == null)
        {
            Debug.LogError("Could not load font asset from: " + fontPath);
            return;
        }

        // Find all TextMeshProUGUI components in scene
        TextMeshProUGUI[] allTexts = GameObject.FindObjectsByType<TextMeshProUGUI>(FindObjectsSortMode.None);
        
        int count = 0;
        foreach (var tmp in allTexts)
        {
            tmp.font = japaneseFont;
            EditorUtility.SetDirty(tmp);
            count++;
        }

        Debug.Log("Japanese font applied to " + count + " text objects!");
        EditorUtility.DisplayDialog("Success", "Japanese font '" + japaneseFont.name + "' applied to " + count + " text objects!", "OK");
    }

    [MenuItem("TowerDefense/3. Copy Japanese Characters (for Font Creator)")]
    public static void CopyJapaneseCharacters()
    {
        string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*()-=_+[]{}|;':\",./<>?`~ " +
            "あいうえおかきくけこさしすせそたちつてとなにぬねのはひふへほまみむめもやゆよらりるれろわをんっ" +
            "がぎぐげござじずぜぞだぢづでどばびぶべぼぱぴぷぺぽ" +
            "アイウエオカキクケコサシスセソタチツテトナニヌネノハヒフヘホマミムメモヤユヨラリルレロワヲンッ" +
            "ガギグゲゴザジズゼゾダヂヅデドバビブベボパピプペポー" +
            "一二三四五六七八九十百千万円波敵倒建設攻撃自動城到達負勝開始終了選択購入強化緑黄青赤白金銀" +
            "遊び方押作戦略守防衛塔砲弾丸速度範囲威力連射残機体力生命";
        
        GUIUtility.systemCopyBuffer = chars;
        EditorUtility.DisplayDialog("Copied!", 
            "Japanese characters copied to clipboard!\n\n" +
            "Now:\n" +
            "1. Window > TextMeshPro > Font Asset Creator\n" +
            "2. Source Font: NotoSansJP\n" +
            "3. Atlas Resolution: 4096 x 4096\n" +
            "4. Character Set: Custom Characters\n" +
            "5. Paste (Ctrl+V) in Custom Character List\n" +
            "6. Generate Font Atlas\n" +
            "7. Save as 'NotoSansJP SDF' in Assets/Fonts", 
            "OK");
    }
}
