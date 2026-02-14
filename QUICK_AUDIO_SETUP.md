# Setup Audio en 3 Minutes ⚡

## Problème: Aucun Son
Le jeu n'a pas de son car l'AudioManager n'est pas créé automatiquement dans la scène.

## Solution Rapide (3 étapes)

### Étape 1: Ouvrir Unity Editor
1. Ouvrir le projet dans Unity 6
2. Ouvrir n'importe quelle scène (Menu, Gameplay, etc.)

### Étape 2: Ajouter le Script Audio Bootstrap
1. Dans `Hierarchy`, faire `Clic droit` → `Create Empty`
2. Renommer en "AudioBootstrap"
3. Dans `Inspector`, cliquer `Add Component`
4. Chercher et ajouter: **RuntimeAudioLoader**
5. Cocher `Load On Awake` ✓
6. Cocher `Generate Missing Clips` ✓

### Étape 3: Play!
1. Appuyer sur `Play` ▶️
2. Vérifier la `Console` - vous devriez voir:
   ```
   [RuntimeAudioLoader] Starting audio loading...
   [RuntimeAudioLoader] Generated 14 audio clips
   ✓ Assigned: menuMusic = MenuMusic
   ✓ Assigned: gameplayMusic90 = Gameplay90BPM
   ...
   [RuntimeAudioLoader] Complete! Loaded: 16, Generated: 14
   [RuntimeAudioLoader] Playing confirmation beep...
   ```

3. **Vous devriez entendre un "beep" de confirmation!** 🔊

## Vérification

### Si vous entendez le beep:
✅ **Le système audio fonctionne!**
- La musique jouera automatiquement dans les menus
- Les SFX joueront quand vous appuyez sur les boutons
- Tous les sons sont générés automatiquement

### Si vous n'entendez RIEN:
Vérifier dans `Console`:

#### Problème 1: "AudioListener NOT FOUND"
**Solution**:
1. Sélectionner `Main Camera` dans Hierarchy
2. `Add Component` → chercher `Audio Listener`
3. Re-lancer Play

#### Problème 2: "AudioManager NOT FOUND"
**Solution**:
1. Le script `RuntimeAudioLoader` devrait créer l'AudioManager automatiquement
2. Vérifier que `Load On Awake` est coché sur RuntimeAudioLoader
3. Si problème persiste, créer manuellement:
   - Hierarchy → Create Empty → "AudioManager"
   - Add Component → AudioManager
   - Add Component → RuntimeAudioLoader

#### Problème 3: Volume du système
**Solution**:
1. Vérifier le volume de votre ordinateur (pas à 0%)
2. Dans Unity: `Edit` → `Audio` → `Volume` = 100%
3. Dans AudioManager Inspector: `Music Volume` = 0.7, `SFX Volume` = 0.8

## Test Avancé

### Tester chaque son individuellement
Dans la `Console`, taper:
```csharp
// Tester UI click
AudioManager.Instance.PlayUIClick();

// Tester musique menu
GameEvents.FireGameStateChanged(GameState.Menu);

// Tester musique gameplay
GameEvents.FireGameStateChanged(GameState.Playing);
```

### Diagnostic complet
1. Sélectionner le GameObject avec `AudioDebugger` (ou en créer un)
2. Dans Inspector → AudioDebugger → Clic droit → `Diagnose Audio System`
3. Lire les résultats dans Console

## Système Audio Runtime

Le nouveau système fonctionne entièrement au **runtime** (pas besoin d'assigner des clips dans Inspector):

1. **RuntimeAudioLoader** démarre automatiquement
2. Génère tous les sons manquants avec `ProceduralAudioGenerator`
3. Assigne automatiquement tous les clips à l'AudioManager
4. Joue un son de confirmation
5. Prêt à l'emploi! 🎉

## Fichiers Audio Générés

Tous les sons sont générés automatiquement avec le style Coupe-Decalé:

### Musique (4 tracks)
- Menu Music (90 BPM, 8s loop)
- Gameplay 90 BPM (16s loop)
- Gameplay 120 BPM (16s loop)
- Gameplay 150 BPM (16s loop)

### SFX (12 effets)
- Hit Pied/Tete/Epaule (percussion graves/medium/aigus)
- Star Collect/Miss (mélodies ascendante/descendante)
- Combo 5/10 (accords majeurs)
- Combo Break (crash)
- UI Click (claquement sec)
- Victory Sting (fanfare 2s)
- Game Over Sting (descente 1.5s)

## Améliorer le Son (Plus tard)

Pour remplacer les sons procéduraux par des vrais enregistrements:

1. Créer dossier: `Assets/_Project/Resources/Audio/`
2. Y placer vos fichiers .mp3/.wav
3. Le système les chargera automatiquement au lieu de générer

Voir `AUDIO_GUIDE_COUPE_DECALE.md` pour les specs complètes.

---

**TL;DR**: Ajouter `RuntimeAudioLoader` sur un GameObject, appuyer Play, entendre le beep = ça marche! 🔊
