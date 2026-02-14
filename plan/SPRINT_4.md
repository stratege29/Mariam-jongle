# SPRINT 4 : Juice & Feedback

> **Objectif** : Le jeu RESPIRE au rythme — chaque beat est visible, audible, ressenti
> **Prerequis** : Sprint 1 (BeatTracker, OnBeat event)
> **Parallelisable avec** : Sprint 3 (Gameplay Integration)
> **Debloque** : Sprint 5 (Depth) — meilleur feedback rend les techniques avancees lisibles

---

## RESUME

| Element | Detail |
|---------|--------|
| **Nouveaux fichiers** | `ScreenPulseUI.cs`, `CameraBeatSync.cs` |
| **Fichiers modifies** | `BallController.cs`, `MariamController.cs`, `CameraShake.cs` |
| **Impact** | Tout l'ecran vibre au rythme. Groove visible PARTOUT. Flow State = climax visuel |
| **Resultat** | Le joueur RESSENT le beat meme sans regarder le djembe |

---

## TACHE 4.1 — ScreenPulseUI.cs (nouveau)

**Fichier** : `Scripts/UI/ScreenPulseUI.cs`
**Namespace** : `MariamJongle.UI`

### Concept

Un overlay plein ecran qui pulse subtilement a chaque beat.
Intensite scale avec le groove tier.
A Flow State : l'ecran entier prend une teinte doree.

### Structure du GameObject

```
ScreenPulse (RectTransform, stretch full screen, raycast OFF)
├── Vignette (Image, sprite vignette noir→transparent, alpha=0)
├── FlowGlow (Image, plein ecran, couleur or, alpha=0)
└── BeatFlash (Image, plein ecran, blanc, alpha=0)
```

### Implementation

```csharp
public class ScreenPulseUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image vignette;
    [SerializeField] private Image flowGlow;
    [SerializeField] private Image beatFlash;

    [Header("Pulse Settings")]
    [SerializeField] private float baseVignetteAlpha = 0.03f;    // a peine visible
    [SerializeField] private float maxVignetteAlpha = 0.15f;     // tier 3+
    [SerializeField] private float pulseFadeDuration = 0.2f;

    [Header("Flow State")]
    [SerializeField] private Color flowColor = new Color(1f, 0.84f, 0f, 0.12f);  // or translucide
    [SerializeField] private float flowFadeInDuration = 0.5f;

    private int currentTier;
    private Coroutine vignetteCoroutine;
}
```

### Logique par tier

```
Tier 0 (Silence):
  Aucun pulse. Ecran normal.

Tier 1 (Cadence):
  OnBeat → vignette flash alpha 0.03, fade out 0.2s
  Effet: bords d'ecran assombrissent tres legerement au beat

Tier 2 (Rythme):
  OnBeat → vignette flash alpha 0.08, fade out 0.2s
  Vignette teintee doree (au lieu de noire)

Tier 3 (Transe):
  OnBeat → vignette flash alpha 0.12, fade out 0.15s (plus rapide)
  Vignette teintee violet/dore
  BeatFlash blanc alpha 0.04 (flash subtil plein ecran)

Tier 4 (Flow State):
  flowGlow active : or translucide permanent (alpha 0.12)
  OnBeat → BeatFlash blanc alpha 0.08 + flowGlow pulse alpha 0.12→0.20→0.12
  Tout l'ecran baigne dans une lumiere chaude
```

### Events ecoutes

```csharp
OnEnable():
  GameEvents.OnBeat += HandleBeat
  GameEvents.OnGrooveTierChanged += HandleTierChange
  GameEvents.OnFlowStateActivated += ActivateFlowGlow
  GameEvents.OnFlowStateEnded += DeactivateFlowGlow

HandleBeat():
  if currentTier == 0: return
  // Pulse vignette selon tier
  float alpha = Mathf.Lerp(baseVignetteAlpha, maxVignetteAlpha, currentTier / 4f)
  StartCoroutine(PulseImage(vignette, alpha, pulseFadeDuration))

  if currentTier >= 3:
    StartCoroutine(PulseImage(beatFlash, 0.04f * currentTier, 0.1f))

PulseImage(Image img, float peakAlpha, float duration):
  img.color = img.color with alpha peakAlpha
  // Lerp alpha to 0 over duration
```

