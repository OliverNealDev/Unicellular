using UnityEngine;
using System.Collections.Generic;
using static Unicell;

public class EntityManager : MonoBehaviour
{
    public static EntityManager Instance;
    
    // Variable Declarations
    #region VariableDeclarations
    // Unicell Prefabs
    public GameObject blueUnicellPrefab;
    public GameObject pinkUnicellPrefab;
    public GameObject yellowUnicellPrefab;
    public GameObject greenUnicellPrefab;
    public GameObject purpleUnicellPrefab;
    public GameObject redUnicellPrefab;
    public GameObject orangeUnicellPrefab;

    [SerializeField] private Sprite AwakeBlueUnicell;
    [SerializeField] private Sprite AwakePinkUnicell; // VAULTED
    [SerializeField] private Sprite AwakeYellowUnicell;


    // Food Prefabs
    public GameObject blueFoodPrefab;
    public GameObject pinkFoodPrefab;
    public GameObject yellowFoodPrefab;
    public GameObject greenFoodPrefab;
    public GameObject purpleFoodPrefab;
    public GameObject redFoodPrefab;
    public GameObject orangeFoodPrefab;
    private GameObject foodPrefabType;

    // Transform Related
    [SerializeField] private GameObject BlueUnicellsGameObject;
    [SerializeField] private GameObject PinkUnicellsGameObject;
    [SerializeField] private GameObject YellowUnicellsGameObject;
    [SerializeField] private GameObject GreenUnicellsGameObject;
    [SerializeField] private GameObject PurpleUnicellsGameObject;
    [SerializeField] private GameObject RedUnicellsGameObject;
    [SerializeField] private GameObject OrangeUnicellsGameObject;

    [SerializeField] private GameObject BlueFoodGameObject;
    [SerializeField] private GameObject PinkFoodGameObject;
    [SerializeField] private GameObject YellowFoodGameObject;
    [SerializeField] private GameObject GreenFoodGameObject;
    [SerializeField] private GameObject PurpleFoodGameObject;
    [SerializeField] private GameObject RedFoodGameObject;
    [SerializeField] private GameObject OrangeFoodGameObject;

    // Entity Lists
    [SerializeField] private List<Unicell> unicellList = new List<Unicell>();
    private List<Unicell> unicellsToRemove = new List<Unicell>();
    private List<Unicell> unicellsToAdd = new List<Unicell>();

    [SerializeField] private List<PersistentUnicellData> persistentBlueUnicells = new List<PersistentUnicellData>();
    [SerializeField] private List<PersistentUnicellData> persistentPinkUnicells = new List<PersistentUnicellData>();
    [SerializeField] private List<PersistentUnicellData> persistentYellowUnicells = new List<PersistentUnicellData>();
    [SerializeField] private List<PersistentUnicellData> persistentGreenUnicells = new List<PersistentUnicellData>();
    [SerializeField] private List<PersistentUnicellData> persistentPurpleUnicells = new List<PersistentUnicellData>();
    [SerializeField] private List<PersistentUnicellData> persistentRedUnicells = new List<PersistentUnicellData>();
    [SerializeField] private List<PersistentUnicellData> persistentOrangeUnicells = new List<PersistentUnicellData>();
    private bool isSpawningPersistentUnicell;
    private PersistentUnicellData stats;

    [SerializeField] private List<Food> foodList = new List<Food>();
    [SerializeField] private GameObject ExperienceSquarePrefab;

    // One entry per species, in the order of UnicellSpecies
    private const int SpeciesCount = 7;
    private Transform[] homes;
    private GameObject[] unicellPrefabs;
    private readonly int[] pregnantUnicells = new int[SpeciesCount];
    private readonly int[] wantedUnicells = new int[SpeciesCount];

    // Wild cells: the dish has life in it before the player buys any. They pay nothing (see EconomyManager), and as the
    // player's own colony grows, the ones that die aren't replaced.
    private int wildCount;
    private static readonly UnicellSpecies[] wildSpecies = { UnicellSpecies.Blue, UnicellSpecies.Pink, UnicellSpecies.Yellow, UnicellSpecies.Green, UnicellSpecies.Purple, UnicellSpecies.Orange };
    private Transform wildHome;
    private readonly int[] wildUnicells = new int[SpeciesCount];
    private readonly int[] pregnantWildUnicells = new int[SpeciesCount];
    private float wildBrightness = 1;
    public int WildAlive => wildHome ? wildHome.childCount : 0;

    // The most of the player's own cells alive at once. Past it each one stands for more than itself, so nothing earned changes.
    public static int MostAlive = int.MaxValue;
    public int Alive => unicellList.Count;

    // Reused by every search for neighbours
    private readonly List<Collider2D> nearby = new List<Collider2D>(64);
    private ContactFilter2D anything;
    #endregion

    // Logic Variables
    #region LogicVariables
    private float logicTurns;
    private int logicIndex;
    private float LogicUpdateTimer;
    float LogicUpdateTimerThreshold; // Set this in inspector
    [SerializeField] float LogicTickRate;

    private float SlowLogicUpdateTimer;
    float SlowLogicUpdateTimerThreshold;
    [SerializeField] float ProximityTickRate;

    private Vector2 Direction; // Used to calculate Unicell direction for fleeing, fighting and hunger
    [SerializeField] float HungryThreshold;

    private float BlueAuraTotal;
    private float PinkAuraTotal;
    private float YellowAuraTotal;
    [SerializeField] private int FoodEntityCountCapacity;
    #endregion

    // Proximity ints
    #region ProximityInts
    [SerializeField] private int ProximityBatchSize;
    [SerializeField] private int currentIndex = 0;
    [SerializeField] private bool isProximityUpdateComplete;
    #endregion

    // Unicellskins
    [SerializeField] private Sprite BlueShiny;
    [SerializeField] private Sprite PinkShiny;
    [SerializeField] private Sprite YellowShiny;
    [SerializeField] private Sprite GreenShiny;
    [SerializeField] private Sprite PurpleShiny;
    [SerializeField] private Sprite OrangeShiny;

    // Upgrade Variables
    [SerializeField] public float BlueDamageStatMultiplier;
    [SerializeField] public float BlueMaxHPStatMultiplier;
    [SerializeField] public int BlueSpawnLvStat;
    [SerializeField] public float BlueElderStatMultiplier;
    [SerializeField] public float BlueShinyStatMultiplier;
    [SerializeField] public float BlueKingStatMultiplier;


    [SerializeField] public float PinkDamageStatMultiplier;
    [SerializeField] public float PinkMaxHPStatMultiplier;
    [SerializeField] public int PinkSpawnLvStat;
    [SerializeField] public float PinkElderStatMultiplier;
    [SerializeField] public float PinkShinyStatMultiplier;
    [SerializeField] public float PinkKingStatMultiplier;

    [SerializeField] public float YellowDamageStatMultiplier;
    [SerializeField] public float YellowMaxHPStatMultiplier;
    [SerializeField] public int YellowSpawnLvStat;
    [SerializeField] public float YellowElderStatMultiplier;
    [SerializeField] public float YellowShinyStatMultiplier;
    [SerializeField] public float YellowKingStatMultiplier;

    [SerializeField] public float GreenDamageStatMultiplier;
    [SerializeField] public float GreenMaxHPStatMultiplier;
    [SerializeField] public int GreenSpawnLvStat;
    [SerializeField] public float GreenElderStatMultiplier;
    [SerializeField] public float GreenShinyStatMultiplier;
    [SerializeField] public float GreenKingStatMultiplier;

    [SerializeField] public float PurpleDamageStatMultiplier;
    [SerializeField] public float PurpleMaxHPStatMultiplier;
    [SerializeField] public int PurpleSpawnLvStat;
    [SerializeField] public float PurpleElderStatMultiplier;
    [SerializeField] public float PurpleShinyStatMultiplier;
    [SerializeField] public float PurpleKingStatMultiplier;

