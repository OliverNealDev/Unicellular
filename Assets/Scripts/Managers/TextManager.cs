using TMPro;
using UnityEngine;

public class TextManager : MonoBehaviour
{
    public static TextManager Instance;

    [SerializeField] private TextMeshProUGUI FPSText;

    [SerializeField] private TextMeshProUGUI UnicellPopulation;
    [SerializeField] private GameObject BlueUnicellsObject;
    [SerializeField] private GameObject PinkUnicellsObject;
    [SerializeField] private GameObject YellowUnicellsObject;
    [SerializeField] private GameObject GreenUnicellsObject;
    [SerializeField] private GameObject PurpleUnicellsObject;
    [SerializeField] private GameObject RedUnicellsObject;
    [SerializeField] private GameObject OrangeUnicellsObject;

    [SerializeField] private TextMeshProUGUI DNAText;
    [SerializeField] private TextMeshProUGUI SpecialDNAText;

    [SerializeField] private float TextTickRate;
    private float TextLogicTimerThreshold;
    private float TextLogicTimer;

    private long shownPopulation = -1, shownCoins = -1, shownSpecialCoins = -1;

    [SerializeField] private EconomyManager economyManager;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        TextLogicTimerThreshold = 1 / TextTickRate;
    }

    void Update()
    {
        TextLogicTimer += Time.deltaTime;
        if (TextLogicTimer > TextLogicTimerThreshold)
        {
            TextLogicUpdate();
            TextLogicTimer -= TextLogicTimerThreshold;
        }
    }

    void TextLogicUpdate()
    {
        //long UnicellPopulationLong = BlueUnicellsObject.transform.childCount + PinkUnicellsObject.transform.childCount + YellowUnicellsObject.transform.childCount + GreenUnicellsObject.transform.childCount + PurpleUnicellsObject.transform.childCount + RedUnicellsObject.transform.childCount + OrangeUnicellsObject.transform.childCount;
        
        Show(UnicellPopulation, economyManager.TotaltargetUnicellPopulation(), ref shownPopulation);
        //PinkUnicellsPopulation.text = PinkUnicellsObject.transform.childCount.ToString();
        Show(DNAText, economyManager.UniCoins, ref shownCoins);
        Show(SpecialDNAText, economyManager.SpecialUniCoins, ref shownSpecialCoins);
    }

    void Show(TextMeshProUGUI text, long number, ref long shown)
    {
        if (number == shown) return;
        shown = number;
        text.text = economyManager.AbbreviateNumber(number);
    }

    public void UpdateSoulText(float BlueSouls, float PinkSouls)
    {
        //BlueSoulsText.text = AbbreviateNumber(Mathf.RoundToInt(BlueSouls)).ToString();
        //PinkSoulsText.text = AbbreviateNumber(Mathf.RoundToInt(PinkSouls)).ToString();
    }
    /*public string AbbreviateNumber(long number)
    {
        if (number >= 1_000_000_000_000_000_000) // Quintillions
        {
            return (number / 1_000_000_000_000_000_000.0).ToString("0.#") + "Qi";
        }
        else if (number >= 1_000_000_000_000_000) // Quadrillions
        {
            return (number / 1_000_000_000_000_000.0).ToString("0.#") + "Q";
        }
        else if (number >= 1_000_000_000_000) // Trillions
        {
            return (number / 1_000_000_000_000.0).ToString("0.#") + "T";
        }
        else if (number >= 1_000_000_000) // Billions
        {
            return (number / 1_000_000_000.0).ToString("0.#") + "B";
        }
        else if (number >= 1_000_000) // Millions
        {
            return (number / 1_000_000.0).ToString("0.#") + "M";
        }
        else if (number >= 1_000) // Thousands
        {
            return (number / 1_000.0).ToString("0.#") + "k";
        }
        else
        {
            return number.ToString(); // Below 1000
        }
    }*/
}
