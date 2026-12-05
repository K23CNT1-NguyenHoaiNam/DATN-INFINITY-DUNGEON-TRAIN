using System;
using System.Collections;
using UnityEngine;

namespace InfiniteDungeon.Audio
{
    /// <summary>
    /// Hệ thống Quản lý Âm thanh Toàn diện (Audio Feedback System).
    /// Hỗ trợ cả file âm thanh tải từ Resources/Audio và cơ chế Tự Tổng Hợp Sóng Âm (Procedural Audio Synth)
    /// đảm bảo 100% các sự kiện chiến đấu, nhạc nền thường, nhạc Boss, nhặt đồ và giao diện đều có âm thanh sống động!
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        private static AudioManager _instance;
        public static AudioManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<AudioManager>();
                    if (_instance == null)
                    {
                        var go = new GameObject("AudioManager");
                        _instance = go.AddComponent<AudioManager>();
                        DontDestroyOnLoad(go);
                    }
                }
                return _instance;
            }
        }

        [Header("Audio Sources")]
        private AudioSource _musicSource;
        private AudioSource _sfxSource;
        private AudioSource[] _sfxPool;
        private int _poolIndex = 0;
        private const int SFX_POOL_SIZE = 8;

        [Header("Volume Settings")]
        [Range(0f, 1f)] public float masterVolume = 1.0f;
        [Range(0f, 1f)] public float musicVolume = 0.65f;
        [Range(0f, 1f)] public float sfxVolume = 0.85f;

        [Header("Clips Cache")]
        private AudioClip _bgmDungeon;
        private AudioClip _bgmBoss;
        private AudioClip _sfxHitNormal;
        private AudioClip _sfxHitCrit;
        private AudioClip _sfxPlayerHurtFlesh;
        private AudioClip _sfxPlayerHurtArmor;
        private AudioClip _sfxLevelUp;
        private AudioClip _sfxCardSelect;
        private AudioClip _sfxMeleeSlash;
        private AudioClip _sfxRangedShoot;
        private AudioClip _sfxCoinPickup;
        private AudioClip _sfxXpPickup;
        private AudioClip _sfxHealthPickup;
        private AudioClip _sfxCarriageCleared;
        private AudioClip _sfxChestOpen;
        private AudioClip _sfxDash;

        private Coroutine _musicFadeCoroutine;
        private bool _isBossMusicActive = false;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeAudioSources();
            GenerateOrLoadAllClips();
        }

        private void Start()
        {
            // Tự động phát nhạc nền hầm ngục toa tàu khi bắt đầu
            PlayDungeonMusic();
        }

        private void InitializeAudioSources()
        {
            if (PlayerPrefs.HasKey("MasterVolume"))
            {
                masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1.0f);
            }
            if (PlayerPrefs.HasKey("MusicVolume"))
            {
                musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.65f);
            }
            if (PlayerPrefs.HasKey("SfxVolume"))
            {
                sfxVolume = PlayerPrefs.GetFloat("SfxVolume", 0.85f);
            }
            AudioListener.volume = masterVolume;

            // Đảm bảo luôn có AudioListener trong Scene tránh cảnh báo Unity
            if (FindObjectOfType<AudioListener>() == null)
            {
                var mainCam = Camera.main;
                if (mainCam != null && mainCam.GetComponent<AudioListener>() == null)
                {
                    mainCam.gameObject.AddComponent<AudioListener>();
                }
                else
                {
                    gameObject.AddComponent<AudioListener>();
                }
            }

            // Music AudioSource (Looping)
            _musicSource = gameObject.AddComponent<AudioSource>();
            _musicSource.loop = true;
            _musicSource.playOnAwake = false;
            _musicSource.volume = musicVolume * masterVolume;
            _musicSource.spatialBlend = 0f; // 2D Sound

            // Main SFX AudioSource
            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.loop = false;
            _sfxSource.playOnAwake = false;
            _sfxSource.volume = sfxVolume * masterVolume;
            _sfxSource.spatialBlend = 0f;

            // SFX Voice Pool (tránh việc âm thanh bị cắt cụt khi nhiều quái bị đánh cùng lúc)
            _sfxPool = new AudioSource[SFX_POOL_SIZE];
            for (int i = 0; i < SFX_POOL_SIZE; i++)
            {
                var src = gameObject.AddComponent<AudioSource>();
                src.loop = false;
                src.playOnAwake = false;
                src.volume = sfxVolume * masterVolume;
                src.spatialBlend = 0f;
                _sfxPool[i] = src;
            }
        }

        public void SetMasterVolume(float vol)
        {
            masterVolume = Mathf.Clamp01(vol);
            AudioListener.volume = masterVolume;
            ApplyAudioSourceVolumes();
            PlayerPrefs.SetFloat("MasterVolume", masterVolume);
            PlayerPrefs.Save();
        }

        public void SetMusicVolume(float vol)
        {
            musicVolume = Mathf.Clamp01(vol);
            ApplyAudioSourceVolumes();
            PlayerPrefs.SetFloat("MusicVolume", musicVolume);
            PlayerPrefs.Save();
        }

        public void SetSfxVolume(float vol)
        {
            sfxVolume = Mathf.Clamp01(vol);
            ApplyAudioSourceVolumes();
            PlayerPrefs.SetFloat("SfxVolume", sfxVolume);
            PlayerPrefs.Save();
        }

        private void ApplyAudioSourceVolumes()
        {
            if (_musicSource != null) _musicSource.volume = musicVolume * masterVolume;
            if (_sfxSource != null) _sfxSource.volume = sfxVolume * masterVolume;
            if (_sfxPool != null)
            {
                for (int i = 0; i < _sfxPool.Length; i++)
                {
                    if (_sfxPool[i] != null) _sfxPool[i].volume = sfxVolume * masterVolume;
                }
            }
        }

        // =========================================================================
        // 1. NHẠC NỀN TOA TÀU & ĐẠI CHIẾN BOSS (BACKGROUND MUSIC - BGM)
        // =========================================================================

        public void PlayDungeonMusic()
        {
            if (_isBossMusicActive || !_musicSource.isPlaying)
            {
                _isBossMusicActive = false;
                CrossFadeMusic(_bgmDungeon, 1.0f);
            }
        }

        public void PlayBossMusic()
        {
            if (!_isBossMusicActive)
            {
                _isBossMusicActive = true;
                CrossFadeMusic(_bgmBoss, 0.6f);
            }
        }

        private void CrossFadeMusic(AudioClip newClip, float fadeDuration)
        {
            if (newClip == null) return;
            if (_musicFadeCoroutine != null) StopCoroutine(_musicFadeCoroutine);
            _musicFadeCoroutine = StartCoroutine(CrossFadeRoutine(newClip, fadeDuration));
        }

        private IEnumerator CrossFadeRoutine(AudioClip newClip, float duration)
        {
            float targetVol = musicVolume * masterVolume;
            if (_musicSource.isPlaying)
            {
                float startVol = _musicSource.volume;
                for (float t = 0; t < duration * 0.5f; t += Time.unscaledDeltaTime)
                {
                    _musicSource.volume = Mathf.Lerp(startVol, 0f, t / (duration * 0.5f));
                    yield return null;
                }
            }

            _musicSource.clip = newClip;
            _musicSource.Play();

            for (float t = 0; t < duration * 0.5f; t += Time.unscaledDeltaTime)
            {
                _musicSource.volume = Mathf.Lerp(0f, targetVol, t / (duration * 0.5f));
                yield return null;
            }
            _musicSource.volume = targetVol;
            _musicFadeCoroutine = null;
        }

        // =========================================================================
        // 2. HIỆU ỨNG ÂM THANH CHIẾN ĐẤU (COMBAT SFX)
        // =========================================================================

        /// <summary>
        /// Gây sát thương lên quái vật (Thường hoặc Chí Mạng)
        /// </summary>
        public void PlayHitEnemy(bool isCrit)
        {
            if (isCrit)
            {
                PlaySfx(_sfxHitCrit, 1.0f, UnityEngine.Random.Range(0.92f, 1.08f));
            }
            else
            {
                PlaySfx(_sfxHitNormal, 0.75f, UnityEngine.Random.Range(0.90f, 1.15f));
            }
        }

        /// <summary>
        /// Người chơi nhận sát thương: Phân biệt giáp đỡ đòn (tiếng kim khí) và mất máu (tiếng thịch đòn đau)
        /// </summary>
        public void PlayPlayerHurt(bool hitArmor, bool hitHp)
        {
            if (hitArmor)
            {
                PlaySfx(_sfxPlayerHurtArmor, 0.95f, UnityEngine.Random.Range(0.95f, 1.10f));
            }
            if (hitHp)
            {
                PlaySfx(_sfxPlayerHurtFlesh, 1.0f, UnityEngine.Random.Range(0.85f, 1.05f));
            }
        }

        /// <summary>
        /// Âm thanh vung vũ khí cận chiến
        /// </summary>
        public void PlayAttackSlash()
        {
            PlaySfx(_sfxMeleeSlash, 0.65f, UnityEngine.Random.Range(0.90f, 1.20f));
        }

        /// <summary>
        /// Âm thanh bắn cung / đạn phép thuật
        /// </summary>
        public void PlayAttackRanged()
        {
            PlaySfx(_sfxRangedShoot, 0.70f, UnityEngine.Random.Range(0.95f, 1.15f));
        }

        /// <summary>
        /// Âm thanh lướt né đòn (Dash Whoosh)
        /// </summary>
        public void PlayDash()
        {
            PlaySfx(_sfxDash, 0.75f, UnityEngine.Random.Range(1.0f, 1.25f));
        }

        // =========================================================================
        // 3. HIỆU ỨNG GIAO DIỆN & LÊN CẤP (UI & LEVEL UP SFX)
        // =========================================================================

        /// <summary>
        /// Mở màn hình Thẻ Nâng Cấp khi Lên Cấp
        /// </summary>
        public void PlayLevelUpFanfare()
        {
            PlaySfx(_sfxLevelUp, 1.0f, 1.0f);
        }

        /// <summary>
        /// Click chọn thẻ bài nâng cấp thành công
        /// </summary>
        public void PlayCardSelect()
        {
            PlaySfx(_sfxCardSelect, 0.9f, 1.0f);
        }

        /// <summary>
        /// Âm thanh dọn sạch toa tàu (Carriage Cleared)
        /// </summary>
        public void PlayCarriageCleared()
        {
            PlaySfx(_sfxCarriageCleared, 0.9f, 1.0f);
        }

        // =========================================================================
        // 4. HIỆU ỨNG NHẶT ĐỒ & VẬT PHẨM (PICKUPS SFX)
        // =========================================================================

        public void PlayCoinPickup()
        {
            PlaySfx(_sfxCoinPickup, 0.75f, UnityEngine.Random.Range(0.95f, 1.15f));
        }

        public void PlayXpPickup()
        {
            PlaySfx(_sfxXpPickup, 0.60f, UnityEngine.Random.Range(0.92f, 1.12f));
        }

        public void PlayHealthPickup()
        {
            PlaySfx(_sfxHealthPickup, 0.85f, 1.0f);
        }

        public void PlayChestOpen()
        {
            PlaySfx(_sfxChestOpen, 0.85f, 1.0f);
        }

        // Helper play through voice pool
        public void PlaySfx(AudioClip clip, float volMultiplier = 1.0f, float pitch = 1.0f)
        {
            if (clip == null) return;
            AudioSource src = _sfxPool[_poolIndex];
            _poolIndex = (_poolIndex + 1) % SFX_POOL_SIZE;

            src.pitch = pitch;
            src.volume = sfxVolume * masterVolume * volMultiplier;
            src.PlayOneShot(clip);
        }

        // =========================================================================
        // 5. BỘ TỔNG HỢP SÓNG ÂM TỰ ĐỘNG (PROCEDURAL AUDIO SYNTHESIZER ENGINE)
        // =========================================================================

        private void GenerateOrLoadAllClips()
        {
            // Kiểm tra nếu trong Resources/Audio có file thì nạp, nếu không sẽ tự tổng hợp sóng âm chất lượng cao!
            _bgmDungeon = Resources.Load<AudioClip>("Audio/bgm_dungeon") ?? SynthDungeonBgm();
            _bgmBoss = Resources.Load<AudioClip>("Audio/bgm_boss") ?? SynthBossBgm();
            _sfxHitNormal = Resources.Load<AudioClip>("Audio/sfx_hit") ?? SynthHitNormal();
            _sfxHitCrit = Resources.Load<AudioClip>("Audio/sfx_crit") ?? SynthHitCrit();
            _sfxPlayerHurtFlesh = Resources.Load<AudioClip>("Audio/sfx_hurt") ?? SynthPlayerHurtFlesh();
            _sfxPlayerHurtArmor = Resources.Load<AudioClip>("Audio/sfx_armor_clang") ?? SynthPlayerHurtArmor();
            _sfxLevelUp = Resources.Load<AudioClip>("Audio/sfx_levelup") ?? SynthLevelUpFanfare();
            _sfxCardSelect = Resources.Load<AudioClip>("Audio/sfx_card_select") ?? SynthCardSelect();
            _sfxMeleeSlash = Resources.Load<AudioClip>("Audio/sfx_slash") ?? SynthMeleeSlash();
            _sfxRangedShoot = Resources.Load<AudioClip>("Audio/sfx_shoot") ?? SynthRangedShoot();
            _sfxCoinPickup = Resources.Load<AudioClip>("Audio/sfx_coin") ?? SynthCoinPickup();
            _sfxXpPickup = Resources.Load<AudioClip>("Audio/sfx_xp") ?? SynthXpPickup();
            _sfxHealthPickup = Resources.Load<AudioClip>("Audio/sfx_heal") ?? SynthHealthPickup();
            _sfxCarriageCleared = Resources.Load<AudioClip>("Audio/sfx_carriage_clear") ?? SynthCarriageClear();
            _sfxChestOpen = Resources.Load<AudioClip>("Audio/sfx_chest") ?? SynthChestOpen();
            _sfxDash = Resources.Load<AudioClip>("Audio/sfx_dash") ?? SynthDash();
        }

        private AudioClip SynthDash()
        {
            int sampleRate = 22050;
            float duration = 0.18f;
            int count = (int)(sampleRate * duration);
            float[] samples = new float[count];

            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count;
                float noise = (UnityEngine.Random.value * 2f - 1f);
                float envelope = Mathf.Sin(t * Mathf.PI);
                float tone = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(450f, 180f, t) * ((float)i / sampleRate));
                samples[i] = (noise * 0.4f + tone * 0.6f) * envelope * 0.5f;
            }

            var clip = AudioClip.Create("Synth_Dash", count, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        // --- Synth BGM Toa Tàu Hầm Ngục (Không Bass - Ethereal Ambient & Chime, 6.4 giây lặp liền mạch) ---
        private AudioClip SynthDungeonBgm()
        {
            int sampleRate = 22050;
            float duration = 6.4f; // 4 bars at 75 BPM
            int samplesCount = (int)(sampleRate * duration);
            float[] samples = new float[samplesCount];

            // Hòa âm không bass (Dm -> Bb -> C -> Dm), tất cả nốt từ D4 (293Hz) trở lên
            float[][] chordFrequencies = new float[][]
            {
                new float[] { 293.66f, 349.23f, 440.00f }, // Dm: D4, F4, A4
                new float[] { 293.66f, 349.23f, 466.16f }, // Bb: D4, F4, Bb4
                new float[] { 329.63f, 392.00f, 523.25f }, // C:  E4, G4, C5
                new float[] { 293.66f, 440.00f, 587.33f }  // Dm: D4, A4, D5
            };
            float barDuration = duration / chordFrequencies.Length;
            float[] chimeNotes = { 587.33f, 659.25f, 783.99f, 880.00f, 783.99f, 659.25f, 587.33f, 440.00f };
            float chimeStep = duration / chimeNotes.Length;

            for (int i = 0; i < samplesCount; i++)
            {
                float t = (float)i / sampleRate;
                int barIndex = (int)(t / barDuration) % chordFrequencies.Length;
                float[] chord = chordFrequencies[barIndex];

                // 1. Ambient Chime Pad (Lush ethereal harmonic pad, không có sub-bass)
                float padLfo = 0.55f + 0.45f * Mathf.Sin(2f * Mathf.PI * 0.35f * t);
                float pad = (
                    Mathf.Sin(2f * Mathf.PI * chord[0] * t) * 0.22f +
                    Mathf.Sin(2f * Mathf.PI * chord[1] * t) * 0.18f +
                    Mathf.Sin(2f * Mathf.PI * chord[2] * t) * 0.14f
                ) * padLfo;

                // 2. Chime melody nhẹ nhàng
                int chimeIdx = (int)(t / chimeStep) % chimeNotes.Length;
                float chimeFreq = chimeNotes[chimeIdx];
                float chimeFrac = (t % chimeStep) / chimeStep;
                float chimeEnv = Mathf.Exp(-4.5f * chimeFrac);
                float chime = Mathf.Sin(2f * Mathf.PI * chimeFreq * t) * chimeEnv * 0.16f;

                // 3. Tiếng nhịp bánh tàu ray nhẹ nhàng
                float beatFrac = (t % 0.4f) / 0.4f;
                float railClick = 0f;
                if (beatFrac < 0.06f)
                {
                    float clickEnv = 1f - (beatFrac / 0.06f);
                    railClick = (UnityEngine.Random.value * 2f - 1f) * clickEnv * 0.12f;
                }

                // Khử click đầu/cuối vòng lặp (Seamless loop edge fade)
                float edgeFade = 1f;
                if (i < 500) edgeFade = i / 500f;
                else if (i > samplesCount - 500) edgeFade = (samplesCount - i) / 500f;

                samples[i] = (pad + chime + railClick) * edgeFade * 0.85f;
            }

            var clip = AudioClip.Create("Bgm_Dungeon_Synth", samplesCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        // --- Synth BGM Đại Chiến Trùm Boss (Fast Battle Synth, 4.8 giây lặp liền mạch, 135 BPM) ---
        private AudioClip SynthBossBgm()
        {
            int sampleRate = 22050;
            float duration = 4.8f; // 135 BPM drive
            int samplesCount = (int)(sampleRate * duration);
            float[] samples = new float[samplesCount];

            float[] arpNotes = { 82.41f, 98.00f, 110.00f, 123.47f, 146.83f, 164.81f }; // E-Minor
            float stepTime = duration / 16f; // 16th beat rhythm

            for (int i = 0; i < samplesCount; i++)
            {
                float t = (float)i / sampleRate;
                int step = (int)(t / stepTime) % arpNotes.Length;
                float arpFreq = arpNotes[step];

                // 1. Driving four-on-the-floor Kick drum every 0.44s
                float kickFrac = (t % 0.444f) / 0.444f;
                float kick = 0f;
                if (kickFrac < 0.22f)
                {
                    float kickEnv = 1f - (kickFrac / 0.22f);
                    float kickFreq = Mathf.Lerp(160f, 40f, kickFrac / 0.22f);
                    kick = Mathf.Sin(2f * Mathf.PI * kickFreq * t) * kickEnv * 0.65f;
                }

                // 2. Aggressive sawtooth running battle bass
                float sawPhase = (t * arpFreq) % 1f;
                float saw = (sawPhase * 2f - 1f) * 0.22f;

                // 3. Tension high drone (E5)
                float tensionDrone = Mathf.Sin(2f * Mathf.PI * 659.25f * t) * 0.08f;

                // Edge fade for looping
                float edgeFade = 1f;
                if (i < 500) edgeFade = i / 500f;
                else if (i > samplesCount - 500) edgeFade = (samplesCount - i) / 500f;

                samples[i] = (kick + saw + tensionDrone) * edgeFade * 0.85f;
            }

            var clip = AudioClip.Create("Bgm_Boss_Synth", samplesCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        // --- SFX: Đánh trúng quái thường (Punchy Impact) ---
        private AudioClip SynthHitNormal()
        {
            int sampleRate = 22050;
            float duration = 0.08f;
            int count = (int)(sampleRate * duration);
            float[] samples = new float[count];

            for (int i = 0; i < count; i++)
            {
                float progress = (float)i / count;
                float env = 1f - progress;
                float freq = Mathf.Lerp(280f, 65f, progress);
                float tone = Mathf.Sin(2f * Mathf.PI * freq * ((float)i / sampleRate));
                float noise = (UnityEngine.Random.value * 2f - 1f) * 0.25f;
                samples[i] = (tone * 0.75f + noise) * env * 0.85f;
            }

            var clip = AudioClip.Create("Sfx_Hit_Normal", count, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        // --- SFX: Đòn Chí Mạng (Heavy Crunch Impact) ---
        private AudioClip SynthHitCrit()
        {
            int sampleRate = 22050;
            float duration = 0.16f;
            int count = (int)(sampleRate * duration);
            float[] samples = new float[count];

            for (int i = 0; i < count; i++)
            {
                float progress = (float)i / count;
                float env = Mathf.Pow(1f - progress, 1.5f);
                float freq = Mathf.Lerp(360f, 40f, progress);
                float tone = Mathf.Sin(2f * Mathf.PI * freq * ((float)i / sampleRate));
                // Bổ sung méo tiếng hài hòa (Crunch distortion)
                float crunch = Mathf.Clamp(tone * 1.8f, -0.9f, 0.9f);
                float noise = (UnityEngine.Random.value * 2f - 1f) * 0.35f * env;
                samples[i] = (crunch * 0.7f + noise) * env;
            }

            var clip = AudioClip.Create("Sfx_Hit_Crit", count, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        // --- SFX: Người chơi mất máu (Flesh Hurt Thud) ---
        private AudioClip SynthPlayerHurtFlesh()
        {
            int sampleRate = 22050;
            float duration = 0.13f;
            int count = (int)(sampleRate * duration);
            float[] samples = new float[count];

            for (int i = 0; i < count; i++)
            {
                float progress = (float)i / count;
                float env = 1f - progress;
                float freq = Mathf.Lerp(130f, 35f, progress);
                float thud = Mathf.Sin(2f * Mathf.PI * freq * ((float)i / sampleRate));
                samples[i] = thud * env * 0.9f;
            }

            var clip = AudioClip.Create("Sfx_Player_Hurt_Flesh", count, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        // --- SFX: Giáp cản đòn (Metallic Clang / Shield Ring) ---
        private AudioClip SynthPlayerHurtArmor()
        {
            int sampleRate = 22050;
            float duration = 0.14f;
            int count = (int)(sampleRate * duration);
            float[] samples = new float[count];

            for (int i = 0; i < count; i++)
            {
                float progress = (float)i / count;
                float env = Mathf.Exp(-6f * progress);
                float t = (float)i / sampleRate;
                // Hai sóng hài kim loại cộng hưởng (1180Hz + 2420Hz)
                float clang1 = Mathf.Sin(2f * Mathf.PI * 1180f * t);
                float clang2 = Mathf.Sin(2f * Mathf.PI * 2420f * t) * 0.5f;
                samples[i] = (clang1 + clang2) * env * 0.75f;
            }

            var clip = AudioClip.Create("Sfx_Player_Hurt_Armor", count, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        // --- SFX: Hiển thị Thẻ Nâng Cấp khi Lên Cấp (Ascending Crystal Fanfare) ---
        private AudioClip SynthLevelUpFanfare()
        {
            int sampleRate = 22050;
            float duration = 0.65f;
            int count = (int)(sampleRate * duration);
            float[] samples = new float[count];

            // Chuỗi hợp âm vinh quang: C5, E5, G5, C6, G6
            float[] notes = { 523.25f, 659.25f, 783.99f, 1046.50f, 1567.98f };
            float step = duration / notes.Length;

            for (int i = 0; i < count; i++)
            {
                float t = (float)i / sampleRate;
                int noteIdx = Mathf.Min(notes.Length - 1, (int)(t / step));
                float freq = notes[noteIdx];
                float noteT = t - (noteIdx * step);
                float env = Mathf.Clamp01(1f - (noteT / (step * 1.5f)));

                float tone = Mathf.Sin(2f * Mathf.PI * freq * t);
                float shimmer = Mathf.Sin(2f * Mathf.PI * (freq * 2.01f) * t) * 0.35f;
                samples[i] = (tone + shimmer) * env * 0.65f;
            }

            var clip = AudioClip.Create("Sfx_Level_Up_Fanfare", count, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        // --- SFX: Click chọn thẻ nâng cấp (Snappy affirmative UI click) ---
        private AudioClip SynthCardSelect()
        {
            int sampleRate = 22050;
            float duration = 0.05f;
            int count = (int)(sampleRate * duration);
            float[] samples = new float[count];

            for (int i = 0; i < count; i++)
            {
                float progress = (float)i / count;
                float env = 1f - progress;
                float tone = Mathf.Sin(2f * Mathf.PI * 880f * ((float)i / sampleRate));
                samples[i] = tone * env * 0.75f;
            }

            var clip = AudioClip.Create("Sfx_Card_Select", count, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        // --- SFX: Nhặt Đồng Vàng (Sparkling Double Chime) ---
        private AudioClip SynthCoinPickup()
        {
            int sampleRate = 22050;
            float duration = 0.15f;
            int count = (int)(sampleRate * duration);
            float[] samples = new float[count];

            for (int i = 0; i < count; i++)
            {
                float t = (float)i / sampleRate;
                float freq = (t < 0.07f) ? 987.77f : 1318.51f; // B5 -> E6
                float noteT = (t < 0.07f) ? t : (t - 0.07f);
                float env = Mathf.Clamp01(1f - (noteT / 0.08f));
                samples[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.65f;
            }

            var clip = AudioClip.Create("Sfx_Coin_Pickup", count, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        // --- SFX: Nhặt Ngọc Kinh Nghiệm (Crystal Blip) ---
        private AudioClip SynthXpPickup()
        {
            int sampleRate = 22050;
            float duration = 0.08f;
            int count = (int)(sampleRate * duration);
            float[] samples = new float[count];

            for (int i = 0; i < count; i++)
            {
                float progress = (float)i / count;
                float env = 1f - progress;
                float freq = Mathf.Lerp(600f, 1200f, progress);
                samples[i] = Mathf.Sin(2f * Mathf.PI * freq * ((float)i / sampleRate)) * env * 0.5f;
            }

            var clip = AudioClip.Create("Sfx_Xp_Pickup", count, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        // --- SFX: Vung kiếm cận chiến (Whoosh Blade Slash) ---
        private AudioClip SynthMeleeSlash()
        {
            int sampleRate = 22050;
            float duration = 0.10f;
            int count = (int)(sampleRate * duration);
            float[] samples = new float[count];

            for (int i = 0; i < count; i++)
            {
                float progress = (float)i / count;
                float env = Mathf.Sin(progress * Mathf.PI);
                float whiteNoise = (UnityEngine.Random.value * 2f - 1f);
                float pitchTone = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(450f, 150f, progress) * ((float)i / sampleRate));
                samples[i] = (whiteNoise * 0.6f + pitchTone * 0.4f) * env * 0.55f;
            }

            var clip = AudioClip.Create("Sfx_Melee_Slash", count, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        // --- SFX: Bắn tầm xa (Arrow Twang / Magic Zap) ---
        private AudioClip SynthRangedShoot()
        {
            int sampleRate = 22050;
            float duration = 0.11f;
            int count = (int)(sampleRate * duration);
            float[] samples = new float[count];

            for (int i = 0; i < count; i++)
            {
                float progress = (float)i / count;
                float env = 1f - progress;
                float freq = Mathf.Lerp(620f, 220f, progress);
                samples[i] = Mathf.Sin(2f * Mathf.PI * freq * ((float)i / sampleRate)) * env * 0.55f;
            }

            var clip = AudioClip.Create("Sfx_Ranged_Shoot", count, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        // --- SFX: Hồi máu (Warm chime) ---
        private AudioClip SynthHealthPickup()
        {
            int sampleRate = 22050;
            float duration = 0.22f;
            int count = (int)(sampleRate * duration);
            float[] samples = new float[count];

            for (int i = 0; i < count; i++)
            {
                float progress = (float)i / count;
                float env = 1f - progress;
                float freq = Mathf.Lerp(330f, 660f, progress);
                samples[i] = Mathf.Sin(2f * Mathf.PI * freq * ((float)i / sampleRate)) * env * 0.6f;
            }

            var clip = AudioClip.Create("Sfx_Health_Pickup", count, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        // --- SFX: Vượt qua toa tàu (Fanfare) ---
        private AudioClip SynthCarriageClear()
        {
            int sampleRate = 22050;
            float duration = 0.45f;
            int count = (int)(sampleRate * duration);
            float[] samples = new float[count];

            float[] notes = { 440f, 554.37f, 659.25f }; // A4, C#5, E5
            float step = duration / notes.Length;

            for (int i = 0; i < count; i++)
            {
                float t = (float)i / sampleRate;
                int idx = Mathf.Min(notes.Length - 1, (int)(t / step));
                float freq = notes[idx];
                float env = 1f - ((t - idx * step) / step);
                samples[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * Mathf.Clamp01(env) * 0.65f;
            }

            var clip = AudioClip.Create("Sfx_Carriage_Clear", count, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        // --- SFX: Mở rương báu ---
        private AudioClip SynthChestOpen()
        {
            int sampleRate = 22050;
            float duration = 0.25f;
            int count = (int)(sampleRate * duration);
            float[] samples = new float[count];

            for (int i = 0; i < count; i++)
            {
                float progress = (float)i / count;
                float env = 1f - progress;
                float tone = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(180f, 520f, progress) * ((float)i / sampleRate));
                float noise = (UnityEngine.Random.value * 2f - 1f) * 0.25f * (1f - progress);
                samples[i] = (tone * 0.7f + noise) * env * 0.7f;
            }

            var clip = AudioClip.Create("Sfx_Chest_Open", count, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