---

## TACHE 4.2 — CameraBeatSync.cs (nouveau)

**Fichier** : `Scripts/Utils/CameraBeatSync.cs`
**Namespace** : `MariamJongle.Utils`

### Concept

La camera fait un micro-zoom a chaque beat. L'effet est subtil mais
cree une sensation de "respiration" alignee avec la musique.

### Implementation

```csharp
public class CameraBeatSync : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera targetCamera;

    [Header("Beat Zoom")]
    [SerializeField] private float zoomAmount = 0.005f;       // 0.5% de FOV
    [SerializeField] private float zoomDuration = 0.12f;
    [SerializeField] private float minGrooveTier = 2;          // Active a partir de tier 2

    [Header("Flow State")]
    [SerializeField] private float flowZoomOut = 0.02f;        // 2% zoom out en Flow
    [SerializeField] private float flowTransitionDuration = 0.5f;

    private float baseFOV;
    private float baseOrthoSize;
    private int currentTier;
    private bool isOrtho;
    private Coroutine zoomCoroutine;
}
```

### Logique

```
Awake():
  baseFOV = camera.fieldOfView
  baseOrthoSize = camera.orthographicSize
  isOrtho = camera.orthographic

OnBeat():
  if currentTier < minGrooveTier: return

  float intensity = (currentTier - 1) / 3f  // 0.33 → 1.0
  float zoom = zoomAmount * intensity

  if isOrtho:
    // Ortho: modifier orthographicSize
    StartCoroutine(PulseOrthoSize(baseOrthoSize - zoom, zoomDuration))
  else:
    // Perspective: modifier FOV
    StartCoroutine(PulseFOV(baseFOV + zoom * 10f, zoomDuration))

OnFlowStateActivated():
  // Zoom out progressif (montre plus de la scene)
  if isOrtho:
    LerpOrthoSize(baseOrthoSize + flowZoomOut, flowTransitionDuration)
  else:
    LerpFOV(baseFOV - flowZoomOut * 50f, flowTransitionDuration)

OnFlowStateEnded():
  // Retour au FOV normal
  RestoreBaseZoom(flowTransitionDuration)
```

### Integration avec CameraShake existant

Le CameraBeatSync modifie le FOV/ortho size.
Le CameraShake existant modifie la position.
Ils sont **independants** et se combinent naturellement.

---

## TACHE 4.3 — BallController : Groove-Aware Bounce

**Fichier** : `Scripts/Gameplay/BallController.cs`

### Changements

1. **Bounce variance reduite a haute groove** : la balle est plus stable
2. **Trail intensity scale avec groove** : trainee plus brillante
3. **Bounce particles scale avec groove** : plus de particules a haute groove

### GetBounceDirection modifie

```csharp
private Vector3 GetBounceDirection(string member)
{
    // NOUVEAU : reduire la variance horizontale quand groove est haut
    float grooveStability = 1f;
    if (GrooveSystem.Instance != null)
    {
        // tier 0 = 1.0 (variance normale), tier 4 = 0.3 (tres stable)
        grooveStability = Mathf.Lerp(1f, 0.3f, GrooveSystem.Instance.GrooveTier / 4f);
    }

    return member switch
    {
        "pied" => new Vector3(
            Random.Range(-0.05f, 0.05f) * grooveStability,
            1f,
            Random.Range(-0.03f, 0.03f) * grooveStability
        ).normalized,

        "tete" => new Vector3(
            Random.Range(-0.03f, 0.03f) * grooveStability,
            1f,
            Random.Range(-0.02f, 0.02f) * grooveStability
        ).normalized,

        "epaule" => new Vector3(
            Random.Range(-0.08f, 0.08f) * grooveStability,
            1f,
            Random.Range(-0.05f, 0.05f) * grooveStability
        ).normalized,

        _ => Vector3.up
    };
}
```

### EmitBounceParticles modifie

```csharp
private void EmitBounceParticles(Vector3 position)
{
    if (bounceParticles == null) return;

    bounceParticles.transform.position = position;

    // NOUVEAU : plus de particules a haute groove
    int baseCount = 8;
    if (GrooveSystem.Instance != null)
    {
        int grooveBonus = GrooveSystem.Instance.GrooveTier * 4;  // +4 par tier
        baseCount += grooveBonus;
    }

    bounceParticles.Emit(baseCount);
}
```

