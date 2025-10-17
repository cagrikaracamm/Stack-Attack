using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Rendering.Universal;

public enum StagePhase { BlockWave, Break, Boss }

public class LevelManager : MonoBehaviour
{
    [Header("Column Spawning")]
    public Column columnPrefab;
    public float spawnInterval = 1f;
    public float spawnY = 6f;
    public int slots = 6;
    public StageItemDatabase itemDatabase;
    public GameObject bulletDuplicatorPrefab;

    [Header("Column Settings")] 
    public int minBlockCount = 2;
    public int maxBlockCount = 5;
    public int minHP = 50;
    public int maxHP = 150;
    public float columnMoveSpeed = 0.5f;
    private List<ClusterData> activeClusters = new List<ClusterData>();

    [Header("Ground Buff System")]
    public GameObject groundBuffPrefab;
    public WeaponController weaponController;
    public float buffSpawnChance = 0.3f;
    public float buffSpacing = 2.5f;

    [Header("Buff Settings")]
    public float baseBuffAmount = 1f;
    public float buffIncrement = 1f;
    public float maxBuffAmount = 4f;
    public float sliderFillAmount = 5f;

    [Header("Boss & Pinata")]
    public GameObject bossPrefab;
    public GameObject pinataPrefab;
    public float bossStopY = 2f;
    public float pinataStopY = 2f;

    [Header("Boss Column Rain")]
    public int bossRainGroupSize = 1; 
    public float bossRainInterval = 1f; 
    public float bossRainSpeed = 1.5f; 

    [Header("Wave System")]
    public float patternDelay = 10f;
    
    private Coroutine bossRainCoroutine;
    private bool isBossAlive = false;
    
    private StagePhase currentPhase = StagePhase.BlockWave;
    private int currentStage = 1;
    private int blockWaveCount = 0;
    private bool isSpawning = false;
    private float[] slotXPositions;
    private int lastEvent = -1;
    private GameObject currentBossRotationParent;

    public LevelStageConfig levelStageConfig;
    
public UIManager uiManager;

    private Dictionary<string, BuffType[]> weaponBuffs = new Dictionary<string, BuffType[]>
    {
        { "Ball", new BuffType[]{ BuffType.FireRate, BuffType.BulletCount, BuffType.Piercing } },
        { "Rocket", new BuffType[]{ BuffType.FireRate, BuffType.BulletCount, BuffType.ExplosionSize } },
        { "Boomerang", new BuffType[]{ BuffType.FireRate, BuffType.BulletCount, BuffType.Size } },
        { "Uzi", new BuffType[]{ BuffType.FireRate, BuffType.BulletCount, BuffType.Piercing } }
    };

    void Start()
    {
        CalculateSlotPositions();

           
    
    }

    void CalculateSlotPositions()
    {
        float screenHalfWidth = Camera.main.orthographicSize * Camera.main.aspect;
        slotXPositions = new float[slots];
        for (int i = 0; i < slots; i++)
            slotXPositions[i] = Mathf.Lerp(-screenHalfWidth, screenHalfWidth, (i + 0.5f) / slots);
    }

    void Update()
    {
        for (int i = 0; i < activeClusters.Count; i++)
        {
            ClusterData cluster = activeClusters[i];
            if (cluster.parent == null)
            {
                activeClusters.RemoveAt(i);
                i--;
                continue;
            }

            cluster.parent.transform.position += Vector3.down * cluster.moveSpeed * Time.deltaTime;

            CarouselData carousel = cluster as CarouselData;
            if (carousel != null)
            {
                carousel.swingPhase += carousel.swingSpeed * Time.deltaTime;
                float xOffset = Mathf.Sin(carousel.swingPhase) * carousel.swingWidth;
                Vector3 pos = carousel.parent.transform.position;
                pos.x = xOffset;
                carousel.parent.transform.position = pos;
            }

            if (cluster.parent.transform.position.y < -10f)
            {
                Destroy(cluster.parent);
                activeClusters.RemoveAt(i);
                i--;
            }
        }

    }

    private class ClusterData
    {
        public GameObject parent;
        public float moveSpeed;
    }

