# Guide Audio - Mariam Jongle (Coupe-Decalé)

## Esprit Musical : Coupe-Decalé Ivoirien

Le Coupe-Decalé est un genre musical né à Abidjan dans les années 2000, caractérisé par :
- **Rythmes énergiques** (90-150 BPM)
- **Percussions africaines** dominantes (djembé, balafon, kalimba)
- **Basses puissantes** et syncopées
- **Ambiance festive** et dansante
- **Influences** : coupé-décalé, zouglou, afrobeat, hip-hop africain

## Structure Audio du Jeu

### 1. Musique (4 tracks + 2 stings)

#### Menu Music (90 BPM) - Ambiance Chill
- **Style** : Afrobeat doux avec kalimba
- **Instruments** : Kalimba/balafon (mélodie), percussion légère, basse douce
- **Loop** : 16-32 secondes
- **Mood** : Accueillant, relaxant, invitation à jouer
- **Référence** : Afrobeat lounge, Magic System (ballades)

#### Gameplay 90 BPM - Act 1 (Learning)
- **Style** : Coupe-Decalé accessible
- **Instruments** : Djembé, basse électrique, clavier synthé
- **Structure** : Intro 4 bars → Verse 8 bars → Chorus 8 bars → Loop
- **Mood** : Enjoué, encourageant
- **Référence** : DJ Arafat, Serge Beynaud (tempo modéré)

#### Gameplay 120 BPM - Act 2 (Mastery)
- **Style** : Coupe-Decalé énergique
- **Instruments** : Percussions rapides, synth leads, talking drum
- **Structure** : Breakdowns courts, builds énergiques
- **Mood** : Festif, dansant, confiance
- **Référence** : DJ Lewis, Safarel Obiang (tempo accéléré)

#### Gameplay 150 BPM - Act 3 (Expert)
- **Style** : Coupe-Decalé intense + polyrythmes
- **Instruments** : Couches percussives multiples, basse agressive
- **Structure** : Transitions rapides, variation constante
- **Mood** : Exaltation, défi ultime
- **Référence** : Debordo Leekunfa, Molare (tempos intenses)

#### Victory Sting (3 secondes)
- **Style** : Fanfare de célébration africaine
- **Instruments** : Trompettes/cuivres, percussions festives, voix encourageantes
- **Mood** : Triomphe, fierté, accomplissement
- **Sample voices** : "Ayeee!", "Champion!", "C'est bon là!"

#### Game Over Sting (2 secondes)
- **Style** : Descente dramatique
- **Instruments** : Percussion grave (djun djun), synthé descendant
- **Mood** : Déception respectueuse (pas trop négatif)

### 2. Sound Effects (10 SFX essentiels)

#### Hits de Membres (3 variations)

**Hit_Pied.wav** (Existant ✓)
- **Type** : Percussion grave + claquement sec
- **Timbre** : Djembé grave (ton), impact corporel
- **Durée** : 50-100ms
- **Pitch** : Grave (100-200 Hz)

**Hit_Tete.wav** (Existant ✓)
- **Type** : Percussion médium + claquement métallique léger
- **Timbre** : Shaker + cloche douce
- **Durée** : 50-100ms
- **Pitch** : Medium (300-500 Hz)

**Hit_Epaule.wav** (Existant ✓)
- **Type** : Percussion aiguë + whoosh court
- **Timbre** : Kalimba + vent
- **Durée** : 50-100ms
- **Pitch** : Aigu (500-1000 Hz)

#### Étoiles

**Star_Collect.wav** (Existant ✓)
- **Type** : Mélodie ascendante courte + scintillement
- **Timbre** : Balafon arpège + clochettes
- **Durée** : 200-300ms
- **Notes** : Pentatonique majeure (C-D-E-G-A)

**Star_Miss.wav** (À créer)
- **Type** : Buzz descendant + respiration déçue
- **Timbre** : Synthé grave + souffle vocal
- **Durée** : 150-200ms
- **Mood** : Négatif mais encourageant

#### Combos

