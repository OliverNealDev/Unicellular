using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// Lays the game's own panels out for the screen they're on. A phone gets tabs under the thumb and one sheet at a time;
/// a computer gets the layout the game was made with. Sizes are CSS pixels on a phone, and those times a round number on
/// anything bigger, so that the 16 pixel icons stay sharp.
public class Layout : MonoBehaviour
{
    public static Layout Instance;

    /// The part of the screen no panel covers, in screen pixels.
    public Rect Clear { get; private set; }

    RectTransform root, hud, owned, purchase, upgrade, biolab, stats, info, hint, centre, again;
    RectTransform[] tabs, sheets; TextMeshProUGUI[] tabNames;
    CanvasScaler scaler; CanvasGroup ownedLook; TMP_FontAsset pixelFont, plainFont; Sprite panelSprite, buttonSprite, crossSprite;
    readonly List<Image> panels = new List<Image>();
    readonly Dictionary<string, RectTransform> parts = new Dictionary<string, RectTransform>();
    Button buyAll; TextMeshProUGUI buyAllName, hintName, againName, centreName; RectTransform purchaseClose, upgradeClose, biolabClose, infoClose;
    PurchasePanelManager shop; EconomyManager economy;
    int width, height, shown = -1, digits; bool touch, wide; Vector4 inset; float againAt = -10;

    static readonly string[] Colours = { "Blue", "Pink", "Yellow", "Green", "Purple", "Orange", "Red" };
    static readonly string[] Upgrades = { "DMG", "MaxHP", "SpawnLv", "Elder", "Shiny", "King" };