    private class CarouselData : ClusterData
    {
        public float swingSpeed;
        public float swingWidth;
        public float swingPhase;
    }

public void StartDynamicLevel(int stage)
{

    StopAllCoroutines();
    isSpawning = false;
    isBossAlive = false;
    bossRainCoroutine = null;
    
    currentStage = stage;
    blockWaveCount = 0;
    currentPhase = StagePhase.BlockWave;
    
    if (uiManager != null)
        uiManager.InitializeStage(stage);
    
    Debug.Log($"🎮 Stage {stage} başladı!");
    StartBlockWave();
}

void StartBlockWave()
{
    if (isSpawning) return;
    
    currentPhase = StagePhase.BlockWave;
    blockWaveCount++;
    LevelStageConfig.StageInfo info = LevelStageConfig.GetStageInfo(currentStage, blockWaveCount);
    minBlockCount = info.minBlockCount;
    maxBlockCount = info.maxBlockCount;
    minHP = info.minHP;
    maxHP = info.maxHP;

    Debug.Log($"📦 Stage {currentStage} - BlockWave #{blockWaveCount} başladı! MinBlocks: {minBlockCount}, MaxBlocks: {maxBlockCount}, MinHP: {minHP}, MaxHP: {maxHP}");
         if (uiManager != null)
        uiManager.OnBlockWaveStart(blockWaveCount);
    StartCoroutine(SpawnBlockWavePatterns());
}
public void RestartStageSmooth()
{
    StopAllCoroutines();

    foreach (var col in FindObjectsByType<Column>(FindObjectsSortMode.None))
        Destroy(col.gameObject);

    var boss = FindFirstObjectByType<Boss>();
    if (boss != null) Destroy(boss.gameObject);

    var pinata = FindFirstObjectByType<Pinata>();
    if (pinata != null) Destroy(pinata.gameObject);

    activeClusters.Clear();
    blockWaveCount = 0;
    currentPhase = StagePhase.BlockWave;
    isBossAlive = false; 
    bossRainCoroutine = null;  

    if (uiManager != null)
        uiManager.InitializeStage(currentStage);

    StartDynamicLevel(currentStage);
}

IEnumerator SpawnBlockWavePatterns()
{
    isSpawning = true;

    System.Random rnd = new System.Random();
    List<string> items = new List<string> { "Dynamite", "Health", "SuperCharge", "Frenzy", "Thorn" };
    int minPatternsPerWave = 6;
    int patternsSpawned = 0;

    while (patternsSpawned < minPatternsPerWave)
    {
        if (!isSpawning)
            yield break;
        if (rnd.Next(0, 100) < 5)
        {
            Vector3 spawnPos = new Vector3(slotXPositions[rnd.Next(slotXPositions.Length)], spawnY, 0);
            string chosenItem = items[rnd.Next(items.Count)];
            itemDatabase.SpawnItem(chosenItem, spawnPos);

            if (rnd.Next(0, 100) < 50)
                SpawnBulletDuplicator(spawnPos);

            yield return new WaitForSeconds(1f);
        }

        int choice = rnd.Next(0, 6);
        if (!isSpawning)
            yield break;

        switch (choice)
        {
            case 0:
                SpawnFullRows(rnd.Next(2, 5), slots);
                break;
            case 1:
                SpawnRotatingClusters(rnd.Next(1, 2), rnd.Next(5, 10), Random.Range(1f, 1.1f), Random.Range(20f, 35f), spawnY);
                break;
            case 2:
                SpawnCarousel(rnd.Next(1, 2), rnd.Next(4, 6), rnd.Next(1, 2), Random.Range(1, 1.5f), Random.Range(1f, 1.5f), spawnY);
                break;
            case 3:
                SpawnStackBy(rnd.Next(2, 4), rnd.Next(2, 4));
                break;
            case 4:
                SpawnRotatingClusters(rnd.Next(1, 2), rnd.Next(5, 10), Random.Range(1f, 1.1f), Random.Range(20f, 35f), spawnY);
                SpawnEdgeColumns(rnd.Next(2, 6));
                break;
            case 5:
                Vector3 pos = new Vector3(slotXPositions[rnd.Next(slotXPositions.Length)], spawnY, 0);
                itemDatabase.SpawnItem(items[rnd.Next(items.Count)], pos);
                break;
        }

        patternsSpawned++;
        
        if (uiManager != null)
        {
            int totalPatterns = (blockWaveCount - 1) * minPatternsPerWave + patternsSpawned;
            float totalProgress = (float)totalPatterns / 18f;
            uiManager.UpdateBlockWaveProgress(totalProgress);
            Debug.Log($"🔵 Pattern {patternsSpawned}/6, Wave {blockWaveCount}, Total: {totalPatterns}/18 = {totalProgress:P0}");
        }
        
        yield return WaitForPatternToReachBottom();
    }

    Debug.Log($"🌊 Block Wave {blockWaveCount} patterns tamamlandı!");
    yield return new WaitUntil(() => FindObjectsByType<Column>(FindObjectsSortMode.None).Length == 0);

    if (blockWaveCount % 3 == 0)
    {
        yield return new WaitForSeconds(3f);
        string bossPattern = "Circle";
        int rain = 1;
        switch (currentStage)
        {
            case 1: bossPattern = "Circle"; rain = 1; break;
            case 2: bossPattern = "Square"; rain = 2; break;
            case 3: bossPattern = "Triangle"; rain = 3; break;
            case 4: bossPattern = "Triangle"; rain = 4; break;
            case 5: bossPattern = "Circle"; rain = 5; break;
            default: bossPattern = "Circle"; rain = 5; break;
        }
        isSpawning = false;
        StartBoss(bossPattern, rain);
    }
    else
    {
        yield return new WaitForSeconds(2f);
        isSpawning = false;
        StartBreak();
    }
}




IEnumerator WaitForPatternToReachBottom()
{
    yield return new WaitForSeconds(0.3f);
    Column[] allColumns = FindObjectsByType<Column>(FindObjectsSortMode.None);
    
    if (allColumns.Length == 0)
    {
        Debug.Log("⚠️ Hiç kolon yok, hemen geç!");
        yield break;
    }
    float highestY = float.MinValue;
    foreach (Column col in allColumns)
    {
        if (col.transform.position.y > highestY)
            highestY = col.transform.position.y;
    }
    
    Debug.Log($"⏳ En yüksek kolon Y: {highestY:F1}, ekranın altına inmesi bekleniyor...");
    float targetY = 4f; 
    float waitTime = 0f;
    float maxWaitTime = 15f; 
    
    while (highestY > targetY && waitTime < maxWaitTime)
    { 
        yield return new WaitForSeconds(0.2f);
        waitTime += 0.2f;
        allColumns = FindObjectsByType<Column>(FindObjectsSortMode.None);
        highestY = float.MinValue;
        
        foreach (Column col in allColumns)
        {
            if (col != null && col.transform.position.y > highestY)
                highestY = col.transform.position.y;
        }
    }
    
    Debug.Log($"✅ Pattern yeterince indi! (Y: {highestY:F1}) - Yeni pattern geliyor...");
    yield return new WaitForSeconds(0.5f);
}

void StartBreak()
{
    isSpawning = false; 
    currentPhase = StagePhase.Break;
    Debug.Log($"☕ Break #{blockWaveCount}/2 başladı!");

    if (uiManager != null)
        uiManager.OnBreakPhase(blockWaveCount);

    int randomEvent = Random.Range(0, 3);
    switch (randomEvent)
    {
        case 0:
            Debug.Log("💰 Gold Rush!");
            SpawnGoldWithThorns(5, 0);
            break;
        case 1:
            Debug.Log("🎉 Pinata Event!");
            SpawnPinata();
            break;
        case 2:
            Debug.Log("⚡ Ground Buff!");
            SpawnGroundBuffRow();
            StartCoroutine(SpawnExtraGroundBuffAfterDelay());
            break;
    }

    CheckNextPhase();
}

IEnumerator SpawnExtraGroundBuffAfterDelay()
{
    yield return new WaitForSeconds(10f);
    SpawnGroundBuffRow();
}


private IEnumerator SpawnGroundBuffAgain()
{
    yield return new WaitForSeconds(10f);
    Debug.Log("⚡ Ekstra Ground Buff spawn oldu!");
    SpawnGroundBuffRow();
}

