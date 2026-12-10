using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDController : MonoBehaviour
{
    
    [Tooltip("Group of HUD elements to display roar cooldown, hidden at the start, to be shown upon game progression.")]
    [SerializeField] private GameObject _roarDisplay;
    [SerializeField] private Slider _poseCooldown, _roarCooldown;
    [SerializeField] private GameObject _objective, _abilities, _dialog;
    [SerializeField] private TMP_Text _objectiveDescription, _dialogTitle, _dialogDescription;

    private bool _hasTorso;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        UpdateAbilitiesDisplay();
        HideDialog();
    }

    public void ObtainBodyPart(BodyPartType bodyPart)
    {
        switch (bodyPart)
        {
            case BodyPartType.Torso:
                _hasTorso = true;
                break;
            default:
                break;
        }
        UpdateAbilitiesDisplay();
    }

    private void UpdateAbilitiesDisplay()
    {
        if (_hasTorso)
        {
            _roarDisplay.SetActive(true);
            
        }
        else
        {
            _roarDisplay.SetActive(false);
            
        }
    }

    public void UpdatePoseCooldownDisplay(float currentValue)
    {
        Debug.Log($"Disguise-HUDReceives:{currentValue}");
        if (currentValue > _poseCooldown.maxValue)
        {
            currentValue = _poseCooldown.maxValue;
        }else if (currentValue < _poseCooldown.minValue)
        {
            currentValue = _poseCooldown.minValue;
        }
        _poseCooldown.value = currentValue;
    }

    public void UpdateRoarCooldownDisplay(float currentValue)
    {
        if (!_hasTorso)
        {
            return;
        }
        if (currentValue > _roarCooldown.maxValue)
        {
            currentValue = _roarCooldown.maxValue;
        }
        else if (currentValue < _roarCooldown.minValue)
        {
            currentValue = _roarCooldown.minValue;
        }
        _roarCooldown.value = currentValue;
    }

    private void ShowObjetive()
    {
        _objective.SetActive(true);
    }

    private void HideObjective()
    {
        _objective.SetActive(false);
    }

    private void ShowAbilities()
    {
        _abilities.SetActive(true);
    }

    private void HideAbilities()
    {
        _abilities.SetActive(false);
    }

    private void ShowDialog()
    {
        _dialog.SetActive(true);
    }

    private void HideDialog()
    {
        _dialog.SetActive(false);
    }

    public void UpdateObjectiveDisplayDescription(string text)
    {
        _objectiveDescription.text = text;
    }

    public void UpdateDialogDisplayTitle(string text)
    {
       _dialogTitle.text = text;
    }

    public void UpdateDialogDisplayDescription(string text)
    {
        _dialogDescription.text = text;
    }

    public void StartDialog()
    {
        HideObjective();
        HideAbilities();
        ShowDialog();
    }

    public void EndDialog()
    {
        HideDialog();
        ShowObjetive();
        ShowAbilities();
    }
}