    // ---------- gathering the pieces ----------
    void Awake()
    {
        Instance = this;
        root = (RectTransform)transform;
        scaler = GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
        shop = GetComponent<PurchasePanelManager>();
        economy = FindAnyObjectByType<EconomyManager>();

        purchase = Find("PurchasePanel"); upgrade = Find("UpgradeMenu"); biolab = Find("BioLabMenu"); stats = Find("StatsPanel"); info = Find("Info");
        sheets = new[] { purchase, upgrade, biolab };
        pixelFont = Find("UpgradeMenu/UpgradeNamePanel/UpgradeName").GetComponent<TMP_Text>().font;
        plainFont = Find("PurchasePanel/Tip").GetComponent<TMP_Text>().font;
        panelSprite = Find("PurchasePanel/Panel").GetComponent<Image>().sprite;
        buttonSprite = Find("UpgradeMenu/InfoPanel/PurchaseUpgradeButton").GetComponent<Image>().sprite;
        crossSprite = Find("StatsPanel/Card/HidePanelButton").GetComponent<Image>().sprite;

        // What's owned
        hud = New("Hud", root); hud.SetAsFirstSibling();
        owned = New("Owned", hud); ownedLook = owned.gameObject.AddComponent<CanvasGroup>();
        string top = "TopBarUI/";
        foreach (var n in new[] { "pop", "coin", "special" }) Plate(n, owned);
        for (int i = 0; i < 4; i++) Plate("tab" + i + "Name", hud);
        Take("popBack", top + "Unicells/PopIconBackground", owned); Take("pop", top + "Unicells/PopIcon", owned); Take("popText", top + "Unicells/UnicellPopulationText", owned);
        Take("coinBack", top + "Coins/CoinsDNABackground", owned); Take("coin", top + "Coins/CoinsDNA", owned); Take("coinText", top + "Coins/DNACoinsText", owned);
        Take("specialBack", top + "SpecialCoins/CoinsDNABackground", owned); Take("special", top + "SpecialCoins/CoinsDNA", owned); Take("specialText", top + "SpecialCoins/DNASpecialCoinsText", owned);
        foreach (var g in hud.GetComponentsInChildren<Graphic>(true)) g.raycastTarget = false;

        // The tabs, with names
        tabs = new[] { Take("tab0", top + "PurchasePanelButton", hud), Take("tab1", top + "UpgradePanelButton", hud), Take("tab2", top + "BioLabButton", hud), Take("tab3", top + "InfoButton", hud) };
        string[] names = { "Unicells", "Upgrades", "Biolab", "Info" };
        tabNames = new TextMeshProUGUI[4];
        for (int i = 0; i < 4; i++) tabNames[i] = Words(names[i], hud, pixelFont, 12, TextAlignmentOptions.Center);
        for (int i = 0; i < 3; i++) tabs[i].GetComponent<Button>().onClick.AddListener(() => info.gameObject.SetActive(false));
        tabs[3].GetComponent<Button>().onClick.AddListener(() => { if (wide) return; foreach (var s in sheets) s.gameObject.SetActive(false); CameraManager.Instance.StopFollowing(); });
        Find("TopBarUI").gameObject.SetActive(false);
        Find("DataText").gameObject.SetActive(false);

        // Unicells
        var cards = Take("cards", "PurchasePanel/Panel", purchase);
        foreach (var c in Colours) parts["buy" + c] = Child(cards, "Purchase" + c);
        foreach (var c in Colours) { parts["buy" + c].gameObject.AddComponent<Hold>(); parts["price" + c] = Child(parts["buy" + c], c + "UnicellCost"); }
        var all = Box("BuyAll", purchase); parts["all"] = all;
        buyAll = Press(all, shop.OnPurchaseAllButtonClicked); all.gameObject.AddComponent<Hold>();
        buyAllName = Take("allText", "PurchasePanel/Tip", all).GetComponent<TextMeshProUGUI>();
        purchaseClose = Cross(purchase);

        // Upgrades
        Take("upName", "UpgradeMenu/UpgradeNamePanel", upgrade); Take("upWallet", "UpgradeMenu/SoulWalletPanel", upgrade); Take("upInfo", "UpgradeMenu/InfoPanel", upgrade);
        Take("upIcons", "UpgradeMenu/Panel", upgrade); Take("upFaces", "UpgradeMenu/SecondPanel/Panel", upgrade);
        foreach (var c in Colours) Take("face" + c, "UpgradeMenu/SecondPanel/Select" + c + "UnicellsButton", upgrade);
        foreach (var u in Upgrades) Take("up" + u, "UpgradeMenu/Upgrade" + u + "Button", upgrade);
        parts["upBuy"] = Child(parts["upInfo"], "PurchaseUpgradeButton"); parts["upBuy"].gameObject.AddComponent<Hold>();
        upgradeClose = Cross(upgrade);

        // Biolab
        Take("bioName", "BioLabMenu/UpgradeName/UpgradeNamePanel", biolab); Take("bioInfo", "BioLabMenu/InfoPanel", biolab); Take("bioIcons", "BioLabMenu/Panel", biolab);
        foreach (var c in Colours) Take("souls" + c, "BioLabMenu/" + c + "SoulsPanel", biolab);
        Take("soulsRainbow", "BioLabMenu/RainbowSoulsPanel", biolab);
        foreach (var u in Upgrades) Take("bio" + u, "BioLabMenu/Upgrade" + u + "Button", biolab);
        parts["bioBuy"] = Child(parts["bioInfo"], "PurchaseUpgradeButton");
        biolabClose = Cross(biolab);

        // One cell
        string card = "StatsPanel/Card/";
        Take("cellPanel", card + "Panel", stats); Take("cellFace", card + "Image", stats); Take("cellName", card + "UnicellTitleTextInput/Text Area/Placeholder", stats);
        parts["cellName"].GetComponent<TMP_Text>().font = pixelFont; parts["cellName"].GetComponent<TMP_Text>().color = Color.white;
        Take("levelIcon", card + "Stats/Level/LvIcon", stats); Take("level", card + "Stats/Level/UnicellLevelText", stats);
        Take("healthIcon", card + "Stats/Health/HPIcon", stats); Take("healthBar", card + "Stats/Health/HPSlider", stats); Take("health", card + "Stats/Health/UnicellHealthText", stats);
        Take("damageIcon", card + "Stats/Damage/DmgIcon", stats); Take("damage", card + "Stats/Damage/UnicellDamageText ", stats);
        Take("valueIcon", card + "Stats/CoinValueOJ/CoinIcon", stats); Take("value", card + "Stats/CoinValueOJ/CoinValue", stats);
        Take("state", card + "Stats/UnicellStateText", stats);
        var x = Take("cellClose", card + "HidePanelButton", stats).GetComponent<Button>();
        x.onClick = new Button.ButtonClickedEvent(); x.onClick.AddListener(() => CameraManager.Instance.StopFollowing());
        Find("StatsPanel/Card").gameObject.SetActive(false);
        var bar = parts["healthBar"].GetComponent<Slider>(); bar.transition = Selectable.Transition.None; bar.interactable = false;

        // How it works, and starting over
        Take("infoPanel", "Info/Panel", info); Take("infoTitle", "Info/Unicellular Information", info);
        for (int i = 1; i <= 4; i++) InfoRow(i);
        infoClose = Take("infoClose", "Info/HidePanelButton", info);
        again = Box("StartOver", info); Press(again, StartOver);
        againName = Words("Start over", again, pixelFont, 14, TextAlignmentOptions.Center);

        // The first thing to do, said where it's done
        hint = Box("Hint", root); hint.GetComponent<Image>().raycastTarget = false;
        hintName = Words("", hint, pixelFont, 14, TextAlignmentOptions.Center);

        // The way back, for a finger (a mouse has its middle button)
        centre = Box("Centre", root); Press(centre, () => CameraManager.Instance.Centre()); centre.SetSiblingIndex(1);
        centreName = Words("Centre", centre, pixelFont, 12, TextAlignmentOptions.Center);

        // Nothing meant for a panel falls through its gaps to the dish
        foreach (var s in sheets) { var i = s.gameObject.AddComponent<Image>(); i.color = Color.clear; }
        foreach (var t in root.GetComponentsInChildren<TMP_Text>(true)) t.raycastTarget = false;
        foreach (var b in root.GetComponentsInChildren<Button>(true))
            foreach (var g in b.GetComponentsInChildren<Graphic>(true)) if (g.gameObject != b.gameObject) g.raycastTarget = false;
        // Buying is green on a finger's screen from the start: there's no pointer to turn it green
        foreach (var n in new[] { "upBuy", "bioBuy" })
        {
            var b = parts[n].GetComponent<Button>(); var c = b.colors; c.normalColor = c.selectedColor = c.highlightedColor; c.highlightedColor = Color.Lerp(c.normalColor, c.pressedColor, .5f); b.colors = c;
        }
        // The game's darkest blue can't be made out on a dark panel at this size
        foreach (var i in root.GetComponentsInChildren<Image>(true)) if (i.color == new Color(0, 0, 1)) i.color = new Color(.2f, .35f, 1);
        foreach (var n in new[] { "cards", "upName", "upWallet", "upInfo", "upIcons", "upFaces", "bioName", "bioInfo", "bioIcons", "cellPanel" }) panels.Add(parts[n].GetComponent<Image>());
        foreach (var c in Colours) panels.Add(parts["souls" + c].GetComponent<Image>());
        panels.Add(hint.GetComponent<Image>());
        // Locked upgrades, and research already done, look a bit under half there. They used to be all but gone
        foreach (var kind in new[] { "up", "bio" }) foreach (var u in Upgrades)
        {
            var b = parts[kind + u].GetComponent<Button>(); var c = b.colors; c.disabledColor = new Color(1, 1, 1, .18f); b.colors = c;
        }
        stats.SetAsLastSibling(); info.SetAsLastSibling();
        // What changes often is kept apart from what doesn't, so a new number doesn't have every panel drawn up again
        foreach (var r in new[] { owned, purchase, upgrade, biolab, stats }) 
        {
            r.gameObject.AddComponent<Canvas>().additionalShaderChannels = GetComponent<Canvas>().additionalShaderChannels;
            r.gameObject.AddComponent<GraphicRaycaster>();
        }
    }