    void CheckNextPhase()
    {
        bool hasPinata = FindFirstObjectByType<Pinata>() != null;
        bool hasGroundBuff = FindObjectsByType<GroundBuffPickup>(FindObjectsSortMode.None).Length > 0;
        bool hasGold = FindObjectsByType<StageItemBase>(FindObjectsSortMode.None)
            .Any(item => item.type == CollectableType.PlayerTouch && item.gameObject.name.Contains("Gold"));

        if (hasPinata || hasGroundBuff || hasGold)
        {
            Invoke(nameof(CheckNextPhase), 0.5f);
            return;
        }

        StartBlockWave();
    }

void StartBoss(string patternType, int columnsize)
{
    StopAllCoroutines();
    isBossAlive = false;
    bossRainCoroutine = null;
    
    currentPhase = StagePhase.Boss;
    isBossAlive = true;
    
    Debug.Log($"👹 Stage {currentStage} - BOSS FIGHT!");
    
    if (uiManager != null)
        uiManager.OnBossPhase();
    
    if (bossPrefab != null)
    {
        Vector3 spawnPos = new Vector3(0, spawnY, 0);
        GameObject boss = Instantiate(bossPrefab, spawnPos, Quaternion.identity);
        currentBossRotationParent = boss;  
        
        SpawnBossRotatingPattern(boss.transform, patternType, 22, 1.7f, 50f);

        StartCoroutine(MoveToCenterAndStop(boss.transform, bossStopY, () =>
        {
            Debug.Log("🔥 Boss durdu, kolonlar spawn ediliyor!");
            if (currentPhase == StagePhase.Boss && isBossAlive)
            {
                bossRainCoroutine = StartCoroutine(BossColumnRainInfinite(columnsize));
            }
        }));
    }
    else
    {
        Debug.LogError("❌ Boss prefab atanmamış!");
    }
}

public void OnBossDefeated()
{
    Debug.Log($"✅ Stage {currentStage} Boss yenildi! Yeni stage başlıyor...");
    isBossAlive = false;
    if (bossRainCoroutine != null)
    {
        StopCoroutine(bossRainCoroutine);
        bossRainCoroutine = null;
        Debug.Log("🛑 Boss rain coroutine durduruldu!");
    }
    if (currentBossRotationParent != null)
    {
        Destroy(currentBossRotationParent);
        currentBossRotationParent = null;
    }
    
    currentStage++;
    Invoke(nameof(StartNextStage), 2f);
}
void StartNextStage()
{
    StopAllCoroutines();
    isBossAlive = false;
    if (bossRainCoroutine != null)
    {
        bossRainCoroutine = null;
    }
    
    StartDynamicLevel(currentStage);
}