    [SerializeField] public float RedDamageStatMultiplier;
    [SerializeField] public float RedMaxHPStatMultiplier;
    [SerializeField] public int RedSpawnLvStat;
    [SerializeField] public float RedElderStatMultiplier;
    [SerializeField] public float RedShinyStatMultiplier;
    [SerializeField] public float RedKingStatMultiplier;

    [SerializeField] public float OrangeDamageStatMultiplier;
    [SerializeField] public float OrangeMaxHPStatMultiplier;
    [SerializeField] public int OrangeSpawnLvStat;
    [SerializeField] public float OrangeElderStatMultiplier;
    [SerializeField] public float OrangeShinyStatMultiplier;
    [SerializeField] public float OrangeKingStatMultiplier;

    // Debug Variables
    [SerializeField] private bool FixedUpdateScaleAnimation;

    // Class References
    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private TargetEnvironmentSizeManager targetEnvironmentSizeController;
    [SerializeField] private UnicellLabelManager unicellLabelManager;
    [SerializeField] private BiolabMenuManager biolabMenuManager;

    // Label Variables
    //[SerializeField] private UnicellLabelManager UnicellLabelManager;

    // Macro Logic
    #region MacroLogic

    void Awake()
    {
        Instance = this;

        homes = new Transform[]
        {
            BlueUnicellsGameObject.transform, PinkUnicellsGameObject.transform, YellowUnicellsGameObject.transform, GreenUnicellsGameObject.transform,
            PurpleUnicellsGameObject.transform, RedUnicellsGameObject.transform, OrangeUnicellsGameObject.transform
        };
        unicellPrefabs = new GameObject[] { blueUnicellPrefab, pinkUnicellPrefab, yellowUnicellPrefab, greenUnicellPrefab, purpleUnicellPrefab, redUnicellPrefab, orangeUnicellPrefab };
        wildHome = new GameObject("WildUnicells").transform;
        wildHome.SetParent(homes[0].parent, false);
        anything = ContactFilter2D.noFilter;
    }
    void Start()
    {
        LogicUpdateTimerThreshold = 1f / LogicTickRate;
        SlowLogicUpdateTimerThreshold = 1f / ProximityTickRate;
    }
    void Update()
    {
        // Each cell acts twenty times a second. They take turns, so that every frame has the same share of the work
        logicTurns = Mathf.Min(logicTurns + unicellList.Count * LogicTickRate * Time.deltaTime, unicellList.Count);
        int turns = (int)logicTurns;
        logicTurns -= turns;
        UnicellLogicUpdate(turns);

        LogicUpdateTimer += Time.deltaTime;
        if (LogicUpdateTimer > LogicUpdateTimerThreshold)
        {
            LogicUpdateTimer -= LogicUpdateTimerThreshold;
            FoodLogicUpdate();
        }

        SlowLogicUpdateTimer += Time.deltaTime;
        if (SlowLogicUpdateTimer > SlowLogicUpdateTimerThreshold)
        {
            SlowLogicUpdateTimer -= SlowLogicUpdateTimerThreshold;
            isProximityUpdateComplete = false;
            ProximityBatchUpdate();
            SlowLogicUpdate();

            CheckUnicellsForHunger();
        }

        // The wild ones step back once the player has cells of their own, so it's clear whose are whose
        float brightness = economyManager.TotaltargetUnicellPopulation() > 0 ? 0.6f : 1f;
        if (wildBrightness != brightness)
        {
            wildBrightness = Mathf.MoveTowards(wildBrightness, brightness, Time.deltaTime);
            for (int i = 0; i < unicellList.Count; i++)
            {
                if (unicellList[i].isWild) unicellList[i].Face.color = WildColour;
            }
        }
    }
    private Color WildColour => new Color(wildBrightness, wildBrightness, wildBrightness, 1);
    void FixedUpdate()
    {
        if (!isProximityUpdateComplete)
        {
            ProximityBatchUpdate();
        }

        float tick = 1 / LogicTickRate;
        for (int i = 0; i < unicellList.Count; i++)
        {
            Unicell unicell = unicellList[i];

            if (unicell is BlueUnicell blueUnicell)
            {
                blueUnicell.InflationCooldown += tick;
                if (blueUnicell.isInflateAbilityActive)
                {
                    InflationAbilityLogicUpdate(blueUnicell);
                }
            }
        }
    }