    RectTransform Find(string path) => (RectTransform)root.Find(path);
    RectTransform Take(string name, string path, RectTransform to)
    {
        var r = Find(path);
        r.SetParent(to, false); r.localRotation = Quaternion.identity; r.localScale = Vector3.one;
        return parts[name] = r;
    }
    /// The child whose name starts like this. Some of the originals end in a space.
    static RectTransform Child(Transform of, string start)
    {
        foreach (Transform t in of) if (t.name.StartsWith(start)) return (RectTransform)t;
        return null;
    }
    static RectTransform New(string name, Transform to)
    {
        var r = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
        r.SetParent(to, false);
        return r;
    }
    RectTransform Box(string name, Transform to)
    {
        var r = New(name, to); var i = r.gameObject.AddComponent<Image>();
        i.sprite = panelSprite; i.type = Image.Type.Sliced; i.color = new Color(.1f, .1f, .1f, .8f);
        return r;
    }
    void Plate(string of, Transform to)
    {
        var r = Box(of + "Plate", to); var i = r.GetComponent<Image>(); i.raycastTarget = false; panels.Add(i);
        parts[of + "Plate"] = r;
    }
    Button Press(RectTransform r, UnityEngine.Events.UnityAction act)
    {
        var b = r.gameObject.AddComponent<Button>(); var i = r.GetComponent<Image>();
        i.sprite = buttonSprite; i.color = Color.white;
        var c = b.colors; c.normalColor = c.selectedColor = new Color(.17f, .17f, .17f); c.highlightedColor = new Color(.24f, .24f, .24f); c.pressedColor = new Color(.4f, .4f, .4f, 1); b.colors = c;
        b.onClick.AddListener(act);
        return b;
    }
    RectTransform Cross(RectTransform on)
    {
        var r = New("Close", on); var i = r.gameObject.AddComponent<Image>(); i.sprite = crossSprite;
        r.gameObject.AddComponent<Button>().onClick.AddListener(() => on.gameObject.SetActive(false));
        return r;
    }
    TextMeshProUGUI Words(string text, Transform on, TMP_FontAsset font, float size, TextAlignmentOptions align)
    {
        var r = New("Name", on); var t = r.gameObject.AddComponent<TextMeshProUGUI>();
        t.font = font; t.text = text; t.color = Color.white; Style(r, size, align);
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero;
        return t;
    }
    /// A row of the information panel: its little scene of icons goes in a holder of its own so it can be made smaller in one go.
    void InfoRow(int n)
    {
        var row = Find("Info/Info" + n); parts["row" + n] = row;
        var icons = New("Icons", row); parts["rowIcons" + n] = icons;
        var move = new List<Transform>();
        foreach (Transform t in row) if (t != icons) { if (t.GetComponent<TMP_Text>()) parts["rowText" + n] = (RectTransform)t; else move.Add(t); }
        foreach (var t in move) t.SetParent(icons, false);
    }

    // ---------- placing them ----------
    /// Left, top, width and height within the parent, from its top left corner.
    static void Put(RectTransform r, float x, float y, float w, float h)
    {
        r.anchorMin = r.anchorMax = new Vector2(0, 1); r.pivot = new Vector2(.5f, .5f);
        r.sizeDelta = new Vector2(w, h); r.anchoredPosition = new Vector2(x + w / 2, -y - h / 2); r.localScale = Vector3.one;
    }
    void Put(string name, float x, float y, float w, float h) => Put(parts[name], x, y, w, h);
    /// Kept at the size it was drawn and scaled as one, with everything in it.
    static void PutScaled(RectTransform r, float x, float y, float w, float h, float drawn)
    {
        Put(r, x, y, w, h); r.sizeDelta = new Vector2(drawn, drawn * h / w); r.localScale = Vector3.one * w / drawn;
    }
    static void Style(RectTransform r, float size, TextAlignmentOptions align, bool wrap = false)
    {
        var t = r.GetComponent<TMP_Text>();
        t.enableAutoSizing = false; t.fontSize = size; t.alignment = align; t.margin = Vector4.zero;
        t.textWrappingMode = wrap ? TextWrappingModes.Normal : TextWrappingModes.NoWrap; t.overflowMode = TextOverflowModes.Overflow;
    }
    /// Smaller only if it has to be, so that a long number or description is never cut off.
    static void Fit(RectTransform r, float least)
    {
        var t = r.GetComponent<TMP_Text>(); t.fontSizeMax = t.fontSize; t.fontSizeMin = least; t.enableAutoSizing = true;
    }
    /// The prices and the information panel are in the plain face on a computer, as they were drawn, and in the pixel one on a phone.
    void Face(RectTransform r) => r.GetComponent<TMP_Text>().font = wide ? plainFont : pixelFont;
    void Write(string name, float x, float y, float w, float h, float size, TextAlignmentOptions align, bool wrap = false) { Style(parts[name], size, align, wrap); Put(name, x, y, w, h); }

