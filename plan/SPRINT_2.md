# SPRINT 2 : Djembe Input & UI

> **Objectif** : Le 4eme bouton est jouable — le joueur peut taper le djembe et voir son groove
> **Prerequis** : Sprint 1 (BeatTracker, GrooveSystem, events)
> **Debloque** : Sprint 3 (integration gameplay), Sprint 4 (juice)

---

## RESUME

| Element | Detail |
|---------|--------|
| **Nouveaux fichiers** | `DjembeButtonUI.cs`, `GrooveUI.cs` |
| **Fichiers modifies** | `InputManager.cs`, `GameManager.cs` |
| **Nouveaux prefabs** | DjembeButton (a creer en scene ou via code) |
| **Resultat** | On peut taper le djembe au clavier (F) ou bouton UI, voir le groove monter/descendre |

---

## TACHE 2.1 — InputManager : Ajouter le Djembe

**Fichier** : `Scripts/Input/InputManager.cs`

### Changements

```csharp
// AJOUTER dans les serialized fields
[SerializeField] private KeyCode djembeKey = KeyCode.F;

// AJOUTER methode publique (pour UI OnClick)
public void OnDjembeButtonPressed() => TriggerDjembe();

// AJOUTER dans Update() apres les boutons existants
#if UNITY_EDITOR || UNITY_STANDALONE
if (UnityEngine.Input.GetKeyDown(djembeKey))
    TriggerDjembe();
#endif

// NOUVELLE methode
private void TriggerDjembe()
{
    // Le djembe bypass le FatigueSystem (pas un bouton membre)
    // Il va directement au GrooveSystem
    if (GrooveSystem.Instance != null)
    {
        GrooveSystem.Instance.HandleDjembeTap();
    }
}
```

### Pourquoi le djembe bypass FatigueSystem

Le djembe n'est pas un bouton membre — il ne remplit pas de barre.
Le FatigueSystem n'a pas a gater le djembe.
Le GrooveSystem gere ses propres penalites (off-beat = -5%).

---

## TACHE 2.2 — GameManager : Integrer GrooveSystem et BeatTracker

**Fichier** : `Scripts/Core/GameManager.cs`

### Changements

```csharp
// AJOUTER dans les serialized fields
[SerializeField] private GrooveSystem grooveSystem;
[SerializeField] private BeatTracker beatTracker;

// AJOUTER dans StartGame(), apres starController.ResetState()
if (grooveSystem != null) grooveSystem.ResetState();
if (beatTracker != null) beatTracker.ResetState();

// AJOUTER accesseurs publics
public GrooveSystem Groove => grooveSystem;
public BeatTracker Beat => beatTracker;
```

---

## TACHE 2.3 — DjembeButtonUI.cs (nouveau)

**Fichier** : `Scripts/UI/DjembeButtonUI.cs`
**Namespace** : `MariamJongle.UI`

### Responsabilites

1. Afficher le bouton djembe avec un look visuel distinctif
2. Afficher le beat ring (cercle qui pulse au rythme)
3. Feedback visuel de precision (parfait/bon/rate)
4. Animation de pression (scale down on press)
5. Mini groove meter autour du bouton (anneau)

### Structure du GameObject

```
DjembeButton (RectTransform, 400x160)
├── Background (Image, couleur chaude #8B4513 brun bois)
├── DjembeIcon (Image, icone de djembe ou cercle stylise)
├── BeatRing (Image, cercle outline, pulse au beat)
│   ├── scale pulse: 0.8 → 1.2 au moment du beat, ease out
│   └── couleur: blanc par defaut, vert si tap perfect, jaune si good
├── AccuracyLabel (TextMeshProUGUI, "PERFECT!", "GOOD", fade out rapide)
├── GrooveRingFill (Image, type Filled, radial, montre groove 0-100%)
└── TapZoneIndicator (Image, fine bande verte au centre du ring = fenetre de timing)
```

### Interface publique