### Trail brightness (optionnel — si TrailRenderer supporte widthMultiplier)

```csharp
// Dans Update(), apres le mouvement:
if (trail != null && GrooveSystem.Instance != null)
{
    float grooveFactor = GrooveSystem.Instance.GrooveLevel / 100f;
    trail.widthMultiplier = Mathf.Lerp(0.5f, 1.5f, grooveFactor);
}
```

---

## TACHE 4.4 — MariamController : Beat-Synced Idle + Dance

**Fichier** : `Scripts/Gameplay/MariamController.cs`

### Concept

Mariam regle son idle animation sur le groove tier :
- Tier 0 : idle standard
- Tier 1 : leger headbob au beat
- Tier 2 : balancement du corps
- Tier 3 : mini-dance moves
- Tier 4 : full Coupe-Decale dance

### Changements

```csharp
// AJOUTER serialized fields
[Header("Beat Sync")]
[SerializeField] private float headBobAmount = 0.02f;
[SerializeField] private float bodySwayAmount = 0.05f;

// AJOUTER champs prives
private int currentGrooveTier;
private Vector3 basePosition;
private float beatPhase;

// AJOUTER dans OnEnable/OnDisable
GameEvents.OnGrooveTierChanged += HandleGrooveTierChange;
GameEvents.OnBeatPhase += HandleBeatPhase;
GameEvents.OnBeat += HandleBeat;

// NOUVELLES methodes
private void HandleGrooveTierChange(int tier)
{
    currentGrooveTier = tier;
    UpdateIdleAnimation();
}

private void HandleBeatPhase(float phase)
{
    beatPhase = phase;
    ApplyBeatSync();
}

private void HandleBeat()
{
    if (currentGrooveTier >= 1)
    {
        // Micro head bob au beat
        // Trigger via animator parameter ou direct transform
    }
}

/// <summary>
/// Applique un mouvement subtil synchronise au beat.
/// Plus le groove est haut, plus Mariam bouge.
/// </summary>
private void ApplyBeatSync()
{
    if (currentGrooveTier == 0) return;
    if (GameManager.Instance == null) return;
    if (GameManager.Instance.CurrentState != GameState.Playing) return;

    float sway = Mathf.Sin(beatPhase * Mathf.PI * 2f);

    switch (currentGrooveTier)
    {
        case 1: // Cadence: leger headbob
            // Offset Y subtil
            break;
        case 2: // Rythme: body sway
            // Offset X + rotation Z subtile
            break;
        case 3: // Transe: dance moves
            // Plus d'amplitude + rotation
            break;
        case 4: // Flow: full dance
            // Declencher animation de danse
            break;
    }
}

private void UpdateIdleAnimation()
{
    // Si un Animator est present, setter des parametres :
    // animator.SetInteger("GrooveTier", currentGrooveTier)
    // L'Animator Controller aura des blend trees par tier
    if (animator != null)
    {
        animator.SetInteger(GrooveTierParam, currentGrooveTier);
    }
}

// AJOUTER hash
private static readonly int GrooveTierParam = Animator.StringToHash("GrooveTier");
```

### Note sur les animations

Sans assets Animator, le beat sync utilise des modifications de Transform directes.
Quand les animations seront ajoutees dans Unity Editor, les blend trees
remplaceront les Transform hacks.

---

## TACHE 4.5 — CameraShake : Beat Integration

**Fichier** : `Scripts/Utils/CameraShake.cs`

### Changements mineurs

```csharp
// AJOUTER : le shake des taps membre est intensifie par le groove
// Dans la methode appelee par OnMemberHit :

public void TriggerMemberShake(string member)
{
    float baseIntensity = member switch
    {
        "pied" => 0.04f,
        "tete" => 0.03f,
        "epaule" => 0.05f,
        _ => 0.04f
    };

    // NOUVEAU : groove intensifie le shake (le jeu "vibre" plus)
    if (GrooveSystem.Instance != null)
    {
        float grooveBoost = 1f + (GrooveSystem.Instance.GrooveTier * 0.15f);
        baseIntensity *= grooveBoost;
    }

    Shake(baseIntensity, 0.08f);
}
```