    static bool On(RectTransform r) => r.gameObject.activeSelf;
    bool SheetOpen => On(purchase) || On(upgrade) || On(biolab);

    /// A tap on nothing: puts away what's in the way.
    public void TapOutside()
    {
        if (On(info)) info.gameObject.SetActive(false);
        else if (!wide) foreach (var s in sheets) s.gameObject.SetActive(false);
    }

    void StartOver()
    {
        float since = Time.unscaledTime - againAt;
        if (since < .6f) return;   // a double tap isn't an answer
        if (since > 4) { againAt = Time.unscaledTime; return; }   // asks first
        againAt = -10;
        economy.StartOver();
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }

    void LateUpdate()
    {
        bool asked = Time.unscaledTime - againAt < 4;
        string say = asked ? "Lose everything?" : "Start over";
        if (againName.text != say) { againName.text = say; againName.color = asked ? new Color(1, .35f, .35f) : Color.white; }

        ownedLook.alpha = Web.Waiting && !wide ? 0 : Mathf.MoveTowards(ownedLook.alpha, 1, Time.unscaledDeltaTime * 4);

        // What's on show decides where everything goes
        int now = 0, bit = 1;
        void Add(bool on) { if (on) now |= bit; bit <<= 1; }
        foreach (var s in sheets) Add(On(s));
        Add(On(stats)); Add(On(info)); Add(CameraManager.Instance && CameraManager.Instance.IsAway);
        foreach (var c in Colours) Add(On(parts["buy" + c]));
        foreach (var c in Colours) Add(On(parts["face" + c]));
        foreach (var c in Colours) Add(On(parts["souls" + c]));
        now = now * 4 + Step;
        int figures = Digits("pop") + Digits("coin") * 16 + Digits("special") * 256;   // a longer number needs a longer plate
        if (now == shown && figures == digits && Screen.width == width && Screen.height == height && touch == Web.Touch && inset == Web.Inset) return;
        shown = now; digits = figures;
        Fit();
    }

    /// Where a newcomer is: 1 nothing bought or open, 2 the shop's open but every colour is locked, 3 a colour's unlocked but there's no cell yet, 0 past all that.
    int Step => economy.TotaltargetUnicellPopulation() > 0 ? 0 : !On(purchase) ? 1 : shop.isBlueUnicellsUnlocked || shop.isPinkUnicellsUnlocked || shop.isYellowUnicellsUnlocked ? 3 : 2;

    public void Fit()
    {
        width = Screen.width; height = Screen.height; touch = Web.Touch; inset = Web.Inset;
        float cssW = width / Web.Px, cssH = height / Web.Px;
        wide = cssW > cssH && cssH >= 560;
        float k = wide ? Mathf.Clamp(Mathf.Floor(Mathf.Min(cssW / 1750, cssH / 1040) * 5 + .01f) / 5, .6f, 1.4f) : Mathf.Min(cssW, cssH) > 700 ? 1.3f : 1;
        scaler.scaleFactor = Web.Px * k;
        float W = cssW / k, H = cssH / k, u = scaler.scaleFactor;
        Vector4 i = inset / u; Vector2 tools = Web.Tools / u;
        Put(hud, 0, 0, W, H); Put(owned, 0, 0, W, H);
        tabs[3].SetParent(wide ? hud : owned, false);
        for (int n = 0; n < 4; n++)
            tabNames[n].color = n < 3 && On(sheets[n]) || n == 3 && On(info) || !SheetOpen && !On(info) ? Color.white : new Color(1, 1, 1, .5f);
        buyAllName.text = touch ? "Buy all" : "[A] Attempt Buy All";
        // Unity mixes light rather than what the eye makes of it: at .985 a bright cell behind a panel looks about 8% there
        foreach (var p in panels) { var c = p.color; c.a = wide ? .8f : .985f; p.color = c; }
        foreach (var c in Colours)
        {
            var price = parts["price" + c]; Face(price); Style(price, 24, TextAlignmentOptions.MidlineLeft); Fit(price, 16); Put(price, 54, 95, 90, 50);   // level with its coin
        }
        var clear = wide ? Wide(W, H, i, tools) : Small(W, H, i, tools, H >= W);
        Clear = new Rect(clear.x * u, height - clear.yMax * u, clear.width * u, clear.height * u);
    }

