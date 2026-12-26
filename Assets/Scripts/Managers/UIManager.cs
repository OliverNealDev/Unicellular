using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public GameObject statPanel;
    public TextMeshProUGUI speciesText;
    public TextMeshProUGUI damageText;
    public TextMeshProUGUI healthText;
    public Slider healthSlider;
    public TextMeshProUGUI speedText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI stateText;
    public TextMeshProUGUI coinText;
    public Button HidePanelButton;

    public GameObject UnicellCardImage;

    [SerializeField] private GameObject CoinObject;
    [SerializeField] private Image CoinSprite;
    [SerializeField] private Sprite Coin;
    [SerializeField] private Sprite SpecialCoin;

    public Unicell StatPanelTargetUnicell;

    [SerializeField] private TMP_InputField UnicellNameInput;
    [SerializeField] private TextMeshProUGUI PlaceHolderText;

    //private UnicellLabelManager unicellLabelManager;

    private float UIManagerTimer;
    private float UIManagerTimerThreshold;

    public bool isStatsLocked;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        CoinSprite = CoinObject.GetComponent<Image>();
        statPanel.SetActive(false);

        UIManagerTimerThreshold = 0.05f;
    }

    private void Update()
    {
        UIManagerTimer += Time.deltaTime;
        if (UIManagerTimer > UIManagerTimerThreshold)
        {
            UIManagerTimer -= UIManagerTimerThreshold;
            LogicUpdate();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (statPanel.gameObject.activeSelf)
            {
                UnlockAndHideUnicellStats();
            }
        }

        /*if ((Input.GetKeyDown(KeyCode.Delete) || Input.GetKeyDown(KeyCode.Backspace)) && StatPanelTargetUnicell != null)
        {
            StatPanelTargetUnicell.IsDead = true;
            economyManager.HarvestUnicell(StatPanelTargetUnicell);
        }*/
    }

    void LogicUpdate()
    {
        if (StatPanelTargetUnicell != null)
        {
            UpdatePanelStats(StatPanelTargetUnicell);
        }
        else
        {
            UnlockAndHideUnicellStats();
        }
    }

    public void ShowUnicellStats(Unicell unicell)
    {
        if (!isStatsLocked)
        {
            ShowPanel(unicell);
        }
    }

    void ShowPanel(Unicell unicell)
    {
        StatPanelTargetUnicell = unicell;

        PlaceHolderText.text = (unicell.isWild ? "Wild " : "") + unicell.Species + " Unicell";
        UnicellCardImage.GetComponent<Image>().sprite = unicell.Face.sprite;
        UpdatePanelStats(unicell);

        statPanel.SetActive(true); // Show the panel
    }

    void UpdatePanelStats(Unicell unicell)
    {
        damageText.text = OneDecimal(unicell.Damage);
        healthText.text = OneDecimal(unicell.CurrentHealth) + "/" + OneDecimal(unicell.MaxHealth);
        healthSlider.value = unicell.CurrentHealth / unicell.MaxHealth;
        levelText.text = unicell.Level.ToString();
        CoinSprite.sprite = unicell.isShinyUnicell || unicell.isElderUnicell || unicell.isKingUnicell ? SpecialCoin : Coin;
        int value = unicell.isWild ? 0 : Mathf.RoundToInt(unicell.Damage + unicell.MaxHealth);
        coinText.text = (unicell.Species == Unicell.UnicellSpecies.Orange ? value * 10 : value).ToString();
        stateText.text = unicell.CurrentState.ToString();
    }

    static string OneDecimal(float number)
    {
        return (Mathf.RoundToInt(number * 10f) / 10f).ToString();
    }

    public void LockUnicellStats(Unicell unicell)
    {
        ShowPanel(unicell);

        isStatsLocked = true;
    }

    public void OnHidePanelButtonClick()
    {
        statPanel.SetActive(false); // Hide the panel
        StatPanelTargetUnicell = null;

        isStatsLocked = false;
    }

    public void HideUnicellStats()
    {
        if (!isStatsLocked)
        {
            statPanel.SetActive(false); // Hide the panel
            StatPanelTargetUnicell = null;
        }
    }

    public void UnlockAndHideUnicellStats()
    {
        statPanel.SetActive(false); // Hide the panel
        StatPanelTargetUnicell = null;

        isStatsLocked = false;
    }

    public void OnPersistUnicellButtonClicked()
    {
        if (!StatPanelTargetUnicell.isPersistent)
        {
            StatPanelTargetUnicell.isPersistent = true;
        }
    }

    public void OnInputFieldChanged()
    {
        if (StatPanelTargetUnicell == null) return;
        PlaceHolderText.text = UnicellNameInput.text;
        StatPanelTargetUnicell.UnicellName = UnicellNameInput.text;
    }
}