**Combo_5.wav** (Existant ✓)
- **Type** : Accord majeur + voix d'encouragement ("Ouais!")
- **Timbre** : Synthé + sample vocal
- **Durée** : 300-400ms

**Combo_10.wav** (À créer)
- **Type** : Fanfare courte + acclamation ("Ayeee!")
- **Timbre** : Cuivres + foule
- **Durée** : 400-500ms
- **Pitch** : +20% plus aigu que Combo_5

**Combo_Break.wav** (Existant ✓)
- **Type** : Crash cymbal + soupir
- **Timbre** : Cymbale cassée + respiration
- **Durée** : 200ms

#### UI & Système

**UI_Click.wav** (À créer)
- **Type** : Claquement sec + tonalité courte
- **Timbre** : Woodblock + kalimba note unique
- **Durée** : 30-50ms
- **Pitch** : 800-1200 Hz

**GameOver.wav** (Existant ✓)
- **Type** : Descente dramatique + percussion finale
- **Durée** : 1-2 secondes

## Assets Audio Requis

### Fichiers Existants (8)
✓ `/Audio/Music/Gameplay_90BPM.mp3`
✓ `/Audio/SFX/Hit_Pied.wav`
✓ `/Audio/SFX/Hit_Tete.wav`
✓ `/Audio/SFX/Hit_Epaule.wav`
✓ `/Audio/SFX/Star_Collect.wav`
✓ `/Audio/SFX/Combo_5.wav`
✓ `/Audio/SFX/Combo_Break.wav`
✓ `/Audio/SFX/GameOver.wav`

### Fichiers à Créer/Acquérir (6)

#### Musique (4)
- [ ] `/Audio/Music/Menu_Music.mp3` (90 BPM, 32s loop)
- [ ] `/Audio/Music/Gameplay_120BPM.mp3` (120 BPM, 32s loop)
- [ ] `/Audio/Music/Gameplay_150BPM.mp3` (150 BPM, 32s loop)
- [ ] `/Audio/Music/Victory_Sting.wav` (3s)

#### SFX (2)
- [ ] `/Audio/SFX/Star_Miss.wav`
- [ ] `/Audio/SFX/Combo_10.wav`
- [ ] `/Audio/SFX/UI_Click.wav`

## Sources Audio Recommandées

### Option 1 : Création Personnalisée
**Logiciels recommandés** :
- **Ableton Live / FL Studio** : Composition complète
- **GarageBand** (iOS/Mac) : Bibliothèque African Drums
- **LMMS** (Gratuit) : Séquenceur + samples

**Sample Packs Coupe-Decalé** :
- "African Drums & Percussion" (Splice, Loopmasters)
- "Afrobeat Essentials" (Cymatics)
- "West African Rhythms" (Native Instruments)

### Option 2 : Musique Libre de Droits
**Plateformes** :
- **Epidemic Sound** : Catégorie "African" / "World Music"
- **Artlist** : Tag "Afrobeat", "African Percussion"
- **AudioJungle** : Recherche "Coupe Decale", "Afrobeat"

### Option 3 : Collaboration Artistes Ivoiriens
**Contacter** :
- Producteurs locaux d'Abidjan (DJ Arafat protégés)
- Studios d'enregistrement ivoiriens
- Freelancers sur Fiverr (tag "Afrobeat Producer")

## Configuration Technique Unity

### Import Settings

**Musique (MP3/OGG)** :
- **Load Type** : Streaming (pour économiser RAM)
- **Compression Format** : Vorbis (qualité 70-80%)
- **Sample Rate** : 44100 Hz
- **Force to Mono** : Non (garder stéréo pour richesse)
- **Preload Audio Data** : Non

**SFX (WAV)** :
- **Load Type** : Decompress on Load
- **Compression Format** : PCM (pas de compression)
- **Sample Rate** : 44100 Hz
- **Force to Mono** : Oui (économie mémoire)
- **Preload Audio Data** : Oui

### Mixer Setup

#### Master Bus
- **Volume** : -3 dB (headroom)
- **Limiter** : -0.1 dB ceiling