    void Tab(int n, float x, float y, float s, float text)
    {
        Put(tabs[n], x, y, s, s);
        tabNames[n].fontSize = text; Put(tabNames[n].rectTransform, x + s / 2 - 60, y + s + 1, 120, text + 6);
        float w = tabNames[n].GetPreferredValues(tabNames[n].text).x + text * .7f;
        Put("tab" + n + "NamePlate", x + (s - w) / 2, y + s + 1, w, text + 6);
    }
    void Owned(string name, float x, float y, float s, float text)
    {
        float edge = s / 12;
        Put(name + "Back", x - edge, y - edge, s + 2 * edge, s + 2 * edge); Put(name, x, y, s, s);
        Write(name + "Text", x + s + s / 5, y, 200, s, text, TextAlignmentOptions.MidlineLeft);
        var number = parts[name + "Text"].GetComponent<TMP_Text>(); float h = Mathf.Round(text * 1.5f);   // from the middle of its icon to just past the number
        Put(name + "Plate", x + s / 2, y + (s - h) / 2, s * .7f + number.GetPreferredValues(number.text).x + text * .5f, h);
    }
    int Digits(string name) => parts[name + "Text"].GetComponent<TMP_Text>().text.Length;
    void Hint(string say, float x, float y, float size, float side)
    {
        hint.gameObject.SetActive(true); hintName.text = say; hintName.fontSize = size;
        float w = hintName.GetPreferredValues(say).x + size * 1.6f, h = size * 2.2f;
        Put(hint, side < 0 ? x : side > 0 ? x - w : x - w / 2, y, w, h);
        Put(hintName.rectTransform, 0, 0, w, h);
    }
    static readonly string[] Steps = { "", "Buy a Unicell", "Unlock a colour", "Tap to buy one" };
    string Say => Step == 3 && !touch ? "Click to buy one" : Steps[Step];

    // ---------- phones and tablets held upright ----------
    Rect Small(float W, float H, Vector4 i, Vector2 tools, bool tall)
    {
        const float gap = 5;
        float w, x, foot, from, till;   // the sheet's width, left and bottom; where the clear part of the dish begins and ends
        int step = Step; bool busy = SheetOpen || On(info);
        hint.gameObject.SetActive(false);

        float top = i.y + (tall && tools.y > i.y ? tools.y : 6), row = (tall ? W - i.x - i.z - 70 : 294) / 3;
        float left = i.x + (tall ? 14 : 22);
        Owned("pop", left, top + 11, 24, 17); Owned("coin", left + row, top + 11, 24, 17); Owned("special", left + 2 * row, top + 11, 24, 17);
        tabNames[3].gameObject.SetActive(false); parts["tab3NamePlate"].gameObject.SetActive(false);
        Put(tabs[3], tall ? W - i.z - 54 : left + 3 * row, top + 1, 44, 44);

        if (tall)
        {
            float y = H - i.w - 84, apart = Mathf.Min(W / 3, 132);
            for (int n = 0; n < 3; n++) Tab(n, W / 2 + (n - 1) * apart - 28, y, 56, 15);
            w = Mathf.Min(W - 12, 392); x = (W - w) / 2; foot = y - 8;
            if (step == 1 && !busy) Hint(Say, W / 2 - apart - 28, y - 40, 14, -1);
        }
        else
        {
            float y = H - i.w - 10 - 3 * 80 + 5;
            for (int n = 0; n < 3; n++) Tab(n, left, y + n * 80, 56, 12);
            x = left + 72; w = Mathf.Clamp(W * .46f, 320, 392); foot = H - i.w - 8;
            if (step == 1 && !busy) Hint(Say, x, y + 13, 14, -1);
        }

        float open = 0, room = foot - top - 52;   // as high as a sheet can go without meeting the counters
        if (On(purchase)) open = Mathf.Max(open, Shop(x, foot, w, gap, room));
        if (On(upgrade)) open = Mathf.Max(open, UpgradeSheet(x, foot, w, gap, room, tall));
        if (On(biolab)) open = Mathf.Max(open, BiolabSheet(x, foot, w, gap, room, tall));
        if (step > 1) Hint(Say, x, foot - open - 36, 14, -1);

        from = top + 50; till = foot - open;
        if (On(stats))
        {
            float cw = tall ? w : Mathf.Clamp( W - i.z - 8 - (x + (SheetOpen ? w + 8 : 0)), 230, 330), cx = tall ? x : W - i.z - 8 - cw, cy = tall ? from : Mathf.Max(i.y, tools.y) + 6;
            CellCard(cx, cy, cw, !tall);
            if (tall) from = cy + 96;
        }
        Put(centre, W - i.z - 80, tall ? foot - open - 48 : H - i.w - 54, 70, 44); centreName.fontSize = 12;
        centre.gameObject.SetActive(touch && CameraManager.Instance.IsAway);
        if (On(info)) InfoSheet(W, Mathf.Min(W - 12, 400), tall ? top + 50 : 8, 1, tall ? 66 : Mathf.Min(66, (H - i.w - 118) / 4), !tall);

        return tall ? new Rect(0, from, W, Mathf.Max(60, till - from)) : new Rect(SheetOpen ? x + w : 0, 0, W - (SheetOpen ? x + w : 0), H);
    }

    float Shop(float x, float foot, float w, float gap, float room)
    {
        int n = 0; foreach (var c in Colours) if (On(parts["buy" + c])) n++;
        int rows = Mathf.Max(1, (n + 2) / 3);
        float s = Mathf.Floor(Mathf.Min((w - 24) / 3, (room - 44 - gap - (rows + 1) * 7) / rows) / 8) * 8, space = (w - 3 * s) / 4, down = Mathf.Min(space, 9), cards = rows * s + (rows + 1) * down, h = 44 + gap + cards;
        Put(purchase, x, foot - h, w, h);
        Put("all", 0, 0, w - 44 - gap, 44); Write("allText", 0, 0, w - 44 - gap, 44, 16, TextAlignmentOptions.Center); buyAllName.font = pixelFont;
        Put(purchaseClose, w - 44, 0, 44, 44); purchaseClose.gameObject.SetActive(true);
        Put("cards", 0, 44 + gap, w, cards);
        n = 0;
        foreach (var c in Colours)
        {
            var b = parts["buy" + c]; if (!On(b)) continue;
            PutScaled(b, space + n % 3 * (s + space), down + n / 3 * (s + down), s, s, 155); n++;
        }
        return h;
    }

