using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class MusicManager : MonoBehaviour
{
	public AudioSource musicSource;

	public AudioMixer masterMixer;
	public AudioMixerGroup sfxMixer;
	public AudioMixerGroup uiMixer;
	public AudioMixerGroup musicMixer;
	public AudioMixerGroup voiceMixer;
	public DefaultMixerTarget defaultMixer = DefaultMixerTarget.None;

	public static readonly string mainVolumeParam = "Master";
	public static readonly string sfxVolumeParam = "SFX";
	public static readonly string uiVolumeParam = "UI";
	public static readonly string musicVolumeParam = "Music";
	public static readonly string voiceVolumeParam = "Voice";

	[SerializeField] private AudioBank soundBank;
	[SerializeField] private AudioBank musicBank;

	AudioLowPassFilter muffle => GetComponent<AudioLowPassFilter>();
	public void SetMuffle(int wha) { muffle.cutoffFrequency = wha; }

	// Singleton

	public static MusicManager Instance { get; private set; }

	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
			//DontDestroyOnLoad(gameObject);
			InitBanks();
			musicSource.outputAudioMixerGroup = musicMixer;
		}
		else
		{
			Destroy(gameObject);
		}
	}

	private void Start()
	{
		InitMixer();
		masterMixer.updateMode = AudioMixerUpdateMode.UnscaledTime;
	}

	// Update

	private void Update()
	{
		SetPitchByTimeScale();
	}

	// Initialization

	private void InitBanks()
	{
		soundBank.Build();
		musicBank.Build();
	}

	private void InitMixer()
	{
		SetMixerFromPref(mainVolumeParam);
		SetMixerFromPref(musicVolumeParam);
		SetMixerFromPref(sfxVolumeParam);
		SetMixerFromPref(uiVolumeParam);
	}

	// Public Functions

	// Play Sounds

	public static void Play(string clip, AudioMixerGroup mixerTarget, Vector3? position = null)
	{
		if (Instance.soundBank.TryGetAudio(clip, out AudioClip audioClip))
		{
			GameObject clipObj = new GameObject(clip, typeof(AudioDestroyer));
			AudioSource src = clipObj.AddComponent<AudioSource>();
			if (position.HasValue)
			{
				clipObj.transform.position = position.Value;
				src.spatialBlend = 1;
				src.rolloffMode = AudioRolloffMode.Linear;
				src.maxDistance = 50;
				src.dopplerLevel = 0;
			}
			src.clip = audioClip;
			src.outputAudioMixerGroup = mixerTarget;
			src.Play();
		}
		else
		{
			Debug.LogWarning($"AudioClip '{clip}' not present in audio bank");
		}
	}

	public static void Play(string clip, MixerTarget mixerTarget, Vector3? position = null)
	{
		if (Instance != null) Play(clip, Instance.GetMixerGroup(mixerTarget), position);
	}

	public static void Play(string clip, string mixerTarget, Vector3? position = null)
	{
		if (Instance != null) Play(clip, Instance.GetMixerGroup(mixerTarget), position);
	}

	public static void Play(string clip, Vector3? position = null)
	{
		Play(clip, MixerTarget.Default, position);
	}

	// Play Music

	public static void PlayMusic(string music, bool loop = true)
	{
		if (string.IsNullOrEmpty(music) == false)
		{
			if (Instance.musicBank.TryGetAudio(music, out AudioClip audio))
			{
				Instance.musicSource.clip = audio;
				Instance.musicSource.loop = loop;
				Instance.musicSource.Play();
			}
			else
			{
				Debug.LogWarning($"AudioClip '{music}' not present in music bank");
			}
		}
	}

	public static void PauseMusic()
	{
		//Instance.masterMixer.FindSnapshot("Paused").TransitionTo(0.5f);
		Instance.musicSource.Pause();
	}

	public static void UnpauseMusic()
	{
		//Instance.masterMixer.FindSnapshot("Default").TransitionTo(0.5f);
		Instance.musicSource.UnPause();
	}

	public static void StopMusic()
	{
		Instance.musicSource.Stop();
		Instance.musicSource.clip = null;
	}

	// Volume

	public static void SetVolumeMaster(float value)
	{
		Instance.masterMixer.SetFloat(mainVolumeParam, ToDecibels(value));
		SetPref(mainVolumeParam, value);
	}

	public static void SetVolumeSFX(float value)
	{
		Instance.masterMixer.SetFloat(sfxVolumeParam, ToDecibels(value));
		SetPref(sfxVolumeParam, value);
	}

	public static void SetVolumeUI(float value)
	{
		Instance.masterMixer.SetFloat(uiVolumeParam, ToDecibels(value));
		SetPref(uiVolumeParam, value);
	}

	public static void SetVolumeMusic(float value)
	{
		Instance.masterMixer.SetFloat(musicVolumeParam, ToDecibels(value));
		SetPref(musicVolumeParam, value);
	}

	public static void SetVolumeVoice(float value)
	{
		Instance.masterMixer.SetFloat(voiceVolumeParam, ToDecibels(value));
		SetPref(voiceVolumeParam, value);
	}

	public static float ToDecibels(float value)
	{
		if (value == 0) return -80;
		return Mathf.Log10(value) * 20;
	}

	public static float FromDecibels(float db)
	{
		if (db == -80) return 0;
		return Mathf.Pow(10, db / 20);
	}

	public static float GetFloatNormalized(string param)
	{
		if (Instance.masterMixer.GetFloat(param, out float v)) return FromDecibels(v);
		return -1;
	}

	// Prefs

	public static float GetPref(string pref)
	{
		float v = PlayerPrefs.GetFloat(pref, 0.75f);
		return v;
	}

	private static void SetPref(string pref, float val)
	{
		PlayerPrefs.SetFloat(pref, val);
	}

	private void SetMixerFromPref(string pref)
	{
		masterMixer.SetFloat(pref, ToDecibels(GetPref(pref)));
	}

	// Mixer & Other

	static void SetPitchByTimeScale()
	{
		//Instance.masterMixer.SetFloat("SFXPitch", Time.timeScale);
	}

	private AudioMixerGroup DefaultMixerGroup()
	{
		return GetMixerGroup((MixerTarget)Instance.defaultMixer);
	}

	private AudioMixerGroup GetMixerGroup(MixerTarget target)
	{
		if (target == MixerTarget.None) return null;
		if (target == MixerTarget.Default) return GetMixerGroup((MixerTarget)defaultMixer);
		if (target == MixerTarget.SFX) return sfxMixer;
		if (target == MixerTarget.UI) return uiMixer;
		throw new System.Exception("Invalid MixerTarget");
	}

	private AudioMixerGroup GetMixerGroup(string target)
	{
		AudioMixerGroup[] foundGroups = masterMixer.FindMatchingGroups(target);
		if (foundGroups.Length > 0) return foundGroups[0];
		throw new System.Exception($"No mixer group by the name {target} could be found");
	}

	public enum MixerTarget { None, Default, SFX, UI }
	public enum DefaultMixerTarget { None = MixerTarget.None, SFX = MixerTarget.SFX, UI = MixerTarget.UI }

	[System.Serializable]
	public class BankKVP
	{
		public string Key;
		public AudioClip Value;
	}

	[System.Serializable]
	public class AudioBank
	{
		[SerializeField] private BankKVP[] kvps;
		private readonly Dictionary<string, AudioClip> dictionary = new Dictionary<string, AudioClip>();

		public bool Validate()
		{
			if (kvps.Length == 0) return false;

			List<string> keys = new List<string>();
			foreach (var kvp in kvps)
			{
				if (keys.Contains(kvp.Key)) return false;
				keys.Add(kvp.Key);
			}
			return true;
		}

		public void Build()
		{
			if (Validate())
			{
				for (int i = 0; i < kvps.Length; i++)
				{
					dictionary.Add(kvps[i].Key, kvps[i].Value);
				}
			}
		}

		public bool TryGetAudio(string key, out AudioClip audio)
		{
			return dictionary.TryGetValue(key, out audio);
		}
	}

#if UNITY_EDITOR
	[CustomPropertyDrawer(typeof(AudioBank))]
	public class AudioBankDrawer : PropertyDrawer
	{
		public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
		{
			return EditorGUI.GetPropertyHeight(property.FindPropertyRelative("kvps"));
		}

		public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
		{
			EditorGUI.BeginProperty(position, label, property);
			EditorGUI.PropertyField(position, property.FindPropertyRelative("kvps"),label, true);
			EditorGUI.EndProperty();
		}
	}

	[CustomPropertyDrawer(typeof(BankKVP))]
	public class BankKVPDrawer : PropertyDrawer
	{
		public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
		{

			EditorGUI.BeginProperty(position, label, property);

			Rect rect1 = new Rect(position.x, position.y, position.width / 2 - 4, position.height);
			Rect rect2 = new Rect(position.center.x + 2, position.y, position.width / 2 - 4, position.height);

			EditorGUI.PropertyField(rect1, property.FindPropertyRelative("Key"), GUIContent.none);
			EditorGUI.PropertyField(rect2, property.FindPropertyRelative("Value"), GUIContent.none);

			EditorGUI.EndProperty();
		}
	}
#endif
}
