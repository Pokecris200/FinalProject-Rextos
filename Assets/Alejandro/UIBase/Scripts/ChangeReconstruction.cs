using System;
using UnityEngine;

public class ChangeReconstruction : MonoBehaviour
{
    [SerializeField] private GameObject[] _reconstructionStates;
    [SerializeField] private BodyPartType _currentBodyPart = BodyPartType.Head;
    private GameObject _activeReconstruction;

    //Runs on editor only. Used to reflect changes in display during scene editing.
    void OnValidate()
    {
        //Verify if there's a display to change into for the current state of collected body parts
        //(exists, has enough positions for the currently-collected parts, and the corresponding
        // position isn't empty)
        if (_reconstructionStates == null || _reconstructionStates.Length < ((int)_currentBodyPart)+1 || _reconstructionStates[(int)_currentBodyPart] == null)
        {
            return;
        }
        //If no _activeReconstruction has been set, load the one for the current reconstruction state
        if (_activeReconstruction == null)
        {
            _activeReconstruction = _reconstructionStates[(int)_currentBodyPart];
        }
        // Refresh the visible reconstruction state depending on the current BodyPartType in the editor
        UpdateReconstruction();
        
    }
    
    //Runs on runtime at script loading. Used to load the editor values, per scene, on the final product.
    void Awake()
    {
        _activeReconstruction = _reconstructionStates[(int)_currentBodyPart];
        //Update visible reconstruction state at level start
        UpdateReconstruction();
    }

    /// <summary> Updates the current body parts that have been obtained. 
    /// Intended for game manager use to update Pause Menu display</summary>
    public void ObtainBodyPart(BodyPartType partType)
    {
        _currentBodyPart = partType;
        UpdateReconstruction();
    }

    /// <summary> Updates display on the Pause Menu for the current reconstruction state. </summary>
    private void UpdateReconstruction()
    {
        _activeReconstruction.SetActive(false);
        _activeReconstruction = _reconstructionStates[((int)_currentBodyPart)];
        _activeReconstruction.SetActive(true);
    }
}