    float UpgradeSheet(float x, float foot, float w, float gap, float room, bool tall)
    {
        bool any = false; foreach (var c in Colours) any |= On(parts["face" + c]);
        parts["upFaces"].gameObject.SetActive(any);
        bool low = room < 291;   // a phone on its side with the browser's own bars showing
        float faces = low ? 50 : 60, face = low ? 44 : 48, icons = low ? 60 : 76, icon = low ? 52 : 64;
        float words = tall ? 108 : Mathf.Clamp(room - 44 - faces - icons - 3 * gap, 84, 96), h = 44 + (any ? faces + gap : 0) + icons + words + 2 * gap;
        Put(upgrade, x, foot - h, w, h);
        Panel("upName", 0, 0, w - 44 - gap, 44, 15);
        Put(upgradeClose, w - 44, 0, 44, 44); upgradeClose.gameObject.SetActive(true);
        float y = 44 + gap;
        if (any)
        {
            Put("upFaces", 0, y, w, faces);
            Row("face", Colours, 6, y + (faces - face) / 2, face, Mathf.Min(8, (w - 12 - 6 * face) / 5)); y += faces + gap;
        }
        float edge = (icons - icon) / 2, used = edge + 3 * (icon + 8);
        Put("upIcons", 0, y, w, icons);
        Row("up", Upgrades, edge, y + edge, icon, 8);
        Wallet(parts["upWallet"], used, y + (icons - 44) / 2, w - used - 6, 44, 28, 18); y += icons + gap;
        About(parts["upInfo"], parts["upBuy"], 0, y, w, words, false);
        return h;
    }

    float BiolabSheet(float x, float foot, float w, float gap, float room, bool tall)
    {
        float icon = Mathf.Min(64, (w - 12 - 4 * 6) / 5), icons = room < 291 ? icon + 8 : 76, souls = 40;
        float words = tall ? 108 : Mathf.Clamp(room - 44 - icons - souls - 3 * gap, 84, 96), h = 44 + icons + souls + words + 3 * gap;
        Put(biolab, x, foot - h, w, h);
        Panel("bioName", 0, 0, w - 44 - gap, 44, 15);
        Put(biolabClose, w - 44, 0, 44, 44); biolabClose.gameObject.SetActive(true);
        float y = 44 + gap;
        Put("bioIcons", 0, y, w, icons);
        Row("bio", Upgrades, 6, y + (icons - icon) / 2, icon, Mathf.Min(8, (w - 12 - 5 * icon) / 4)); y += icons + gap;
        Souls(0, y, w, souls, gap, 24, 16); y += souls + gap;
        About(parts["bioInfo"], parts["bioBuy"], 0, y, w, words, true);
        return h;
    }

    void Panel(string name, float x, float y, float w, float h, float size)
    {
        Put(name, x, y, w, h);
        var t = Child(parts[name], "UpgradeName"); Style(t, size, TextAlignmentOptions.Center); Fit(t, 12); Put(t, 6, 0, w - 12, h);
    }
    void Row(string kind, string[] names, float x, float y, float s, float gap)
    {
        foreach (var n in names) { var r = parts[kind + n]; if (!On(r)) continue; Put(r, x, y, s, s); x += s + gap; }
    }
    void Wallet(RectTransform r, float x, float y, float w, float h, float s, float size)
    {
        Put(r, x, y, w, h);
        float edge = w < 100 ? 4 : 8;
        Put(Child(r, "WalletSoulImage"), edge, (h - s) / 2, s, s);
        var t = Child(r, "SoulCount"); Style(t, size, TextAlignmentOptions.MidlineLeft); Fit(t, size * .6f); Put(t, s + 2 * edge, 0, w - s - 3 * edge, h);
    }
    void Souls(float x, float y, float w, float h, float gap, float s, float size)
    {
        int n = 0; foreach (var c in Colours) if (On(parts["souls" + c])) n++;
        float each = Mathf.Min((w - gap * (Mathf.Max(1, n) - 1)) / Mathf.Max(1, n), size * 12);
        foreach (var c in Colours) if (On(parts["souls" + c])) { Wallet(parts["souls" + c], x, y, each, h, s, size); x += each + gap; }
    }
    /// What the chosen upgrade does, and its button.
    void About(RectTransform r, RectTransform buy, float x, float y, float w, float h, bool bio)
    {
        Put(r, x, y, w, h);
        float bw = w < 350 ? 96 : 116, words = w - bw - 26;
        var about = Child(r, "UpgradeInfo"); Style(about, 14, TextAlignmentOptions.TopLeft, true); about.GetComponent<TMP_Text>().fontStyle = FontStyles.Normal; Fit(about, 12); Put(about, 10, 9, words, h - 41);
        var change = Child(r, "UpgradePreviewText"); Style(change, 15, TextAlignmentOptions.BottomLeft); Fit(change, 11); Put(change, 10, h - 32, words, 24);
        Put(buy, w - bw - 8, 8, bw, h - 16);
        // The skulls over the number, so that four of them and a long number both fit
        const float s = 26, size = 20;
        var cost = Child(buy, "Text"); Style(cost, size, TextAlignmentOptions.Center); Fit(cost, 12); Put(cost, 6, h / 2, bw - 12, 24);
        float over = h / 2 - s - 4;
        if (!bio) { Put(Child(buy, "SoulImage"), (bw - s) / 2, over, s, s); return; }
        var icons = Child(buy, "SoulIcons"); Put(icons, 0, 0, bw, h - 16);
        int n = 0; foreach (RectTransform t in icons) if (On(t)) n++;
        float at = (bw - s - (n - 1) * s * .38f) / 2;
        foreach (RectTransform t in icons) if (On(t)) { Put(t, at, over, s, s); at += s * .38f; }
    }
    void Price(RectTransform buy, float w, float h, float s, float size, bool bio)
    {
        var cost = Child(buy, "Text"); Style(cost, size, TextAlignmentOptions.MidlineRight); Put(cost, 0, 0, w - size * .6f, h);
        if (!bio) { Put(Child(buy, "SoulImage"), size * .5f, (h - s) / 2, s, s); return; }
        var icons = Child(buy, "SoulIcons"); Put(icons, 0, 0, w, h);
        float x = size * .5f;
        foreach (RectTransform t in icons) if (On(t)) { Put(t, x, (h - s) / 2, s, s); x += s * .38f; }
    }