    void SpawnPinata()
    {
        if (pinataPrefab == null)
        {
            Debug.LogError("❌ Pinata prefab atanmamış!");
            return;
        }

        Vector3 spawnPos = new Vector3(0, spawnY, 0);
        GameObject pinata = Instantiate(pinataPrefab, spawnPos, Quaternion.identity);
        
        StartCoroutine(PinataToCenter(pinata.transform));
    }

    IEnumerator PinataToCenter(Transform pinataTransform)
    {
        yield return MoveToCenterAndStop(pinataTransform, pinataStopY);

        Pinata pinataScript = pinataTransform.GetComponent<Pinata>();
        if (pinataScript != null)
        {
            pinataScript.StartLifetimeTimer();
            Pinata.can_damage = true;
        }
    }

    IEnumerator MoveToCenterAndStop(Transform target, float stopY, System.Action onComplete = null)
    {
        if (target == null) yield break;

        float moveSpeed = 4f;

        while (target != null && target.position.y > stopY)
        {
            target.position += Vector3.down * moveSpeed * Time.deltaTime;
            yield return null;
        }

        if (target != null)
        {
            Vector3 finalPos = target.position;
            finalPos.y = stopY;
            target.position = finalPos;
            Debug.Log($"✅ {target.name} ortada durdu! Y: {stopY}");
            Boss.can_damage = true;
        }

        onComplete?.Invoke();
    }

public void SpawnGroundBuffRow()
{
    if (groundBuffPrefab == null || weaponController == null) return;
    if (weaponController.activeWeapons.Count == 0) return;

    GameObject groupParent = new GameObject("GroundBuffGroup");
    groupParent.transform.position = new Vector3(0, spawnY, 0);
    
    float spacing = buffSpacing * 0.5f;
    float totalWidth = spacing * 2f;
    float startX = -totalWidth / 2f;
    List<BuffType> usedBuffs = new List<BuffType>();

    for (int i = 0; i < 3; i++)
    {
        Vector3 pos = new Vector3(startX + (i * spacing), spawnY, 0);
        SpawnSingleGroundBuff(pos, groupParent.transform, usedBuffs);
    }
}

void SpawnSingleGroundBuff(Vector3 position, Transform parent = null, List<BuffType> usedBuffs = null)
{
    WeaponData randomWeapon = weaponController.activeWeapons[Random.Range(0, weaponController.activeWeapons.Count)];
    BulletConfig config = randomWeapon.config;

    BuffType[] possibleBuffs = weaponBuffs.ContainsKey(config.bulletName) 
        ? weaponBuffs[config.bulletName] 
        : new BuffType[] { BuffType.FireRate, BuffType.BulletCount };
    List<BuffType> availableBuffs = new List<BuffType>(possibleBuffs);
    if (usedBuffs != null)
    {
        availableBuffs.RemoveAll(b => usedBuffs.Contains(b));
    }
    BuffType selectedBuff = availableBuffs.Count > 0 
        ? availableBuffs[Random.Range(0, availableBuffs.Count)] 
        : possibleBuffs[Random.Range(0, possibleBuffs.Length)];

    if (usedBuffs != null && !usedBuffs.Contains(selectedBuff))
        usedBuffs.Add(selectedBuff);

    GameObject buffObj = Instantiate(groundBuffPrefab, position, Quaternion.identity, parent);
    GroundBuffPickup buffPickup = buffObj.GetComponent<GroundBuffPickup>();

    if (buffPickup != null)
    {
        buffPickup.targetWeapon = config;
        buffPickup.buffType = selectedBuff;
        buffPickup.baseBuffAmount = baseBuffAmount;
        buffPickup.buffIncrement = buffIncrement;
        buffPickup.maxBuffAmount = maxBuffAmount;
        buffPickup.sliderFillAmount = sliderFillAmount;
    }

    Rigidbody2D rb = buffObj.GetComponent<Rigidbody2D>();
    if (rb == null) rb = buffObj.AddComponent<Rigidbody2D>();
    rb.bodyType = RigidbodyType2D.Kinematic;
    rb.gravityScale = 0f;
    rb.linearVelocity = Vector2.down * columnMoveSpeed;
}
    public void SpawnRotatingClusters(int clusterCount, int columnsPerCluster, float radius, float angularSpeed, float startY)
    {
        float screenHalfWidth = Camera.main.orthographicSize * Camera.main.aspect;

        for (int c = 0; c < clusterCount; c++)
        {
            float clusterColor = Column.GetRandomMainColor();
            float xCenter = Mathf.Lerp(-screenHalfWidth + 1f, screenHalfWidth - 1f, (c + 0.5f) / clusterCount);
            Vector3 clusterPos = new Vector3(xCenter, startY, 0);

            GameObject clusterParent = new GameObject("ClusterParent");
            clusterParent.transform.position = clusterPos;

            activeClusters.Add(new ClusterData { parent = clusterParent, moveSpeed = columnMoveSpeed });

            for (int i = 0; i < columnsPerCluster; i++)
            {
                float angleStep = 360f / columnsPerCluster;
                float startAngle = i * angleStep;

                Column col = Instantiate(columnPrefab, clusterParent.transform.position, Quaternion.identity, clusterParent.transform);
                col.SpawnStack(Random.Range(minBlockCount, maxBlockCount + 1), 
                              Random.Range(minHP, maxHP + 1), 
                              clusterColor);

                col.rotationCenter = Vector3.zero;
                col.radius = radius;
                col.angularSpeed = angularSpeed;
                col.startAngle = startAngle;
            }
        }
    }

