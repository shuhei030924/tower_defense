using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class GameSetup : EditorWindow
{
    [MenuItem("TowerDefense/1. Setup Complete Game (Phase 4)")]
    public static void SetupCompleteGame()
    {
        // Clear existing objects
        ClearScene();
        
        // Setup Tags
        CreateTag("Enemy");

        // Setup Camera for 2D
        if (Camera.main != null)
        {
            Camera.main.transform.position = new Vector3(0, 0, -10);
            Camera.main.orthographic = true;
            Camera.main.orthographicSize = 8;
            Camera.main.backgroundColor = new Color(0.2f, 0.3f, 0.4f);
            
            // Add Physics2DRaycaster for UI clicks on 2D objects
            if (Camera.main.GetComponent<UnityEngine.EventSystems.Physics2DRaycaster>() == null)
            {
                Camera.main.gameObject.AddComponent<UnityEngine.EventSystems.Physics2DRaycaster>();
            }
        }

        // Create folder structure
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs")) AssetDatabase.CreateFolder("Assets", "Prefabs");
        if (!AssetDatabase.IsValidFolder("Assets/Sprites")) AssetDatabase.CreateFolder("Assets", "Sprites");

        // Create Sprites
        Sprite whiteSquare = CreateAndSaveSprite("WhiteSquare", Color.white, 64);
        
        // Create Managers
        GameObject managers = new GameObject("--- MANAGERS ---");
        
        GameObject gameManagerObj = new GameObject("GameManager");
        gameManagerObj.transform.parent = managers.transform;
        GameManager gm = gameManagerObj.AddComponent<GameManager>();
        BuildManager bm = gameManagerObj.AddComponent<BuildManager>();

        GameObject levelManagerObj = new GameObject("LevelManager");
        levelManagerObj.transform.parent = managers.transform;
        LevelManager lm = levelManagerObj.AddComponent<LevelManager>();
        
        // Add DamagePopupManager
        GameObject damagePopupManagerObj = new GameObject("DamagePopupManager");
        damagePopupManagerObj.transform.parent = managers.transform;
        damagePopupManagerObj.AddComponent<DamagePopupManager>();
        
        // Add EffectsManager
        GameObject effectsManagerObj = new GameObject("EffectsManager");
        effectsManagerObj.transform.parent = managers.transform;
        effectsManagerObj.AddComponent<EffectsManager>();
        
        // Add AudioManager
        GameObject audioManagerObj = new GameObject("AudioManager");
        audioManagerObj.transform.parent = managers.transform;
        audioManagerObj.AddComponent<AudioManager>();

        // Create Map
        GameObject mapParent = new GameObject("--- MAP ---");

        // Create Background
        GameObject background = new GameObject("Background");
        background.transform.parent = mapParent.transform;
        SpriteRenderer bgSr = background.AddComponent<SpriteRenderer>();
        bgSr.sprite = whiteSquare;
        bgSr.color = new Color(0.15f, 0.2f, 0.25f);
        background.transform.localScale = new Vector3(20, 16, 1);
        bgSr.sortingOrder = -10;

        // Create Path Points (visible waypoints)
        GameObject waypointsParent = new GameObject("Waypoints");
        waypointsParent.transform.parent = mapParent.transform;
        
        Vector3[] pathPoints = new Vector3[] {
            new Vector3(-8, 0, 0),   // Start (spawn)
            new Vector3(-4, 0, 0),
            new Vector3(-4, 4, 0),
            new Vector3(4, 4, 0),
            new Vector3(4, -4, 0),
            new Vector3(8, -4, 0)    // End (base)
        };

        List<Transform> waypointList = new List<Transform>();
        for (int i = 0; i < pathPoints.Length; i++)
        {
            GameObject wp = new GameObject("Waypoint_" + i);
            wp.transform.position = pathPoints[i];
            wp.transform.parent = waypointsParent.transform;
            wp.AddComponent<Waypoint>();
            waypointList.Add(wp.transform);

            // Visual marker for waypoint
            GameObject wpVisual = new GameObject("Visual");
            wpVisual.transform.parent = wp.transform;
            wpVisual.transform.localPosition = Vector3.zero;
            SpriteRenderer wpSr = wpVisual.AddComponent<SpriteRenderer>();
            wpSr.sprite = whiteSquare;
            wpSr.color = Color.yellow;
            wpVisual.transform.localScale = new Vector3(0.3f, 0.3f, 1);
            wpSr.sortingOrder = 0;
        }

        lm.waypoints = waypointList.ToArray();
        lm.spawnPoint = waypointList[0];

        // Draw Path Lines
        GameObject pathLines = new GameObject("PathLines");
        pathLines.transform.parent = mapParent.transform;
        for (int i = 0; i < pathPoints.Length - 1; i++)
        {
            GameObject pathSegment = new GameObject("PathSegment_" + i);
            pathSegment.transform.parent = pathLines.transform;
            
            Vector3 start = pathPoints[i];
            Vector3 end = pathPoints[i + 1];
            Vector3 mid = (start + end) / 2;
            Vector3 dir = end - start;
            float length = dir.magnitude;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            
            pathSegment.transform.position = mid;
            pathSegment.transform.rotation = Quaternion.Euler(0, 0, angle);
            pathSegment.transform.localScale = new Vector3(length, 0.5f, 1);
            
            SpriteRenderer pathSr = pathSegment.AddComponent<SpriteRenderer>();
            pathSr.sprite = whiteSquare;
            pathSr.color = new Color(0.4f, 0.3f, 0.2f);
            pathSr.sortingOrder = -5;
        }

        // Create Spawn Point Visual
        GameObject spawnVisual = new GameObject("SpawnPoint");
        spawnVisual.transform.parent = mapParent.transform;
        spawnVisual.transform.position = pathPoints[0] + new Vector3(-1, 0, 0);
        SpriteRenderer spawnSr = spawnVisual.AddComponent<SpriteRenderer>();
        spawnSr.sprite = whiteSquare;
        spawnSr.color = Color.red;
        spawnVisual.transform.localScale = new Vector3(1.5f, 2f, 1);
        spawnSr.sortingOrder = 1;

        // Create Base (Goal) Visual
        GameObject baseVisual = new GameObject("Base");
        baseVisual.transform.parent = mapParent.transform;
        baseVisual.transform.position = pathPoints[pathPoints.Length - 1] + new Vector3(1.5f, 0, 0);
        SpriteRenderer baseSr = baseVisual.AddComponent<SpriteRenderer>();
        baseSr.sprite = whiteSquare;
        baseSr.color = Color.green;
        baseVisual.transform.localScale = new Vector3(2f, 3f, 1);
        baseSr.sortingOrder = 1;

        // Create Build Nodes
        GameObject nodesParent = new GameObject("Nodes");
        nodesParent.transform.parent = mapParent.transform;
        
        Vector3[] nodePositions = new Vector3[] {
            new Vector3(-6, 2, 0),
            new Vector3(-6, -2, 0),
            new Vector3(-2, 2, 0),
            new Vector3(-2, 6, 0),
            new Vector3(2, 2, 0),
            new Vector3(2, 6, 0),
            new Vector3(6, -2, 0),
            new Vector3(6, -6, 0),
            new Vector3(0, -2, 0),
            new Vector3(-4, -4, 0),
        };

        foreach (var pos in nodePositions)
        {
            GameObject nodeGO = new GameObject("Node");
            nodeGO.transform.position = pos;
            nodeGO.transform.parent = nodesParent.transform;
            nodeGO.transform.localScale = new Vector3(1.2f, 1.2f, 1);
            
            SpriteRenderer nodeSr = nodeGO.AddComponent<SpriteRenderer>();
            nodeSr.sprite = whiteSquare;
            nodeSr.color = new Color(0.3f, 0.5f, 0.3f);
            nodeSr.sortingOrder = 2;
            
            BoxCollider2D col = nodeGO.AddComponent<BoxCollider2D>();
            
            Node node = nodeGO.AddComponent<Node>();
            node.hoverColor = Color.green;
            node.positionOffset = Vector3.zero;
        }

        // Create Prefabs
        CreateAllPrefabs(lm, bm);

        // Create UI
        CreateUI();

        EditorUtility.SetDirty(lm);
        EditorUtility.SetDirty(bm);
        AssetDatabase.SaveAssets();
        
        Debug.Log("=== GAME SETUP COMPLETE (PHASE 4) ===");
        Debug.Log("Press PLAY to start the game!");
        Debug.Log("Features: 6 Towers, 7 Enemies, Upgrades, Abilities, Save/Load!");
    }
    
    static void CreateAllPrefabs(LevelManager lm, BuildManager bm)
    {
        Sprite whiteSquare = CreateAndSaveSprite("WhiteSquare", Color.white, 64);
        
        // Enemy Prefab
        string enemyPath = "Assets/Prefabs/Enemy.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(enemyPath) != null)
        {
            AssetDatabase.DeleteAsset(enemyPath);
        }
        {
            GameObject enemyGO = new GameObject("Enemy");
            SpriteRenderer enemySr = enemyGO.AddComponent<SpriteRenderer>();
            enemySr.sprite = whiteSquare;
            enemySr.color = Color.red;
            enemySr.sortingOrder = 100;
            enemyGO.transform.localScale = new Vector3(1.0f, 1.0f, 1);
            enemyGO.tag = "Enemy";
            BoxCollider2D enemyCol = enemyGO.AddComponent<BoxCollider2D>();
            enemyCol.isTrigger = true;
            enemyGO.AddComponent<Enemy>();
            PrefabUtility.SaveAsPrefabAsset(enemyGO, enemyPath);
            DestroyImmediate(enemyGO);
        }
        // LevelManager creates its own enemy prefabs dynamically

        // Bullet Prefab
        string bulletPath = "Assets/Prefabs/Bullet.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(bulletPath) != null)
        {
            AssetDatabase.DeleteAsset(bulletPath);
        }
        {
            GameObject bulletGO = new GameObject("Bullet");
            SpriteRenderer bulletSr = bulletGO.AddComponent<SpriteRenderer>();
            bulletSr.sprite = whiteSquare;
            bulletSr.color = Color.yellow;
            bulletSr.sortingOrder = 50;
            bulletGO.transform.localScale = new Vector3(0.3f, 0.3f, 1);
            bulletGO.AddComponent<Bullet>();
            PrefabUtility.SaveAsPrefabAsset(bulletGO, bulletPath);
            DestroyImmediate(bulletGO);
        }
        GameObject bulletPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(bulletPath);

        // Tower Prefab
        string towerPath = "Assets/Prefabs/Tower.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(towerPath) != null)
        {
            AssetDatabase.DeleteAsset(towerPath);
        }
        {
            GameObject towerGO = new GameObject("Tower");
            SpriteRenderer towerSr = towerGO.AddComponent<SpriteRenderer>();
            towerSr.sprite = whiteSquare;
            towerSr.color = Color.blue;
            towerSr.sortingOrder = 30;
            towerGO.transform.localScale = new Vector3(1.2f, 1.2f, 1);
            
            GameObject firePoint = new GameObject("FirePoint");
            firePoint.transform.parent = towerGO.transform;
            firePoint.transform.localPosition = new Vector3(0, 0.5f, 0);
            
            Tower tower = towerGO.AddComponent<Tower>();
            tower.firePoint = firePoint.transform;
            tower.bulletPrefab = bulletPrefab;
            tower.range = 4f;
            tower.fireRate = 1f;
            tower.damage = 5;
            
            // Add LineRenderer for Tesla tower
            LineRenderer lr = towerGO.AddComponent<LineRenderer>();
            lr.startWidth = 0.1f;
            lr.endWidth = 0.1f;
            lr.positionCount = 0;
            lr.material = new Material(Shader.Find("Sprites/Default"));
            lr.startColor = Color.cyan;
            lr.endColor = Color.cyan;
            lr.enabled = false;
            
            PrefabUtility.SaveAsPrefabAsset(towerGO, towerPath);
            DestroyImmediate(towerGO);
        }
        bm.towerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(towerPath);
        bm.bulletPrefab = bulletPrefab;
    }

    static void ClearScene()
    {
        string[] objectsToDestroy = { 
            "--- MANAGERS ---", "--- MAP ---", "GameManager", "LevelManager",
            "Waypoints", "Nodes", "Path", "PathLines", "Background", 
            "SpawnPoint", "Base", "Canvas", "EventSystem", "UIManager",
            "Ground", "DontDestroyOnLoad"
        };
        
        foreach (string name in objectsToDestroy)
        {
            GameObject obj = GameObject.Find(name);
            if (obj != null) DestroyImmediate(obj);
        }
    }

    static void CreateUI()
    {
        // Create Canvas
        GameObject canvasObj = new GameObject("Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        // Create EventSystem
        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventSystem.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();

        // ================== HUD Panel (top-left) ==================
        GameObject hudPanel = CreateUIPanel(canvasObj.transform, "HUD", 
            new Vector2(0, 1), new Vector2(0, 1), new Vector2(20, -20), new Vector2(280, 150));

        CreateUIText(hudPanel.transform, "MoneyText", "$ 200", new Vector2(10, -15), 32, Color.yellow, TextAnchor.UpperLeft);
        CreateUIText(hudPanel.transform, "LivesText", "Lives: 20", new Vector2(10, -55), 28, Color.red, TextAnchor.UpperLeft);
        CreateUIText(hudPanel.transform, "WaveText", "Wave: 0 / 15", new Vector2(10, -90), 24, Color.white, TextAnchor.UpperLeft);
        CreateUIText(hudPanel.transform, "WavePreviewText", "Next: Normal x3", new Vector2(10, -120), 18, Color.cyan, TextAnchor.UpperLeft);

        // ================== Game Over Panel (center) ==================
        GameObject gameOverPanel = CreateUIPanel(canvasObj.transform, "GameOverPanel",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 0), new Vector2(450, 300));
        RectTransform goPanelRt = gameOverPanel.GetComponent<RectTransform>();
        goPanelRt.pivot = new Vector2(0.5f, 0.5f);
        gameOverPanel.GetComponent<Image>().color = new Color(0, 0, 0, 0.95f);
        gameOverPanel.SetActive(false);
        
        CreateUITextCentered(gameOverPanel.transform, "GameOverText", "GAME OVER", 
            new Vector2(0, 80), new Vector2(400, 60), 48, Color.red);
        
        CreateUITextCentered(gameOverPanel.transform, "StatsText", "Waves: 0 | Kills: 0 | Gold: 0", 
            new Vector2(0, 20), new Vector2(400, 40), 20, Color.white);
        
        // Restart Button
        CreateRestartButton(gameOverPanel.transform, new Vector2(0, -60));

        // ================== Victory Panel (center, hidden) ==================
        GameObject victoryPanel = CreateUIPanel(canvasObj.transform, "VictoryPanel",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 0), new Vector2(500, 350));
        RectTransform vpRt = victoryPanel.GetComponent<RectTransform>();
        vpRt.pivot = new Vector2(0.5f, 0.5f);
        victoryPanel.GetComponent<Image>().color = new Color(0, 0.1f, 0, 0.95f);
        victoryPanel.SetActive(false);
        
        CreateUITextCentered(victoryPanel.transform, "VictoryText", "VICTORY!", 
            new Vector2(0, 100), new Vector2(400, 70), 56, Color.green);
        
        // Stars display
        CreateUITextCentered(victoryPanel.transform, "StarsText", "★ ★ ★", 
            new Vector2(0, 40), new Vector2(400, 60), 48, Color.yellow);
        
        CreateUITextCentered(victoryPanel.transform, "VictoryStatsText", "Lives Remaining: 20 | Gold: 1000", 
            new Vector2(0, -20), new Vector2(400, 40), 20, Color.white);
        
        CreateRestartButton(victoryPanel.transform, new Vector2(0, -90));

        // ================== Tower Build Panel (bottom) ==================
        GameObject buildPanel = CreateUIPanel(canvasObj.transform, "BuildPanel",
            new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 20), new Vector2(800, 100));
        RectTransform buildPanelRt = buildPanel.GetComponent<RectTransform>();
        buildPanelRt.pivot = new Vector2(0.5f, 0);

        HorizontalLayoutGroup hlg = buildPanel.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 10;
        hlg.childAlignment = TextAnchor.MiddleCenter;
        hlg.padding = new RectOffset(10, 10, 5, 5);
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = false;

        // Create tower buttons for all 6 tower types
        CreateTowerButton(buildPanel.transform, TowerType.Basic, "Basic", "$100", new Color(0.3f, 0.3f, 1f));
        CreateTowerButton(buildPanel.transform, TowerType.Sniper, "Sniper", "$150", new Color(0.6f, 0.3f, 0.1f));
        CreateTowerButton(buildPanel.transform, TowerType.MachineGun, "MachineGun", "$120", new Color(0.5f, 0.5f, 0.5f));
        CreateTowerButton(buildPanel.transform, TowerType.Slow, "Slow", "$80", new Color(0.3f, 0.7f, 1f));
        CreateTowerButton(buildPanel.transform, TowerType.Cannon, "Cannon", "$200", new Color(0.8f, 0.4f, 0f));
        CreateTowerButton(buildPanel.transform, TowerType.Tesla, "Tesla", "$250", new Color(0.5f, 0f, 1f));

        // ================== Ability Panel (bottom-left) ==================
        GameObject abilityPanel = CreateUIPanel(canvasObj.transform, "AbilityPanel",
            new Vector2(0, 0), new Vector2(0, 0), new Vector2(20, 20), new Vector2(320, 80));
        RectTransform abilityPanelRt = abilityPanel.GetComponent<RectTransform>();
        abilityPanelRt.pivot = new Vector2(0, 0);

        HorizontalLayoutGroup ahlg = abilityPanel.AddComponent<HorizontalLayoutGroup>();
        ahlg.spacing = 10;
        ahlg.childAlignment = TextAnchor.MiddleCenter;
        ahlg.padding = new RectOffset(10, 10, 5, 5);
        ahlg.childForceExpandWidth = false;
        ahlg.childForceExpandHeight = false;

        CreateAbilityButton(abilityPanel.transform, AbilityType.Airstrike, "Air", Color.red);
        CreateAbilityButton(abilityPanel.transform, AbilityType.Freeze, "Freeze", Color.cyan);
        CreateAbilityButton(abilityPanel.transform, AbilityType.GoldRush, "Gold", Color.yellow);
        CreateAbilityButton(abilityPanel.transform, AbilityType.Repair, "Repair", Color.green);

        // ================== Speed Control (bottom-right) ==================
        GameObject speedPanel = CreateUIPanel(canvasObj.transform, "SpeedPanel",
            new Vector2(1, 0), new Vector2(1, 0), new Vector2(-20, 20), new Vector2(100, 80));
        RectTransform speedPanelRt = speedPanel.GetComponent<RectTransform>();
        speedPanelRt.pivot = new Vector2(1, 0);

        CreateSpeedButton(speedPanel.transform);

        // ================== Tower Info Panel (right side, hidden) ==================
        GameObject towerInfoPanel = CreateUIPanel(canvasObj.transform, "TowerInfoPanel",
            new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-20, 0), new Vector2(220, 280));
        RectTransform tipRt = towerInfoPanel.GetComponent<RectTransform>();
        tipRt.pivot = new Vector2(1, 0.5f);
        towerInfoPanel.SetActive(false);

        CreateUIText(towerInfoPanel.transform, "TowerNameText", "Basic Tower", new Vector2(10, -15), 24, Color.white, TextAnchor.UpperLeft);
        CreateUIText(towerInfoPanel.transform, "TowerLevelText", "Level: 1 / 3", new Vector2(10, -45), 18, Color.cyan, TextAnchor.UpperLeft);
        CreateUIText(towerInfoPanel.transform, "TowerDamageText", "Damage: 15", new Vector2(10, -70), 16, Color.white, TextAnchor.UpperLeft);
        CreateUIText(towerInfoPanel.transform, "TowerRangeText", "Range: 5", new Vector2(10, -95), 16, Color.white, TextAnchor.UpperLeft);
        CreateUIText(towerInfoPanel.transform, "TowerFireRateText", "Fire Rate: 1.5", new Vector2(10, -120), 16, Color.white, TextAnchor.UpperLeft);

        // Upgrade Button
        CreateActionButton(towerInfoPanel.transform, "UpgradeButton", "Upgrade $75", new Vector2(110, -170), Color.green);
        
        // Sell Button
        CreateActionButton(towerInfoPanel.transform, "SellButton", "Sell $50", new Vector2(110, -220), new Color(0.8f, 0.2f, 0.2f));
        
        // Close Button
        GameObject closeBtn = new GameObject("CloseButton");
        closeBtn.transform.SetParent(towerInfoPanel.transform);
        RectTransform closeRt = closeBtn.AddComponent<RectTransform>();
        closeRt.anchorMin = new Vector2(1, 1);
        closeRt.anchorMax = new Vector2(1, 1);
        closeRt.pivot = new Vector2(1, 1);
        closeRt.anchoredPosition = new Vector2(-5, -5);
        closeRt.sizeDelta = new Vector2(30, 30);
        Image closeImg = closeBtn.AddComponent<Image>();
        closeImg.color = Color.red;
        Button closeBtnComp = closeBtn.AddComponent<Button>();
        
        GameObject closeText = new GameObject("Text");
        closeText.transform.SetParent(closeBtn.transform);
        RectTransform closeTextRt = closeText.AddComponent<RectTransform>();
        closeTextRt.anchorMin = Vector2.zero;
        closeTextRt.anchorMax = Vector2.one;
        closeTextRt.offsetMin = Vector2.zero;
        closeTextRt.offsetMax = Vector2.zero;
        Text closeTxt = closeText.AddComponent<Text>();
        closeTxt.text = "X";
        closeTxt.fontSize = 20;
        closeTxt.color = Color.white;
        closeTxt.alignment = TextAnchor.MiddleCenter;
        closeTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // ================== Instructions Panel (top-right) ==================
        GameObject instructPanel = CreateUIPanel(canvasObj.transform, "Instructions",
            new Vector2(1, 1), new Vector2(1, 1), new Vector2(-20, -20), new Vector2(300, 200));
        RectTransform instRt = instructPanel.GetComponent<RectTransform>();
        instRt.pivot = new Vector2(1, 1);
        
        string instructions = "=== HOW TO PLAY ===\n\n" +
            "1. Select tower from bottom\n" +
            "2. Click GREEN squares to build\n" +
            "3. Click tower to upgrade/sell\n" +
            "4. Use abilities (bottom-left)\n" +
            "5. Speed control (bottom-right)\n\n" +
            "Survive 15 waves to win!";
        
        CreateUIText(instructPanel.transform, "InstructText", instructions, 
            new Vector2(10, -10), 14, Color.white, TextAnchor.UpperLeft);

        // ================== Create UIManager ==================
        GameObject uiManagerObj = new GameObject("UIManager");
        UIManager uiManager = uiManagerObj.AddComponent<UIManager>();
        
        // Link HUD elements
        uiManager.moneyText = hudPanel.transform.Find("MoneyText")?.GetComponent<TextMeshProUGUI>();
        uiManager.livesText = hudPanel.transform.Find("LivesText")?.GetComponent<TextMeshProUGUI>();
        uiManager.waveText = hudPanel.transform.Find("WaveText")?.GetComponent<TextMeshProUGUI>();
        uiManager.wavePreviewText = hudPanel.transform.Find("WavePreviewText")?.GetComponent<TextMeshProUGUI>();
        
        // Link GameOver Panel
        uiManager.gameOverPanel = gameOverPanel;
        uiManager.gameOverText = gameOverPanel.transform.Find("GameOverText")?.GetComponent<TextMeshProUGUI>();
        uiManager.statsText = gameOverPanel.transform.Find("StatsText")?.GetComponent<TextMeshProUGUI>();
        
        // Link Tower Info Panel
        uiManager.towerInfoPanel = towerInfoPanel;
        uiManager.towerNameText = towerInfoPanel.transform.Find("TowerNameText")?.GetComponent<TextMeshProUGUI>();
        uiManager.towerStatsText = towerInfoPanel.transform.Find("TowerLevelText")?.GetComponent<TextMeshProUGUI>();
        uiManager.upgradeButton = towerInfoPanel.transform.Find("UpgradeButton")?.GetComponent<Button>();
        uiManager.sellButton = towerInfoPanel.transform.Find("SellButton")?.GetComponent<Button>();
        
        // Link Speed Button
        uiManager.speedButton = speedPanel.transform.Find("SpeedButton")?.GetComponent<Button>();
        uiManager.speedText = speedPanel.transform.Find("SpeedButton/Text")?.GetComponent<TextMeshProUGUI>();
    }

    static void CreateTowerButton(Transform parent, TowerType type, string name, string cost, Color color)
    {
        GameObject btnObj = new GameObject(name + "Button");
        btnObj.transform.SetParent(parent);
        
        RectTransform rt = btnObj.AddComponent<RectTransform>();
        rt.sizeDelta = new Vector2(110, 80);
        
        Image img = btnObj.AddComponent<Image>();
        img.color = color;
        
        Button btn = btnObj.AddComponent<Button>();
        ColorBlock colors = btn.colors;
        colors.highlightedColor = Color.white;
        btn.colors = colors;
        
        TowerButton towerBtn = btnObj.AddComponent<TowerButton>();
        towerBtn.towerType = type;
        
        // Button text
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(btnObj.transform);
        RectTransform textRt = textObj.AddComponent<RectTransform>();
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.sizeDelta = Vector2.zero;
        textRt.anchoredPosition = Vector2.zero;
        
        Text txt = textObj.AddComponent<Text>();
        txt.text = name + "\n" + cost;
        txt.fontSize = 14;
        txt.color = Color.white;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    static void CreateAbilityButton(Transform parent, AbilityType type, string name, Color color)
    {
        GameObject btnObj = new GameObject(name + "AbilityButton");
        btnObj.transform.SetParent(parent);
        
        RectTransform rt = btnObj.AddComponent<RectTransform>();
        rt.sizeDelta = new Vector2(65, 65);
        
        Image img = btnObj.AddComponent<Image>();
        img.color = color;
        
        Button btn = btnObj.AddComponent<Button>();
        
        AbilityButton abilityBtn = btnObj.AddComponent<AbilityButton>();
        abilityBtn.abilityType = type;
        
        // Cooldown overlay
        GameObject cooldownOverlay = new GameObject("CooldownOverlay");
        cooldownOverlay.transform.SetParent(btnObj.transform);
        RectTransform cooldownRt = cooldownOverlay.AddComponent<RectTransform>();
        cooldownRt.anchorMin = Vector2.zero;
        cooldownRt.anchorMax = Vector2.one;
        cooldownRt.offsetMin = Vector2.zero;
        cooldownRt.offsetMax = Vector2.zero;
        Image cooldownImg = cooldownOverlay.AddComponent<Image>();
        cooldownImg.color = new Color(0, 0, 0, 0.7f);
        cooldownImg.type = Image.Type.Filled;
        cooldownImg.fillMethod = Image.FillMethod.Radial360;
        cooldownImg.fillAmount = 0;
        abilityBtn.cooldownOverlay = cooldownImg;
        
        // Button text
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(btnObj.transform);
        RectTransform textRt = textObj.AddComponent<RectTransform>();
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.sizeDelta = Vector2.zero;
        textRt.anchoredPosition = Vector2.zero;
        
        Text txt = textObj.AddComponent<Text>();
        txt.text = name;
        txt.fontSize = 12;
        txt.color = Color.white;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    static void CreateSpeedButton(Transform parent)
    {
        GameObject btnObj = new GameObject("SpeedButton");
        btnObj.transform.SetParent(parent);
        
        RectTransform rt = btnObj.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(80, 60);
        
        Image img = btnObj.AddComponent<Image>();
        img.color = new Color(0.3f, 0.3f, 0.3f);
        
        Button btn = btnObj.AddComponent<Button>();
        btnObj.AddComponent<SpeedButton>();
        
        // Button text
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(btnObj.transform);
        RectTransform textRt = textObj.AddComponent<RectTransform>();
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.sizeDelta = Vector2.zero;
        textRt.anchoredPosition = Vector2.zero;
        
        Text txt = textObj.AddComponent<Text>();
        txt.text = "1x";
        txt.fontSize = 24;
        txt.color = Color.white;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    static void CreateRestartButton(Transform parent, Vector2 position)
    {
        GameObject restartBtn = new GameObject("RestartButton");
        restartBtn.transform.SetParent(parent);
        RectTransform restartRt = restartBtn.AddComponent<RectTransform>();
        restartRt.anchorMin = new Vector2(0.5f, 0.5f);
        restartRt.anchorMax = new Vector2(0.5f, 0.5f);
        restartRt.pivot = new Vector2(0.5f, 0.5f);
        restartRt.anchoredPosition = position;
        restartRt.sizeDelta = new Vector2(200, 60);
        
        Image restartImg = restartBtn.AddComponent<Image>();
        restartImg.color = Color.green;
        Button restartButton = restartBtn.AddComponent<Button>();
        restartBtn.AddComponent<RestartButton>();
        
        GameObject restartText = new GameObject("Text");
        restartText.transform.SetParent(restartBtn.transform);
        RectTransform restartTextRt = restartText.AddComponent<RectTransform>();
        restartTextRt.anchorMin = Vector2.zero;
        restartTextRt.anchorMax = Vector2.one;
        restartTextRt.offsetMin = Vector2.zero;
        restartTextRt.offsetMax = Vector2.zero;
        Text restartTxt = restartText.AddComponent<Text>();
        restartTxt.text = "RESTART";
        restartTxt.fontSize = 28;
        restartTxt.color = Color.black;
        restartTxt.alignment = TextAnchor.MiddleCenter;
        restartTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    static void CreateActionButton(Transform parent, string name, string text, Vector2 position, Color color)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent);
        
        RectTransform rt = btnObj.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1);
        rt.anchorMax = new Vector2(0.5f, 1);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = position;
        rt.sizeDelta = new Vector2(180, 40);
        
        Image img = btnObj.AddComponent<Image>();
        img.color = color;
        
        Button btn = btnObj.AddComponent<Button>();
        
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(btnObj.transform);
        RectTransform textRt = textObj.AddComponent<RectTransform>();
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.sizeDelta = Vector2.zero;
        textRt.anchoredPosition = Vector2.zero;
        
        Text txt = textObj.AddComponent<Text>();
        txt.text = text;
        txt.fontSize = 18;
        txt.color = Color.white;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    static Sprite CreateAndSaveSprite(string name, Color color, int size)
    {
        Texture2D tex = new Texture2D(size, size);
        tex.filterMode = FilterMode.Point;
        Color[] colors = new Color[size * size];
        for (int i = 0; i < colors.Length; i++) colors[i] = color;
        tex.SetPixels(colors);
        tex.Apply();
        
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    static GameObject CreateUIPanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent);
        RectTransform rt = panel.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = anchorMin;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        
        Image img = panel.AddComponent<Image>();
        img.color = new Color(0, 0, 0, 0.7f);
        
        return panel;
    }

    static GameObject CreateUIText(Transform parent, string name, string text, Vector2 pos, int fontSize, Color color, TextAnchor anchor)
    {
        GameObject textObj = new GameObject(name);
        textObj.transform.SetParent(parent);
        RectTransform rt = textObj.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(1, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(0, 40);
        
        TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = anchor == TextAnchor.UpperLeft ? TextAlignmentOptions.TopLeft : TextAlignmentOptions.Center;
        tmp.font = GetDefaultFont();
        
        return textObj;
    }

    static GameObject CreateUITextCentered(Transform parent, string name, string text, Vector2 pos, Vector2 size, int fontSize, Color color)
    {
        GameObject textObj = new GameObject(name);
        textObj.transform.SetParent(parent);
        RectTransform rt = textObj.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        
        TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.font = GetDefaultFont();
        
        return textObj;
    }

    static TMP_FontAsset GetDefaultFont()
    {
        string[] fontGuids = AssetDatabase.FindAssets("t:TMP_FontAsset");
        if (fontGuids.Length > 0)
        {
            string fontPath = AssetDatabase.GUIDToAssetPath(fontGuids[0]);
            TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(fontPath);
            if (font != null) return font;
        }
        
        return TMP_Settings.defaultFontAsset;
    }

    static void CreateTag(string tag)
    {
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tagsProp = tagManager.FindProperty("tags");
        
        bool found = false;
        for (int i = 0; i < tagsProp.arraySize; i++)
        {
            SerializedProperty t = tagsProp.GetArrayElementAtIndex(i);
            if (t.stringValue.Equals(tag)) { found = true; break; }
        }
        
        if (!found)
        {
            tagsProp.InsertArrayElementAtIndex(0);
            SerializedProperty n = tagsProp.GetArrayElementAtIndex(0);
            n.stringValue = tag;
            tagManager.ApplyModifiedProperties();
        }
    }
}