    void CellCard(float x, float y, float w, bool crossLeft)
    {
        // Sideways, the page's own close button is just above the card's right end, so the card's goes on the left
        bool narrow = w < 290;
        float at = crossLeft ? 50 : 8, face = narrow ? 44 : 64, words = at + face + 10, end = crossLeft ? 8 : 48;
        Put(stats, x, y, w, 92); Put("cellPanel", 0, 0, w, 92); Put("cellFace", at, narrow ? 38 : (92 - face) / 2, face, face);
        Put("cellClose", crossLeft ? 0 : w - 44, 0, 44, 44);
        Write("cellName", narrow ? at + 6 : words, 6, w - words - end, 20, 14, TextAlignmentOptions.MidlineLeft);
        float each = (w - words - end) / 3, state = narrow ? 8 : 84;
        float first = narrow ? 40 : each, second = narrow ? 42 : each;   // the value is the long one
        Stat("level", words, 30, 22, 14, first); Stat("damage", words + first, 30, 22, 14, second); Stat("value", words + first + second, 30, 22, 14, w - words - end - first - second);
        Put("healthIcon", words, 60, 22, 22); Put("healthBar", words + 28, 54, w - words - 28 - state, 34); Write("health", words + 28, 60, w - words - 28 - state, 22, 12, TextAlignmentOptions.Center);
        parts["state"].gameObject.SetActive(!narrow); Write("state", w - 84, 60, 76, 22, 12, TextAlignmentOptions.MidlineRight);
    }
    void Stat(string name, float x, float y, float s, float size, float w)
    {
        Put(name + "Icon", x, y, s, s); Write(name, x + s * 1.25f, y, w - s * 1.25f, s, size, TextAlignmentOptions.MidlineLeft); Fit(parts[name], size * .7f);
    }

    void InfoSheet(float W, float w, float y, float z, float row, bool crossLeft)
    {
        float h = 44 + 4 * row + 58;
        Put(info, (W - w * z) / 2, y, w, h); info.localScale = Vector3.one * z; info.anchoredPosition = new Vector2(W / 2, -y - h * z / 2);
        Put("infoPanel", 0, 0, w, h); parts["infoPanel"].GetComponent<Image>().color = new Color(.1f, .1f, .1f, .985f);
        Face(parts["infoTitle"]); Write("infoTitle", crossLeft ? 56 : 12, 0, w - 60, 44, 16, TextAlignmentOptions.MidlineLeft);
        Put(infoClose, crossLeft ? 0 : w - 44, 0, 44, 44);
        for (int n = 1; n <= 4; n++)
        {
            Put("row" + n, 0, 44 + (n - 1) * row, w, row);
            // The icons were drawn round a spot up and to the left of the row's middle, a hundred units across
            var icons = parts["rowIcons" + n]; Put(icons, 0, 0, 0, 0); float k = .5f * Mathf.Min(1, row / 66);   // smaller in a short row, so one row's icons don't meet the next's
            icons.localScale = Vector3.one * k; icons.anchoredPosition = new Vector2(38 + 264 * k, -row / 2 - 294 * k);
            Face(parts["rowText" + n]); Write("rowText" + n, 76, 1, w - 88, row - 2, 14, TextAlignmentOptions.MidlineLeft, true); Fit(parts["rowText" + n], 12);
        }
        Put(again, 12, h - 54, w - 24, 44); Put(againName.rectTransform, 0, 0, w - 24, 44);
    }