    public void SpawnFullRows(int rowCount, int columnsPerRow)
    {
        float rowColor = Column.GetRandomMainColor();
        columnsPerRow = Mathf.Clamp(columnsPerRow, 1, slots);

        for (int row = 0; row < rowCount; row++)
        {
            for (int colIndex = 0; colIndex < columnsPerRow; colIndex++)
            {
                Vector3 pos = new Vector3(slotXPositions[colIndex], spawnY + row * 1.2f, 0);
                SpawnColumn(pos, rowColor);
            }
        }
    }

    void SpawnColumn(Vector3 pos, float colorHue)
    {
        Column col = Instantiate(columnPrefab, pos, Quaternion.identity);
        int blockCount = Random.Range(minBlockCount, maxBlockCount + 1);
        int totalHP = Random.Range(minHP, maxHP + 1);
        col.SpawnStack(blockCount, totalHP, colorHue);
    }

    public void SpawnCarousel(int rowCount, int carouselsPerRow, int columnCount, float swingWidth, float swingSpeed, float startY)
    {
        float screenHalfWidth = Camera.main.orthographicSize * Camera.main.aspect;
        
        for (int row = 0; row < rowCount; row++)
        {
            for (int c = 0; c < carouselsPerRow; c++)
            {
                float carouselColor = Column.GetRandomMainColor();
                float xCenter = Mathf.Lerp(-screenHalfWidth + 2f, screenHalfWidth - 2f, (c + 0.5f) / carouselsPerRow);
                float yPos = startY + row * 1.5f;

                GameObject carouselParent = new GameObject($"CarouselParent_R{row}_C{c}");
                carouselParent.transform.position = new Vector3(xCenter, yPos, 0);

                CarouselData carouselData = new CarouselData 
                { 
                    parent = carouselParent, 
                    moveSpeed = columnMoveSpeed,
                    swingSpeed = swingSpeed,
                    swingWidth = swingWidth,
                    swingPhase = Random.Range(0f, Mathf.PI * 2f)
                };
                activeClusters.Add(carouselData);

                float spacing = 1.5f;
                float totalWidth = (columnCount - 1) * spacing;
                float startX = -totalWidth / 2f;

                for (int i = 0; i < columnCount; i++)
                {
                    Vector3 localPos = new Vector3(startX + i * spacing, 0, 0);
                    Column col = Instantiate(columnPrefab, carouselParent.transform.position + localPos, Quaternion.identity, carouselParent.transform);
                    col.SpawnStack(Random.Range(minBlockCount, maxBlockCount + 1), 
                                  Random.Range(minHP, maxHP + 1), 
                                  carouselColor);
                }
            }
        }
    }

