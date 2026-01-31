using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public abstract class Keeper : MonoBehaviour, IInteractable
{
    [SerializeField] Collider2D Detector;
    [SerializeField] TextMeshProUGUI[] Texts;
    [SerializeField] GameObject[] TextContainers;
    [SerializeField] GameObject[] InteractionColliders;
    public TextMeshProUGUI ChosenText;
    public GameObject ChosenContainer;
    [SerializeField] Animator eyeAnimator;
    [SerializeField] Animator speechAnimator;
    [SerializeField] Vector2 animTimer;
    protected List<WeightedItem> possibleItems;
    public List<Item> inventory = new List<Item>();
    public List<UIItem> newItems = new List<UIItem>();
    [SerializeField] RollingText text;
    public bool importantText;
    public bool ending;
    List<KeeperDialogue> world = new List<KeeperDialogue>();
    List<KeeperDialogue> greetings = new List<KeeperDialogue>();
    List<KeeperDialogue> departing = new List<KeeperDialogue>();
    protected Vector2Int minMaxItems;
    protected int classItems;

    protected KeeperData data;
    protected bool isOpen;
    public bool discount;
    public bool madeTransaction;
    int maxTime;
    float currentTime;
    protected PlayerEntity player;
    PlayerMovement movement;
    InputReader reader;
    protected UIShop keeperUI;
    int shiftHash = Animator.StringToHash("Shift");
    int blinkHash = Animator.StringToHash("Blink");
    int openHash = Animator.StringToHash("Open");
    bool canGreet = true;
    bool canFarewell = true;
    protected bool lucky;

    private void Update()
    {
        currentTime += Time.deltaTime;
        if(currentTime >= maxTime)
        {
            int coin = Random.Range(0, 9);
            if (coin == 0) eyeAnimator.SetTrigger(shiftHash);
            else eyeAnimator.SetTrigger(blinkHash);
            currentTime = 0;
            maxTime = (int)Random.Range(animTimer.x, animTimer.y + 1);
        }
    }
    void OnDestroy()
    {
        if (isOpen && movement != null)
        {
            movement.OnMove -= EndInteraction;
            player.Input.OnPressedEscape -= EndInteraction;
        }
    }
    public virtual void Initialize(KeeperData data, int bitmask)
    {
        this.data = data;
        discount = data.discount;
        possibleItems = new List<WeightedItem>(data.Inventory);
        minMaxItems = data.minMaxItems;
        classItems = data.classItems;
        PopulateShop();
        importantText = data.importantText;
        foreach (KeeperDialogue dia in data.worldDialogues)
            world.Add(dia);
        foreach (KeeperDialogue dia in data.greetingDialogues)
            greetings.Add(dia);
        foreach (KeeperDialogue dia in data.departureDialogues)
            departing.Add(dia);
        if (importantText)
        {
            for (int i = 0; i < greetings.Count; i++)
                text.text.Add(greetings[i].Dialogue);
        }
        else
        {
            greetings.Shuffle();
            text.text.Add(greetings[0].Dialogue);
        }
        departing.Shuffle();
        text.departText.Add(departing[0].Dialogue);
        world.Shuffle();
        text.worldText.Add(world[0].Dialogue);
        Detector.enabled = true;
    }
    public void Interact(PlayerEntity entity)
    {
        if (!isOpen && entity.Stats.SpendStamina(1))
        {
            player = entity;
            if (lucky) player.PlayerRenderer.PlayLuckEffect();
            if (GameManager.Instance.displayTutTips) TutorialManager.Instance.CheckBox(TutTip.Keepers, 0);
            if (player.isShopping) player.currentShop.EndInteraction();
            keeperUI = player.PlayerInventoryUIManager.ShopWindow;
            movement = player.PlayerMovement;
            reader = player.Input;
            player.currentShop = this;
            movement.OnMove += EndInteraction;
            reader.OnPressedEscape += EndInteraction;
            if (ChosenContainer != null) ChosenContainer.SetActive(false);
            Detector.enabled = false;
            BeginShop();
            BeginDialogue(player);
            SoundManager.Instance.PlaySound("Shop", SoundType.Interaction, 1f, true);
            if (player.Stats.stamina <= 0) player.TryEndTurn();
            if (GameManager.Instance.displayTips)
            {
                if (this is ShopKeeper) TooltipManager.Instance.DisplayTip(Tip.Shop);
                else TooltipManager.Instance.DisplayTip(Tip.AbilityShop);
            }
        }
        else if (isOpen) { EndInteraction(); }
    }
    public void EndInteraction()
    {
        if (player != null)
        {
            reader.ActiveInteraction = null;
            reader.OnPressedEscape -= EndInteraction;
            movement.OnMove -= EndInteraction;
            if (canFarewell && madeTransaction) StartCoroutine(DepartingMessage());
            EndShop();
            player.PlayerInventoryUIManager.ClearInfo();
            player.currentShop = null;
            player = null;
        }
    }
    protected abstract void PopulateShop();
    void BeginShop()
    {
        isOpen = true;

        player.PlayerInventoryUIManager.Equipment.SetActive(false);
        player.PlayerInventoryUIManager.ShopWindow.gameObject.SetActive(true);
        keeperUI.PopulateUI(this, player);
    }
    void EndShop()
    {
        if (isOpen)
        {
            isOpen = false;
            if (keeperUI != null && keeperUI.isOpen)
            {
                keeperUI.CloseUI();
                player.PlayerInventoryUIManager.ShopWindow.gameObject.SetActive(false);
                player.PlayerInventoryUIManager.Equipment.SetActive(true);
                foreach (UIItem item in newItems) item.item.SellValue = item.item.Cost;
                newItems.Clear();
            }
        }
    }
    public void BeginDialogue(PlayerEntity player)
    {
        if(InteractionColliders.Length > 0)
        {
            for (int i = InteractionColliders.Length - 1; i >= 0; i--) InteractionColliders[i].GetComponent<BoxCollider2D>().enabled = false;
        }
        if (!canGreet) return;
        canGreet = false;
        this.player = player;
        speechAnimator.SetBool(openHash, true);
        text.ActivateGreeting(player, ChosenText);
        ChosenContainer.SetActive(true);
    }
    IEnumerator DepartingMessage()
    {
        canFarewell = false;
        yield return new WaitForSeconds(.05f);
        ChosenContainer.SetActive(true);
        text.ActivateDeparture();
        speechAnimator.SetBool(openHash, true);
    }
    public void WorldMessage()
    {
        if (ChosenContainer == null)
        {
            ChosenContainer = TextContainers[0];
            ChosenText = Texts[0];
        }
        ChosenContainer.SetActive(true);
        text.ActivateWorld(ChosenText);
        speechAnimator.SetBool(openHash, true);
    }
    public void FinishDialogue(PlayerEntity player)
    {
        if(importantText) 
        {
            player.isTalking = false;
            player.Input.EnableControls(); 
            player.currentInteractions--;
            if (player.currentInteractions == 0) CameraManager.Instance.ResetView();
        }
        speechAnimator.SetBool(openHash, false);
    }
    public bool BlockPlayer() { return true; }
}
