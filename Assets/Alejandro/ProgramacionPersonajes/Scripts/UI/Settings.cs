using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    [SerializeField] 
    Slider sliderGeneral,sliderMusica,sliderSFX;
    [SerializeField] AudioMixer audioMixer;
   
    void Start()
    {
        float generalValue = PlayerPrefs.GetFloat("ValueMaster", 1f);
        float musicValue = PlayerPrefs.GetFloat("ValueMusic", 1f);
        float sfxValue = PlayerPrefs.GetFloat("ValueSFX",1f);
        sliderGeneral.value = generalValue;
        sliderMusica.value = musicValue;
        sliderSFX.value = sfxValue;
        GeneralChanges(generalValue);
        MusicChanges(musicValue);
        SFXChanges(sfxValue);
        sliderGeneral.onValueChanged.AddListener(GeneralChanges);
        sliderMusica.onValueChanged.AddListener(MusicChanges);
        sliderSFX.onValueChanged.AddListener(SFXChanges);
    }


    public void GeneralChanges(float value)
    {
        ApplyChanges("ValueMaster", value);
        PlayerPrefs.SetFloat("ValueMaster", value);
        PlayerPrefs.Save();
    }

    public void MusicChanges(float value)
    {
        ApplyChanges("ValueMusic", value);
        PlayerPrefs.SetFloat("ValueMusic", value);
        PlayerPrefs.Save();
    }

    public void SFXChanges(float value)
    {
        ApplyChanges("ValueSFX", value);
        PlayerPrefs.SetFloat("ValueSFX", value);
        PlayerPrefs.Save();
    }
    void ApplyChanges(string name,float value)
    {

        float valueFix = Mathf.Max(value, 0.0001f);

        float decibels = Mathf.Log10(valueFix) * 20;

        audioMixer.SetFloat(name, decibels);
               

    }
}