#### Music Bus
- **Volume** : -6 dB (laisser place aux SFX)
- **EQ High-Pass** : 80 Hz (enlever basses parasites)
- **Compression** : Ratio 2:1 (égaliser volume)

#### SFX Bus
- **Volume** : 0 dB
- **EQ** : Boost 2-5 kHz (+2 dB, clarté)
- **Reverb Send** : 10% (ambiance légère)

#### UI Bus
- **Volume** : -3 dB
- **High-Pass** : 500 Hz (UI sharp et distinct)

## Adaptive Audio System

### BPM Transitions (Déjà implémenté)
- **90 BPM** (Levels 1-5) : Apprentissage relaxé
- **120 BPM** (Levels 6-12) : Maîtrise énergique
- **150 BPM** (Levels 13-16) : Expertise intense

### Crossfade (MusicController)
- **Duration** : 1.5 secondes (transition douce)
- **Sync** : Position normalisée (continuité rythmique)

### Dynamic Ducking
- **Fever Mode** : Music -6 dB (SFX + voix prioritaires)
- **Boss Phase Change** : Music -3 dB pendant 0.5s (impact)
- **Combo Milestone** : Music -2 dB pendant 0.3s (highlight)

### Combo Pitch Escalation
- **Combo 5** : Pitch 1.0x
- **Combo 10** : Pitch 1.1x
- **Combo 20** : Pitch 1.2x
- **Combo 30+** : Pitch 1.3x

## Authenticité Culturelle

### Voix Ivoiriennes
**Intégrer samples vocaux locaux** :
- "Ayeee!" (célébration)
- "C'est chaud!" (encouragement)
- "On est ensemble!" (solidarité)
- "Vas-y champion!" (motivation)

### Instruments Traditionnels
**Prioritaires** :
- **Djembé** : Percussion de base (hits)
- **Balafon** : Mélodie (étoiles, UI)
- **Kalimba** : Ambiance magique (collecte)
- **Talking Drum** : Tension rythmique (boss)

### Éviter
- Sons trop "génériques EDM"
- Samples asiatiques/latino (hors contexte)
- Voix anglaises uniquement (préférer français/nouchi)

## Testing Audio

### Checklist de Vérification
- [ ] Tous les AudioClips assignés dans AudioManager Inspector
- [ ] Volume musique/SFX équilibré (70%/80% default)
- [ ] Aucun clipping (vu dans Mixer)
- [ ] Transitions BPM fluides entre niveaux
- [ ] SFX ne se coupent pas (pool de 8 sources)
- [ ] Pas de lag audio sur mobile (tester build Android/iOS)

### Debug Commands
**Console Unity** :
```csharp
// Tester système audio
AudioManager.Instance.PlayUIClick();
AudioManager.Instance.SetMusicVolume(0.5f);

// Forcer changement BPM
GameEvents.FireMusicBPMChanged("Gameplay_120BPM");
```

## Prochaines Étapes

1. **Immédiat** (Phase 5)
   - [x] Créer ProceduralAudioGenerator (sons temporaires)
   - [ ] Assigner fichiers audio existants dans AudioManager (Unity Editor)
   - [ ] Tester système audio en Play Mode

2. **Court terme** (Phase 6)
   - [ ] Commander/créer musiques 120 BPM et 150 BPM
   - [ ] Générer SFX manquants (Star_Miss, Combo_10, UI_Click)
   - [ ] Enregistrer samples vocaux ivoiriens

3. **Moyen terme** (Phase 7-8)
   - [ ] Implémenter Audio Mixer avec buses (Music/SFX/UI)
   - [ ] Ajouter ducking dynamique (Fever mode)
   - [ ] Polir crossfade transitions

4. **Long terme** (Phase 9+)
   - [ ] Enregistrer musique originale avec artistes ivoiriens
   - [ ] Capturer SFX authentiques (percussion, voix, ambiances Abidjan)
   - [ ] Masteriser tous les assets audio professionnellement

---

**Note** : Le ProceduralAudioGenerator fournit des sons de test, mais pour l'expérience finale, il faut des enregistrements authentiques d'instruments et voix ivoiriens pour capturer l'esprit du Coupe-Decalé.