```csharp
public class DjembeButtonUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image background;
    [SerializeField] private Image beatRing;
    [SerializeField] private Image grooveRingFill;
    [SerializeField] private TextMeshProUGUI accuracyLabel;

    [Header("Beat Ring Animation")]
    [SerializeField] private float beatPulseScale = 1.3f;
    [SerializeField] private float beatPulseDuration = 0.15f;
    [SerializeField] private Color perfectColor = new Color(0.1f, 0.9f, 0.3f);   // vert
    [SerializeField] private Color goodColor = new Color(1f, 0.85f, 0f);          // jaune
    [SerializeField] private Color missColor = new Color(0.9f, 0.2f, 0.15f);      // rouge

    [Header("Press Animation")]
    [SerializeField] private float pressScale = 0.92f;
    [SerializeField] private float pressDuration = 0.08f;
}
```

### Logique

```
OnEnable():
  GameEvents.OnBeat += AnimateBeatPulse
  GameEvents.OnDjembeTap += ShowAccuracyFeedback
  GameEvents.OnGrooveChanged += UpdateGrooveRing

OnDisable():
  unsub

AnimateBeatPulse():
  // Scale le beatRing de 1.0 → beatPulseScale → 1.0
  // Duree: beatPulseDuration
  // Ease: EaseOutQuad
  // Si groove > 50%: pulse plus brillant (alpha plus haut)

ShowAccuracyFeedback(string accuracy):
  switch accuracy:
    "perfect":
      beatRing.color = perfectColor
      accuracyLabel.text = "PERFECT!"
      accuracyLabel.color = perfectColor
    "good":
      beatRing.color = goodColor
      accuracyLabel.text = "GOOD"
      accuracyLabel.color = goodColor
    "miss":
      beatRing.color = missColor
      accuracyLabel.text = ""  // pas de texte pour miss, juste flash rouge

  // Fade out accuracy label en 0.4s
  // Reset beatRing color en 0.2s

UpdateGrooveRing(float groove):
  grooveRingFill.fillAmount = groove / 100f
  // Couleur de l'anneau scale avec le tier
  // Tier 0: gris, Tier 1: vert, Tier 2: dore, Tier 3: violet, Tier 4: blanc brillant

OnPress(): // IPointerDownHandler
  // Scale 0.92f pendant 0.08s
  // Appeler InputManager.Instance.OnDjembeButtonPressed()

OnRelease(): // IPointerUpHandler
  // Scale retour a 1.0
```

### Couleurs du groove ring par tier

```csharp
private static readonly Color[] TierColors =
{
    new Color(0.4f, 0.4f, 0.4f),     // 0: gris
    new Color(0.1f, 0.8f, 0.4f),     // 1: vert Cadence
    new Color(1f, 0.84f, 0f),         // 2: dore Rythme
    new Color(0.58f, 0.17f, 0.75f),   // 3: violet Transe
    new Color(1f, 1f, 1f),            // 4: blanc Flow State
};
```

---

## TACHE 2.4 — GrooveUI.cs (nouveau)

**Fichier** : `Scripts/UI/GrooveUI.cs`
**Namespace** : `MariamJongle.UI`

### Responsabilites

1. Afficher le groove level en haut de l'ecran (barre horizontale ou label %)
2. Afficher le tier actuel avec nom et couleur
3. Feedback visuel lors des changements de tier (flash + texte)
4. Feedback continu (barre pulse au beat a haute groove)

### Structure du GameObject

```
GrooveUI (RectTransform, ancre top-right)
├── GrooveBarBG (Image, fond sombre, 200x20)
├── GrooveBarFill (Image, type Filled horizontal, couleur = tier)
├── GroovePercentLabel (TMP, "74%", align right)
├── TierLabel (TMP, "RYTHME", couleur tier, plus gros quand change)
└── TierChangeFlash (Image, full width, alpha 0, flash lors transition)
```

### Interface publique