    /*void GrowAsBaby(Unicell unicell)
    {
        unicell.Body.localScale = new Vector2(
            unicell.Body.localScale.x + unicell.BaseScale.x / 2000f, 
            unicell.Body.localScale.y + unicell.BaseScale.y / 2000f);
        if (unicell.Body.localScale.x >= unicell.BaseScale.x)
        {
            unicell.Body.localScale = unicell.BaseScale;
            unicell.isBaby = false;
            switch (unicell)
            {
                case BlueUnicell:
                    unicell.Face.sprite = AwakeBlueUnicell; break;
                case PinkUnicell:
                    unicell.Face.sprite = AwakePinkUnicell; break;
                case YellowUnicell:
                    unicell.Face.sprite = AwakeYellowUnicell; break;
            }
        }
    }*/
    void ProximityBatchUpdate()
    {
        // Determines end index for this batch
        int batch = Mathf.Min(ProximityBatchSize, Mathf.CeilToInt(unicellList.Count * Time.fixedDeltaTime / SlowLogicUpdateTimerThreshold)); // No more than it takes to get round in time
        int endIndex = Mathf.Min(currentIndex + batch, unicellList.Count);

       
            // Updates the batch of unicells
        for (int i = currentIndex; i < endIndex; i++)
        {
            Unicell unicell = unicellList[i];

            if (unicell.BaseScale.x < 2)
            {
                unicell.BaseScale = new Vector2(unicell.BaseScale.x + 0.001f, unicell.BaseScale.y + 0.001f);
                unicell.Body.localScale = new Vector2(unicell.Body.localScale.x + 0.001f, unicell.Body.localScale.y + 0.001f);
                unicell.PregnantScaleThreshold = unicell.BaseScale * 2; 
                if (unicell is BlueUnicell)
                {
                    BlueUnicell blueUnicell = (BlueUnicell)unicell;
                    blueUnicell.InflationScale = unicell.BaseScale * 2;
                }
            }

            FindNearest(unicell, unicell.CurrentState == UnicellState.Hungry, out Food NewNearestFood, out Unicell NewNearestUnicell);
            if (NewNearestFood != null)
            {
                unicell.NearestFood = NewNearestFood;
            }
            if (NewNearestUnicell != null)
            {
                unicell.NearestUnicell = NewNearestUnicell;
            }

            DecideUnicellState(unicell);
        }

        // Updates current index
        currentIndex = endIndex;

        // Resets current index if it reaches the end of the list
        if (currentIndex >= unicellList.Count)
        {
            currentIndex = 0;
            isProximityUpdateComplete = true;
        }
    }
    void SlowLogicUpdate()
    {
        System.Array.Clear(pregnantUnicells, 0, SpeciesCount);
        System.Array.Clear(pregnantWildUnicells, 0, SpeciesCount);
        System.Array.Clear(wildUnicells, 0, SpeciesCount);

        for (int s = 0; s < SpeciesCount; s++)
        {
            wantedUnicells[s] = AliveUnicells(s);
        }
        if (MostAlive < int.MaxValue) ThinOut();
        int wantedWild = Mathf.CeilToInt(Mathf.Max(0, wildCount - economyManager.TotaltargetUnicellPopulation()) / (float)wildSpecies.Length);
        for (int i = 0; i < unicellList.Count; i++)
        {
            if (unicellList[i].isWild) wildUnicells[(int)unicellList[i].Species]++;
        }

        for (int i = 0; i < unicellList.Count; i++)
        {
            Unicell unicell = unicellList[i];
            int s = (int)unicell.Species;
            int[] pregnant = unicell.isWild ? pregnantWildUnicells : pregnantUnicells;
            int population = unicell.isWild ? wildUnicells[s] : homes[s].childCount;

            if (unicell.isPregnant)
            {
                pregnant[s]++;
            }
            unicell.PregnantTimerThreshold = 0.1f * (population / 32f);

            if (unicell.PregnantTimer >= unicell.PregnantTimerThreshold && !unicell.isPregnant) // Needs changed to be pregnant X time after either birth or gave birth - ok
            {
                if ((unicell.isWild ? wantedWild : wantedUnicells[s]) > population + pregnant[s])
                {
                    unicell.isPregnant = true;
                    pregnant[s]++;
                }
            }

            if (unicell.XP >= unicell.XP_Threshold)
            {
                LevelUp(unicell);
            }

            CheckUnicellsForPersistence(unicell);

        }

        // The first of each species comes from nowhere, and the rest from it
        for (int s = 0; s < SpeciesCount; s++)
        {
            if (homes[s].childCount < 1 && wantedUnicells[s] > 0)
            {
                SpawnUnicells((UnicellSpecies)s, 1);
            }
        }

        FoodEntityCountCapacity = unicellList.Count / 2;

        // Removes food when food count goes above unicell population count for performance reasons. Despawns oldest food first.
        if (foodList.Count > FoodEntityCountCapacity)
        {
            for (int i = 0; i < foodList.Count - FoodEntityCountCapacity; i++)
            {
                foodList[i].isDead = true;
            }
        }
    }
    /// More of the player's cells are alive than the device can keep up with, so half of the spare ones leave each time. They pay
    /// nothing: the ones that stay already stand for them. Those that can't be seen go first.
    void ThinOut()
    {
        Rect view = CameraManager.Instance.View;
        for (int s = 0; s < SpeciesCount; s++)
        {
            int spare = Mathf.CeilToInt((homes[s].childCount - wantedUnicells[s]) / 2f);
            for (int pass = 0; pass < 2 && spare > 0; pass++)
            {
                for (int i = 0; i < unicellList.Count && spare > 0; i++)
                {
                    Unicell unicell = unicellList[i];
                    if (unicell.isWild || unicell.isLeaving || (int)unicell.Species != s || ReferenceEquals(unicell, CameraManager.Instance.followedUnicell)) continue;
                    if (pass == 0 && view.Contains(unicell.Body.position)) continue;
                    unicell.isLeaving = true;
                    spare--;
                }
            }
        }
    }
    void UnicellLogicUpdate(int turns)
    {
        for (int turn = 0; turn < turns && unicellList.Count > 0; turn++)
        {
            // Backwards, so that a death only moves cells that have had their turn
            logicIndex--;
            if (logicIndex < 0 || logicIndex >= unicellList.Count) logicIndex = unicellList.Count - 1;
            Unicell unicell = unicellList[logicIndex];
            if (unicell.isLeaving || unicell.Hunger <= 0 || unicell.CurrentHealth <= 0 || unicell.IsDead)
            {
                if (!unicell.isLeaving) HandleUnicellDeath(unicell);
                unicellList.RemoveAt(logicIndex);
                Destroy(unicell.gameObject);
                continue;
            }
            else
            {
                unicell.Age += 1 / LogicTickRate;
                StateLogicUpdate(unicell);
                if (unicell.isLookingAtSomething && !(unicell is PinkUnicell))
                {
                    unicell.Rigidbody.rotation = Mathf.Atan2(unicell.LookingAtTarget.y, unicell.LookingAtTarget.x) * Mathf.Rad2Deg;
                    unicell.Rigidbody.angularVelocity = 0;
                }
                if (unicell.isPregnant)
                {
                    UnicellPregnantUpdate(unicell);
                }
                if (unicell.isColliding && unicell.collidingObjectCollision != null)
                {
                    HandleUnicellCollision(unicell);
                    unicell.isColliding = false;
                    unicell.collidingObjectCollision = null;
                }
            }


            unicell.PregnantTimer += 1 / LogicTickRate;
            unicell.Hunger -= (1 / LogicTickRate) / 120; // Unicells die in 60 seconds from 1 Hunger to 0 without eating
        }
    }
    void FoodLogicUpdate()
    {
        for (int i = foodList.Count - 1; i >= 0; i--)
        {
            Food food = foodList[i];

            // Food used to be nudged along here, too slowly to see, which kept every crumb awake in the physics
            if (food.isDead)
            {
                foodList.RemoveAt(i);
                Destroy(food.gameObject);
            }
        }
    }
    void UnicellPregnantUpdate(Unicell unicell)
    {
        unicell.Body.localScale = new Vector2(
                    unicell.Body.localScale.x + (2f / LogicTickRate),
                    unicell.Body.localScale.y + (2f / LogicTickRate));
        if (unicell.Body.localScale.x >= unicell.PregnantScaleThreshold.x)
        {
            HandleReproduction(unicell);
            unicell.Body.localScale = unicell.BaseScale;
            unicell.PregnantTimer = 0;
            unicell.isPregnant = false;

            DecideUnicellState(unicell);
        }
    }
    #endregion


    // Species-Exclusive Functions
    #region SpeciesExclusiveFunctions
    void InflationAbilityLogicUpdate(BlueUnicell blueUnicell)
    {
        if (blueUnicell.isInflating)
        {
            blueUnicell.Body.localScale = new Vector2(blueUnicell.Body.localScale.x + ((1f / 50f) * 20f), blueUnicell.Body.localScale.y + ((1f / 50f) * 20f));
            if (blueUnicell.Body.localScale.x > blueUnicell.InflationScale.x)
            {
                blueUnicell.isInflating = false;
                blueUnicell.Body.localScale = new Vector2(blueUnicell.InflationScale.x, blueUnicell.InflationScale.y);
            }
        }
        else
        {
            blueUnicell.Body.localScale = new Vector2(blueUnicell.Body.localScale.x - ((1f / 50f) * 4f), blueUnicell.Body.localScale.y - ((1f / 50f) * 4f));
            if (blueUnicell.Body.localScale.x < blueUnicell.BaseScale.x)
            {
                blueUnicell.isInflateAbilityActive = false;
                blueUnicell.Body.localScale = new Vector2(blueUnicell.BaseScale.x, blueUnicell.BaseScale.y);
            }
        }
    }
    #endregion

