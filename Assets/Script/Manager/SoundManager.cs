using Cysharp.Threading.Tasks;
using MyChocolate;
using System.ComponentModel;
using UnityEngine;

public sealed class SoundManager : SingletonBase<SoundManager>
{
    [SerializeField] private AudioSource AudioSource_Melanger;
    [SerializeField] private string _melangerSoundId;

    [SerializeField] private AudioSource AudioSource_Ingredient;
    [SerializeField] private string _ingredientSoundId;

    [SerializeField] private AudioSource AudioSource_Powder;
    [SerializeField] private string _powderSoundId;
    [SerializeField] private string[] _powderIngredientIds;

    [SerializeField] private AudioSource AudioSource_Butter;
    [SerializeField] private string _butterSoundId;
    [SerializeField] private string _butterIngredientId;

    [SerializeField] private AudioSource AudioSource_Pour;
    [SerializeField] private string _pourSoundId;

    private MelangerViewModel _melanger;
    private ResourceManager _resources;
    private string _melangerAddress;
    private string _ingredientAddress;
    private string _powderAddress;
    private string _butterAddress;
    private string _pourAddress;

    private void Start()
    {
        if (Instance != this)
            return;

        _melanger = GameServiceManager.Instance.MelangerService.ViewModel;
        Bind();
        LoadSound(_melangerSoundId, AudioSource_Melanger).Forget();
        LoadSound(_ingredientSoundId, AudioSource_Ingredient).Forget();
        LoadSound(_powderSoundId, AudioSource_Powder).Forget();
        LoadSound(_butterSoundId, AudioSource_Butter).Forget();
        LoadSound(_pourSoundId, AudioSource_Pour).Forget();
    }

    /// <summary>재료가 그릇에 닿을 때 한 번 재생한다. 연속 투입해도 앞 소리를 끊지 않는다.</summary>
    public void PlayIngredientDrop(string ingredientId)
    {
        if (!isActiveAndEnabled)
            return;

        AudioSource source = AudioSource_Ingredient;
        if (ingredientId == _butterIngredientId)
        {
            source = AudioSource_Butter;
        }
        else if (System.Array.IndexOf(_powderIngredientIds, ingredientId) >= 0)
        {
            source = AudioSource_Powder;
        }

        if (source.clip != null)
        {
            source.PlayOneShot(source.clip);
        }
    }

    /// <summary>사운드 ID에 해당하는 볼륨을 0~100 범위에서 조절한다.</summary>
    public void SetVolume(string id, int volume)
    {
        float value = Mathf.Clamp(volume, 0, 100) / 100f;
        if (id == _melangerSoundId)
        {
            AudioSource_Melanger.volume = value;
        }
        else if (id == _ingredientSoundId)
        {
            AudioSource_Ingredient.volume = value;
        }
        else if (id == _powderSoundId)
        {
            AudioSource_Powder.volume = value;
        }
        else if (id == _butterSoundId)
        {
            AudioSource_Butter.volume = value;
        }
        else if (id == _pourSoundId)
        {
            AudioSource_Pour.volume = value;
        }
    }

    /// <summary>초콜릿 방울이 출발할 때 몰드에 붓는 소리를 한 번 재생한다.</summary>
    public void PlayChocolatePour()
    {
        if (isActiveAndEnabled && AudioSource_Pour.clip != null)
        {
            AudioSource_Pour.Play();
        }
    }

    /// <summary>붓는 도중 화면이 닫히면 남은 소리를 멈춘다.</summary>
    public void StopChocolatePour()
    {
        AudioSource_Pour.Stop();
    }

    private async UniTask LoadSound(string id, AudioSource source)
    {
        SoundData data = GameDataManager.Instance.GetData<SoundData>(id);
        if (data == null || string.IsNullOrWhiteSpace(data.Address))
        {
            Debug.LogError($"[SoundManager] 사운드 데이터를 확인하세요: {id}");
            return;
        }

        SetVolume(id, data.Volume);
        string address = data.Address;
        ResourceManager resources = ResourceManager.Instance;

        AudioClip clip = await resources.LoadAsset<AudioClip>(address);
        if (clip == null)
            return;

        // 공유 로드가 끝나기 전에 화면이 종료된 경우에도 참조를 돌려준다.
        if (this == null || Instance != this || source == null)
        {
            if (resources != null)
            {
                resources.Release(address);
            }
            return;
        }

        _resources = resources;
        source.clip = clip;
        if (source == AudioSource_Ingredient)
        {
            _ingredientAddress = address;
            return;
        }

        if (source == AudioSource_Powder)
        {
            _powderAddress = address;
            return;
        }

        if (source == AudioSource_Butter)
        {
            _butterAddress = address;
            return;
        }

        if (source == AudioSource_Pour)
        {
            _pourAddress = address;
            return;
        }

        _melangerAddress = address;
        if (isActiveAndEnabled)
        {
            UpdateMelangerSound();
        }
    }

    private void OnEnable()
    {
        if (_melanger == null)
            return;

        Bind();
        UpdateMelangerSound();
    }

    private void OnDisable()
    {
        if (_melanger != null)
        {
            _melanger.PropertyChanged -= OnChangeMelanger;
        }

        AudioSource_Melanger.Stop();
        AudioSource_Ingredient.Stop();
        AudioSource_Powder.Stop();
        AudioSource_Butter.Stop();
        StopChocolatePour();
    }

    private void Bind()
    {
        _melanger.PropertyChanged += OnChangeMelanger;
    }

    private void OnChangeMelanger(object sender, PropertyChangedEventArgs args)
    {
        if (args.PropertyName == nameof(MelangerViewModel.State))
        {
            UpdateMelangerSound();
        }
    }

    private void UpdateMelangerSound()
    {
        if (AudioSource_Melanger.clip == null)
            return;

        if (_melanger.State == MelangerState.Running)
        {
            AudioSource_Melanger.Play();
        }
        else
        {
            AudioSource_Melanger.Stop();
        }
    }

    protected override void OnDestroy()
    {
        if (_resources != null)
        {
            _resources.Release(_melangerAddress);
            _resources.Release(_ingredientAddress);
            _resources.Release(_powderAddress);
            _resources.Release(_butterAddress);
            _resources.Release(_pourAddress);
        }

        base.OnDestroy();
    }
}
