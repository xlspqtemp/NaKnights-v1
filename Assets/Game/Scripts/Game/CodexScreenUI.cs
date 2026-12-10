using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

/// <summary>Builds and manages the gameplay Codex overlay.</summary>
public sealed class CodexScreenUI : MonoBehaviour
{
    private const string RootObjectName = "CodexScreenRoot";
    private const string CodexIconResourcePath = "UI/Codex icon";
    private const string ConceptCardIconResourcePath = "UI/Concept card icon";
    private const string ConceptVideoPlayIconResourcePath = "UI/Play button";
    private const string ConceptVideoResourceFolder = "Concept card videos";
    private const int ConceptVideoTextureWidth = 1280;
    private const int ConceptVideoTextureHeight = 720;
    private const float ConceptVideoPlayButtonHeightRatio = 0.065f;
    private const float ConceptVideoPlayButtonMinimumSize = 40f;
    private const float ConceptVideoPlayButtonMaximumSize = 68f;
    private const float ConceptVideoPlayButtonVerticalLift = 72f;
    private const float ConceptVideoPlayButtonPulseSpeed = 3f;
    private const float ConceptVideoPlayButtonPulseAmount = 0.12f;
    private const float ConceptVideoPlayerFrameTop = 112f;
    private const float ConceptVideoPlayerFrameBottomPadding = 86f;
    private const string PathogenTabIconResourcePath = "UI/Pathogen for codex";
    private const string CellUnitsTabIconResourcePath = "UI/Units for codex";
    private const string GameplayTabIconResourcePath = "UI/Gameplay icon actual";
    private const string ConceptLockedMessage = "Locked! play the game more!";
    private const string PathogenLockedMessage = "Locked! play the game more! theres more to discover!";
    private const int ConceptCardCount = 10;
    private const float ConceptIconSize = 148f;
    private const float OpenBlinkOpacity = 0.075f;
    private const float OpenBlinkDuration = 0.045f;
    private const float OpenBlinkSettleDuration = 0.035f;
    private const float SidebarWidthRatio = 0.19f;
    private const float ConceptDiscoveryIconSize = 96f;
    private const float ConceptDiscoveryPulseSpeed = 4f;
    private const float ConceptDiscoveryPulseAmount = 0.12f;
    private const float ConceptCardFlightDuration = 0.72f;
    private const int CirculatoryLayerNumber = 2;
    private const int DigestiveBarrierLayerNumber = 3;
    private const int RespiratoryBarrierLayerNumber = 4;
    private const float InnateConceptPanelWidthRatio = 0.88f;
    private const float InnateConceptPanelHeightRatio = 0.84f;
    private const float InnateConceptPanelEdgePadding = 36f;
    private const float InnateConceptPanelMaxWidth = 1120f;
    private const float InnateConceptPanelMaxHeight = 680f;
    private const float InnateConceptDescriptionFontSize = 24f;
    private const float ConceptCardGlowSizeMultiplier = 1.8f;
    private const float ConceptCardGlowPulseAmount = 0.22f;
    private const float ConceptCardGlowAlpha = 0.42f;
    private const string InnateConceptCardId = "InnateImmuneSystem";
    private const string ApoptosisConceptCardId = "Apoptosis";
    private const string PhagocytosisConceptCardId = "Phagocytosis";
    private const string ExtracellularPathogensConceptCardId = "ExtracellularPathogens";
    private const string IntracellularPathogensConceptCardId = "IntracellularPathogens";
    private const string DendriticResearchConceptCardId = "DendriticResearchAntigenPresentation";
    private const string AdaptiveImmuneSystemConceptCardId = "AdaptiveImmuneSystem";
    private const string OpsonizationConceptCardId = "Opsonization";
    private const string HemostasisConceptCardId = "Hemostasis";
    private const string PhysicalBarriersConceptCardId = "PhysicalChemicalBarriers";
    private const string InnateConceptCardTitle = "INNATE IMMUNE SYSTEM";
    private const string ApoptosisConceptCardTitle = "APOPTOSIS";
    private const string PhagocytosisConceptCardTitle = "PHAGOCYTOSIS";
    private const string ExtracellularPathogensConceptCardTitle = "EXTRACELLULAR PATHOGENS";
    private const string IntracellularPathogensConceptCardTitle = "INTRACELLULAR PATHOGENS";
    private const string DendriticResearchConceptCardTitle = "DENDRITIC RESEARCH & ANTIGEN PRESENTATION";
    private const string AdaptiveImmuneSystemConceptCardTitle = "SPECIFIC (ADAPTIVE) IMMUNE SYSTEM";
    private const string OpsonizationConceptCardTitle = "OPSONIZATION";
    private const string HemostasisConceptCardTitle = "HEMOSTASIS";
    private const string PhysicalBarriersConceptCardTitle = "PHYSICAL & CHEMICAL BARRIERS";
    private const string InnateConceptCardHint = "Train a cell in the Lymphatic layer and send it out. Your first responders don't need to know the enemy.";
    private const string ApoptosisConceptCardHint = "Some of your fighters don't last forever. Watch what happens when a deployed unit's time runs out.";
    private const string PhagocytosisConceptCardHint = "Send a unit against bacteria or fungi and watch how it deals with them. Some cells literally eat their enemies.";
    private const string ExtracellularPathogensConceptCardHint = "Some invaders float out in the open. Take down a bacterium or fungus and see who's best at the job.";
    private const string IntracellularPathogensConceptCardHint = "Some enemies hide inside your own cells. Try to clear a virus and see why it won't go away.";
    private const string DendriticResearchConceptCardHint = "Contain a virus, then wait. Something is being studied in the background, and the result comes back as a reward.";
    private const string AdaptiveImmuneSystemConceptCardHint = "Use an antigen to train a special T cell. It will only fit one enemy, so choose its target well.";
    private const string OpsonizationConceptCardHint = "Deploy a B cell against bacteria and watch how it helps the other units.";
    private const string HemostasisConceptCardHint = "A wound is open and pathogens are lining up. Seal it before they get in.";
    private const string PhysicalBarriersConceptCardHint = "Watch the cough and vomit gauges. Let one fill up and see what gets through.";
    private const string InnateConceptCardDescription = "Your body's built-in first line of defense, which responds within minutes to any threat without needing to recognize it first. Cells like neutrophils and macrophages attack anything that doesn't belong, but they aren't specialized to a specific pathogen.\n\nIn the game: This is the <color=#0ACFD9>cells</color> you train and <color=#FF3344>deploy</color> yourself.";
    private const string ApoptosisConceptCardDescription = "Apoptosis is the body's controlled, programmed form of cell death, where a cell safely breaks itself down without spilling harmful contents. It clears out old, damaged, or infected cells, and it's why short-lived fighters like neutrophils disappear after their job is done.\n\nIn the game: Use this for units that expire after a deployment.";
    private const string PhagocytosisConceptCardDescription = "Phagocytosis is the process by which a cell engulfs and digests pathogens and cellular debris. Neutrophils and macrophages use it to capture and destroy invading microbes.\n\nIn the game: Macrophages, neutrophils, and their specialized siblings use this to clear pathogen waves.";
    private const string ExtracellularPathogensConceptCardDescription = "Extracellular pathogens live and multiply outside your cells, in the blood and the spaces between tissues. Because they're out in the open, immune cells can reach, swallow, and destroy them directly.\n\nIn the game: <color=#FF3344>Bacteria</color>, <color=#55D66B>fungi</color>, and <color=#FFD23F>parasites</color> fall here, which is why neutrophils and macrophages work on them.";
    private const string IntracellularPathogensConceptCardDescription = "Intracellular pathogens hide and multiply inside your own cells, where eating cells and antibodies can't reach them. <color=#00E5FF>Viruses</color> are the classic example, and to stop them the body has to destroy or contain the infected cell itself.\n\nIn the game: This is why viruses can only be contained at first, not cleared.";
    private const string DendriticResearchConceptCardDescription = "Dendritic cells collect pieces of a pathogen, called antigens, and carry them to the lymph nodes to show them to T cells. This is the bridge between the fast, general response and the slow, specific one, because it tells the T cells exactly what to hunt.\n\nIn the game: This is the 2-3 day \"research\" after a viral containment that rewards you with an antigen.";
    private const string AdaptiveImmuneSystemConceptCardDescription = "The specific immune system targets one particular pathogen with highly specialized cells, and it remembers it for next time. It takes days to build, but once ready, it's far more precise and powerful than the innate response.\n\nIn the game: A killer T cell trained from an antigen works only on its matching virus, like a key fitting one lock.";
    private const string OpsonizationConceptCardDescription = "Opsonization is the process where antibodies from B cells coat a pathogen, tagging it so phagocytes can find and destroy it more easily. Think of it as painting a target on the invader.\n\nIn the game: This is what your B cells do when deployed against <color=#FF3344>bacteria</color>.";
    private const string HemostasisConceptCardDescription = "Hemostasis is your body's way of stopping bleeding after an injury. Platelets rush to the wound, stick together to form a plug, and trigger clotting, sealing the break before pathogens can get in.\n\nIn the game: This is the platelet drones that deploy to the wound repair QTE.";
    private const string PhysicalBarriersConceptCardDescription = "Barriers are your body's outermost defenses, physical ones like skin and mucus, and chemical ones like stomach acid and enzymes. They block or destroy most pathogens before the immune cells ever need to act.\n\nIn the game: The <color=#00E5FF>Respiratory</color> cough and <color=#FF9B42>Digestive</color> vomit gauges are these barriers, and a breach lets stronger pathogens through.";
    private static readonly Color ConceptModalBackgroundColor = new Color(0.004f, 0.10f, 0.12f, 0.96f);
    private static readonly Color ConceptModalDimColor = new Color(0f, 0.018f, 0.026f, 0.34f);
    private static readonly Color ConceptModalAccentColor = new Color(0.02f, 0.82f, 0.88f, 1f);
    private static readonly Color ScreenBackgroundColor = new Color(0.004f, 0.105f, 0.105f, 0.985f);
    private static readonly Color SidebarBackgroundColor = new Color(0.005f, 0.075f, 0.078f, 0.98f);
    private static readonly Color DividerColor = new Color(0.015f, 0.31f, 0.30f, 0.55f);
    private static readonly Color RowBackgroundColor = new Color(0.005f, 0.43f, 0.39f, 0.94f);
    private static readonly Color LockedIconColor = new Color(0.43f, 0.48f, 0.50f, 0.82f);
    private static readonly Color LockedTextColor = new Color(0.60f, 0.65f, 0.66f, 1f);
    private static readonly Color AvailableTextColor = new Color(0.91f, 0.98f, 0.98f, 1f);
    private static readonly Color AccentColor = new Color(0.02f, 0.82f, 0.88f, 1f);
    private static readonly Color CloseButtonColor = new Color(0.91f, 0.035f, 0.09f, 1f);
    private static readonly Dictionary<string, Sprite> LoadedSprites = new Dictionary<string, Sprite>();
    private static Sprite conceptCardGlowSprite;
    private static readonly CategoryDefinition[] Categories =
    {
        new CategoryDefinition(InfectionPathogenType.Allergen, "ALLERGEN", "UI/Allergen icon"),
        new CategoryDefinition(InfectionPathogenType.Bacterial, "BACTERIAL", "UI/Red bacteria icon"),
        new CategoryDefinition(InfectionPathogenType.Parasite, "PARASITE", "UI/Parasite icon"),
        new CategoryDefinition(InfectionPathogenType.Viral, "VIRAL", "UI/Blue virus icon"),
        new CategoryDefinition(InfectionPathogenType.Fungal, "FUNGAL", "UI/Neon_Circuit_Mushroom_Emblem-removebg-preview")
    };
    private static readonly Dictionary<string, string> PathogenImageResourcePaths =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "Pollen", "Pathogen images/Allergen/Pollen grains allergen" },
            { "Dust Mites", "Pathogen images/Allergen/Dust mites Allergen" },
            { "Pet Dander", "Pathogen images/Allergen/Pet Dander allergen" },
            { "Mold Spores", "Pathogen images/Allergen/Mold Spores Allergen" },
            { "Peanut", "Pathogen images/Allergen/Peanut Allergen" },
            { "Staph", "Pathogen images/Bacteria/Staph bacteria" },
            { "Strep", "Pathogen images/Bacteria/Streptococcus bacteria" },
            { "E. coli", "Pathogen images/Bacteria/E coli bacteria" },
            { "Salmonella", "Pathogen images/Bacteria/Salmonella bacteria" },
            { "Listeria", "Pathogen images/Bacteria/Listeria bacteria" },
            { "Bordetella", "Pathogen images/Bacteria/Bordetella bacteria" },
            { "Pneumococcus", "Pathogen images/Bacteria/Pneumococcus bacteria" },
            { "Clostridium", "Pathogen images/Bacteria/Clostridium Bacteria" },
            { "Ringworm", "Pathogen images/Fungus/Ringworm Fungus" },
            { "Athlete's Foot", "Pathogen images/Fungus/Athlete's Foot Fungus" },
            { "Candida", "Pathogen images/Fungus/Candida Fungus" },
            { "Aspergillus", "Pathogen images/Fungus/Aspergillus Fungus" },
            { "Histoplasmosis", "Pathogen images/Fungus/Hiptoplasmosis fungus" },
            { "Sporotrichosis", "Pathogen images/Fungus/Sporotrichosis fungus" },
            { "Cryptococcus", "Pathogen images/Fungus/Cryptococcus fungus" },
            { "Mucormycosis", "Pathogen images/Fungus/Mucormycosis fungus" },
            { "Pinworm", "Pathogen images/Parasite/Pinworm parasite" },
            { "Giardia", "Pathogen images/Parasite/Giarda Parasite" },
            { "Tapeworm", "Pathogen images/Parasite/Tapeworm parasite" },
            { "Ascaris", "Pathogen images/Parasite/Ascaris parasite" },
            { "Malaria", "Pathogen images/Parasite/Plasmodium Parasite" },
            { "Common Cold", "Pathogen images/Viral/Common cold virus" },
            { "Stomach Flu", "Pathogen images/Viral/Stomach flu virus" },
            { "Hand, Foot, Mouth", "Pathogen images/Viral/Hand, Foot, Mouth disease virus" },
            { "Influenza (Flu)", "Pathogen images/Viral/Influenza virus" },
            { "Chickenpox", "Pathogen images/Viral/Shingles virus" },
            { "Measles", "Pathogen images/Viral/Measles virus" },
            { "COVID-19", "Pathogen images/Viral/Covid - 19 Virus" },
            { "Dengue", "Pathogen images/Viral/Dengue Virus" }
        };
    private const string NeutrophilRecommendationIconPath = "UI/WBC HEADSHOT ICON";
    private const string MacrophageRecommendationIconPath = "UI/Macrophage Headshot icon";
    private const string KillerTRecommendationIconPath = "UI/Killet t cell headshot icon";
    private static readonly Color DetailPanelColor = new Color(0.015f, 0.40f, 0.36f, 0.98f);
    private static readonly Color DetailPanelInsetColor = new Color(0.005f, 0.31f, 0.33f, 0.94f);
    private static readonly Color DetailPlaceholderColor = new Color(0.01f, 0.34f, 0.36f, 0.68f);
    private static readonly Color DetailMetaLabelColor = new Color(0.88f, 0.98f, 0.97f, 0.84f);
    private static readonly Color BasophilRecommendationTint = new Color(0.48f, 0.32f, 1f, 1f);
    private static readonly Color EosinophilRecommendationTint = new Color(1f, 0.28f, 0.14f, 1f);
    private static readonly Color BacterialPathogenTextColor = new Color(0.95f, 0.2f, 0.18f, 1f);
    private static readonly Color ViralPathogenTextColor = new Color(0.2f, 0.55f, 1f, 1f);
    private static readonly Color FungalPathogenTextColor = new Color(0.3f, 0.85f, 0.35f, 1f);
    private static readonly Color AllergenPathogenTextColor = new Color(0.96f, 0.97f, 1f, 1f);
    private static readonly Color ParasitePathogenTextColor = new Color(1f, 0.78f, 0.04f, 1f);
    private static readonly Color MildSeverityColor = new Color(0.22f, 0.95f, 0.42f, 1f);
    private static readonly Color ModerateSeverityColor = new Color(1f, 0.58f, 0.12f, 1f);
    private static readonly Color SevereSeverityColor = new Color(1f, 0.22f, 0.20f, 1f);
    private static readonly Dictionary<string, string> PathogenDescriptions = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { "Staph", "Round bacteria that live on the skin and in the noses of many healthy people but can cause boils, wound infections, and worse once they get inside the body. Some strains, like MRSA, resist common antibiotics." },
        { "Strep", "The bacteria behind strep throat and skin infections like impetigo, spread through coughs, sneezes, and close contact. Left untreated, it can lead to complications such as rheumatic fever." },
        { "E. coli", "Most strains live harmlessly in your gut, but some produce toxins that cause bloody diarrhea and cramps. You usually catch the harmful ones from undercooked beef or contaminated water and produce." },
        { "Salmonella", "A common cause of food poisoning, bringing diarrhea, fever, and stomach cramps within hours to days. It spreads through undercooked poultry, raw eggs, and unwashed produce." },
        { "Listeria", "Bacteria found in soil and foods like deli meats and unpasteurized cheese, and they can keep growing even in the fridge. They are most dangerous to pregnant people, newborns, and older adults." },
        { "Bordetella", "Bordetella pertussis causes whooping cough, with violent coughing fits that can leave you gasping for air. It spreads through airborne droplets and is prevented by the DTaP/Tdap vaccine." },
        { "Pneumococcus", "Streptococcus pneumoniae is a leading cause of pneumonia, ear infections, and meningitis. Many people carry it in the throat without symptoms, and vaccines protect against its most dangerous strains." },
        { "Clostridium", "Spore-forming bacteria that thrive without oxygen, such as in deep wounds or the gut. Depending on the species, they cause tetanus, botulism, or severe diarrhea after antibiotics disrupt your gut bacteria." },
        { "Common Cold", "Caused by many different viruses, most often rhinoviruses, which infect the nose and throat and cause sneezing, a runny nose, and a sore throat. It usually clears up in about a week, and antibiotics do nothing against it." },
        { "Stomach Flu", "Usually caused by norovirus or rotavirus, which inflame the gut and cause vomiting and diarrhea. It spreads easily through contaminated food, surfaces, and close contact, and it isn't related to influenza." },
        { "Hand, Foot, Mouth", "A virus (often coxsackievirus) that causes fever, mouth sores, and a blistering rash on the hands and feet, mostly in young children. It spreads through saliva, blister fluid, and stool." },
        { "Influenza (Flu)", "A respiratory virus that causes sudden fever, body aches, cough, and exhaustion. It mutates constantly, which is why a new flu vaccine is made every year." },
        { "Chickenpox", "Caused by the varicella-zoster virus, it brings an itchy blister rash and is highly contagious. The virus stays dormant in your nerves afterward and can return years later as shingles." },
        { "Measles", "One of the most contagious viruses known, spreading through the air and causing fever, cough, and a full-body rash. It can lead to serious complications like pneumonia, and the MMR vaccine prevents it." },
        { "COVID-19", "Caused by the SARS-CoV-2 virus, which spreads through respiratory droplets and tiny airborne particles. Symptoms range from mild cold-like illness to severe pneumonia, and vaccines reduce the risk of serious disease." },
        { "Dengue", "A virus spread by the bite of Aedes mosquitoes, causing high fever and intense joint and muscle pain. It is common in tropical regions, including the Philippines, and the best prevention is avoiding mosquito bites and standing water." },
        { "Ringworm", "Despite the name, it's a skin fungus, not a worm, and it makes a circular, red, itchy rash. It spreads through contact with infected people, pets, or surfaces." },
        { "Athlete's Foot", "A fungus that thrives in warm, damp places like sweaty shoes and causes itchy, peeling skin between the toes. Keeping your feet dry and changing socks often helps prevent it." },
        { "Candida", "A yeast that normally lives harmlessly in your mouth, gut, and skin. It can overgrow and cause infections like thrush when antibiotics or a weakened immune system upset the balance." },
        { "Aspergillus", "A common mold found in soil and decaying plants, whose spores most people breathe in every day without harm. In people with weakened immunity or lung disease, it can cause serious lung infections." },
        { "Histoplasmosis", "A fungus that grows in soil enriched by bird or bat droppings, and people get sick by inhaling its spores. Many cases are mild and flu-like, but it can become severe in people with weak immune systems." },
        { "Sporotrichosis", "Nicknamed 'rose gardener's disease,' it's caused by a fungus in soil and plants that enters through a cut or thorn prick. It causes slow-growing bumps and sores on the skin." },
        { "Cryptococcus", "A fungus found in soil and bird droppings that is inhaled and usually causes no problems in healthy people. In people with weakened immunity, it can spread to the brain and cause meningitis." },
        { "Mucormycosis", "A rare but dangerous infection caused by molds, mostly affecting people with diabetes or weakened immune systems. It can spread rapidly through the sinuses to the brain, so it needs urgent treatment." },
        { "Pinworm", "Tiny worms that live in the intestines and lay eggs around the anus at night, causing itching. They spread when eggs are swallowed from hands or surfaces, which is why handwashing matters." },
        { "Giardia", "A microscopic parasite found in contaminated water that causes diarrhea, cramps, and greasy stools. It is a common risk for hikers who drink untreated stream water." },
        { "Tapeworm", "A long, flat worm that lives in the intestines, usually after eating undercooked beef, pork, or fish containing its larvae. It often causes mild symptoms, though some types can spread into other tissues." },
        { "Ascaris", "A large roundworm whose eggs spread through soil contaminated with feces. Its larvae travel through the lungs before settling in the intestines, and it is one of the most common human worm infections worldwide." },
        { "Malaria", "Caused by Plasmodium, a single-celled parasite spread by Anopheles mosquitoes. It invades the liver and red blood cells, causing cycles of fever and chills, and can be fatal without treatment." },
        { "Pollen", "A fine powder released by plants that is harmless in itself, but some immune systems mistake it for a threat. The result is sneezing, itchy eyes, and a runny nose, known as hay fever." },
        { "Dust Mites", "Microscopic creatures that live in bedding, carpets, and upholstery. It's their droppings, not the mites themselves, that trigger allergies and asthma." },
        { "Pet Dander", "Tiny flakes of skin, along with proteins from saliva and urine, shed by animals like cats and dogs. They float in the air and cling to fabric, triggering sneezing and itchy eyes in sensitive people." },
        { "Mold Spores", "Tiny airborne particles released by mold growing in damp places. Breathing them in can set off allergy and asthma symptoms in sensitive people." },
        { "Peanut", "Peanut proteins are harmless to most people, but in an allergic person, the immune system reacts as if they were dangerous. This can cause hives, swelling, or a life-threatening reaction called anaphylaxis." }
    };

    private enum CodexPage
    {
        None,
        ConceptCards,
        Pathogens,
        CellUnits,
        Gameplay
    }

    private sealed class CategoryDefinition
    {
        public readonly InfectionPathogenType Type;
        public readonly string Label;
        public readonly string IconResourcePath;

        public CategoryDefinition(InfectionPathogenType type, string label, string iconResourcePath)
        {
            Type = type;
            Label = label;
            IconResourcePath = iconResourcePath;
        }
    }

    private sealed class FloatingConceptCard
    {
        public RectTransform IconRect;
        public Image IconImage;
        public RectTransform GlowRect;
        public Image GlowImage;
        public Vector3 WorldPosition;
    }

    private RectTransform canvasRect;
    private GameObject rootObject;
    private GameObject openBlinkObject;
    private Image openBlinkImage;
    private RectTransform titleRect;
    private TextMeshProUGUI titleLabel;
    private RectTransform conceptPageRoot;
    private RectTransform pathogenPageRoot;
    private RectTransform cellUnitsPageRoot;
    private RectTransform gameplayPageRoot;
    private CodexCellUnitsPageUI cellUnitsPageUI;
    private CodexGameplayPageUI gameplayPageUI;
    private RectTransform modalRoot;
    private TextMeshProUGUI modalMessageLabel;
    private Button conceptTabButton;
    private Button pathogenTabButton;
    private Button cellUnitsTabButton;
    private Button gameplayTabButton;
    private Button mainCloseButton;
    private Image conceptTabBackground;
    private Image pathogenTabBackground;
    private Image cellUnitsTabBackground;
    private Image gameplayTabBackground;
    private TextMeshProUGUI pathogenProgressLabel;
    private CodexPage activePage;
    private InfectionPathogenType activePathogenCategoryType;
    private bool isPathogenDetailView;
    private bool transitionInProgress;
    private float canvasWidth;
    private float canvasHeight;
    private float sidebarWidth;
    private TMP_FontAsset codexFont;
    private RectTransform conceptModalRoot;
    private RectTransform conceptModalPanelRoot;
    private TextMeshProUGUI conceptModalTitleLabel;
    private TextMeshProUGUI conceptModalDescriptionLabel;
    private TextMeshProUGUI conceptModalActionLabel;
    private RectTransform conceptModalVideoButtonRect;
    private RectTransform conceptVideoPlayerViewRoot;
    private TextMeshProUGUI conceptVideoCardTitleLabel;
    private TextMeshProUGUI conceptVideoHeadingLabel;
    private VideoPlayer conceptVideoPlayer;
    private RawImage conceptVideoImage;
    private RenderTexture conceptVideoRenderTexture;
    private readonly Dictionary<string, FloatingConceptCard> floatingConceptCards = new Dictionary<string, FloatingConceptCard>();
    private string activeConceptCardId;
    private bool conceptModalIsCollectMode;
    private bool conceptCardFlightInProgress;
    private CameraScript cameraController;
    private PauseController pauseController;
    private InfectionIntelPopup infectionIntelPopup;

    /// <summary>Creates the full-screen Codex UI under the gameplay HUD canvas.</summary>
    public void Initialize(RectTransform targetCanvas)
    {
        canvasRect = targetCanvas;
        if (canvasRect == null)
            return;

        Transform existingRoot = canvasRect.Find(RootObjectName);
        if (existingRoot != null)
            Destroy(existingRoot.gameObject);

        canvasWidth = Mathf.Max(1f, canvasRect.rect.width);
        canvasHeight = Mathf.Max(1f, canvasRect.rect.height);
        sidebarWidth = Mathf.Clamp(canvasWidth * SidebarWidthRatio, 180f, 365f);
        codexFont = Resources.Load<TMP_FontAsset>("BankGothicMediumSDF");
        if (codexFont == null)
            codexFont = TMP_Settings.defaultFontAsset;

        rootObject = new GameObject(RootObjectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        rootObject.transform.SetParent(canvasRect, false);
        RectTransform rootRect = rootObject.GetComponent<RectTransform>();
        SetFullRect(rootRect);
        Image background = rootObject.GetComponent<Image>();
        background.color = ScreenBackgroundColor;
        background.raycastTarget = true;

        CreateSidebar(rootRect);
        CreateTitle(rootRect);
        CreatePageRoots(rootRect);
        CreateNavigationButtons(rootRect);
        CreateMainCloseButton(rootRect);
        CreateLockedMessageModal(rootRect);
        CreateInnateConceptModal(canvasRect);
        DrawSubtleBackgroundMarks(rootRect);

        rootObject.SetActive(false);
        CreateOpenBlinkOverlay();
        CodexProgress.InnateConceptCardPending -= HandleInnateConceptCardPending;
        CodexProgress.InnateConceptCardPending += HandleInnateConceptCardPending;
        CodexProgress.ApoptosisConceptCardPending -= HandleApoptosisConceptCardPending;
        CodexProgress.ApoptosisConceptCardPending += HandleApoptosisConceptCardPending;
        CodexProgress.PhagocytosisConceptCardPending -= HandlePhagocytosisConceptCardPending;
        CodexProgress.PhagocytosisConceptCardPending += HandlePhagocytosisConceptCardPending;
        CodexProgress.ExtracellularPathogensConceptCardPending -= HandleExtracellularPathogensConceptCardPending;
        CodexProgress.ExtracellularPathogensConceptCardPending += HandleExtracellularPathogensConceptCardPending;
        CodexProgress.IntracellularPathogensConceptCardPending -= HandleIntracellularPathogensConceptCardPending;
        CodexProgress.IntracellularPathogensConceptCardPending += HandleIntracellularPathogensConceptCardPending;
        CodexProgress.DendriticResearchConceptCardPending -= HandleDendriticResearchConceptCardPending;
        CodexProgress.DendriticResearchConceptCardPending += HandleDendriticResearchConceptCardPending;
        CodexProgress.AdaptiveImmuneSystemConceptCardPending -= HandleAdaptiveImmuneSystemConceptCardPending;
        CodexProgress.AdaptiveImmuneSystemConceptCardPending += HandleAdaptiveImmuneSystemConceptCardPending;
        CodexProgress.OpsonizationConceptCardPending -= HandleOpsonizationConceptCardPending;
        CodexProgress.OpsonizationConceptCardPending += HandleOpsonizationConceptCardPending;
        CodexProgress.HemostasisConceptCardPending -= HandleHemostasisConceptCardPending;
        CodexProgress.HemostasisConceptCardPending += HandleHemostasisConceptCardPending;
        CodexProgress.PhysicalBarriersConceptCardPending -= HandlePhysicalBarriersConceptCardPending;
        CodexProgress.PhysicalBarriersConceptCardPending += HandlePhysicalBarriersConceptCardPending;
        activePage = CodexPage.None;
        UpdateTitleAndTabs();
        if (CodexProgress.IsInnateConceptCardPending)
            ShowPendingConceptCard(InnateConceptCardId, CodexProgress.InnateConceptCardWorldPosition);
        if (CodexProgress.IsApoptosisConceptCardPending)
            ShowPendingConceptCard(ApoptosisConceptCardId, CodexProgress.ApoptosisConceptCardWorldPosition);
        if (CodexProgress.IsPhagocytosisConceptCardPending)
            ShowPendingConceptCard(PhagocytosisConceptCardId, CodexProgress.PhagocytosisConceptCardWorldPosition);
        if (CodexProgress.IsExtracellularPathogensConceptCardPending)
            ShowPendingConceptCard(ExtracellularPathogensConceptCardId, CodexProgress.ExtracellularPathogensConceptCardWorldPosition);
        if (CodexProgress.IsIntracellularPathogensConceptCardPending)
            ShowPendingConceptCard(IntracellularPathogensConceptCardId, CodexProgress.IntracellularPathogensConceptCardWorldPosition);
        if (CodexProgress.IsDendriticResearchConceptCardPending)
            ShowPendingConceptCard(DendriticResearchConceptCardId, CodexProgress.DendriticResearchConceptCardWorldPosition);
        if (CodexProgress.IsAdaptiveImmuneSystemConceptCardPending)
            ShowPendingConceptCard(AdaptiveImmuneSystemConceptCardId, CodexProgress.AdaptiveImmuneSystemConceptCardWorldPosition);
        if (CodexProgress.IsOpsonizationConceptCardPending)
            ShowPendingConceptCard(OpsonizationConceptCardId, CodexProgress.OpsonizationConceptCardWorldPosition);
        if (CodexProgress.IsHemostasisConceptCardPending)
            ShowPendingConceptCard(HemostasisConceptCardId, CodexProgress.HemostasisConceptCardWorldPosition);
        if (CodexProgress.IsPhysicalBarriersConceptCardPending)
            ShowPendingConceptCard(PhysicalBarriersConceptCardId, CodexProgress.PhysicalBarriersConceptCardWorldPosition);
    }

    private void UpdateConceptVideoPlayButtonPulse()
    {
        if (conceptModalVideoButtonRect == null)
            return;

        bool shouldPulse = conceptModalRoot != null && conceptModalRoot.gameObject.activeSelf &&
            conceptModalPanelRoot != null && conceptModalPanelRoot.gameObject.activeSelf;
        float scale = shouldPulse
            ? 1f + Mathf.Sin(Time.unscaledTime * ConceptVideoPlayButtonPulseSpeed) * ConceptVideoPlayButtonPulseAmount
            : 1f;
        conceptModalVideoButtonRect.localScale = Vector3.one * scale;
    }

    private void Update()
    {
        if (TutorialConfig.IsTutorialModeActive)
        {
            foreach (FloatingConceptCard card in floatingConceptCards.Values)
            {
                if (card == null)
                    continue;
                if (card.IconRect != null)
                    card.IconRect.gameObject.SetActive(false);
                if (card.GlowRect != null)
                    card.GlowRect.gameObject.SetActive(false);
            }
            return;
        }

        UpdateConceptVideoPlayButtonPulse();
        bool overlaysOpen = AreConceptCardOverlaysOpen();
        if (overlaysOpen)
        {
            HideFloatingConceptCards();
            return;
        }

        if (conceptCardFlightInProgress)
            return;

        bool isConceptModalOpen = conceptModalRoot != null && conceptModalRoot.gameObject.activeSelf;
        foreach (KeyValuePair<string, FloatingConceptCard> entry in floatingConceptCards)
        {
            FloatingConceptCard card = entry.Value;
            bool isPending = IsConceptCardPending(entry.Key);
            bool shouldShow = isPending && !isConceptModalOpen && IsConceptCardLayerSelected(entry.Key);
            if (card.IconRect.gameObject.activeSelf != shouldShow)
            {
                card.IconRect.gameObject.SetActive(shouldShow);
                card.GlowRect.gameObject.SetActive(shouldShow);
            }
            if (!shouldShow)
                continue;

            UpdateFloatingConceptCardPosition(card);
            float pulse = 1f + Mathf.Sin(Time.unscaledTime * ConceptDiscoveryPulseSpeed) * ConceptDiscoveryPulseAmount;
            card.IconRect.localScale = Vector3.one * pulse;
            float glowPulse = 1f + Mathf.Sin(Time.unscaledTime * ConceptDiscoveryPulseSpeed) * ConceptCardGlowPulseAmount;
            card.GlowRect.localScale = Vector3.one * glowPulse;
            Color glowColor = card.GlowImage.color;
            glowColor.a = ConceptCardGlowAlpha * (0.65f + 0.35f * (0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * ConceptDiscoveryPulseSpeed)));
            card.GlowImage.color = glowColor;
            Color iconColor = card.IconImage.color;
            iconColor.a = 0.82f + 0.18f * (0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * ConceptDiscoveryPulseSpeed));
            card.IconImage.color = iconColor;
        }
    }

    private bool AreConceptCardOverlaysOpen()
    {
        if (rootObject != null && rootObject.activeInHierarchy)
            return true;

        if (AdaptiveResponsePopup.IsPopupVisible || WoundBreachQtePopupUI.IsAnyVisible || Time.timeScale <= 0f)
            return true;

        if (pauseController == null)
            pauseController = FindFirstObjectByType<PauseController>();
        if (pauseController != null && pauseController.IsPaused)
            return true;

        if (infectionIntelPopup == null)
            infectionIntelPopup = FindFirstObjectByType<InfectionIntelPopup>();
        return infectionIntelPopup != null && infectionIntelPopup.IsOpen;
    }

    private void HideFloatingConceptCards()
    {
        foreach (FloatingConceptCard card in floatingConceptCards.Values)
        {
            if (card == null)
                continue;

            if (card.IconRect != null)
                card.IconRect.gameObject.SetActive(false);
            if (card.GlowRect != null)
                card.GlowRect.gameObject.SetActive(false);
        }
    }

    private bool IsConceptCardPending(string conceptCardId)
    {
        if (conceptCardId == InnateConceptCardId)
            return CodexProgress.IsInnateConceptCardPending;
        if (conceptCardId == ApoptosisConceptCardId)
            return CodexProgress.IsApoptosisConceptCardPending;
        if (conceptCardId == PhagocytosisConceptCardId)
            return CodexProgress.IsPhagocytosisConceptCardPending;
        if (conceptCardId == ExtracellularPathogensConceptCardId)
            return CodexProgress.IsExtracellularPathogensConceptCardPending;
        if (conceptCardId == IntracellularPathogensConceptCardId)
            return CodexProgress.IsIntracellularPathogensConceptCardPending;
        if (conceptCardId == DendriticResearchConceptCardId)
            return CodexProgress.IsDendriticResearchConceptCardPending;
        if (conceptCardId == AdaptiveImmuneSystemConceptCardId)
            return CodexProgress.IsAdaptiveImmuneSystemConceptCardPending;
        if (conceptCardId == OpsonizationConceptCardId)
            return CodexProgress.IsOpsonizationConceptCardPending;
        if (conceptCardId == HemostasisConceptCardId)
            return CodexProgress.IsHemostasisConceptCardPending;
        return conceptCardId == PhysicalBarriersConceptCardId &&
            CodexProgress.IsPhysicalBarriersConceptCardPending;
    }

    private bool IsConceptCardUnlocked(string conceptCardId)
    {
        if (conceptCardId == InnateConceptCardId)
            return CodexProgress.IsInnateConceptCardUnlocked;
        if (conceptCardId == ApoptosisConceptCardId)
            return CodexProgress.IsApoptosisConceptCardUnlocked;
        if (conceptCardId == PhagocytosisConceptCardId)
            return CodexProgress.IsPhagocytosisConceptCardUnlocked;
        if (conceptCardId == ExtracellularPathogensConceptCardId)
            return CodexProgress.IsExtracellularPathogensConceptCardUnlocked;
        if (conceptCardId == IntracellularPathogensConceptCardId)
            return CodexProgress.IsIntracellularPathogensConceptCardUnlocked;
        if (conceptCardId == DendriticResearchConceptCardId)
            return CodexProgress.IsDendriticResearchConceptCardUnlocked;
        if (conceptCardId == AdaptiveImmuneSystemConceptCardId)
            return CodexProgress.IsAdaptiveImmuneSystemConceptCardUnlocked;
        if (conceptCardId == OpsonizationConceptCardId)
            return CodexProgress.IsOpsonizationConceptCardUnlocked;
        if (conceptCardId == HemostasisConceptCardId)
            return CodexProgress.IsHemostasisConceptCardUnlocked;
        return conceptCardId == PhysicalBarriersConceptCardId &&
            CodexProgress.IsPhysicalBarriersConceptCardUnlocked;
    }

    private string GetConceptCardTitle(string conceptCardId)
    {
        if (conceptCardId == ApoptosisConceptCardId)
            return ApoptosisConceptCardTitle;
        if (conceptCardId == PhagocytosisConceptCardId)
            return PhagocytosisConceptCardTitle;
        if (conceptCardId == ExtracellularPathogensConceptCardId)
            return ExtracellularPathogensConceptCardTitle;
        if (conceptCardId == IntracellularPathogensConceptCardId)
            return IntracellularPathogensConceptCardTitle;
        if (conceptCardId == DendriticResearchConceptCardId)
            return DendriticResearchConceptCardTitle;
        if (conceptCardId == AdaptiveImmuneSystemConceptCardId)
            return AdaptiveImmuneSystemConceptCardTitle;
        if (conceptCardId == OpsonizationConceptCardId)
            return OpsonizationConceptCardTitle;
        if (conceptCardId == HemostasisConceptCardId)
            return HemostasisConceptCardTitle;
        if (conceptCardId == PhysicalBarriersConceptCardId)
            return PhysicalBarriersConceptCardTitle;
        return InnateConceptCardTitle;
    }

    private string GetConceptCardDescription(string conceptCardId)
    {
        if (conceptCardId == ApoptosisConceptCardId)
            return ApoptosisConceptCardDescription;
        if (conceptCardId == PhagocytosisConceptCardId)
            return PhagocytosisConceptCardDescription;
        if (conceptCardId == ExtracellularPathogensConceptCardId)
            return ExtracellularPathogensConceptCardDescription;
        if (conceptCardId == IntracellularPathogensConceptCardId)
            return IntracellularPathogensConceptCardDescription;
        if (conceptCardId == DendriticResearchConceptCardId)
            return DendriticResearchConceptCardDescription;
        if (conceptCardId == AdaptiveImmuneSystemConceptCardId)
            return AdaptiveImmuneSystemConceptCardDescription;
        if (conceptCardId == OpsonizationConceptCardId)
            return OpsonizationConceptCardDescription;
        if (conceptCardId == HemostasisConceptCardId)
            return HemostasisConceptCardDescription;
        if (conceptCardId == PhysicalBarriersConceptCardId)
            return PhysicalBarriersConceptCardDescription;
        return InnateConceptCardDescription;
    }

    private void ClaimConceptCard(string conceptCardId)
    {
        if (conceptCardId == ApoptosisConceptCardId)
            CodexProgress.ClaimApoptosisConceptCard();
        else if (conceptCardId == PhagocytosisConceptCardId)
            CodexProgress.ClaimPhagocytosisConceptCard();
        else if (conceptCardId == ExtracellularPathogensConceptCardId)
            CodexProgress.ClaimExtracellularPathogensConceptCard();
        else if (conceptCardId == IntracellularPathogensConceptCardId)
            CodexProgress.ClaimIntracellularPathogensConceptCard();
        else if (conceptCardId == DendriticResearchConceptCardId)
            CodexProgress.ClaimDendriticResearchConceptCard();
        else if (conceptCardId == AdaptiveImmuneSystemConceptCardId)
            CodexProgress.ClaimAdaptiveImmuneSystemConceptCard();
        else if (conceptCardId == OpsonizationConceptCardId)
            CodexProgress.ClaimOpsonizationConceptCard();
        else if (conceptCardId == HemostasisConceptCardId)
            CodexProgress.ClaimHemostasisConceptCard();
        else if (conceptCardId == PhysicalBarriersConceptCardId)
            CodexProgress.ClaimPhysicalBarriersConceptCard();
        else
            CodexProgress.ClaimInnateConceptCard();
    }

    private bool IsCirculatoryLayerSelected()
    {
        if (cameraController == null)
            cameraController = FindFirstObjectByType<CameraScript>();

        return cameraController != null && cameraController.SelectedLayer == CirculatoryLayerNumber;
    }

    private bool IsConceptCardLayerSelected(string conceptCardId)
    {
        if (conceptCardId != PhysicalBarriersConceptCardId)
            return IsCirculatoryLayerSelected();

        if (cameraController == null)
            cameraController = FindFirstObjectByType<CameraScript>();
        if (cameraController == null)
            return false;

        int cardLayer = CodexProgress.PhysicalBarriersConceptCardLayerNumber;
        return (cardLayer == DigestiveBarrierLayerNumber || cardLayer == RespiratoryBarrierLayerNumber) &&
            cameraController.SelectedLayer == cardLayer;
    }

    private void OnDestroy()
    {
        CodexProgress.InnateConceptCardPending -= HandleInnateConceptCardPending;
        CodexProgress.ApoptosisConceptCardPending -= HandleApoptosisConceptCardPending;
        CodexProgress.PhagocytosisConceptCardPending -= HandlePhagocytosisConceptCardPending;
        CodexProgress.ExtracellularPathogensConceptCardPending -= HandleExtracellularPathogensConceptCardPending;
        CodexProgress.IntracellularPathogensConceptCardPending -= HandleIntracellularPathogensConceptCardPending;
        CodexProgress.DendriticResearchConceptCardPending -= HandleDendriticResearchConceptCardPending;
        CodexProgress.AdaptiveImmuneSystemConceptCardPending -= HandleAdaptiveImmuneSystemConceptCardPending;
        CodexProgress.OpsonizationConceptCardPending -= HandleOpsonizationConceptCardPending;
        CodexProgress.HemostasisConceptCardPending -= HandleHemostasisConceptCardPending;
        CodexProgress.PhysicalBarriersConceptCardPending -= HandlePhysicalBarriersConceptCardPending;
        StopConceptCardVideo();
        if (conceptVideoPlayer != null)
        {
            conceptVideoPlayer.prepareCompleted -= HandleConceptVideoPrepared;
            conceptVideoPlayer.errorReceived -= HandleConceptVideoError;
            Destroy(conceptVideoPlayer);
        }
        if (conceptVideoRenderTexture != null)
        {
            conceptVideoRenderTexture.Release();
            Destroy(conceptVideoRenderTexture);
        }
    }

    /// <summary>Opens the Codex on its landing view and blocks input to the HUD beneath it.</summary>
    public void Open()
    {
        if (TutorialConfig.IsTutorialModeActive)
            return;
        if (rootObject == null)
            Initialize(canvasRect);
        if (rootObject == null || rootObject.activeSelf || transitionInProgress)
            return;

        StartCoroutine(OpenAfterBlink());
    }

    private IEnumerator OpenAfterBlink()
    {
        transitionInProgress = true;
        if (openBlinkObject != null && openBlinkImage != null)
        {
            openBlinkObject.SetActive(true);
            openBlinkObject.transform.SetAsLastSibling();
            openBlinkImage.color = new Color(0.55f, 0.97f, 1f, OpenBlinkOpacity);
            yield return new WaitForSecondsRealtime(OpenBlinkDuration);

            Color transparentBlink = openBlinkImage.color;
            transparentBlink.a = 0f;
            openBlinkImage.color = transparentBlink;
            yield return new WaitForSecondsRealtime(OpenBlinkSettleDuration);
            openBlinkObject.SetActive(false);
        }

        ShowCodexMenu();
        transitionInProgress = false;
    }

    private void ShowCodexMenu()
    {
        HideLockedMessage();
        CodexProgress.MarkPathogenDiscoveriesRead();
        SetPage(CodexPage.None);
        rootObject.SetActive(true);
        rootObject.transform.SetAsLastSibling();
    }

    private void CreateOpenBlinkOverlay()
    {
        Transform existingBlink = canvasRect.Find("CodexOpenBlink");
        if (existingBlink != null)
            Destroy(existingBlink.gameObject);

        openBlinkObject = CreateImageObject("CodexOpenBlink", canvasRect);
        RectTransform blinkRect = openBlinkObject.GetComponent<RectTransform>();
        SetFullRect(blinkRect);
        openBlinkImage = openBlinkObject.GetComponent<Image>();
        openBlinkImage.color = new Color(0.55f, 0.97f, 1f, 0f);
        openBlinkImage.raycastTarget = false;
        openBlinkObject.SetActive(false);
    }

    private void CreateSidebar(RectTransform parent)
    {
        GameObject sidebarObject = CreateImageObject("Codex Sidebar", parent);
        RectTransform sidebarRect = sidebarObject.GetComponent<RectTransform>();
        sidebarRect.anchorMin = new Vector2(0f, 0f);
        sidebarRect.anchorMax = new Vector2(0f, 1f);
        sidebarRect.pivot = new Vector2(0f, 0.5f);
        sidebarRect.anchoredPosition = Vector2.zero;
        sidebarRect.sizeDelta = new Vector2(sidebarWidth, 0f);
        Image sidebarImage = sidebarObject.GetComponent<Image>();
        sidebarImage.color = SidebarBackgroundColor;
        sidebarImage.raycastTarget = false;

        for (int index = 0; index < 8; index++)
        {
            GameObject dividerObject = CreateImageObject("Codex Sidebar Segment " + index, parent);
            RectTransform dividerRect = dividerObject.GetComponent<RectTransform>();
            SetTopLeftRect(dividerRect, sidebarWidth - 18f, index * canvasHeight / 8f, 16f,
                Mathf.Max(42f, canvasHeight / 8f - 18f));
            Image divider = dividerObject.GetComponent<Image>();
            divider.color = DividerColor;
            divider.raycastTarget = false;
        }
    }

    private void CreateTitle(RectTransform parent)
    {
        titleLabel = CreateText("Codex Title", parent, "CODEX", 38f, AvailableTextColor,
            TextAlignmentOptions.Center, FontStyles.Bold, 1.8f);
        titleRect = titleLabel.rectTransform;
        SetTopLeftRect(titleRect, 30f, 0f, 250f, 58f);
    }

    private void CreatePageRoots(RectTransform parent)
    {
        conceptPageRoot = CreateRectObject("Concept Cards Page", parent);
        conceptPageRoot.anchorMin = Vector2.zero;
        conceptPageRoot.anchorMax = Vector2.one;
        conceptPageRoot.offsetMin = Vector2.zero;
        conceptPageRoot.offsetMax = Vector2.zero;
        conceptPageRoot.gameObject.SetActive(false);

        pathogenPageRoot = CreateRectObject("Pathogens Page", parent);
        pathogenPageRoot.anchorMin = Vector2.zero;
        pathogenPageRoot.anchorMax = Vector2.one;
        pathogenPageRoot.offsetMin = Vector2.zero;
        pathogenPageRoot.offsetMax = Vector2.zero;
        pathogenPageRoot.gameObject.SetActive(false);

        cellUnitsPageRoot = CreatePageRoot("Cell Units Page", parent);
        cellUnitsPageUI = cellUnitsPageRoot.gameObject.AddComponent<CodexCellUnitsPageUI>();
        cellUnitsPageUI.Initialize(cellUnitsPageRoot, canvasWidth, canvasHeight, sidebarWidth);

        gameplayPageRoot = CreatePageRoot("Gameplay Page", parent);
        gameplayPageUI = gameplayPageRoot.gameObject.AddComponent<CodexGameplayPageUI>();
        gameplayPageUI.Initialize(gameplayPageRoot, canvasWidth, canvasHeight, sidebarWidth);
    }

    private RectTransform CreatePageRoot(string objectName, Transform parent)
    {
        RectTransform pageRoot = CreateRectObject(objectName, parent);
        pageRoot.anchorMin = Vector2.zero;
        pageRoot.anchorMax = Vector2.one;
        pageRoot.offsetMin = Vector2.zero;
        pageRoot.offsetMax = Vector2.zero;
        pageRoot.gameObject.SetActive(false);
        return pageRoot;
    }

    private void CreateNavigationButtons(RectTransform parent)
    {
        float tabWidth = Mathf.Max(148f, sidebarWidth - 48f);
        float slotHeight = canvasHeight / 4f;
        float tabHeight = Mathf.Min(180f, slotHeight * 0.86f);
        float topInset = (slotHeight - tabHeight) * 0.5f;
        conceptTabButton = CreateNavigationButton(parent, "Concept Cards Tab", "CONCEPT CARDS",
            ConceptCardIconResourcePath, 20f, topInset, tabWidth, tabHeight,
            out conceptTabBackground, () => SetPage(CodexPage.ConceptCards));
        pathogenTabButton = CreateNavigationButton(parent, "Pathogens Tab", "PATHOGENS",
            PathogenTabIconResourcePath, 20f, slotHeight + topInset, tabWidth, tabHeight,
            out pathogenTabBackground, () => SetPage(CodexPage.Pathogens));
        cellUnitsTabButton = CreateNavigationButton(parent, "Cell Units Tab", "CELL UNITS",
            CellUnitsTabIconResourcePath, 20f, slotHeight * 2f + topInset, tabWidth, tabHeight,
            out cellUnitsTabBackground, () => SetPage(CodexPage.CellUnits));
        gameplayTabButton = CreateNavigationButton(parent, "Gameplay Tab", "GAMEPLAY",
            GameplayTabIconResourcePath, 20f, slotHeight * 3f + topInset, tabWidth, tabHeight,
            out gameplayTabBackground, () => SetPage(CodexPage.Gameplay));
    }

    private Button CreateNavigationButton(RectTransform parent, string objectName, string label,
        string iconResourcePath, float x, float y, float width, float height, out Image buttonBackground,
        UnityEngine.Events.UnityAction onClick)
    {
        GameObject buttonObject = new GameObject(objectName,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        SetTopLeftRect(buttonRect, x, y, width, height);

        buttonBackground = buttonObject.GetComponent<Image>();
        buttonBackground.color = Color.clear;
        buttonBackground.raycastTarget = true;

        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = buttonBackground;
        button.transition = Selectable.Transition.ColorTint;
        button.colors = CreateButtonColors(Color.clear, new Color(0.03f, 0.48f, 0.50f, 0.22f));
        button.onClick.AddListener(onClick);

        Image icon = CreateChildImage(buttonRect, "Icon", iconResourcePath);
        RectTransform iconRect = icon.rectTransform;
        float iconHeight = height - 44f;
        float iconWidth = Mathf.Min(width - 42f, iconResourcePath == PathogenTabIconResourcePath ? iconHeight * 1.65f : iconHeight);
        SetTopLeftRect(iconRect, (width - iconWidth) * 0.5f, 0f, iconWidth, iconHeight);
        icon.preserveAspect = true;
        icon.raycastTarget = false;

        TextMeshProUGUI labelText = CreateText("Label", buttonRect, label, 20f, AvailableTextColor,
            TextAlignmentOptions.Center, FontStyles.Bold, 0.8f);
        SetTopLeftRect(labelText.rectTransform, 4f, height - 40f, width - 8f, 34f);
        if (objectName == "Pathogens Tab")
        {
            SetTopLeftRect(labelText.rectTransform, 4f, height - 75f, width - 8f, 27f);
            pathogenProgressLabel = CreateText("Pathogen Discovery Count", buttonRect, string.Empty,
                16.5f, AccentColor, TextAlignmentOptions.Center, FontStyles.Bold, 0.4f);
            SetTopLeftRect(pathogenProgressLabel.rectTransform, 4f, height - 44f, width - 8f, 28f);
            UpdatePathogenProgressLabel();
        }
        return button;
    }

    private void CreateMainCloseButton(RectTransform parent)
    {
        float buttonWidth = Mathf.Clamp(canvasWidth * 0.14f, 176f, 264f);
        float buttonHeight = Mathf.Clamp(canvasHeight * 0.06f, 52f, 72f);
        float x = canvasWidth - buttonWidth - 40f;
        float y = canvasHeight - buttonHeight - 32f;
        mainCloseButton = CreateButton(parent, "Codex Close Button", x, y, buttonWidth, buttonHeight,
            CloseButtonColor, null, HandleMainCloseButton, Color.white, FontStyles.Bold, 1.2f);
        SetButtonLabel(mainCloseButton, "CLOSE", 19f, Color.white);
    }

    private void CreateLockedMessageModal(RectTransform parent)
    {
        GameObject modalObject = new GameObject("Codex Locked Message", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        modalObject.transform.SetParent(parent, false);
        modalRoot = modalObject.GetComponent<RectTransform>();
        SetFullRect(modalRoot);
        Image dimmer = modalObject.GetComponent<Image>();
        dimmer.color = new Color(0f, 0.025f, 0.035f, 0.30f);
        dimmer.raycastTarget = true;

        float panelWidth = Mathf.Min(canvasWidth * 0.72f, canvasWidth - sidebarWidth - 60f);
        float panelHeight = Mathf.Min(270f, canvasHeight * 0.36f);
        GameObject panelObject = CreateImageObject("Locked Message Panel", modalRoot);
        RectTransform panelRect = panelObject.GetComponent<RectTransform>();
        SetTopLeftRect(panelRect, sidebarWidth + (canvasWidth - sidebarWidth - panelWidth) * 0.5f,
            (canvasHeight - panelHeight) * 0.5f, panelWidth, panelHeight);
        panelObject.GetComponent<Image>().color = new Color(0.005f, 0.30f, 0.38f, 0.95f);
        panelObject.GetComponent<Image>().raycastTarget = true;

        modalMessageLabel = CreateText("Locked Message", panelRect, string.Empty, 34f, AvailableTextColor,
            TextAlignmentOptions.Center, FontStyles.Bold, 1.1f);
        SetTopLeftRect(modalMessageLabel.rectTransform, 28f, 30f, panelWidth - 56f, panelHeight - 112f);
        modalMessageLabel.enableAutoSizing = true;
        modalMessageLabel.richText = true;
        modalMessageLabel.textWrappingMode = TextWrappingModes.Normal;
        modalMessageLabel.lineSpacing = 6f;
        modalMessageLabel.fontSizeMin = 20f;
        modalMessageLabel.fontSizeMax = 36f;

        float closeWidth = Mathf.Clamp(panelWidth * 0.17f, 150f, 200f);
        float closeHeight = 76f;
        Button closeButton = CreateButton(panelRect, "Locked Message Close Button",
            (panelWidth - closeWidth) * 0.5f, panelHeight - closeHeight - 4f,
            closeWidth, closeHeight, CloseButtonColor, null, HideLockedMessage,
            Color.white, FontStyles.Bold, 1.1f);
        SetButtonLabel(closeButton, "CLOSE", 25f, Color.white);
        modalRoot.gameObject.SetActive(false);
    }

    private void CreateInnateConceptModal(RectTransform parent)
    {
        GameObject modalObject = CreateImageObject("Innate Concept Card Detail", parent);
        conceptModalRoot = modalObject.GetComponent<RectTransform>();
        SetFullRect(conceptModalRoot);
        Image dimmer = modalObject.GetComponent<Image>();
        dimmer.color = ConceptModalDimColor;
        dimmer.raycastTarget = true;

        float panelWidth = Mathf.Min(InnateConceptPanelMaxWidth,
            canvasWidth - InnateConceptPanelEdgePadding * 2f,
            canvasWidth * InnateConceptPanelWidthRatio);
        float panelHeight = Mathf.Min(InnateConceptPanelMaxHeight,
            canvasHeight - InnateConceptPanelEdgePadding * 2f,
            canvasHeight * InnateConceptPanelHeightRatio);
        float panelX = (canvasWidth - panelWidth) * 0.5f;
        float panelY = (canvasHeight - panelHeight) * 0.5f;
        GameObject panelObject = CreateImageObject("Innate Concept Card Panel", conceptModalRoot);
        RectTransform panelRect = panelObject.GetComponent<RectTransform>();
        SetTopLeftRect(panelRect, panelX, panelY, panelWidth, panelHeight);
        Image panelImage = panelObject.GetComponent<Image>();
        panelImage.color = ConceptModalBackgroundColor;
        panelImage.raycastTarget = true;

        float contentPadding = Mathf.Clamp(panelWidth * 0.035f, 28f, 44f);
        conceptModalPanelRoot = panelRect;
        Image cardIcon = CreateChildImage(panelRect, "Innate Concept Card Icon", ConceptCardIconResourcePath);
        SetTopLeftRect(cardIcon.rectTransform, (panelWidth - 90f) * 0.5f, 18f, 90f, 90f);
        cardIcon.preserveAspect = true;

        conceptModalTitleLabel = CreateText("Innate Concept Card Title", panelRect, InnateConceptCardTitle,
            38f, AvailableTextColor, TextAlignmentOptions.Center, FontStyles.Bold, 1.8f);
        SetTopLeftRect(conceptModalTitleLabel.rectTransform, 0f, 112f, panelWidth, 56f);
        conceptModalTitleLabel.enableAutoSizing = true;
        conceptModalTitleLabel.fontSizeMin = 24f;
        conceptModalTitleLabel.fontSizeMax = 38f;

        GameObject accentObject = CreateImageObject("Innate Concept Card Accent", panelRect);
        SetTopLeftRect(accentObject.GetComponent<RectTransform>(), contentPadding, 180f, panelWidth - contentPadding * 2f, 3f);
        accentObject.GetComponent<Image>().color = ConceptModalAccentColor;

        float actionWidth = Mathf.Clamp(panelWidth * 0.20f, 180f, 230f);
        float actionHeight = Mathf.Clamp(canvasHeight * 0.09f, 64f, 82f);
        float playButtonSize = Mathf.Clamp(canvasHeight * ConceptVideoPlayButtonHeightRatio,
            ConceptVideoPlayButtonMinimumSize, ConceptVideoPlayButtonMaximumSize);
        float playButtonTop = panelHeight - actionHeight - playButtonSize - 18f -
            ConceptVideoPlayButtonVerticalLift;
        float descriptionHeight = Mathf.Max(52f, playButtonTop - 204f - 12f);

        conceptModalDescriptionLabel = CreateText("Innate Concept Card Description", panelRect,
            InnateConceptCardDescription, InnateConceptDescriptionFontSize, AvailableTextColor, TextAlignmentOptions.TopLeft,
            FontStyles.Normal, 0.7f);
        SetTopLeftRect(conceptModalDescriptionLabel.rectTransform, contentPadding, 204f,
            panelWidth - contentPadding * 2f, descriptionHeight);
        conceptModalDescriptionLabel.alignment = TextAlignmentOptions.Top;
        conceptModalDescriptionLabel.richText = true;
        conceptModalDescriptionLabel.textWrappingMode = TextWrappingModes.Normal;
        conceptModalDescriptionLabel.overflowMode = TextOverflowModes.Truncate;
        conceptModalDescriptionLabel.lineSpacing = 6f;

        Button conceptVideoButton = CreateButton(panelRect, "Concept Card Video Play Button",
            (panelWidth - playButtonSize) * 0.5f, playButtonTop, playButtonSize, playButtonSize,
            Color.clear, ConceptVideoPlayIconResourcePath, HandleConceptVideoButtonClicked,
            Color.white, FontStyles.Bold, 0f);
        conceptModalVideoButtonRect = conceptVideoButton.GetComponent<RectTransform>();

        Button actionButton = CreateButton(panelRect, "Innate Concept Card Action",
            (panelWidth - actionWidth) * 0.5f, panelHeight - actionHeight - 18f,
            actionWidth, actionHeight, new Color(0.015f, 0.40f, 0.41f, 1f), null,
            HandleConceptModalAction, Color.white, FontStyles.Bold, 0.9f);
        conceptModalActionLabel = CreateText("Innate Concept Card Action Label", actionButton.transform,
            "COLLECT", 23f, AvailableTextColor, TextAlignmentOptions.Center, FontStyles.Bold, 0.9f);
        SetFullRect(conceptModalActionLabel.rectTransform);
        CreateConceptVideoPlayerView(conceptModalRoot, panelX, panelY, panelWidth, panelHeight);
        conceptModalRoot.gameObject.SetActive(false);
    }

    private void CreateConceptVideoPlayerView(RectTransform modalRoot, float panelX, float panelY,
        float panelWidth, float panelHeight)
    {
        GameObject videoPanelObject = CreateImageObject("Concept Card Video Player", modalRoot);
        conceptVideoPlayerViewRoot = videoPanelObject.GetComponent<RectTransform>();
        SetTopLeftRect(conceptVideoPlayerViewRoot, panelX, panelY, panelWidth, panelHeight);
        Image panelBackground = videoPanelObject.GetComponent<Image>();
        panelBackground.color = ConceptModalBackgroundColor;
        panelBackground.raycastTarget = true;

        conceptVideoCardTitleLabel = CreateText("Concept Video Card Title", conceptVideoPlayerViewRoot,
            string.Empty, 27f, AvailableTextColor, TextAlignmentOptions.Center, FontStyles.Bold, 1.2f);
        SetTopLeftRect(conceptVideoCardTitleLabel.rectTransform, 12f, 18f, panelWidth - 24f, 42f);

        conceptVideoHeadingLabel = CreateText("Concept Video Heading", conceptVideoPlayerViewRoot,
            "VIDEO PLAYS HERE", 24f, AvailableTextColor, TextAlignmentOptions.Center, FontStyles.Bold, 0.8f);
        SetTopLeftRect(conceptVideoHeadingLabel.rectTransform, 12f, 62f, panelWidth - 24f, 38f);

        float framePadding = Mathf.Clamp(panelWidth * 0.025f, 18f, 32f);
        float frameHeight = Mathf.Max(120f, panelHeight - ConceptVideoPlayerFrameBottomPadding - ConceptVideoPlayerFrameTop);
        GameObject videoFrameObject = CreateImageObject("Concept Video Frame", conceptVideoPlayerViewRoot);
        SetTopLeftRect(videoFrameObject.GetComponent<RectTransform>(), framePadding, ConceptVideoPlayerFrameTop,
            panelWidth - framePadding * 2f, frameHeight);
        Image videoFrameBackground = videoFrameObject.GetComponent<Image>();
        videoFrameBackground.color = Color.black;
        videoFrameBackground.raycastTarget = false;

        GameObject videoImageObject = new GameObject("Concept Video Image",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
        videoImageObject.transform.SetParent(videoFrameObject.transform, false);
        RectTransform videoImageRect = videoImageObject.GetComponent<RectTransform>();
        videoImageRect.anchorMin = Vector2.zero;
        videoImageRect.anchorMax = Vector2.one;
        videoImageRect.offsetMin = Vector2.zero;
        videoImageRect.offsetMax = Vector2.zero;
        conceptVideoImage = videoImageObject.GetComponent<RawImage>();
        conceptVideoImage.raycastTarget = false;

        conceptVideoRenderTexture = new RenderTexture(ConceptVideoTextureWidth, ConceptVideoTextureHeight, 0,
            RenderTextureFormat.ARGB32)
        {
            name = "Concept Card Video Render Texture",
            useMipMap = false,
            autoGenerateMips = false
        };
        conceptVideoRenderTexture.Create();
        conceptVideoImage.texture = conceptVideoRenderTexture;

        conceptVideoPlayer = videoPanelObject.AddComponent<VideoPlayer>();
        conceptVideoPlayer.playOnAwake = false;
        conceptVideoPlayer.isLooping = true;
        conceptVideoPlayer.waitForFirstFrame = true;
        conceptVideoPlayer.skipOnDrop = true;
        conceptVideoPlayer.source = VideoSource.VideoClip;
        conceptVideoPlayer.renderMode = VideoRenderMode.RenderTexture;
        conceptVideoPlayer.targetTexture = conceptVideoRenderTexture;
        conceptVideoPlayer.aspectRatio = VideoAspectRatio.FitInside;
        conceptVideoPlayer.audioOutputMode = VideoAudioOutputMode.None;
        conceptVideoPlayer.prepareCompleted += HandleConceptVideoPrepared;
        conceptVideoPlayer.errorReceived += HandleConceptVideoError;

        float backButtonWidth = Mathf.Clamp(panelWidth * 0.19f, 150f, 205f);
        float backButtonHeight = Mathf.Clamp(canvasHeight * 0.075f, 58f, 72f);
        Button backButton = CreateButton(conceptVideoPlayerViewRoot, "Concept Video Back Button",
            panelWidth - backButtonWidth - 20f, panelHeight - backButtonHeight - 14f,
            backButtonWidth, backButtonHeight, CloseButtonColor, null, HandleConceptVideoBackToCard,
            Color.white, FontStyles.Bold, 0.9f);
        SetButtonLabel(backButton, "BACK TO CARD", 20f, Color.white);

        videoPanelObject.SetActive(false);
    }

    private void HandleInnateConceptCardPending(Vector3 worldPosition)
    {
        ShowPendingConceptCard(InnateConceptCardId, worldPosition);
    }

    private void HandleApoptosisConceptCardPending(Vector3 worldPosition)
    {
        ShowPendingConceptCard(ApoptosisConceptCardId, worldPosition);
    }

    private void HandlePhagocytosisConceptCardPending(Vector3 worldPosition)
    {
        ShowPendingConceptCard(PhagocytosisConceptCardId, worldPosition);
    }

    private void HandleExtracellularPathogensConceptCardPending(Vector3 worldPosition)
    {
        ShowPendingConceptCard(ExtracellularPathogensConceptCardId, worldPosition);
    }

    private void HandleIntracellularPathogensConceptCardPending(Vector3 worldPosition)
    {
        ShowPendingConceptCard(IntracellularPathogensConceptCardId, worldPosition);
    }

    private void HandleDendriticResearchConceptCardPending(Vector3 worldPosition)
    {
        ShowPendingConceptCard(DendriticResearchConceptCardId, worldPosition);
    }

    private void HandleAdaptiveImmuneSystemConceptCardPending(Vector3 worldPosition)
    {
        ShowPendingConceptCard(AdaptiveImmuneSystemConceptCardId, worldPosition);
    }

    private void HandleOpsonizationConceptCardPending(Vector3 worldPosition)
    {
        ShowPendingConceptCard(OpsonizationConceptCardId, worldPosition);
    }

    private void HandleHemostasisConceptCardPending(Vector3 worldPosition)
    {
        ShowPendingConceptCard(HemostasisConceptCardId, worldPosition);
    }

    private void HandlePhysicalBarriersConceptCardPending(Vector3 worldPosition)
    {
        ShowPendingConceptCard(PhysicalBarriersConceptCardId, worldPosition);
    }

    private void ShowPendingConceptCard(string conceptCardId, Vector3 worldPosition)
    {
        if (TutorialConfig.IsTutorialModeActive)
            return;

        FloatingConceptCard card = GetOrCreateFloatingConceptCard(conceptCardId);
        card.WorldPosition = worldPosition;
        if (conceptCardFlightInProgress)
            return;

        bool shouldShow = !AreConceptCardOverlaysOpen() && IsConceptCardLayerSelected(conceptCardId) &&
            (conceptModalRoot == null || !conceptModalRoot.gameObject.activeSelf);
        card.IconRect.gameObject.SetActive(shouldShow);
        card.GlowRect.gameObject.SetActive(shouldShow);
        if (shouldShow)
            UpdateFloatingConceptCardPosition(card);
    }

    private FloatingConceptCard GetOrCreateFloatingConceptCard(string conceptCardId)
    {
        if (floatingConceptCards.TryGetValue(conceptCardId, out FloatingConceptCard existingCard))
            return existingCard;

        GameObject glowObject = new GameObject(GetConceptCardTitle(conceptCardId) + " Glow",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        glowObject.transform.SetParent(canvasRect, false);
        RectTransform glowRect = glowObject.GetComponent<RectTransform>();
        SetCenteredRect(glowRect, new Vector2(ConceptDiscoveryIconSize, ConceptDiscoveryIconSize) * ConceptCardGlowSizeMultiplier);
        Image glowImage = glowObject.GetComponent<Image>();
        glowImage.sprite = GetConceptCardGlowSprite();
        glowImage.color = new Color(0.04f, 0.88f, 0.96f, ConceptCardGlowAlpha);
        glowImage.raycastTarget = false;
        glowObject.SetActive(false);

        GameObject iconObject = new GameObject("Floating " + GetConceptCardTitle(conceptCardId),
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        iconObject.transform.SetParent(canvasRect, false);
        RectTransform iconRect = iconObject.GetComponent<RectTransform>();
        SetCenteredRect(iconRect, new Vector2(ConceptDiscoveryIconSize, ConceptDiscoveryIconSize));
        Image iconImage = iconObject.GetComponent<Image>();
        iconImage.sprite = LoadIconSprite(ConceptCardIconResourcePath);
        iconImage.preserveAspect = true;
        iconImage.raycastTarget = true;
        Button discoveryButton = iconObject.GetComponent<Button>();
        discoveryButton.targetGraphic = iconImage;
        discoveryButton.transition = Selectable.Transition.None;
        discoveryButton.onClick.AddListener(() => HandlePendingConceptCardClicked(conceptCardId));
        iconObject.SetActive(false);

        FloatingConceptCard card = new FloatingConceptCard
        {
            IconRect = iconRect,
            IconImage = iconImage,
            GlowRect = glowRect,
            GlowImage = glowImage
        };
        floatingConceptCards.Add(conceptCardId, card);
        return card;
    }

    private static void SetCenteredRect(RectTransform rect, Vector2 size)
    {
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
    }

    private void HandlePendingConceptCardClicked(string conceptCardId)
    {
        if (TutorialConfig.IsTutorialModeActive)
            return;

        if (!IsConceptCardPending(conceptCardId) || !IsConceptCardLayerSelected(conceptCardId))
            return;

        ShowConceptCardModal(conceptCardId, true);
    }

    private Camera GetConceptCardProjectionCamera()
    {
        if (cameraController == null)
            cameraController = FindFirstObjectByType<CameraScript>();

        Camera layerCamera = cameraController != null ? cameraController.GetComponentInChildren<Camera>() : null;
        return layerCamera != null ? layerCamera : Camera.main;
    }

    private void UpdateFloatingConceptCardPosition(FloatingConceptCard card)
    {
        if (card == null || card.IconRect == null || card.GlowRect == null || canvasRect == null)
            return;

        Camera targetCamera = GetConceptCardProjectionCamera();
        if (targetCamera == null)
        {
            card.IconRect.anchoredPosition = Vector2.zero;
            card.GlowRect.anchoredPosition = Vector2.zero;
            return;
        }

        Vector3 screenPosition = targetCamera.WorldToScreenPoint(card.WorldPosition);
        if (screenPosition.z <= 0f)
            return;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect, screenPosition, null, out Vector2 localPosition))
        {
            localPosition.x += GetConceptCardHorizontalOffset(conceptCardIdFor(card));
            card.IconRect.anchoredPosition = localPosition;
            card.GlowRect.anchoredPosition = localPosition;
            card.GlowRect.SetAsLastSibling();
            card.IconRect.SetAsLastSibling();
        }
    }

    private string conceptCardIdFor(FloatingConceptCard targetCard)
    {
        foreach (KeyValuePair<string, FloatingConceptCard> entry in floatingConceptCards)
        {
            if (entry.Value == targetCard)
                return entry.Key;
        }

        return string.Empty;
    }

    private float GetConceptCardHorizontalOffset(string conceptCardId)
    {
        int pendingCardCount = 0;
        int pendingCardIndex = -1;
        if (CodexProgress.IsInnateConceptCardPending)
        {
            if (conceptCardId == InnateConceptCardId)
                pendingCardIndex = pendingCardCount;
            pendingCardCount++;
        }
        if (CodexProgress.IsApoptosisConceptCardPending)
        {
            if (conceptCardId == ApoptosisConceptCardId)
                pendingCardIndex = pendingCardCount;
            pendingCardCount++;
        }
        if (CodexProgress.IsPhagocytosisConceptCardPending)
        {
            if (conceptCardId == PhagocytosisConceptCardId)
                pendingCardIndex = pendingCardCount;
            pendingCardCount++;
        }

        if (pendingCardCount < 2 || pendingCardIndex < 0)
            return 0f;

        float centeredIndex = pendingCardIndex - (pendingCardCount - 1) * 0.5f;
        return centeredIndex * ConceptDiscoveryIconSize * 0.92f;
    }

    private static Sprite GetConceptCardGlowSprite()
    {
        if (conceptCardGlowSprite != null)
            return conceptCardGlowSprite;

        const int textureSize = 64;
        Texture2D glowTexture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false)
        {
            name = "ConceptCardSoftGlow",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };
        Color32[] pixels = new Color32[textureSize * textureSize];
        for (int y = 0; y < textureSize; y++)
        {
            for (int x = 0; x < textureSize; x++)
            {
                float normalizedX = (x + 0.5f) / textureSize * 2f - 1f;
                float normalizedY = (y + 0.5f) / textureSize * 2f - 1f;
                float radiusSquared = normalizedX * normalizedX + normalizedY * normalizedY;
                byte alpha = (byte)(Mathf.Clamp01(Mathf.Exp(-radiusSquared * 3.8f) * 255f));
                pixels[y * textureSize + x] = new Color32(255, 255, 255, alpha);
            }
        }

        glowTexture.SetPixels32(pixels);
        glowTexture.Apply(false, true);
        conceptCardGlowSprite = Sprite.Create(glowTexture, new Rect(0f, 0f, textureSize, textureSize),
            new Vector2(0.5f, 0.5f), textureSize);
        conceptCardGlowSprite.name = "ConceptCardSoftGlow";
        return conceptCardGlowSprite;
    }

    private void ShowConceptCardModal(string conceptCardId, bool collectMode)
    {
        if (TutorialConfig.IsTutorialModeActive || conceptModalRoot == null)
            return;

        activeConceptCardId = conceptCardId;
        conceptModalIsCollectMode = collectMode;
        StopConceptCardVideo();
        if (conceptVideoPlayerViewRoot != null)
            conceptVideoPlayerViewRoot.gameObject.SetActive(false);
        if (conceptModalPanelRoot != null)
            conceptModalPanelRoot.gameObject.SetActive(true);
        conceptModalTitleLabel.text = GetConceptCardTitle(conceptCardId);
        conceptModalDescriptionLabel.text = GetConceptCardDescription(conceptCardId);
        conceptModalActionLabel.text = collectMode ? "COLLECT" : "CLOSE";
        Image actionBackground = conceptModalActionLabel.transform.parent.GetComponent<Image>();
        if (actionBackground != null)
            actionBackground.color = collectMode ? new Color(0.015f, 0.40f, 0.41f, 1f) : CloseButtonColor;
        conceptModalRoot.gameObject.SetActive(true);
        conceptModalRoot.SetAsLastSibling();
        FloatingConceptCard card;
        if (floatingConceptCards.TryGetValue(conceptCardId, out card))
        {
            card.IconRect.gameObject.SetActive(false);
            card.GlowRect.gameObject.SetActive(false);
        }
    }

    private void HandleConceptVideoButtonClicked()
    {
        if (conceptVideoPlayer == null || conceptVideoPlayerViewRoot == null ||
            conceptModalPanelRoot == null || string.IsNullOrEmpty(activeConceptCardId))
        {
            return;
        }

        string videoFileName = GetConceptCardVideoFileName(activeConceptCardId);
        if (string.IsNullOrEmpty(videoFileName))
        {
            Debug.LogWarning("No concept-card video is mapped for " + activeConceptCardId + ".", this);
            return;
        }

        string videoResourcePath = ConceptVideoResourceFolder + "/" + videoFileName;
        VideoClip videoClip = Resources.Load<VideoClip>(videoResourcePath);
        if (videoClip == null)
        {
            Debug.LogWarning("Concept-card video was not found at Resources/" + videoResourcePath + ".mp4", this);
            return;
        }

        StopConceptCardVideo();
        conceptVideoCardTitleLabel.text = GetConceptCardTitle(activeConceptCardId);
        conceptVideoHeadingLabel.text = "VIDEO PLAYS HERE";
        conceptVideoPlayer.clip = videoClip;
        conceptVideoPlayer.isLooping = true;
        conceptVideoPlayer.audioOutputMode = VideoAudioOutputMode.None;
        conceptModalPanelRoot.gameObject.SetActive(false);
        conceptVideoPlayerViewRoot.gameObject.SetActive(true);
        conceptVideoPlayerViewRoot.SetAsLastSibling();
        conceptVideoPlayer.Prepare();
    }

    private static string GetConceptCardVideoFileName(string conceptCardId)
    {
        switch (conceptCardId)
        {
            case InnateConceptCardId: return "Innate immune system ";
            case ApoptosisConceptCardId: return "Apoptosis ";
            case PhagocytosisConceptCardId: return "Phagocytosis ";
            case ExtracellularPathogensConceptCardId: return "Extracellular pathogens ";
            case IntracellularPathogensConceptCardId: return "Intracellular pathogens actual ";
            case DendriticResearchConceptCardId: return "Dentritic research and antigen presentation ";
            case AdaptiveImmuneSystemConceptCardId: return "Specific immune system ";
            case OpsonizationConceptCardId: return "Opsonization ";
            case HemostasisConceptCardId: return "Hemostasis";
            case PhysicalBarriersConceptCardId: return "Physical and chemical barriers 1 ";
            default: return null;
        }
    }

    private void HandleConceptVideoPrepared(VideoPlayer source)
    {
        if (source == conceptVideoPlayer && conceptVideoPlayerViewRoot != null &&
            conceptVideoPlayerViewRoot.gameObject.activeInHierarchy)
        {
            source.Play();
        }
    }

    private void HandleConceptVideoError(VideoPlayer source, string message)
    {
        if (source != conceptVideoPlayer)
            return;

        Debug.LogError("Concept-card video playback failed: " + message, this);
        if (conceptVideoHeadingLabel != null)
            conceptVideoHeadingLabel.text = "VIDEO COULD NOT BE PLAYED";
    }

    private void HandleConceptVideoBackToCard()
    {
        StopConceptCardVideo();
        if (conceptVideoPlayerViewRoot != null)
            conceptVideoPlayerViewRoot.gameObject.SetActive(false);
        if (conceptModalPanelRoot != null)
            conceptModalPanelRoot.gameObject.SetActive(true);
        if (conceptModalRoot != null)
            conceptModalRoot.SetAsLastSibling();
    }

    private void StopConceptCardVideo()
    {
        if (conceptVideoPlayer == null)
            return;

        conceptVideoPlayer.Stop();
        conceptVideoPlayer.clip = null;
    }

    private void HandleConceptModalAction()
    {
        if (conceptModalIsCollectMode)
        {
            StartCoroutine(AnimateConceptCardIntoCodex(activeConceptCardId));
            return;
        }

        HideConceptCardModal();
    }

    private void HideConceptCardModal()
    {
        StopConceptCardVideo();
        if (conceptVideoPlayerViewRoot != null)
            conceptVideoPlayerViewRoot.gameObject.SetActive(false);
        if (conceptModalRoot != null)
            conceptModalRoot.gameObject.SetActive(false);
        foreach (KeyValuePair<string, FloatingConceptCard> entry in floatingConceptCards)
        {
            bool shouldShow = IsConceptCardPending(entry.Key) && IsConceptCardLayerSelected(entry.Key);
            entry.Value.IconRect.gameObject.SetActive(shouldShow);
            entry.Value.GlowRect.gameObject.SetActive(shouldShow);
            if (shouldShow)
                UpdateFloatingConceptCardPosition(entry.Value);
        }
    }

    private IEnumerator AnimateConceptCardIntoCodex(string conceptCardId)
    {
        if (!floatingConceptCards.TryGetValue(conceptCardId, out FloatingConceptCard card) || conceptTabButton == null)
        {
            ClaimConceptCard(conceptCardId);
            HideConceptCardModal();
            BuildConceptCards();
            yield break;
        }

        if (conceptModalRoot != null)
            conceptModalRoot.gameObject.SetActive(false);
        card.IconRect.gameObject.SetActive(true);
        card.GlowRect.gameObject.SetActive(true);
        card.IconRect.SetAsLastSibling();
        conceptCardFlightInProgress = true;

        Vector2 startPosition = card.IconRect.anchoredPosition;
        Transform codexIconTransform = canvasRect.Find("CodexIcon");
        if (codexIconTransform == null && conceptTabButton != null)
            codexIconTransform = conceptTabButton.transform;
        Vector2 targetPosition = startPosition;
        if (codexIconTransform is RectTransform targetRect)
        {
            Vector3 targetWorldCenter = targetRect.TransformPoint(targetRect.rect.center);
            Vector2 targetScreenPosition = RectTransformUtility.WorldToScreenPoint(null, targetWorldCenter);
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, targetScreenPosition, null,
                    out Vector2 convertedTargetPosition))
            {
                targetPosition = convertedTargetPosition;
            }
        }

        float elapsed = 0f;
        while (elapsed < ConceptCardFlightDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float normalizedTime = Mathf.Clamp01(elapsed / ConceptCardFlightDuration);
            float easedTime = 1f - Mathf.Pow(1f - normalizedTime, 3f);
            Vector2 currentPosition = Vector2.LerpUnclamped(startPosition, targetPosition, easedTime);
            card.IconRect.anchoredPosition = currentPosition;
            card.GlowRect.anchoredPosition = currentPosition;
            float iconScale = Mathf.Lerp(1f, 0.22f, easedTime);
            card.IconRect.localScale = Vector3.one * iconScale;
            card.GlowRect.localScale = Vector3.one * iconScale;
            Color iconColor = card.IconImage.color;
            iconColor.a = 1f - easedTime * 0.25f;
            card.IconImage.color = iconColor;
            Color glowColor = card.GlowImage.color;
            glowColor.a = ConceptCardGlowAlpha * (1f - easedTime);
            card.GlowImage.color = glowColor;
            yield return null;
        }

        ClaimConceptCard(conceptCardId);
        conceptCardFlightInProgress = false;
        card.IconRect.gameObject.SetActive(false);
        card.GlowRect.gameObject.SetActive(false);
        card.IconRect.localScale = Vector3.one;
        card.GlowRect.localScale = Vector3.one;
        Color restoredIconColor = card.IconImage.color;
        restoredIconColor.a = 1f;
        card.IconImage.color = restoredIconColor;
        Color restoredGlowColor = card.GlowImage.color;
        restoredGlowColor.a = ConceptCardGlowAlpha;
        card.GlowImage.color = restoredGlowColor;
        BuildConceptCards();
    }


    private void DrawSubtleBackgroundMarks(RectTransform parent)
    {
        float[] xPositions = { canvasWidth * 0.35f, canvasWidth * 0.58f, canvasWidth * 0.82f };
        float[] yPositions = { canvasHeight * 0.17f, canvasHeight * 0.52f, canvasHeight * 0.91f };
        for (int xIndex = 0; xIndex < xPositions.Length; xIndex++)
        {
            for (int yIndex = 0; yIndex < yPositions.Length; yIndex++)
            {
                TextMeshProUGUI mark = CreateText("Codex Background Mark", parent, "+", 28f,
                    new Color(0.10f, 0.50f, 0.49f, 0.22f), TextAlignmentOptions.Center,
                    FontStyles.Normal, 0f);
                SetTopLeftRect(mark.rectTransform, xPositions[xIndex] - 18f, yPositions[yIndex] - 18f, 36f, 36f);
            }
        }
    }

    private void SetPage(CodexPage page)
    {
        activePage = page;
        if (mainCloseButton != null)
            mainCloseButton.gameObject.SetActive(page != CodexPage.Gameplay);
        if (conceptPageRoot != null)
            conceptPageRoot.gameObject.SetActive(page == CodexPage.ConceptCards);
        if (pathogenPageRoot != null)
            pathogenPageRoot.gameObject.SetActive(page == CodexPage.Pathogens);
        if (cellUnitsPageRoot != null)
        {
            cellUnitsPageRoot.gameObject.SetActive(page == CodexPage.CellUnits);
            if (page != CodexPage.CellUnits && cellUnitsPageUI != null)
                cellUnitsPageUI.ResetDetailView();
        }
        if (gameplayPageRoot != null)
            gameplayPageRoot.gameObject.SetActive(page == CodexPage.Gameplay);

        if (page == CodexPage.ConceptCards)
            BuildConceptCards();
        else if (page == CodexPage.Pathogens)
        {
            UpdatePathogenProgressLabel();
            BuildPathogenRows();
        }
        else if (page == CodexPage.Gameplay && gameplayPageUI != null)
            gameplayPageUI.Open();

        UpdateTitleAndTabs();
    }

    private void UpdateTitleAndTabs()
    {
        if (titleLabel != null)
        {
            if (activePage == CodexPage.Gameplay)
                titleLabel.text = "CODEX - GAMEPLAY";
            else if (activePage == CodexPage.CellUnits)
                titleLabel.text = "CODEX - CELL UNITS";
            else if (activePage == CodexPage.Pathogens)
                titleLabel.text = "CODEX - PATHOGENS";
            else if (activePage == CodexPage.ConceptCards)
                titleLabel.text = "CODEX - CONCEPT CARDS";
            else
                titleLabel.text = "CODEX";
        }
        if (titleRect != null)
        {
            float titleWidth = activePage == CodexPage.None ? 300f : 420f;
            float x = activePage == CodexPage.None
                ? 34f
                : sidebarWidth + (canvasWidth - sidebarWidth - titleWidth) * 0.5f;
            SetTopLeftRect(titleRect, x, 0f, titleWidth, 58f);
        }

        if (conceptTabBackground != null)
            conceptTabBackground.color = activePage == CodexPage.ConceptCards
                ? new Color(0.02f, 0.36f, 0.38f, 0.26f)
                : Color.clear;
        if (pathogenTabBackground != null)
            pathogenTabBackground.color = activePage == CodexPage.Pathogens
                ? new Color(0.02f, 0.36f, 0.38f, 0.26f)
                : Color.clear;
        if (cellUnitsTabBackground != null)
            cellUnitsTabBackground.color = activePage == CodexPage.CellUnits
                ? new Color(0.02f, 0.36f, 0.38f, 0.26f)
                : Color.clear;
        if (gameplayTabBackground != null)
            gameplayTabBackground.color = activePage == CodexPage.Gameplay
                ? new Color(0.02f, 0.36f, 0.38f, 0.26f)
                : Color.clear;
    }

    private void BuildConceptCards()
    {
        ClearChildren(conceptPageRoot);
        float contentLeft = sidebarWidth + 64f;
        float contentRight = canvasWidth - 56f;
        float columnWidth = (contentRight - contentLeft) / 4f;
        float iconSize = Mathf.Min(ConceptIconSize, columnWidth * 0.68f, canvasHeight * 0.18f);
        float firstRowY = Mathf.Max(94f, canvasHeight * 0.13f);
        float rowStep = Mathf.Clamp(canvasHeight * 0.28f, 190f, 310f);

        for (int cardIndex = 0; cardIndex < ConceptCardCount; cardIndex++)
        {
            int currentCardIndex = cardIndex;
            int row = currentCardIndex / 4;
            int column = currentCardIndex % 4;
            float x = contentLeft + column * columnWidth + (columnWidth - iconSize) * 0.5f;
            float y = firstRowY + row * rowStep;
            string conceptCardId = currentCardIndex == 0
                ? InnateConceptCardId
                : currentCardIndex == 1
                    ? ApoptosisConceptCardId
                    : currentCardIndex == 2
                        ? PhagocytosisConceptCardId
                        : currentCardIndex == 3
                            ? ExtracellularPathogensConceptCardId
                            : currentCardIndex == 4
                                ? IntracellularPathogensConceptCardId
                                : currentCardIndex == 5
                                    ? DendriticResearchConceptCardId
                                    : currentCardIndex == 6
                                        ? AdaptiveImmuneSystemConceptCardId
                                        : currentCardIndex == 7
                                            ? OpsonizationConceptCardId
                                            : currentCardIndex == 8
                                                ? HemostasisConceptCardId
                                                : currentCardIndex == 9 ? PhysicalBarriersConceptCardId : null;
            bool isKnownConceptCard = conceptCardId != null;
            bool unlocked = isKnownConceptCard && IsConceptCardUnlocked(conceptCardId);
            string buttonName = unlocked ? GetConceptCardTitle(conceptCardId) : "Locked Concept Card " + (currentCardIndex + 1);
            UnityEngine.Events.UnityAction onClick = unlocked
                ? (UnityEngine.Events.UnityAction)(() => ShowConceptCardModal(conceptCardId, false))
                : () => ShowLockedConceptMessage(conceptCardId);
            Button cardButton = CreateButton(conceptPageRoot, buttonName,
                x, y, iconSize, iconSize, Color.clear, ConceptCardIconResourcePath,
                onClick, unlocked ? Color.white : LockedIconColor, FontStyles.Normal, 0f);
            cardButton.transition = Selectable.Transition.None;

            if (unlocked)
            {
                string cardTitle = GetConceptCardTitle(conceptCardId);
                TextMeshProUGUI cardLabel = CreateText(cardTitle + " Label", conceptPageRoot,
                    cardTitle, 15f, AvailableTextColor, TextAlignmentOptions.Center,
                    FontStyles.Bold, 0.45f);
                SetTopLeftRect(cardLabel.rectTransform, x - 20f, y + iconSize + 2f, iconSize + 40f, 28f);
                cardLabel.enableAutoSizing = true;
                cardLabel.fontSizeMin = 10f;
                cardLabel.fontSizeMax = 15f;
            }
        }
    }

    private void UpdatePathogenProgressLabel()
    {
        if (pathogenProgressLabel == null)
            return;

        InfectionSpawner infectionSpawner = FindFirstObjectByType<InfectionSpawner>();
        List<InfectionData> entries = infectionSpawner != null
            ? infectionSpawner.GetNamedPathogenEntriesForCodex()
            : new List<InfectionData>();
        int unlockedCount = 0;
        foreach (InfectionData entry in entries)
        {
            if (CodexProgress.IsPathogenUnlocked(GetPathogenName(entry)))
                unlockedCount++;
        }

        pathogenProgressLabel.text = $"{unlockedCount}/{entries.Count} DISCOVERED";
    }

    private void BuildPathogenRows()
    {
        isPathogenDetailView = false;
        ClearChildren(pathogenPageRoot);
        InfectionSpawner infectionSpawner = FindFirstObjectByType<InfectionSpawner>();
        List<InfectionData> namedEntries = infectionSpawner != null
            ? infectionSpawner.GetNamedPathogenEntriesForCodex()
            : new List<InfectionData>();

        float rowX = sidebarWidth + 32f;
        float rowWidth = canvasWidth - rowX - 26f;
        float rowStartY = Mathf.Max(88f, canvasHeight * 0.115f);
        float rowHeight = Mathf.Clamp((canvasHeight - rowStartY - 88f - 64f) / Categories.Length, 100f, 152f);
        float rowGap = Mathf.Clamp(canvasHeight * 0.016f, 10f, 20f);
        float categoryColumnWidth = Mathf.Clamp(rowWidth * 0.19f, 160f, 220f);
        float iconSize = Mathf.Min(rowHeight - 20f, 112f);

        for (int categoryIndex = 0; categoryIndex < Categories.Length; categoryIndex++)
        {
            CategoryDefinition category = Categories[categoryIndex];
            float rowY = rowStartY + categoryIndex * (rowHeight + rowGap);
            GameObject rowObject = CreateImageObject(category.Label + " Pathogen Row", pathogenPageRoot);
            RectTransform rowRect = rowObject.GetComponent<RectTransform>();
            SetTopLeftRect(rowRect, rowX, rowY, rowWidth, rowHeight);
            Image rowBackground = rowObject.GetComponent<Image>();
            rowBackground.color = RowBackgroundColor;
            rowBackground.raycastTarget = false;

            Image categoryIcon = CreateChildImage(rowRect, category.Label + " Category Icon", category.IconResourcePath);
            float categoryIconWidth = category.IconResourcePath == "UI/Parasite icon" ? iconSize * 1.25f : iconSize;
            SetTopLeftRect(categoryIcon.rectTransform,
                (categoryColumnWidth - categoryIconWidth) * 0.5f, 4f, categoryIconWidth, iconSize - 10f);
            categoryIcon.preserveAspect = true;
            categoryIcon.raycastTarget = false;

            TextMeshProUGUI categoryLabel = CreateText(category.Label + " Label", rowRect, category.Label,
                18f, AvailableTextColor, TextAlignmentOptions.Center, FontStyles.Bold, 0.8f);
            SetTopLeftRect(categoryLabel.rectTransform, 4f, rowHeight - 36f,
                categoryColumnWidth - 8f, 32f);

            List<InfectionData> entriesForCategory = GetEntriesForCategory(namedEntries, category.Type);
            if (entriesForCategory.Count == 0)
                continue;

            float entryAreaX = categoryColumnWidth;
            float entryAreaWidth = rowWidth - entryAreaX - 8f;
            float cellWidth = entryAreaWidth / entriesForCategory.Count;
            float entryIconSize = Mathf.Clamp(Mathf.Min((rowHeight - 32f) * 0.60f, cellWidth * 0.58f), 42f, 88f);
            for (int entryIndex = 0; entryIndex < entriesForCategory.Count; entryIndex++)
            {
                InfectionData entry = entriesForCategory[entryIndex];
                bool unlocked = CodexProgress.IsPathogenUnlocked(GetPathogenName(entry));
                float entryX = entryAreaX + entryIndex * cellWidth;
                CreatePathogenEntry(rowRect, entry,
                    unlocked ? GetPathogenImageResourcePath(entry) : category.IconResourcePath,
                    entryX, rowHeight, cellWidth, entryIconSize, unlocked);
            }
        }
    }

    private void ShowPathogenDetails(InfectionData infection)
    {
        if (infection == null)
            return;

        string pathogenName = GetPathogenName(infection);
        if (!CodexProgress.IsPathogenUnlocked(pathogenName))
            return;

        ClearChildren(pathogenPageRoot);
        BuildPathogenDetailsView(infection, pathogenName);
        isPathogenDetailView = true;
    }

    private void BuildPathogenDetailsView(InfectionData infection, string pathogenName)
    {
        float panelTop = canvasHeight * 0.10f;
        float panelX = sidebarWidth + Mathf.Clamp(canvasWidth * 0.125f, 105f, 240f);
        float panelWidth = canvasWidth - panelX - 24f;
        float panelHeight = canvasHeight - panelTop - 14f;
        activePathogenCategoryType = infection.pathogenType;
        BuildPathogenDetailCategoryRail(panelX, panelTop, panelHeight);

        GameObject panelObject = CreateImageObject("Pathogen Details Panel", pathogenPageRoot);
        RectTransform panelRect = panelObject.GetComponent<RectTransform>();
        SetTopLeftRect(panelRect, panelX, panelTop, panelWidth, panelHeight);
        Image panelImage = panelObject.GetComponent<Image>();
        panelImage.color = DetailPanelColor;
        panelImage.raycastTarget = false;
        Outline panelOutline = panelObject.AddComponent<Outline>();
        panelOutline.effectColor = new Color(0.02f, 0.8f, 0.76f, 0.55f);
        panelOutline.effectDistance = new Vector2(2f, -2f);
        panelOutline.useGraphicAlpha = true;

        float metadataWidth = (panelWidth - 48f) / 3f;
        CreatePathogenMetadata(panelRect, "NAME OF PATHOGEN", pathogenName, 18f, metadataWidth, AvailableTextColor);
        CreatePathogenMetadata(panelRect, "DATE OBTAINED", CodexProgress.GetPathogenAcquisitionDate(pathogenName),
            24f + metadataWidth, metadataWidth, AvailableTextColor);
        CreatePathogenMetadata(panelRect, "TYPE OF PATHOGEN", GetCategoryName(infection.pathogenType).ToUpperInvariant(),
            30f + metadataWidth * 2f, metadataWidth - 6f, GetPathogenTypeColor(infection.pathogenType));

        float imageColumnWidth = panelWidth * 0.30f;
        float imageX = 20f;
        float imageY = 100f;
        float imageWidth = imageColumnWidth - 38f;
        float imageHeight = Mathf.Min(panelHeight * 0.43f, imageWidth * 1.04f);
        GameObject imageContainer = CreateImageObject("Pathogen Type Icon Container", panelRect);
        RectTransform imageRect = imageContainer.GetComponent<RectTransform>();
        SetTopLeftRect(imageRect, imageX, imageY, imageWidth, imageHeight);
        Image imageBackground = imageContainer.GetComponent<Image>();
        imageBackground.color = DetailPlaceholderColor;
        imageBackground.raycastTarget = false;
        Outline imageOutline = imageContainer.AddComponent<Outline>();
        imageOutline.effectColor = new Color(0.45f, 0.93f, 0.92f, 0.85f);
        imageOutline.effectDistance = new Vector2(2f, -2f);
        imageOutline.useGraphicAlpha = true;

        Image pathogenImage = CreateChildImage(imageContainer.transform, "Pathogen Image",
            GetPathogenImageResourcePath(infection));
        SetFullRect(pathogenImage.rectTransform);
        pathogenImage.preserveAspect = false;
        pathogenImage.raycastTarget = false;

        TextMeshProUGUI imageCaption = CreateText("Pathogen Image Caption", panelRect, "PATHOGEN IMAGE", 18f,
            AvailableTextColor, TextAlignmentOptions.Center, FontStyles.Bold, 0.6f);
        SetTopLeftRect(imageCaption.rectTransform, imageX, imageY + imageHeight + 8f, imageWidth, 30f);
        CreatePathogenGameplayFacts(panelRect, infection, imageX, imageY + imageHeight + 48f, imageWidth);

        float detailsX = imageColumnWidth + 16f;
        float detailsWidth = panelWidth - detailsX - 18f;
        float recommendationY = 84f;
        float recommendationHeight = Mathf.Clamp(panelHeight * 0.30f, 144f, 260f);
        CreateRecommendedUnitPanel(panelRect, infection.pathogenType, detailsX, recommendationY,
            detailsWidth, recommendationHeight);

        float descriptionHeaderY = recommendationY + recommendationHeight + 14f;
        TextMeshProUGUI descriptionHeader = CreateText("Pathogen Description Header", panelRect, "DESCRIPTION", 18f,
            DetailMetaLabelColor, TextAlignmentOptions.TopLeft, FontStyles.Bold, 0.7f);
        SetTopLeftRect(descriptionHeader.rectTransform, detailsX, descriptionHeaderY, detailsWidth, 28f);

        TextMeshProUGUI descriptionLabel = CreateText("Pathogen Description", panelRect,
            GetPathogenDescription(pathogenName), 22f, AvailableTextColor,
            TextAlignmentOptions.TopJustified, FontStyles.Normal, 0.35f);
        SetTopLeftRect(descriptionLabel.rectTransform, detailsX, descriptionHeaderY + 32f,
            detailsWidth, panelHeight - descriptionHeaderY - 50f);
        descriptionLabel.textWrappingMode = TextWrappingModes.Normal;
        descriptionLabel.lineSpacing = 5f;
        descriptionLabel.richText = true;
        descriptionLabel.enableAutoSizing = true;
        descriptionLabel.fontSizeMin = 21f;
        descriptionLabel.fontSizeMax = 33f;

        float backX = sidebarWidth + 12f;
        float backWidth = Mathf.Max(84f, panelX - sidebarWidth - 24f);
        Button backButton = CreateButton(pathogenPageRoot, "Back To Pathogen List Button", backX,
            canvasHeight - 66f, backWidth, 44f, new Color(0.005f, 0.30f, 0.33f, 0.96f), null,
            BuildPathogenRows, Color.white, FontStyles.Bold, 0.3f);
        SetButtonLabel(backButton, "BACK", 16f, AvailableTextColor);
    }

    private void BuildPathogenDetailCategoryRail(float panelX, float panelTop, float panelHeight)
    {
        float railX = sidebarWidth + 12f;
        float railWidth = panelX - railX - 12f;
        float rowHeight = Mathf.Max(58f, (panelHeight - 104f) / Categories.Length);
        float iconSize = Mathf.Min(76f, railWidth * 0.62f, rowHeight * 0.66f);

        for (int index = 0; index < Categories.Length; index++)
        {
            CategoryDefinition category = Categories[index];
            float rowY = panelTop + 8f + index * rowHeight;
            Image categoryIcon = CreateChildImage(pathogenPageRoot, category.Label + " Detail Category Icon",
                category.IconResourcePath);
            SetTopLeftRect(categoryIcon.rectTransform, railX + (railWidth - iconSize) * 0.5f,
                rowY, iconSize, iconSize);
            categoryIcon.preserveAspect = true;
            categoryIcon.color = category.Type == activePathogenCategoryType
                ? Color.white : new Color(0.82f, 0.92f, 0.92f, 0.82f);

            TextMeshProUGUI categoryLabel = CreateText(category.Label + " Detail Category Label", pathogenPageRoot,
                category.Label, 13f, category.Type == activePathogenCategoryType ? AccentColor : AvailableTextColor,
                TextAlignmentOptions.Center, FontStyles.Bold, 0.45f);
            SetTopLeftRect(categoryLabel.rectTransform, railX, rowY + iconSize, railWidth, 22f);
        }
    }


    private void CreatePathogenMetadata(RectTransform parent, string label, string value, float x, float width,
        Color valueColor)
    {
        TextMeshProUGUI metadataLabel = CreateText(label + " Label", parent, label, 21f,
            DetailMetaLabelColor, TextAlignmentOptions.TopLeft, FontStyles.Bold, 0.35f);
        SetTopLeftRect(metadataLabel.rectTransform, x, 12f, width, 28f);

        TextMeshProUGUI metadataValue = CreateText(label + " Value", parent, value, 27f,
            valueColor, TextAlignmentOptions.TopLeft, FontStyles.Bold, 0.2f);
        SetTopLeftRect(metadataValue.rectTransform, x, 39f, width, 38f);
        metadataValue.enableAutoSizing = true;
        metadataValue.fontSizeMin = 18f;
        metadataValue.fontSizeMax = 27f;
    }

    private void CreatePathogenGameplayFacts(RectTransform parent, InfectionData infection, float x, float y, float width)
    {
        Color severityColor = GetSeverityColor(infection.severityStage);
        string severityHex = ColorUtility.ToHtmlStringRGB(severityColor);
        TextMeshProUGUI severityLabel = CreateText("Pathogen Severity Label", parent, "SEVERITY",
            33f, DetailMetaLabelColor, TextAlignmentOptions.TopLeft, FontStyles.Bold, 0.4f);
        SetTopLeftRect(severityLabel.rectTransform, x, y, width, 40f);

        TextMeshProUGUI severityValue = CreateText("Pathogen Severity Value", parent,
            $"<color=#{severityHex}>{infection.severityStage.ToString().ToUpperInvariant()}</color>",
            33f, AvailableTextColor, TextAlignmentOptions.TopLeft, FontStyles.Bold, 0.3f);
        severityValue.richText = true;
        severityValue.fontSizeMin = 21f;
        severityValue.fontSizeMax = 33f;
        SetTopLeftRect(severityValue.rectTransform, x, y + 40f, width, 42f);

        TextMeshProUGUI clearanceLabel = CreateText("Pathogen Clearance Label", parent, "CLEARANCE",
            33f, DetailMetaLabelColor, TextAlignmentOptions.TopLeft, FontStyles.Bold, 0.4f);
        SetTopLeftRect(clearanceLabel.rectTransform, x, y + 90f, width, 40f);

        TextMeshProUGUI clearanceValue = CreateText("Pathogen Clearance Guidance", parent,
            GetClearanceGuidance(infection.pathogenType), 33f, AvailableTextColor,
            TextAlignmentOptions.TopJustified, FontStyles.Normal, 0.2f);
        SetTopLeftRect(clearanceValue.rectTransform, x, y + 132f, width,
            Mathf.Max(96f, parent.rect.height - y - 156f));
        clearanceValue.textWrappingMode = TextWrappingModes.Normal;
        clearanceValue.enableAutoSizing = true;
        clearanceValue.fontSizeMin = 21f;
        clearanceValue.fontSizeMax = 33f;
    }

    private static Color GetSeverityColor(InfectionSeverityStage severityStage)
    {
        return severityStage switch
        {
            InfectionSeverityStage.Mild => MildSeverityColor,
            InfectionSeverityStage.Moderate => ModerateSeverityColor,
            InfectionSeverityStage.Severe => SevereSeverityColor,
            _ => AvailableTextColor
        };
    }

    private static string GetClearanceGuidance(InfectionPathogenType pathogenType)
    {
        return pathogenType switch
        {
            InfectionPathogenType.Viral => "NEEDS CONTAINMENT FIRST. A MATCHING KILLER T-CELL CAN CLEAR IT DIRECTLY.",
            InfectionPathogenType.Parasite => "NEEDS CONTAINMENT UNLESS CLEARED DIRECTLY BY AN EOSINOPHIL.",
            InfectionPathogenType.Bacterial => "CAN BE CLEARED DIRECTLY BY NEUTROPHILS OR MACROPHAGES.",
            InfectionPathogenType.Fungal => "CAN BE CLEARED DIRECTLY BY NEUTROPHILS OR MACROPHAGES.",
            InfectionPathogenType.Allergen => "CAN BE CLEARED DIRECTLY BY A BASOPHIL.",
            _ => "Use the recommended immune unit to clear this infection."
        };
    }

    private static Color GetPathogenTypeColor(InfectionPathogenType pathogenType)
    {
        return pathogenType switch
        {
            InfectionPathogenType.Bacterial => BacterialPathogenTextColor,
            InfectionPathogenType.Viral => ViralPathogenTextColor,
            InfectionPathogenType.Fungal => FungalPathogenTextColor,
            InfectionPathogenType.Allergen => AllergenPathogenTextColor,
            InfectionPathogenType.Parasite => ParasitePathogenTextColor,
            _ => AvailableTextColor
        };
    }

    private void CreateRecommendedUnitPanel(RectTransform parent, InfectionPathogenType pathogenType,
        float x, float y, float width, float height)
    {
        GameObject recommendationObject = CreateImageObject("Recommended Unit Panel", parent);
        RectTransform recommendationRect = recommendationObject.GetComponent<RectTransform>();
        SetTopLeftRect(recommendationRect, x, y, width, height);
        Image recommendationBackground = recommendationObject.GetComponent<Image>();
        recommendationBackground.color = DetailPanelInsetColor;
        recommendationBackground.raycastTarget = false;

        TextMeshProUGUI recommendationTitle = CreateText("Recommended Unit Title", recommendationRect,
            "RECOMMENDED UNIT", 18f, AvailableTextColor, TextAlignmentOptions.Center,
            FontStyles.Bold, 0.45f);
        SetTopLeftRect(recommendationTitle.rectTransform, 8f, 8f, width - 16f, 26f);

        switch (pathogenType)
        {
            case InfectionPathogenType.Bacterial:
            case InfectionPathogenType.Fungal:
                CreateRecommendedUnitSlot(recommendationRect, "NEUTROPHIL", NeutrophilRecommendationIconPath,
                    Color.white, 0, 2, width, height);
                CreateRecommendedUnitSlot(recommendationRect, "MACROPHAGE", MacrophageRecommendationIconPath,
                    Color.white, 1, 2, width, height);
                break;
            case InfectionPathogenType.Viral:
                CreateRecommendedUnitSlot(recommendationRect, "KILLER T-CELL", KillerTRecommendationIconPath,
                    Color.white, 0, 1, width, height);
                break;
            case InfectionPathogenType.Allergen:
                CreateRecommendedUnitSlot(recommendationRect, "BASOPHIL", NeutrophilRecommendationIconPath,
                    BasophilRecommendationTint, 0, 1, width, height);
                break;
            case InfectionPathogenType.Parasite:
                CreateRecommendedUnitSlot(recommendationRect, "EOSINOPHIL", NeutrophilRecommendationIconPath,
                    EosinophilRecommendationTint, 0, 1, width, height);
                break;
        }
    }

    private void CreateRecommendedUnitSlot(RectTransform parent, string unitName, string iconResourcePath,
        Color iconTint, int index, int count, float panelWidth, float panelHeight)
    {
        float slotWidth = panelWidth / count;
        float iconSize = Mathf.Min(120f, slotWidth * 0.72f, panelHeight - 62f);
        float slotX = index * slotWidth;
        Image unitIcon = CreateChildImage(parent, unitName + " Recommended Icon", iconResourcePath);
        SetTopLeftRect(unitIcon.rectTransform, slotX + (slotWidth - iconSize) * 0.5f,
            40f, iconSize, iconSize);
        unitIcon.color = iconTint;
        unitIcon.preserveAspect = true;

        TextMeshProUGUI unitLabel = CreateText(unitName + " Recommended Label", parent, unitName,
            13f, AvailableTextColor, TextAlignmentOptions.Center, FontStyles.Bold, 0.15f);
        SetTopLeftRect(unitLabel.rectTransform, slotX + 2f, 42f + iconSize, slotWidth - 4f, 24f);
        unitLabel.enableAutoSizing = true;
        unitLabel.fontSizeMin = 10f;
        unitLabel.fontSizeMax = 13f;
    }

    private static string GetPathogenTypeIconResourcePath(InfectionPathogenType pathogenType)
    {
        foreach (CategoryDefinition category in Categories)
        {
            if (category.Type == pathogenType)
                return category.IconResourcePath;
        }

        return string.Empty;
    }

    private static string GetPathogenImageResourcePath(InfectionData infection)
    {
        if (infection == null)
            return string.Empty;

        string pathogenName = GetPathogenName(infection);
        if (!string.IsNullOrWhiteSpace(pathogenName) &&
            PathogenImageResourcePaths.TryGetValue(pathogenName, out string imageResourcePath))
            return imageResourcePath;

        return GetPathogenTypeIconResourcePath(infection.pathogenType);
    }


    private static string GetPathogenDescription(string pathogenName)
    {
        return !string.IsNullOrWhiteSpace(pathogenName) &&
            PathogenDescriptions.TryGetValue(pathogenName.Trim(), out string description)
            ? description
            : "No pathogen description is available yet.";
    }

    private static string GetCategoryName(InfectionPathogenType pathogenType)
    {
        return pathogenType switch
        {
            InfectionPathogenType.Bacterial => "Bacterial",
            InfectionPathogenType.Viral => "Viral",
            InfectionPathogenType.Fungal => "Fungal",
            InfectionPathogenType.Allergen => "Allergen",
            InfectionPathogenType.Parasite => "Parasite",
            _ => pathogenType.ToString()
        };
    }

    private static List<InfectionData> GetEntriesForCategory(List<InfectionData> allEntries, InfectionPathogenType type)
    {
        List<InfectionData> categoryEntries = new List<InfectionData>();
        for (int index = 0; index < allEntries.Count; index++)
        {
            InfectionData entry = allEntries[index];
            if (entry != null && entry.pathogenType == type)
                categoryEntries.Add(entry);
        }
        return categoryEntries;
    }

    private void CreatePathogenEntry(RectTransform parent, InfectionData entry, string iconResourcePath,
        float x, float rowHeight, float cellWidth, float iconSize, bool unlocked)
    {
        string pathogenName = GetPathogenName(entry);
        GameObject entryObject = new GameObject("Pathogen Entry " + pathogenName,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        entryObject.transform.SetParent(parent, false);
        RectTransform entryRect = entryObject.GetComponent<RectTransform>();
        SetTopLeftRect(entryRect, x, 0f, cellWidth, rowHeight);
        Image hitTarget = entryObject.GetComponent<Image>();
        hitTarget.color = Color.clear;
        hitTarget.raycastTarget = true;
        Button entryButton = entryObject.GetComponent<Button>();
        entryButton.targetGraphic = hitTarget;
        entryButton.transition = Selectable.Transition.None;
        if (unlocked)
            entryButton.onClick.AddListener(() => ShowPathogenDetails(entry));
        else
            entryButton.onClick.AddListener(() => ShowLockedMessage(PathogenLockedMessage));

        Image pathogenIcon = CreateChildImage(entryRect, "Pathogen Icon", iconResourcePath);
        SetTopLeftRect(pathogenIcon.rectTransform, (cellWidth - iconSize) * 0.5f, 6f, iconSize, iconSize);
        pathogenIcon.color = unlocked ? Color.white : LockedIconColor;
        pathogenIcon.preserveAspect = false;
        pathogenIcon.raycastTarget = false;

        TextMeshProUGUI nameLabel = CreateText("Pathogen Name", entryRect, unlocked ? pathogenName : string.Empty,
            15f, AvailableTextColor, TextAlignmentOptions.Center, FontStyles.Bold, 0.1f);
        SetTopLeftRect(nameLabel.rectTransform, 2f, rowHeight - 30f, cellWidth - 4f, 26f);
        nameLabel.enableAutoSizing = true;
        nameLabel.fontSizeMin = 10f;
        nameLabel.fontSizeMax = 15f;
    }

    private void ShowLockedMessage(string message)
    {
        if (modalRoot == null || modalMessageLabel == null)
            return;

        modalMessageLabel.alignment = TextAlignmentOptions.Center;
        modalMessageLabel.text = message;
        modalRoot.gameObject.SetActive(true);
        modalRoot.SetAsLastSibling();
    }

    private void ShowLockedConceptMessage(string conceptCardId)
    {
        if (modalRoot == null || modalMessageLabel == null)
            return;

        string hint = GetConceptCardHint(conceptCardId);
        modalMessageLabel.alignment = TextAlignmentOptions.TopLeft;
        modalMessageLabel.text = "<align=center>LOCKED! PLAY THE GAME MORE!</align>\n\n" +
            $"<align=left><color=#02D1DF>HINT:</color> {hint}</align>";
        modalRoot.gameObject.SetActive(true);
        modalRoot.SetAsLastSibling();
    }

    private static string GetConceptCardHint(string conceptCardId)
    {
        return conceptCardId switch
        {
            InnateConceptCardId => InnateConceptCardHint,
            ApoptosisConceptCardId => ApoptosisConceptCardHint,
            PhagocytosisConceptCardId => PhagocytosisConceptCardHint,
            ExtracellularPathogensConceptCardId => ExtracellularPathogensConceptCardHint,
            IntracellularPathogensConceptCardId => IntracellularPathogensConceptCardHint,
            DendriticResearchConceptCardId => DendriticResearchConceptCardHint,
            AdaptiveImmuneSystemConceptCardId => AdaptiveImmuneSystemConceptCardHint,
            OpsonizationConceptCardId => OpsonizationConceptCardHint,
            HemostasisConceptCardId => HemostasisConceptCardHint,
            PhysicalBarriersConceptCardId => PhysicalBarriersConceptCardHint,
            _ => ConceptLockedMessage
        };
    }

    private void HideLockedMessage()
    {
        if (modalRoot != null)
            modalRoot.gameObject.SetActive(false);
    }

    private void HandleMainCloseButton()
    {
        if (activePage == CodexPage.Pathogens && isPathogenDetailView)
        {
            BuildPathogenRows();
            UpdatePathogenProgressLabel();
            return;
        }

        Close();
    }

    private void Close()
    {
        if (rootObject == null || !rootObject.activeSelf || transitionInProgress)
            return;

        StartCoroutine(CloseAfterBlink());
    }

    private IEnumerator CloseAfterBlink()
    {
        transitionInProgress = true;
        if (openBlinkObject != null && openBlinkImage != null)
        {
            openBlinkObject.SetActive(true);
            openBlinkObject.transform.SetAsLastSibling();
            openBlinkImage.color = new Color(0.55f, 0.97f, 1f, OpenBlinkOpacity);
            yield return new WaitForSecondsRealtime(OpenBlinkDuration);

            Color transparentBlink = openBlinkImage.color;
            transparentBlink.a = 0f;
            openBlinkImage.color = transparentBlink;
            yield return new WaitForSecondsRealtime(OpenBlinkSettleDuration);
            openBlinkObject.SetActive(false);
        }

        HideLockedMessage();
        rootObject.SetActive(false);
        activePage = CodexPage.None;
        isPathogenDetailView = false;
        transitionInProgress = false;
    }

    private Button CreateButton(Transform parent, string objectName, float x, float y, float width, float height,
        Color backgroundColor, string iconResourcePath, UnityEngine.Events.UnityAction onClick,
        Color iconColor, FontStyles labelStyle, float characterSpacing)
    {
        GameObject buttonObject = new GameObject(objectName,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        SetTopLeftRect(buttonRect, x, y, width, height);

        Image buttonImage = buttonObject.GetComponent<Image>();
        buttonImage.color = backgroundColor;
        buttonImage.raycastTarget = true;

        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = buttonImage;
        button.transition = backgroundColor.a > 0f ? Selectable.Transition.ColorTint : Selectable.Transition.None;
        button.colors = CreateButtonColors(backgroundColor, new Color(0.15f, 0.85f, 0.88f, 0.25f));
        if (onClick != null)
            button.onClick.AddListener(onClick);

        if (!string.IsNullOrWhiteSpace(iconResourcePath))
        {
            Image icon = CreateChildImage(buttonRect, "Icon", iconResourcePath);
            SetFullRect(icon.rectTransform);
            icon.color = iconColor;
            icon.preserveAspect = true;
            icon.raycastTarget = false;
        }
        return button;
    }

    private void SetButtonLabel(Button button, string text, float fontSize, Color color)
    {
        if (button == null)
            return;
        TextMeshProUGUI label = CreateText("Label", button.transform, text, fontSize, color,
            TextAlignmentOptions.Center, FontStyles.Bold, 1f);
        SetFullRect(label.rectTransform);
        label.raycastTarget = false;
    }

    private Image CreateChildImage(Transform parent, string objectName, string resourcePath)
    {
        GameObject imageObject = CreateImageObject(objectName, parent);
        Image image = imageObject.GetComponent<Image>();
        image.sprite = LoadIconSprite(resourcePath);
        image.color = Color.white;
        image.preserveAspect = true;
        image.raycastTarget = false;
        if (image.sprite == null)
            Debug.LogWarning("Codex UI icon resource was not found: " + resourcePath);
        return image;
    }

    private GameObject CreateImageObject(string objectName, Transform parent)
    {
        GameObject imageObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        imageObject.transform.SetParent(parent, false);
        return imageObject;
    }

    private static RectTransform CreateRectObject(string objectName, Transform parent)
    {
        GameObject rectObject = new GameObject(objectName, typeof(RectTransform));
        rectObject.transform.SetParent(parent, false);
        return rectObject.GetComponent<RectTransform>();
    }

    private TextMeshProUGUI CreateText(string objectName, Transform parent, string value, float fontSize,
        Color color, TextAlignmentOptions alignment, FontStyles style, float characterSpacing)
    {
        GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);
        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.font = codexFont != null ? codexFont : TMP_Settings.defaultFontAsset;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = alignment;
        text.fontStyle = style;
        text.characterSpacing = characterSpacing;
        text.text = value;
        text.raycastTarget = false;
        text.enableAutoSizing = true;
        text.fontSizeMin = Mathf.Max(8f, fontSize * 0.65f);
        text.fontSizeMax = fontSize;
        return text;
    }

    private static Sprite LoadIconSprite(string resourcePath)
    {
        if (string.IsNullOrWhiteSpace(resourcePath))
            return null;
        if (LoadedSprites.TryGetValue(resourcePath, out Sprite cachedSprite) && cachedSprite != null)
            return cachedSprite;

        Sprite sprite = Resources.Load<Sprite>(resourcePath);
        if (sprite == null)
        {
            Texture2D texture = Resources.Load<Texture2D>(resourcePath);
            if (texture != null)
                sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f), 100f);
        }

        if (sprite != null)
            LoadedSprites[resourcePath] = sprite;
        return sprite;
    }

    private static string GetPathogenName(InfectionData infection)
    {
        if (infection == null)
            return string.Empty;
        return !string.IsNullOrWhiteSpace(infection.pathogenDatabaseName)
            ? infection.pathogenDatabaseName.Trim()
            : infection.displayName?.Trim();
    }

    private static void ClearChildren(RectTransform parent)
    {
        if (parent == null)
            return;
        for (int index = parent.childCount - 1; index >= 0; index--)
        {
            Transform child = parent.GetChild(index);
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }
    }

    private static ColorBlock CreateButtonColors(Color normalColor, Color highlightedColor)
    {
        return new ColorBlock
        {
            normalColor = normalColor,
            highlightedColor = highlightedColor,
            pressedColor = new Color(0.01f, 0.73f, 0.80f, 0.42f),
            selectedColor = highlightedColor,
            disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.5f),
            colorMultiplier = 1f,
            fadeDuration = 0.12f
        };
    }

    private static void SetFullRect(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void SetTopLeftRect(RectTransform rect, float x, float y, float width, float height)
    {
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(x, -y);
        rect.sizeDelta = new Vector2(width, height);
    }
}