    // State Enter/Change/Update
    #region StateEnterChangeUpdate
    void StateEnter(Unicell unicell)
    {
        switch (unicell.CurrentState)
        {
            case UnicellState.Idle:
                IdleStart(unicell);
                break;
            case UnicellState.Fighting:
                FightStart(unicell);
                break;
            case UnicellState.Fleeing:
                FleeStart(unicell);
                break;
            case UnicellState.Hungry:
                HungryStart(unicell);
                break;
            case UnicellState.Reproducing:
                ReproduceStart(unicell);
                break;
        }
    }
    void ChangeState(Unicell unicell, UnicellState newState)
    {
        unicell.isLookingAtSomething = false;
        unicell.CurrentState = newState; StateEnter(unicell);

        if (ReferenceEquals(UIManager.Instance.StatPanelTargetUnicell, unicell))
        {
            UIManager.Instance.ShowUnicellStats(unicell);
        }
    }
    void StateLogicUpdate(Unicell unicell)
    {
        switch (unicell.CurrentState)
        {
            case UnicellState.Idle:
                unicell.Rigidbody.angularVelocity += unicell.RandomAngularVelocity * (1 / LogicTickRate);
                unicell.Rigidbody.linearVelocity += unicell.RandomLinearVelocity * (1 / LogicTickRate);
                if (unicell.CurrentHealth < unicell.MaxHealth)
                {
                    unicell.CurrentHealth += (unicell.MaxHealth / LogicTickRate) / 10;
                    if (unicell.CurrentHealth > unicell.MaxHealth)
                    {
                        unicell.CurrentHealth = unicell.MaxHealth;
                    }
                }
                break;
            case UnicellState.Fighting:

                if (unicell is PinkUnicell)
                {
                    if (unicell.Rigidbody.angularVelocity < 720)
                    {
                        unicell.Rigidbody.angularVelocity += 30;
                    }
                }

                // If nearest Unicell is null, attempt to find a new nearest Unicell to fight, otherwise change state
                if (unicell.NearestUnicell == null)
                {
                    FindNearest(unicell, false, out _, out Unicell Unicell);
                    if (Unicell != null)
                    {
                        unicell.NearestUnicell = Unicell;
                    }
                    else
                    {
                        DecideUnicellState(unicell);
                        break;
                    }
                }

                // Sets target to a variable so that FixedUpdate can set unicell rotation at physics tickrate
                Vector3 CurrentLookingTarget = unicell.NearestUnicell.Body.position - unicell.Body.position;
                if (CurrentLookingTarget != unicell.LookingAtTarget || !unicell.isLookingAtSomething)
                {
                    unicell.LookingAtTarget = CurrentLookingTarget;
                    unicell.isLookingAtSomething = true;
                }

                Direction = CurrentLookingTarget;
                if (Direction.x > 0)
                {
                    Direction.x = unicell.Speed;
                }
                else
                {
                    Direction.x = -unicell.Speed;
                }
                if (Direction.y > 0)
                {
                    Direction.y = unicell.Speed;
                }
                else
                {
                    Direction.y = -unicell.Speed;
                }

                unicell.Rigidbody.linearVelocity += Direction / LogicTickRate;

                break;
            case UnicellState.Fleeing:
                // If nearest Unicell is null, attempt to find a new nearest Unicell to flee from, otherwise change state
                if (unicell.NearestUnicell == null)
                {
                    FindNearest(unicell, false, out _, out Unicell Unicell);
                    if (Unicell != null)
                    {
                        unicell.NearestUnicell = Unicell;
                    }
                    else
                    {
                        DecideUnicellState(unicell);
                        break;
                    }
                }

                Direction = unicell.NearestUnicell.Body.position - unicell.Body.position;
                if (Direction.x > 0)
                {
                    Direction.x = unicell.Speed;
                }
                else
                {
                    Direction.x = -unicell.Speed;
                }
                if (Direction.y > 0)
                {
                    Direction.y = unicell.Speed;
                }
                else
                {
                    Direction.y = -unicell.Speed;
                }

                unicell.Rigidbody.linearVelocity -= Direction / LogicTickRate;
                break;
            case UnicellState.Hungry:
                // If nearest Unicell is null, attempt to find a new nearest Unicell to fight, otherwise change state
                if (unicell.NearestFood == null)
                {

                    if (unicell.RandomLocation == Vector2.zero)
                    {
                        unicell.RandomLocation = new Vector2(Random.Range(-(8 * targetEnvironmentSizeController.transform.localScale.x), (8 * targetEnvironmentSizeController.transform.localScale.x)), Random.Range(-(4.5f * targetEnvironmentSizeController.transform.localScale.y), (4.5f * targetEnvironmentSizeController.transform.localScale.y)));
                        //Debug.Log(unicell.RandomLocation);

                        /*float DistanceFromSpawn = Vector2.Distance(unicell.Body.position, unicell.SpawnLocation);
                        if (DistanceFromSpawn > 30)
                        {
                            unicell.RandomLocation = new Vector2(unicell.SpawnLocation.x, unicell.SpawnLocation.y);
                        }
                        else
                        {
                            //unicell.RandomLocation = new Vector2(unicell.Body.position.x + (Random.Range(-10, 10)), unicell.Body.position.y + (Random.Range(-50, 50)));
                        }*/
                    }

                    float DistanceToRandomLocation = Vector2.Distance(unicell.Body.position, unicell.RandomLocation);
                    if (DistanceToRandomLocation < 1)
                    {
                        unicell.RandomLocation = new Vector2(Random.Range(-(8 * targetEnvironmentSizeController.transform.localScale.x), (8 * targetEnvironmentSizeController.transform.localScale.x)), Random.Range(-(4.5f * targetEnvironmentSizeController.transform.localScale.y), (4.5f * targetEnvironmentSizeController.transform.localScale.y)));
                        //Debug.Log(unicell.RandomLocation);

                        /*float DistanceFromSpawn = Vector2.Distance(unicell.Body.position, unicell.SpawnLocation);
                        if (DistanceFromSpawn > 30)
                        {
                            unicell.RandomLocation = new Vector2(unicell.SpawnLocation.x, unicell.SpawnLocation.y);
                        }
                        else
                        {
                            unicell.RandomLocation = new Vector2(unicell.Body.position.x + (Random.Range(-10, 10)), unicell.Body.position.y + (Random.Range(-50, 50)));
                        }*/
                    }
                    else
                    {
                        // Go towards random location

                        Direction = unicell.RandomLocation - new Vector2(unicell.Body.position.x, unicell.Body.position.y);
                        if (Direction.x > 0)
                        {
                            Direction.x = unicell.Speed;
                        }
                        else
                        {
                            Direction.x = -unicell.Speed;
                        }
                        if (Direction.y > 0)
                        {
                            Direction.y = unicell.Speed;
                        }
                        else
                        {
                            Direction.y = -unicell.Speed;
                        }

                        unicell.Rigidbody.linearVelocity += Direction / LogicTickRate;
                    }
                }
                else
                {
                    // Go towards food

                    // Sets target to a variable so that FixedUpdate can set unicell rotation at physics tickrate
                    Vector3 CurrentLookingTargetFood = unicell.NearestFood.transform.position - unicell.Body.position;
                    if (CurrentLookingTargetFood != unicell.LookingAtTarget || !unicell.isLookingAtSomething)
                    {
                        unicell.LookingAtTarget = CurrentLookingTargetFood;
                        unicell.isLookingAtSomething = true;
                    }

                    Direction = CurrentLookingTargetFood;
                    if (Direction.x > 0)
                    {
                        Direction.x = unicell.Speed;
                    }
                    else
                    {
                        Direction.x = -unicell.Speed;
                    }
                    if (Direction.y > 0)
                    {
                        Direction.y = unicell.Speed;
                    }
                    else
                    {
                        Direction.y = -unicell.Speed;
                    }

                    unicell.Rigidbody.linearVelocity += Direction / LogicTickRate;
                }
                break;
            case UnicellState.Reproducing:
                /*unicell.Body.localScale = new Vector2(
                    unicell.Body.localScale.x + (0.5f / LogicTickRate),
                    unicell.Body.localScale.y + (0.5f / LogicTickRate));
                if (unicell.Body.localScale.x >= unicell.PregnantScaleThreshold.x)
                {
                    HandleReproduction(unicell);
                    unicell.Body.localScale = unicell.BaseScale;
                    unicell.PregnantTimer = 0;
                    unicell.isPregnant = false;

                    DecideUnicellState(unicell);
                }*/
                break;
        }
    }
    #endregion

    // State Starts
    #region StateStarts
    void FightStart(Unicell unicell)
    {
        
    }
    void IdleStart(Unicell unicell)
    {
        
    }
    void FleeStart(Unicell unicell)
    {

    }
    void HungryStart(Unicell unicell)
    {
        //var PickedFood = FindNearestFoodObject(this, BaseScale.x * 2); // Attempts to pick a food object near itself in an area the size of its scale * 2
    }
    void ReproduceStart(Unicell unicell)
    {
        unicell.isPregnant = true;
    }
    #endregion

    // Events
    #region Events
    void LevelUp(Unicell unicell)
    {
        // While the unicell has enough XP to level up:
        while (unicell.XP >= unicell.XP_Threshold)
        {
            // Subtract the threshold so that XP is "spent"
            unicell.XP -= unicell.XP_Threshold;

            // Increase the level
            unicell.Level++;

            // Increase the XP threshold (for example, double it)
            unicell.XP_Threshold = Mathf.CeilToInt(unicell.XP_Threshold * 1.1f);

            // Increase stats
            unicell.MaxHealth = Mathf.CeilToInt(unicell.MaxHealth * 1.1f);
            unicell.Damage = Mathf.CeilToInt(unicell.Damage * 1.1f);

            // Update UI if this unicell is currently being inspected
            if (ReferenceEquals(UIManager.Instance.StatPanelTargetUnicell, unicell))
            {
                UIManager.Instance.ShowUnicellStats(unicell);
            }

            unicell.labelUpdateRequested = true;
        }
    }