---

## TACHE 4.6 — Audio Feedback (Design specs pour integration future)

Pas de code audio a ecrire (les assets n'existent pas encore),
mais documenter les sons necessaires pour le AudioManager :

### Nouveaux SFX requis

| Nom | Trigger | Description | Duree |
|-----|---------|-------------|-------|
| `Djembe_Perfect.wav` | Djembe tap on-beat | Son de djembe aigu, resonnant, satisfaisant | 0.15s |
| `Djembe_Good.wav` | Djembe tap near-beat | Son de djembe moyen, moins brillant | 0.12s |
| `Djembe_Miss.wav` | Djembe tap off-beat | Son mat, etouffe, bref | 0.08s |
| `Groove_TierUp.wav` | Tier augmente | 3 notes montantes (pentatonique), joyeux | 0.4s |
| `Groove_TierDown.wav` | Tier diminue | 2 notes descendantes, subtil | 0.3s |
| `Flow_Activate.wav` | Entree Flow State | DROP musical + crowd "HEEY!", puissant | 0.8s |
| `Flow_End.wav` | Fin Flow State | Fade out doux, whoosh descendant | 0.5s |
| `Beat_Kick.wav` | Chaque beat (optionnel) | Kick leger, volume scale avec groove | 0.05s |

### Nouveau mapping dans AudioManager

```csharp
// A ajouter dans le sfxDictionary quand les assets sont prets
{ "Djembe_Perfect", djembePerfect },
{ "Djembe_Good", djembeGood },
{ "Djembe_Miss", djembeMiss },
{ "Groove_TierUp", grooveTierUp },
{ "Groove_TierDown", grooveTierDown },
{ "Flow_Activate", flowActivate },
{ "Flow_End", flowEnd },
```

---

## RESUME VISUEL : UN BEAT A HAUTE GROOVE

```
Frame 0 (just before beat):
  - Ecran normal, vignette doree a alpha 0.02
  - Barres a leur valeur actuelle
  - Beat ring du djembe a 80% de sa taille max

Frame 1 (ON BEAT):
  - GameEvents.FireBeat()
  - Vignette flash alpha 0.12, teintee violet (tier 3)
  - BeatFlash blanc alpha 0.04
  - Camera micro-zoom 0.3%
  - Barres: drain pulse -3% d'un coup
  - Beat ring: scale 1.0 → 1.3 instantane
  - Mariam: head bob
  - Si joueur tape djembe ICI: "PERFECT BEAT!", groove +8%
  - Si joueur tape membre ICI: +50% score bonus

Frames 2-8 (after beat):
  - Vignette fade out (0.12 → 0)
  - Camera zoom retour (0.3% → 0%)
  - Beat ring ease out (1.3 → 1.0)
  - Barres: pas de drain (accumulateur a 0, attente prochain beat)
  - Affichage smooth des segments suit la valeur reelle
```

---

## CRITERES DE COMPLETION

- [ ] L'ecran pulse visuellement a chaque beat (quand groove > 0)
- [ ] Le pulse d'ecran est plus intense a haute groove
- [ ] La camera micro-zoom au beat a groove tier 2+
- [ ] Le Flow State active un glow dore plein ecran
- [ ] La balle bounce plus stable a haute groove
- [ ] Plus de particules a haute groove
- [ ] Mariam a un mouvement subtil au beat
- [ ] Le CameraShake est plus intense avec le groove
- [ ] Les specs audio sont documentees pour integration future

---

## FICHIERS TOUCHES (RESUME)

| Action | Fichier | Lignes estimees |
|--------|---------|----------------|
| CREATE | `Scripts/UI/ScreenPulseUI.cs` | ~120 |
| CREATE | `Scripts/Utils/CameraBeatSync.cs` | ~100 |
| MODIFY | `Scripts/Gameplay/BallController.cs` | ~25 lignes |
| MODIFY | `Scripts/Gameplay/MariamController.cs` | ~60 lignes |
| MODIFY | `Scripts/Utils/CameraShake.cs` | ~10 lignes |