    public void SpawnXPattern(int rowCount)
    {
        float xColor = Column.GetRandomMainColor();

        for (int row = 0; row < rowCount; row++)
        {
            float yPos = spawnY + row * 0.6f;
            int leftSlot = Mathf.RoundToInt(Mathf.Lerp(0, slots - 1, (float)row / Mathf.Max(1, rowCount - 1)));
            Vector3 leftPos = new Vector3(slotXPositions[leftSlot], yPos, 0);
            SpawnColumn(leftPos, xColor);
            
            int rightSlot = Mathf.RoundToInt(Mathf.Lerp(slots - 1, 0, (float)row / Mathf.Max(1, rowCount - 1)));
            
            if (leftSlot != rightSlot)
            {
                Vector3 rightPos = new Vector3(slotXPositions[rightSlot], yPos, 0);
                SpawnColumn(rightPos, xColor);
            }
        }
    }

    public void SpawnEdgeColumns(int rowCount)
    {
        float edgeColor = Column.GetRandomMainColor();

        for (int row = 0; row < rowCount; row++)
        {
            float yPos = spawnY + row * 1f;
            Vector3 leftPos = new Vector3(slotXPositions[0], yPos, 0);
            SpawnColumn(leftPos, edgeColor);
            
            Vector3 rightPos = new Vector3(slotXPositions[slots - 1], yPos, 0);
            SpawnColumn(rightPos, edgeColor);
        }
    }