```csharp
public class GrooveUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image grooveBarFill;
    [SerializeField] private TextMeshProUGUI percentLabel;
    [SerializeField] private TextMeshProUGUI tierLabel;
    [SerializeField] private Image tierChangeFlash;

    [Header("Tier Names")]
    [SerializeField] private string[] tierNames = { "", "CADENCE", "RYTHME", "TRANSE", "FLOW STATE" };
}
```

### Logique

```
OnEnable():
  GameEvents.OnGrooveChanged += UpdateBar
  GameEvents.OnGrooveTierChanged += HandleTierChange
  GameEvents.OnBeat += PulseBar

UpdateBar(float groove):
  grooveBarFill.fillAmount = groove / 100f
  percentLabel.text = $"{Mathf.RoundToInt(groove)}%"
  grooveBarFill.color = TierColors[currentTier]

HandleTierChange(int newTier):
  currentTier = newTier

  // Texte du tier
  tierLabel.text = tierNames[newTier]
  tierLabel.color = TierColors[newTier]

  // Flash de transition
  if newTier > previousTier:  // tier UP = celebration
    tierChangeFlash.color = TierColors[newTier] with alpha 0.5
    // Fade out en 0.5s
    // Scale punch sur tierLabel (1.0 → 1.4 → 1.0, 0.3s)
  else:  // tier DOWN = warning subtil
    tierChangeFlash.color = rouge with alpha 0.2
    // Fade out en 0.3s

PulseBar():
  if currentTier >= 2:
    // Scale x pulse sur la barre (1.0 → 1.02 → 1.0) au beat
    // Intensite augmente avec le tier
```

---

## TACHE 2.5 — Layout Integration

### Positionnement dans la scene Gameplay

Le DjembeButton s'insere dans le Canvas entre GameArea et ControlsArea :

```
Canvas
├── Header (score, combo, groove%)
├── GameArea (Mariam + balle)
├── DjembeArea              ← NOUVEAU
│   └── DjembeButton
├── ControlsArea
│   ├── BarsContainer (pied, tete, epaule)
│   └── ButtonsContainer (pied, tete, epaule)
└── Panels (pause, gameover, etc.)
```

### Dimensions recommandees

```
DjembeButton:
  Width: 70% de l'ecran (756px sur 1080)
  Height: 120px
  Anchor: center horizontal, au-dessus des barres
  Margin bottom: 20px au-dessus de BarsContainer

BeatRing:
  Width/Height: 90px (cercle)
  Anchor: center du DjembeButton

GrooveRingFill:
  Width/Height: 100px (cercle plus grand, entoure le beat ring)
```

### Adaptation tactile

- Zone de tap : tout le DjembeButton (400x120 = zone large pour le pouce)
- Le beat ring est visuel uniquement (pas besoin de taper dessus precisement)
- Safe area : DjembeButton respecte le safe area (notch)

---

## TACHE 2.6 — Clavier de test (Editor)

Mapping clavier mis a jour :

| Touche | Action |
|--------|--------|
| A | Pied |
| S | Tete |
| D | Epaule |
| Space | Bonus (etoile) |
| **F** | **Djembe** (nouveau) |

---

## CRITERES DE COMPLETION

- [ ] Appuyer sur F (ou bouton UI) fait monter le groove quand on-beat
- [ ] Appuyer sur F off-beat fait descendre le groove
- [ ] Le beat ring pulse visuellement a chaque beat
- [ ] L'accuracy label montre "PERFECT!" ou "GOOD" temporairement
- [ ] La groove bar en haut montre le % et le tier name
- [ ] Les transitions de tier ont un flash visuel
- [ ] Le groove decay passivement quand on ne tape pas
- [ ] Le groove se reset a 0 au StartGame

---

## FICHIERS TOUCHES (RESUME)

| Action | Fichier | Lignes estimees |
|--------|---------|----------------|
| CREATE | `Scripts/UI/DjembeButtonUI.cs` | ~180 |
| CREATE | `Scripts/UI/GrooveUI.cs` | ~120 |
| MODIFY | `Scripts/Input/InputManager.cs` | +20 lignes |
| MODIFY | `Scripts/Core/GameManager.cs` | +10 lignes |