    // ---------- computers, and tablets on their side: as the game was made, but held to the edges of any window ----------
    Rect Wide(float W, float H, Vector4 i, Vector2 tools)
    {
        const float edge = 12, gap = 12;
        int step = Step; bool busy = SheetOpen || On(info);
        float top = Mathf.Max(i.y, tools.y);   // clear of the strip the page opens with
        hint.gameObject.SetActive(false);
        tabNames[3].gameObject.SetActive(true); parts["tab3NamePlate"].gameObject.SetActive(true);
        for (int n = 0; n < 4; n++) Tab(n, i.x + 16 + n * 104, top + 14, 80, 16);
        float y = top + 140;
        Owned("pop", i.x + 28, y, 56, 32); Owned("coin", i.x + 28, y + 80, 56, 32); Owned("special", i.x + 28, y + 160, 56, 32);
        if (step == 1 && !busy) Hint(Say, i.x + 16 + 4 * 104 + 6, top + 14 + 18, 20, -1);

        float left = i.x + edge, w = W - i.x - i.z - 2 * edge, foot = H - i.w - edge, open = 0;
        const float words = 520;   // the panel on the left, that says what the chosen upgrade does
        if (On(purchase))
        {
            open = 184;
            Put(purchase, left, foot - open, w, open); Put("cards", 0, 0, w, open);
            purchaseClose.gameObject.SetActive(false);
            Row("buy", Colours, 12, 12, 160, 12, 155);
            float bw = touch ? 200 : 330;
            Put("all", w - bw - 12, 12, bw, 72); buyAllName.font = plainFont; Write("allText", 0, 0, bw, 72, 28, TextAlignmentOptions.Center);
        }
        if (On(upgrade))
        {
            float low = 204; open = low + gap + 64;
            Put(upgrade, left, foot - open, w, open); upgradeClose.gameObject.SetActive(false);
            Panel("upName", 0, 0, words, 64, 32); Wallet(parts["upWallet"], words + gap, 0, 420, 64, 45, 36);
            float x = words + gap, rest = w - x;
            parts["upFaces"].gameObject.SetActive(true); Put("upFaces", x, 64 + gap, rest, 96); Row("face", Colours, x + 10, 64 + gap + 8, 80, 12);
            Put("upIcons", x, open - 96, rest, 96); Row("up", Upgrades, x + 10, open - 88, 80, 12);
            WideWords(parts["upInfo"], parts["upBuy"], 0, open - low, words, low, 180, false);
        }
        if (On(biolab))
        {
            float low = 268; open = low + gap + 64;
            Put(biolab, left, foot - open, w, open); biolabClose.gameObject.SetActive(false);
            Panel("bioName", 0, 0, words, 64, 32);
            float x = words + gap, rest = w - x;
            Put("bioIcons", x, open - 96, rest, 96); Row("bio", Upgrades, x + 10, open - 88, 80, 12);
            Souls(x, open - 96 - gap - 64, rest, 64, gap, 45, 32);
            WideWords(parts["bioInfo"], parts["bioBuy"], 0, open - low, words, low, 280, true);
        }
        if (step > 1) Hint(Say, left, foot - open - 56, 20, -1);

        if (On(stats))
        {
            const float cw = 320; float cy = Mathf.Max(i.y, tools.y) + 44;
            Put(stats, W - i.z - cw - edge, cy, cw, 470); Put("cellPanel", 0, 0, cw, 470);
            Put("cellClose", 10, 10, 55, 55); Put("cellFace", 80, 16, 160, 160);
            Write("cellName", 0, 180, cw, 44, 26, TextAlignmentOptions.Center);
            Stat("level", 24, 236, 40, 28, 260); Stat("damage", 24, 336, 40, 28, 260); Stat("value", 24, 386, 40, 28, 260);
            Put("healthIcon", 24, 286, 40, 40); Put("healthBar", 74, 266, 226, 80); Write("health", 74, 286, 226, 40, 24, TextAlignmentOptions.Center);
            parts["state"].gameObject.SetActive(true); Write("state", 24, 430, 272, 34, 26, TextAlignmentOptions.MidlineLeft);
        }
        Put(centre, W - i.z - edge - 130, foot - open - (open > 0 ? 84 : 72), 130, 72); centreName.fontSize = 20;
        centre.gameObject.SetActive(touch && CameraManager.Instance.IsAway);
        if (On(info)) InfoSheet(W, 420, Mathf.Max(20, (H - 366 * 1.7f) / 2), 1.7f, 66, false);
        return new Rect(0, 0, W, Mathf.Max(100, foot - open));
    }
    void Row(string kind, string[] names, float x, float y, float s, float gap, float drawn)
    {
        foreach (var n in names) { var r = parts[kind + n]; if (!On(r)) continue; PutScaled(r, x, y, s, s, drawn); x += s + gap; }
    }
    void WideWords(RectTransform r, RectTransform buy, float x, float y, float w, float h, float bw, bool bio)
    {
        Put(r, x, y, w, h);
        var about = Child(r, "UpgradeInfo"); about.GetComponent<TMP_Text>().fontStyle = FontStyles.Bold; Style(about, 24, TextAlignmentOptions.Top, true); Put(about, 16, 14, w - 32, 60);
        var change = Child(r, "UpgradePreviewText"); Style(change, bio ? 34 : 38, TextAlignmentOptions.Center); Put(change, 0, 74, w, h - 74 - 72);
        Put(buy, (w - bw) / 2, h - 68, bw, 56);
        Price(buy, bw, 56, 34, 28, bio);
    }
}

/// A button that goes on pressing itself while it's held down.
public class Hold : MonoBehaviour, UnityEngine.EventSystems.IPointerDownHandler, UnityEngine.EventSystems.IPointerUpHandler, UnityEngine.EventSystems.IPointerExitHandler
{
    const float After = .4f, Every = .12f;
    Button button; UnityEngine.EventSystems.PointerEventData held; float next;

    void Awake() => button = GetComponent<Button>();
    public void OnPointerDown(UnityEngine.EventSystems.PointerEventData e) { held = e; next = Time.unscaledTime + After; }
    public void OnPointerUp(UnityEngine.EventSystems.PointerEventData e) => held = null;
    public void OnPointerExit(UnityEngine.EventSystems.PointerEventData e) => held = null;
    void OnDisable() => held = null;
    void Update()
    {
        if (held == null || Time.unscaledTime < next) return;
        next = Time.unscaledTime + Every;
        held.eligibleForClick = false;   // letting go shouldn't buy one more
        if (button.IsInteractable()) button.onClick.Invoke();
    }
}