    public void SpawnGoldWithThorns(int rowCount, int thornCount)
    {
        if (itemDatabase == null) return;
        thornCount = Mathf.Clamp(thornCount, 0, slots);

        for (int row = 0; row < rowCount; row++)
        {
            float yPos = spawnY + row * 1f;

            List<int> thornSlots = new List<int>();
            List<int> availableSlots = new List<int>();
            for (int i = 0; i < slots; i++)
                availableSlots.Add(i);

            for (int i = 0; i < thornCount; i++)
            {
                if (availableSlots.Count == 0) break;
                int randomIndex = Random.Range(0, availableSlots.Count);
                thornSlots.Add(availableSlots[randomIndex]);
                availableSlots.RemoveAt(randomIndex);
            }

            for (int i = 0; i < slots; i++)
            {
                Vector3 pos = new Vector3(slotXPositions[i], yPos, 0);
                if (thornSlots.Contains(i))
                    itemDatabase.SpawnItem("Thorn", pos);
                else
                    itemDatabase.SpawnItem("Gold", pos);
            }
        }
    }
    public void SpawnBossRotatingPattern(Transform bossTransform, string patternType, int columnCount = 8, float radius = 1.2f, float angularSpeed = 50f)
    {
        if (bossTransform == null) return;

        switch (patternType.ToLower())
        {
            case "circle":
                SpawnCirclePattern(bossTransform, columnCount, radius, angularSpeed);
                break;
            case "square":
                SpawnSquarePattern(bossTransform, columnCount, radius, angularSpeed);
                break;
            case "triangle":
                SpawnTrianglePattern(bossTransform, columnCount, radius, angularSpeed);
                break;
            default:
                Debug.LogWarning($"⚠️ Bilinmeyen pattern: {patternType}, Circle kullanılıyor.");
                SpawnCirclePattern(bossTransform, columnCount, radius, angularSpeed);
                break;
        }
    }

    void SpawnCirclePattern(Transform bossTransform, int count, float radius, float angularSpeed)
    {
        float color = Column.GetRandomMainColor();
        
        for (int i = 0; i < count; i++)
        {
            float angleStep = 360f / count;
            float startAngle = i * angleStep;

            Column col = Instantiate(columnPrefab, bossTransform.position, Quaternion.identity, bossTransform);
            col.SpawnStack(Random.Range(minBlockCount, maxBlockCount + 1), 
                          Random.Range(minHP, maxHP + 1), 
                          color);

            col.rotationCenter = Vector3.zero;
            col.radius = radius;
            col.angularSpeed = angularSpeed;
            col.startAngle = startAngle;
        }
        
        Debug.Log($"🔵 Circle pattern spawn edildi! {count} kolon, radius: {radius}");
    }

    void SpawnSquarePattern(Transform bossTransform, int count, float radius, float angularSpeed)
    {
        float color = Column.GetRandomMainColor();
        int perSide = count / 4;
        
        for (int i = 0; i < count; i++)
        {
            int side = i / perSide;
            float step = (radius * 2f) / perSide;
            float posOnSide = (i % perSide) * step - radius + step / 2f;
            
            Vector3 localOffset = Vector3.zero;
            if (side == 0) localOffset = new Vector3(-radius, posOnSide, 0);
            else if (side == 1) localOffset = new Vector3(posOnSide, radius, 0);
            else if (side == 2) localOffset = new Vector3(radius, -posOnSide, 0);
            else localOffset = new Vector3(-posOnSide, -radius, 0);

            float angle = Mathf.Atan2(localOffset.y, localOffset.x) * Mathf.Rad2Deg;
            float distance = localOffset.magnitude;

            Column col = Instantiate(columnPrefab, bossTransform.position, Quaternion.identity, bossTransform);
            col.SpawnStack(Random.Range(minBlockCount, maxBlockCount + 1), 
                          Random.Range(minHP, maxHP + 1), 
                          color);

            col.rotationCenter = Vector3.zero;
            col.radius = distance;
            col.angularSpeed = angularSpeed;
            col.startAngle = angle;
        }
        
        Debug.Log($"🟦 Square pattern spawn edildi! {count} kolon, radius: {radius}");
    }