    void HandleUnicellDeath(Unicell unicell)
    {
        Vector2 spawnPosition = unicell.Body.position;
        if (unicell is BlueUnicell)
        {
            foodPrefabType = blueFoodPrefab;
        }
        else if (unicell is PinkUnicell)
        {
            foodPrefabType = pinkFoodPrefab;
        }
        else if (unicell is YellowUnicell)
        {
            foodPrefabType = yellowFoodPrefab;
        }
        else if (unicell is GreenUnicell)
        {
            foodPrefabType = greenFoodPrefab;
        }
        else if (unicell is PurpleUnicell)
        {
            foodPrefabType = purpleFoodPrefab;
        }
        else if (unicell is RedUnicell)
        {
            foodPrefabType = redFoodPrefab;
        }
        else if (unicell is OrangeUnicell)
        {
            foodPrefabType = orangeFoodPrefab;
        }
        else
        {
            Debug.LogError("UnicellManager HandleUnicellDeath() - Unknown food type for death");
        }
        GameObject newFoodObject = Instantiate(foodPrefabType, spawnPosition, Quaternion.identity);
        Food newFood = newFoodObject.GetComponent<Food>();
        InitialiseFood(newFood);
        RegisterFood(newFood);

        economyManager.IncrementSoul(unicell);

        // Persistent Unicell Mechanic, checks if Unicell is marked as persistent and saves it to a list of Persistent Unicells to be reborn
        if (unicell.isPersistent)
        {
            PersistentUnicellData stats = new PersistentUnicellData(
                unicell.Species.ToString(),
                unicell.Damage,
                unicell.MaxHealth,
                unicell.Level,
                unicell.XP,
                unicell.XP_Threshold,
                unicell.BaseScale);
            switch (unicell)
            {
                case BlueUnicell:
                    persistentBlueUnicells.Add(stats);
                    break;
                case PinkUnicell:
                    persistentPinkUnicells.Add(stats);
                    break;
                case YellowUnicell:
                    persistentYellowUnicells.Add(stats);
                    break;
                default:
                    Debug.LogError("EntityManager HandleUnicellDeath() - Unkown Unicell species");
                    break;
            }
        }
        else
        {
            if (unicell.XP > 0)
            {
                int ExperienceSquareSpawnCount = Mathf.CeilToInt(unicell.XP / 500);

                /*if (ExperienceSquareSpawnCount == 0)
                {
                    ExperienceSquareSpawnCount = 1;
                }
                else if (ExperienceSquareSpawnCount > 4)
                {
                    ExperienceSquareSpawnCount = 4;
                }*/

                ExperienceSquareSpawnCount = 2;

                float ExperienceSquareValue = unicell.XP / ExperienceSquareSpawnCount;
                for (int i = 0; i < ExperienceSquareSpawnCount; i++)
                {
                    GameObject newfoodObject = Instantiate(ExperienceSquarePrefab, spawnPosition, Quaternion.identity);
                    Food food = newfoodObject.GetComponent<Food>();
                    InitialiseFood(food);
                    food.ExperienceValue = ExperienceSquareValue;
                    RegisterFood(food);
                }
            }

        }

        economyManager.GrantCurrenciesOnUnicellDeath(unicell);

        //UnicellLabelManager unicellLabelManager = GetComponent<UnicellLabelManager>();
        //unicellLabelManager.RemoveUnicellLabel(unicell);
    }
    void HandleReproduction(Unicell unicell)
    {
        Vector2 randomDirection = Random.insideUnitCircle.normalized;
        //Vector2 parentPositionSkewed = new Vector2(unicell.Body.position.x + Random.Range(-0.5f, 0.5f), unicell.Body.position.y + Random.Range(-0.5f, 0.5f));

        Unicell newUnicell = Make(unicell.Species, (Vector2)unicell.Body.position + randomDirection, unicell.isWild);
        newUnicell.ParentUnicell = unicell;

        unicell.Rigidbody.linearVelocity = -randomDirection * 10;
        newUnicell.Rigidbody.linearVelocity = randomDirection * 10;
    }
    void HandleUnicellCollision(Unicell unicell)
    {
        switch (unicell)
        {
            case BlueUnicell:
                BlueUnicell blueUnicell = (BlueUnicell)unicell;
                if (unicell.isCollisionWithUnicell)
                {
                    if (blueUnicell.isInflateAbilityActive || blueUnicell.InflationCooldown >= blueUnicell.InflationCooldownThreshold)
                    {
                        if (!blueUnicell.isInflateAbilityActive)
                        {
                            blueUnicell.isInflateAbilityActive = true;
                            blueUnicell.isInflating = true;
                            blueUnicell.InflationCooldown -= blueUnicell.InflationCooldownThreshold;
                        }

                        if (blueUnicell.collidingUnicellClass != null && blueUnicell != null && blueUnicell.collidingUnicellClass.Age > 1 && blueUnicell.Age > 1)
                        {
                            blueUnicell.collidingUnicellClass.CurrentHealth -= blueUnicell.Damage;
                            if (blueUnicell.collidingUnicellClass.CurrentHealth <= 0)
                            {
                                blueUnicell.XP += 50;
                            }
                            else
                            {
                                if (UIManager.Instance.StatPanelTargetUnicell == blueUnicell.collidingUnicellClass)
                                {
                                    UIManager.Instance.ShowUnicellStats(blueUnicell.collidingUnicellClass);
                                }
                            }
                        }
                    }
                }
                break;
            case PinkUnicell:
                PinkUnicell pinkUnicell = (PinkUnicell)unicell;
                if (unicell.isCollisionWithUnicell)
                {
                    if (pinkUnicell.collidingUnicellClass != null && pinkUnicell != null && pinkUnicell.collidingUnicellClass.Age > 1 && pinkUnicell.Age > 1)
                    {
                        pinkUnicell.collidingUnicellClass.CurrentHealth -= pinkUnicell.Damage;
                        if (pinkUnicell.collidingUnicellClass.CurrentHealth <= 0)
                        {
                            pinkUnicell.XP += 50;
                        }
                        else
                        {
                            if (UIManager.Instance.StatPanelTargetUnicell == pinkUnicell.collidingUnicellClass)
                            {
                                UIManager.Instance.ShowUnicellStats(pinkUnicell.collidingUnicellClass);
                            }
                        }
                    }
                }
                break;
            default:
                Unicell Unicell = unicell;
                if (unicell.isCollisionWithUnicell)
                {
                    if (Unicell.collidingUnicellClass != null && Unicell != null && Unicell.collidingUnicellClass.Age > 1 && Unicell.Age > 1)
                    {
                        Unicell.collidingUnicellClass.CurrentHealth -= Unicell.Damage;
                        if (Unicell.collidingUnicellClass.CurrentHealth <= 0)
                        {
                            Unicell.XP += 50;
                        }
                        else
                        {
                            if (UIManager.Instance.StatPanelTargetUnicell == Unicell.collidingUnicellClass)
                            {
                                UIManager.Instance.ShowUnicellStats(Unicell.collidingUnicellClass);
                            }
                        }
                    }
                }
                break;
        }

        if (!unicell.isCollisionWithUnicell)
        {
            if (unicell.collidingFoodClass.isExperience != true)
            {
                unicell.Hunger += 0.5f; // This should be moved to Food or as a serialized variable in editor
                unicell.CurrentHealth = unicell.MaxHealth;
                unicell.collidingFoodClass.isDead = true;
                if (unicell.Hunger >= HungryThreshold && unicell.CurrentState == UnicellState.Hungry)
                {
                    DecideUnicellState(unicell);
                }
            }
            else
            {
                unicell.XP += unicell.collidingFoodClass.ExperienceValue; // This should be moved to Food or as a serialized variable in editor
                unicell.collidingFoodClass.isDead = true;
                if (unicell.XP >= unicell.XP_Threshold)
                {
                    LevelUp(unicell);
                }
            }
        }
    }
    void Initialise(Unicell unicell, Unicell.UnicellSpecies species)
    {
        isSpawningPersistentUnicell = false;
        unicell.Species = species;

        unicell.CurrentState = Unicell.UnicellState.Idle;
        unicell.Rigidbody = unicell.GetComponent<Rigidbody2D>();
        unicell.RandomAngularVelocity = Random.Range(-0.025f, 0.025f);
        unicell.RandomLinearVelocity = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f));

        unicell.Level = 1;
        unicell.XP = 0;
        unicell.XP_Threshold = 100;

        unicell.MaxHealth = 5;
        unicell.Damage = 1;
        unicell.PregnantScaleThreshold = new Vector2(unicell.BaseScale.x * 2, unicell.BaseScale.y * 2);
        unicell.PregnantTimerThreshold = 0.1f;

        unicell.Hunger = 1;
        unicell.Speed = 5;
        unicell.SpawnLocation = unicell.Body.position;

        unicell.BaseScale = new Vector2(1, 1);
        unicell.Body.localScale = new Vector2(unicell.BaseScale.x, unicell.BaseScale.y);
        unicell.isPregnant = false;
        unicell.ProximityRadius = 4 * unicell.BaseScale.x;

        switch (unicell)
        {
            case BlueUnicell:
                for (int i = 0; i < BlueSpawnLvStat; i++)
                {
                    unicell.XP = unicell.XP_Threshold;
                    LevelUp(unicell);
                }
                break;
            case PinkUnicell:
                for (int i = 0; i < PinkSpawnLvStat; i++)
                {
                    unicell.XP = unicell.XP_Threshold;
                    LevelUp(unicell);
                }
                break;
            case YellowUnicell:
                for (int i = 0; i < YellowSpawnLvStat; i++)
                {
                    unicell.XP = unicell.XP_Threshold;
                    LevelUp(unicell);
                }
                break;
            case GreenUnicell:
                for (int i = 0; i < GreenSpawnLvStat; i++)
                {
                    unicell.XP = unicell.XP_Threshold;
                    LevelUp(unicell);
                }
                break;
            case PurpleUnicell:
                for (int i = 0; i < PurpleSpawnLvStat; i++)
                {
                    unicell.XP = unicell.XP_Threshold;
                    LevelUp(unicell);
                }
                break;
            case RedUnicell:
                for (int i = 0; i < RedSpawnLvStat; i++)
                {
                    unicell.XP = unicell.XP_Threshold;
                    LevelUp(unicell);
                }
                break;
            case OrangeUnicell:
                for (int i = 0; i < OrangeSpawnLvStat; i++)
                {
                    unicell.XP = unicell.XP_Threshold;
                    LevelUp(unicell);
                }
                break;
        }

        if (!unicell.isWild && biolabMenuManager.isBioElderUnlocked && Random.Range(1, 101) == 1)
        {
            unicell.isElderUnicell = true;
            unicell.BaseScale = new Vector2(5, 5);
            unicell.Body.localScale = new Vector2(unicell.BaseScale.x, unicell.BaseScale.y);

            unicell.Damage *= 10;
            unicell.MaxHealth *= 10;
        }
        if (!unicell.isWild && biolabMenuManager.isBioShinyUnlocked && Random.Range(1, 101) == 1)
        {
            unicell.isShinyUnicell = true;
            switch (unicell)
            {
                case BlueUnicell:
                    unicell.Face.sprite = BlueShiny;
                    break;
                case PinkUnicell:
                    unicell.Face.sprite = PinkShiny;
                    break;
                case YellowUnicell:
                    unicell.Face.sprite = YellowShiny;
                    break;
                case GreenUnicell:
                    unicell.Face.sprite = GreenShiny;
                    break;
                case PurpleUnicell:
                    unicell.Face.sprite = PurpleShiny;
                    break;
                case OrangeUnicell:
                    unicell.Face.sprite = OrangeShiny;
                    break;
            }

            unicell.Damage *= 10;
            unicell.MaxHealth *= 10;
        }

        switch (unicell)
        {
            case BlueUnicell:
                BlueUnicell blueUnicell = (BlueUnicell)unicell;
                blueUnicell.InflationCooldownThreshold = 3;
                blueUnicell.InflationScale = new Vector2(unicell.BaseScale.x * 2f, unicell.BaseScale.y * 2f);
                break;
            case PinkUnicell:
                PinkUnicell pinkUnicell = unicell.GetComponent<PinkUnicell>();
                // Set Species-Exclusive Stats Here
                break;
            case YellowUnicell:
                YellowUnicell yellowUnicell = unicell.GetComponent<YellowUnicell>();
                // Set Species-Exclusive Stats Here
                break;
            case GreenUnicell:
                GreenUnicell greenUnicell = unicell.GetComponent<GreenUnicell>();
                // Set Species-Exclusive Stats Here
                break;
            case PurpleUnicell:
                PurpleUnicell purpleUnicell = unicell.GetComponent<PurpleUnicell>();
                // Set Species-Exclusive Stats Here
                break;
            case RedUnicell:
                RedUnicell redUnicell = unicell.GetComponent<RedUnicell>();
                // Set Species-Exclusive Stats Here
                break;
            case OrangeUnicell:
                OrangeUnicell orangeUnicell = unicell.GetComponent<OrangeUnicell>();
                // Set Species-Exclusive Stats Here
                break;
            default:
                Debug.LogError("EntityManager Initialise(none-persistent unicell) - Unknown unicell species");
                break;
        }

        //MutateUnicellStats(unicell);
        unicell.CurrentHealth = unicell.MaxHealth;
        unicell.isPersistent = false;
    }
    void MutateUnicellStats(Unicell unicell) // Generated Mutation Value typically ranges between -2 & 2
    {
        // Try to multiply value to the stat divided by 20

        unicell.DamageMutation = (GenerateMutationValue() * 0.05f) + unicell.Damage;
        unicell.Damage = unicell.DamageMutation;
        unicell.MaxHealthMutation = (GenerateMutationValue() * 0.25f) + unicell.MaxHealth;
        unicell.MaxHealth = unicell.MaxHealthMutation;
    }
    void InitialiseFood(Food food)
    {
        food.RandomAngularVelocity = Random.Range(-0.05f, 0.05f);
        food.RandomLinearVelocity = new Vector2(Random.Range(-0.05f, 0.05f), Random.Range(-0.05f, 0.05f));
        food.Rigidbody = food.GetComponent<Rigidbody2D>();
    }
    void InitialiseExperienceSquare(Food food, float experienceSquareXPValue)
    {
        food.RandomAngularVelocity = Random.Range(-0.05f, 0.05f);
        food.RandomLinearVelocity = new Vector2(Random.Range(-0.05f, 0.05f), Random.Range(-0.05f, 0.05f));
        food.Rigidbody = food.GetComponent<Rigidbody2D>();
        food.ExperienceValue = experienceSquareXPValue;
    }
    Unicell Make(UnicellSpecies species, Vector2 position, bool wild)
    {
        Unicell unicell = Instantiate(unicellPrefabs[(int)species], position, Quaternion.identity).GetComponent<Unicell>();
        unicell.Body.SetParent(wild ? wildHome : homes[(int)species]);
        unicell.isWild = wild;
        if (wild) unicell.Face.color = WildColour;
        Initialise(unicell, species);
        RegisterUnicell(unicell);
        return unicell;
    }
    public void SpawnUnicells(UnicellSpecies species, int Amount)
    {
        for (int x = 0; x < Amount; x++)
        {
            Make(species, new Vector2((Random.value * Amount * 10) - (Amount / 2f), (Random.value * Amount * 10) - (Amount / 2f)), false);
        }
    }

    /// Opens on a dish with life in it: the player's colony as they left it, and wild cells for as long as it's small.
    /// Most start inside the part of the dish that can be seen, about as close together as in a busy colony.
    public void Fill(Rect view, int settled)
    {
        wildCount = settled;
        int own = economyManager.TotaltargetUnicellPopulation(), wild = Mathf.Max(0, wildCount - own);
        float share = Mathf.Min(1, 300f / Mathf.Max(1, own)); // The rest are born in the first few seconds, as they always were
        var species = new List<(UnicellSpecies, bool)>();
        int spread = 0;
        for (int s = 0; s < SpeciesCount; s++)
        {
            int count = Mathf.CeilToInt(AliveUnicells(s) * share);
            for (int i = 0; i < count; i++) species.Add(((UnicellSpecies)s, false));
            if (s <= (int)UnicellSpecies.Yellow) spread += AliveUnicells(s);
        }
        for (int i = 0; i < wild; i++) species.Add((wildSpecies[i % wildSpecies.Length], true));

        targetEnvironmentSizeController.Suit(spread + wild);
        Vector2 dish = new Vector2(16 * targetEnvironmentSizeController.transform.localScale.x, 9 * targetEnvironmentSizeController.transform.localScale.y);
        float inView = Mathf.Min(0.9f, view.width * view.height / 40f / species.Count);
        for (int i = 0; i < species.Count; i++)
        {
            Vector2 position = Random.value < inView || !species[i].Item2 && i < 40 // A small colony is where it can be seen
                ? new Vector2(Random.Range(view.xMin, view.xMax), Random.Range(view.yMin, view.yMax))
                : new Vector2(Random.Range(-0.5f, 0.5f) * dish.x, Random.Range(-0.5f, 0.5f) * dish.y);
            Unicell unicell = Make(species[i].Item1, position, species[i].Item2);
            unicell.Hunger = Random.Range(0.6f, 1f);
            unicell.Age = 2;
            unicell.Rigidbody.rotation = Random.Range(0f, 360f);
            unicell.Rigidbody.linearVelocity = Random.insideUnitCircle * 5;
        }
        SlowLogicUpdateTimer = SlowLogicUpdateTimerThreshold; // They look around at once
    }

    /// How many of a species to keep alive.
    int AliveUnicells(int species)
    {
        int bought = economyManager.TargetUnicellPopulation(species), all = economyManager.TotaltargetUnicellPopulation();
        return all <= MostAlive || bought == 0 ? bought : Mathf.Max(1, (int)((long)bought * MostAlive / all));
    }
    /// How many of the player's cells this one stands for: 1, unless there are more than the web version keeps alive.
    public float StandsFor(Unicell unicell)
    {
        int species = (int)unicell.Species, bought = economyManager.TargetUnicellPopulation(species);
        return economyManager.TotaltargetUnicellPopulation() <= MostAlive || bought == 0 ? 1 : (float)bought / AliveUnicells(species);
    }
    void CheckUnicellsForHunger()
    {
        foreach (Unicell unicell in unicellList)
        {
            if (unicell.CurrentState != UnicellState.Fighting && !unicell.isHungry)
            {
                if (isHungry(unicell))
                {
                    ChangeState(unicell, UnicellState.Hungry);
                    unicell.isHungry = true;
                }
            }
        }
    }
    public void CheckUnicellsForPersistence(Unicell unicell)
    {
        if (unicell.isPersistent && !unicell.isLabelled)
        {
            /*UnicellLabelManager.Instance.InitialiseUnicellLabel(unicell);
            unicell.isLabelled = true;*/

            //Debug.Log("I am persistent, my name is " + unicell.UnicellName);
            //unicell.isLabelled = true;
        }
    }
    void DecideUnicellState(Unicell unicell)
    {
        // Fight, Idle, Flee, Hungry, Reproduce

        if (unicell.NearestUnicell != null)
        {
            if (/*unicell.CurrentHealth < unicell.MaxHealth / 5f*/ false)
            {
                ChangeState(unicell, UnicellState.Fleeing); // Shows a fear of death from Unicells, even if inevitable it would still make them feel more sentient and convincing
            }
            else
            {
                ChangeState(unicell, UnicellState.Fighting); 
            }
        }
        else
        {
            if (unicell.CurrentHealth < unicell.MaxHealth)
            {
                ChangeState(unicell, UnicellState.Idle); // Idle regenerates health
            }
            else
            {
                ChangeState(unicell, UnicellState.Hungry); // Default behaviour
            }
        }
    }
    public void UpgradeUnicellStats(string UnicellType, string UpgradeType)
    {
        for (int i = 0; i < unicellList.Count; i++)
        {
            Unicell unicell = unicellList[i];

            switch (unicell)
            {
                case BlueUnicell:
                    if (UnicellType == "Blue")
                    {
                        switch (UpgradeType)
                        {
                            case "Damage":
                                unicell.Damage *= 1.2f;
                                break;
                            case "MaxHP":
                                unicell.MaxHealth *= 1.2f;
                                break;
                        }
                    }
                    break;
                case PinkUnicell:
                    if (UnicellType == "Pink")
                    {
                        switch (UpgradeType)
                        {
                            case "Damage":
                                unicell.Damage *= 1.2f;
                                break;
                            case "MaxHP":
                                unicell.MaxHealth *= 1.2f;
                                break;
                        }
                    }
                    break;
                case YellowUnicell:
                    if (UnicellType == "Yellow")
                    {
                        switch (UpgradeType)
                        {
                            case "Damage":
                                unicell.Damage *= 1.2f;
                                break;
                            case "MaxHP":
                                unicell.MaxHealth *= 1.2f;
                                break;
                        }
                    }
                    break;
                case GreenUnicell:
                    if (UnicellType == "Green")
                    {
                        switch (UpgradeType)
                        {
                            case "Damage":
                                unicell.Damage *= 1.2f;
                                break;
                            case "MaxHP":
                                unicell.MaxHealth *= 1.2f;
                                break;
                        }
                    }
                    break;
                case PurpleUnicell:
                    if (UnicellType == "Purple")
                    {
                        switch (UpgradeType)
                        {
                            case "Damage":
                                unicell.Damage *= 1.2f;
                                break;
                            case "MaxHP":
                                unicell.MaxHealth *= 1.2f;
                                break;
                        }
                    }
                    break;
                case RedUnicell:
                    if (UnicellType == "Red")
                    {
                        switch (UpgradeType)
                        {
                            case "Damage":
                                unicell.Damage *= 1.2f;
                                break;
                            case "MaxHP":
                                unicell.MaxHealth *= 1.2f;
                                break;
                        }
                    }
                    break;
                case OrangeUnicell:
                    if (UnicellType == "Orange")
                    {
                        switch (UpgradeType)
                        {
                            case "Damage":
                                unicell.Damage *= 1.2f;
                                break;
                            case "MaxHP":
                                unicell.MaxHealth *= 1.2f;
                                break;
                        }
                    }
                    break;
                default:
                    Debug.LogError("EntityManager UpdateUnicellStats() Unknown Unicell for stat update");
                    break;
            }

            unicell.labelUpdateRequested = true;
        }

        switch (UnicellType)
        {
            case "Blue":
                switch (UpgradeType)
                {
                    case "Damage":
                        BlueDamageStatMultiplier *= 1.2f;
                        break;
                    case "MaxHP":
                        BlueMaxHPStatMultiplier *= 1.2f;
                        break;
                    case "SpawnLv":
                        BlueSpawnLvStat ++;
                        break;
                }
                break;
            case "Pink":
                switch (UpgradeType)
                {
                    case "Damage":
                        PinkDamageStatMultiplier *= 1.2f;
                        break;
                    case "MaxHP":
                        PinkMaxHPStatMultiplier *= 1.2f;
                        break;
                    case "SpawnLv":
                        PinkSpawnLvStat++;
                        break;
                }
                break;
            case "Yellow":
                switch (UpgradeType)
                {
                    case "Damage":
                        YellowDamageStatMultiplier *= 1.2f;
                        break;
                    case "MaxHP":
                        YellowMaxHPStatMultiplier *= 1.2f;
                        break;
                    case "SpawnLv":
                        YellowSpawnLvStat ++;
                        break;
                }
                break;
            case "Green":
                switch (UpgradeType)
                {
                    case "Damage":
                        GreenDamageStatMultiplier *= 1.2f;
                        break;
                    case "MaxHP":
                        GreenMaxHPStatMultiplier *= 1.2f;
                        break;
                    case "SpawnLv":
                        GreenSpawnLvStat++;
                        break;
                }
                break;
            case "Purple":
                switch (UpgradeType)
                {
                    case "Damage":
                        PurpleDamageStatMultiplier *= 1.2f;
                        break;
                    case "MaxHP":
                        PurpleMaxHPStatMultiplier *= 1.2f;
                        break;
                    case "SpawnLv":
                        PurpleSpawnLvStat++;
                        break;
                }
                break;
            case "Red":
                switch (UpgradeType)
                {
                    case "Damage":
                        RedDamageStatMultiplier *= 1.2f;
                        break;
                    case "MaxHP":
                        RedMaxHPStatMultiplier *= 1.2f;
                        break;
                    case "SpawnLv":
                        RedSpawnLvStat++;
                        break;
                }
                break;
            case "Orange":
                switch (UpgradeType)
                {
                    case "Damage":
                        OrangeDamageStatMultiplier *= 1.2f;
                        break;
                    case "MaxHP":
                        OrangeMaxHPStatMultiplier *= 1.2f;
                        break;
                    case "SpawnLv":
                        OrangeSpawnLvStat++;
                        break;
                }
                break;
        }
    }
    public void UnrenderUnicells()
    {

    }
    public void RenderUnicells()
    {

    }
    #endregion

    // Returning Functions
    #region ReturningFunctions
    /// The nearest cell and, if asked for, the nearest food, from one search.
    void FindNearest(Unicell unicell, bool lookForFood, out Food nearestFood, out Unicell nearestUnicell)
    {
        Vector2 position = unicell.Body.position;
        int count = Physics2D.OverlapCircle(position, unicell.ProximityRadius, anything, nearby);
        nearestFood = null;
        nearestUnicell = null;
        float minFood = float.MaxValue, minUnicell = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            Collider2D hit = nearby[i];
            if (hit.TryGetComponent(out Unicell hitUnicell))
            {
                // Checks if they are a parent or if you are a parent of the unicell. Prevents mitosis ending badly
                if (hitUnicell == unicell || hitUnicell.ParentUnicell == unicell || unicell.ParentUnicell == hitUnicell) continue;

                float distance = ((Vector2)hitUnicell.Body.position - position).sqrMagnitude;
                if (distance < minUnicell)
                {
                    minUnicell = distance;
                    nearestUnicell = hitUnicell;
                }
            }
            else if (lookForFood && hit.TryGetComponent(out Food food))
            {
                float distance = ((Vector2)hit.transform.position - position).sqrMagnitude;
                if (distance < minFood)
                {
                    minFood = distance;
                    nearestFood = food;
                }
            }
        }
    }
    bool isHungry(Unicell unicell)
    {
        if (unicell.Hunger <= HungryThreshold)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    float GenerateMutationValue()
    {
        // Marsaglia polar method to generate a standard normal (Gaussian) distribution
        float u, v, s;
        do
        {
            u = 2.0f * Random.Range(0.0f, 1.0f) - 1.0f;
            v = 2.0f * Random.Range(0.0f, 1.0f) - 1.0f;
            s = u * u + v * v;
        }
        while (s >= 1.0f || s == 0.0f);

        float mul = Mathf.Sqrt(-2.0f * Mathf.Log(s) / s);
        float randStdNormal = u * mul;

        float randNormal = 0 + 1 * randStdNormal; // Mean + Standard Deviation + randStdNormal
        return randNormal;
    }
    public float CurrentUpgradeValue(string UpgradeType, string UnicellSelected)
    {
        switch (UpgradeType)
        {
            case "Damage":
                switch (UnicellSelected)
                {
                    case "Blue":
                        return BlueDamageStatMultiplier;
                    case "Pink":
                        return PinkDamageStatMultiplier;
                    case "Yellow":
                        return YellowDamageStatMultiplier;
                    case "Green":
                        return GreenDamageStatMultiplier;
                    case "Purple":
                        return PurpleDamageStatMultiplier;
                    case "Red":
                        return RedDamageStatMultiplier;
                    case "Orange":
                        return OrangeDamageStatMultiplier;
                    default:
                        Debug.LogError("EntityManager CurrentUpgradeValue() - Unknown UnicellSelected for return");
                        return 0;
                }
            case "MaxHealth":
                switch (UnicellSelected)
                {
                    case "Blue":
                        return BlueMaxHPStatMultiplier;
                    case "Pink":
                        return PinkMaxHPStatMultiplier;
                    case "Yellow":
                        return YellowMaxHPStatMultiplier;
                    case "Green":
                        return GreenMaxHPStatMultiplier;
                    case "Purple":
                        return PurpleMaxHPStatMultiplier;
                    case "Red":
                        return RedMaxHPStatMultiplier;
                    case "Orange":
                        return OrangeMaxHPStatMultiplier;
                    default:
                        Debug.LogError("EntityManager CurrentUpgradeValue() - Unknown UnicellSelected for return");
                        return 0;
                }
            case "SpawnLv":
                switch (UnicellSelected)
                {
                    case "Blue":
                        return BlueSpawnLvStat;
                    case "Pink":
                        return PinkSpawnLvStat;
                    case "Yellow":
                        return YellowSpawnLvStat;
                    case "Green":
                        return GreenSpawnLvStat;
                    case "Purple":
                        return PurpleSpawnLvStat;
                    case "Red":
                        return RedSpawnLvStat;
                    case "Orange":
                        return OrangeSpawnLvStat;
                    default:
                        Debug.LogError("EntityManager CurrentUpgradeValue() - Unknown UnicellSelected for return");
                        return 0;
                }
            case "Elder":
                switch (UnicellSelected)
                {
                    case "Blue":
                        return BlueElderStatMultiplier;
                    case "Pink":
                        return PinkElderStatMultiplier;
                    case "Yellow":
                        return YellowElderStatMultiplier;
                    case "Green":
                        return GreenElderStatMultiplier;
                    case "Purple":
                        return PurpleElderStatMultiplier;
                    case "Red":
                        return RedElderStatMultiplier;
                    case "Orange":
                        return OrangeElderStatMultiplier;
                    default:
                        Debug.LogError("EntityManager CurrentUpgradeValue() - Unknown UnicellSelected for return");
                        return 0;
                }
            case "Shiny":
                switch (UnicellSelected)
                {
                    case "Blue":
                        return BlueShinyStatMultiplier;
                    case "Pink":
                        return PinkShinyStatMultiplier;
                    case "Yellow":
                        return YellowShinyStatMultiplier;
                    case "Green":
                        return GreenShinyStatMultiplier;
                    case "Purple":
                        return PurpleShinyStatMultiplier;
                    case "Red":
                        return RedShinyStatMultiplier;
                    case "Orange":
                        return OrangeShinyStatMultiplier;
                    default:
                        Debug.LogError("EntityManager CurrentUpgradeValue() - Unknown UnicellSelected for return");
                        return 0;
                }
            case "King":
                switch (UnicellSelected)
                {
                    case "Blue":
                        return BlueKingStatMultiplier;
                    case "Pink":
                        return PinkKingStatMultiplier;
                    case "Yellow":
                        return YellowKingStatMultiplier;
                    case "Green":
                        return GreenKingStatMultiplier;
                    case "Purple":
                        return PurpleKingStatMultiplier;
                    case "Red":
                        return RedKingStatMultiplier;
                    case "Orange":
                        return OrangeKingStatMultiplier;
                    default:
                        Debug.LogError("EntityManager CurrentUpgradeValue() - Unknown UnicellSelected for return");
                        return 0;
                }
            default:
                Debug.LogError("EntityManager CurrentUpgradeValue() - Unknown UpgradeType for return");
                return 0;
        }
    }
    #endregion

    // Registration Functions
    #region RegistrationFunctions
    void RegisterUnicell(Unicell unicell)
    {
        //unicellsToAdd.Add(unicell);
        //UnicellLabelManager unicellLabelManager = GetComponent<UnicellLabelManager>();
        //UnicellLabelManager.InitialiseUnicellLabel(unicell);

        unicellList.Add(unicell);
    }
    void UnregisterUnicell(Unicell unicell)
    {
        unicellsToRemove.Add(unicell);
    }
    void RegisterFood(Food food)
    {
        foodList.Add(food);
    }
    void UnregisterFood(Food food)
    {
        foodList.Remove(food);
    }
    #endregion
}