    void SpawnTrianglePattern(Transform bossTransform, int count, float radius, float angularSpeed)
    {
        float color = Column.GetRandomMainColor();
        
        for (int i = 0; i < count; i++)
        {
            int vertexIndex = i % 3;
            float t = (i / 3) / Mathf.Max(1f, (count / 3f) - 1f);
            
            Vector3 v0 = new Vector3(0, radius, 0);
            Vector3 v1 = new Vector3(-radius * 0.866f, -radius * 0.5f, 0);
            Vector3 v2 = new Vector3(radius * 0.866f, -radius * 0.5f, 0);
            
            Vector3 localOffset = Vector3.zero;
            if (vertexIndex == 0) localOffset = Vector3.Lerp(v0, v1, t);
            else if (vertexIndex == 1) localOffset = Vector3.Lerp(v1, v2, t);
            else localOffset = Vector3.Lerp(v2, v0, t);

            float angle = Mathf.Atan2(localOffset.y, localOffset.x) * Mathf.Rad2Deg;
            float distance = localOffset.magnitude;

            Column col = Instantiate(columnPrefab, bossTransform.position, Quaternion.identity, bossTransform);
            col.SpawnStack(Random.Range(minBlockCount, maxBlockCount + 1), 
                          Random.Range(minHP, maxHP + 1), 
                          color);

            col.rotationCenter = Vector3.zero;
            col.radius = distance;
            col.angularSpeed = angularSpeed;
            col.startAngle = angle;
        }
        
        Debug.Log($"🔺 Triangle pattern spawn edildi! {count} kolon, radius: {radius}");
    }

    
IEnumerator BossColumnRainInfinite(int bossRainGroupSize)
{
    Debug.Log($"🌧️ Boss kolon yağmuru başladı! Grup büyüklüğü: {bossRainGroupSize}");
    while (isBossAlive && currentPhase == StagePhase.Boss)
    {
        int randomSlot = Random.Range(0, slots);

        for (int g = 0; g < bossRainGroupSize; g++)
        {
            if (!isBossAlive || currentPhase != StagePhase.Boss)
            {
                Debug.Log("⚠️ Boss rain loop içinde durduruldu!");
                yield break;
            }
            
            Vector3 spawnPos = new Vector3(slotXPositions[randomSlot], spawnY + (g * 1.2f), 0);

            Column col = Instantiate(columnPrefab, spawnPos, Quaternion.identity);
            col.SpawnStack(Random.Range(minBlockCount, maxBlockCount + 1),
                          Random.Range(minHP, maxHP + 1),
                          Column.GetRandomMainColor());

            Rigidbody2D rb = col.GetComponent<Rigidbody2D>();
            if (rb == null) rb = col.gameObject.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.down * bossRainSpeed;
        }

        yield return new WaitForSeconds(bossRainInterval);
    }

    Debug.Log("✅ Boss kolon yağmuru durdu (Boss öldü veya phase değişti)!");
    bossRainCoroutine = null;  
}
    void SpawnBulletDuplicator(Vector3 position)
    {
        if (bulletDuplicatorPrefab == null)
        {
            Debug.LogError("❌ BulletDuplicator prefab atanmamış!");
            return;
        }

        GameObject duplicator = Instantiate(bulletDuplicatorPrefab, position, Quaternion.identity);

        Rigidbody2D rb = duplicator.GetComponent<Rigidbody2D>();
        if (rb == null) rb = duplicator.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.down * columnMoveSpeed; 
    }
    public void SpawnStackBy(int rows, int perRow)
    {
        perRow = Mathf.Clamp(perRow, 1, slots);  
        float color = Column.GetRandomMainColor();
        float spacing = 0.8f; 

        for (int row = 0; row < rows; row++)
        {
            float rowWidth = (perRow - 1) * spacing;
            float startX = -rowWidth / 2f;

            for (int i = 0; i < perRow; i++)
            {
                Vector3 pos = new Vector3(startX + i * spacing, spawnY + row * spacing, 0);
                Column col = Instantiate(columnPrefab, pos, Quaternion.identity);
                col.SpawnStack(Random.Range(minBlockCount, maxBlockCount + 1),
                              Random.Range(minHP, maxHP + 1),
                              color);
            }
        }

        Debug.Log($"📦 SpawnStackBy: {rows} satır, her satırda {perRow} kolon spawn edildi!");
    }
public void SpawnRotatingClustersMultiple(int count, float interval, int clusterCount, int columnsPerCluster, float radius, float angularSpeed, float startY)
{
    StartCoroutine(SpawnRotatingClustersMultipleCoroutine(count, interval, clusterCount, columnsPerCluster, radius, angularSpeed, startY));
}

private IEnumerator SpawnRotatingClustersMultipleCoroutine(int count, float interval, int clusterCount, int columnsPerCluster, float radius, float angularSpeed, float startY)
{
    for (int i = 0; i < count; i++)
    {
        SpawnRotatingClusters(clusterCount, columnsPerCluster, radius, angularSpeed, startY);
        yield return new WaitForSeconds(interval);
    }
}

}
