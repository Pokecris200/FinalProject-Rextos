using System;
using UnityEngine;


/// <summary> 
/// Swaps the player's visual model according to the collected body parts by enabling
/// and disabling models that already exist as children of the ModelHolder.
/// The model of the most advanced collected part is the one shown (Head is the default).
/// Each model also defines the capsule used by the player's CharacterController.
/// </summary>

[RequireComponent(typeof(CharacterController))]
public class PlayerModelSwitcher : MonoBehaviour
{
    // Links a "body part" with the prefab used as the player's model.
    [Serializable]
    private struct BodyPartModel
    {
        [SerializeField] private BodyPartType _partType;
        [SerializeField] private GameObject _model;

        [Tooltip("CharacterController radius for this model.")]
        [Min(0.01f)]
        [SerializeField] private float _capsuleRadius;

        [Tooltip("CharacterController height for this model. The model's pivot must be at its feet.")]
        [Min(0.01f)]
        [SerializeField] private float _capsuleHeight;


        public BodyPartType partType => _partType;
        public GameObject model => _model;
        public float capsuleRadius => _capsuleRadius;
        public float capsuleHeight => _capsuleHeight;
    }

    [Tooltip("Child of the player where the model is placed.")]
    [SerializeField] private Transform _modelHolder; 

    [Tooltip("One entry per body part (max 5). Each model must be a child of the holder.")]
    [SerializeField] private BodyPartModel[] _bodyPartModels;

    //[SerializeField] private PlayerColorChanger _colorChanger;

    private CharacterController _characterController;
    private GameObject _currentModel;

    private const int maxModels = 5;
    private const float minCapsuleSize = 0.01f;

    private const float positionTolerance = 0.001f; // Meters.
    private const float rotationTolerance = 0.1f;   // Degrees.



    private void OnValidate()
    {
        // Keeps the list within the design limit.
        if (_bodyPartModels != null && _bodyPartModels.Length > maxModels)
        {
            Array.Resize(ref _bodyPartModels, maxModels);
        }
        OffsetWarning();
    }


    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();

        if (_modelHolder == null)
        {
            Debug.LogError("Model holder is not assigned.", this);
            return;
        }

        // Start with every model disabled so only one has an active collider at a time.
        foreach (BodyPartModel entry in _bodyPartModels)
        {
            GameObject model = entry.model;

            if (!IsUsable(model))
            {
                // Never touch an object that is not under the holder (it could be a prefab asset).
                Debug.LogError($"Model for {entry.partType} is missing or is not a child of the holder.", this);
                continue;
            }

            WarnIfMisplaced(model);
            CollidersWarning(model);
            model.SetActive(false);
        }
    }


    private void Start()
    {
        // Show the model matching the progress kept between scenes.
        RefreshModel();
    }


    /// <summary>
    /// Registers a new body part and updates the model.
    /// Returns false (and does nothing) if the part was already collected.
    /// </summary>
    public bool TryCollectBodyPart(BodyPartType partType)
    {
        if (GameManager.Instance == null || !GameManager.Instance.TryCollectBodyPart(partType))
        {
            return false;
        }

        RefreshModel();
        return true;
    }


    /// <summary>Shows the model of the most advanced collected part. Keeps the default if none.</summary>
    private void RefreshModel()
    {
        if (GameManager.Instance == null
            || !GameManager.Instance.TryGetMostAdvancedBodyPart(out BodyPartType partType))
        {
            return;
        }

        
        if (!TryFindModel(partType, out BodyPartModel check))
        {
            Debug.LogWarning($"No valid model assigned for {partType}.", this);
            return;
        }

        GameObject nextModel = check.model;

        // Disable the previous model first: its colliders leave physics immediately.
        if (_currentModel != null)
        {
            _currentModel.SetActive(false);
        }

        nextModel.SetActive(true);
        _currentModel = nextModel;

        //Change CharacterController's collider to match the current model
        ApplyCapsule(check);

        // The color changer must tint the new model; it re-applies the tint if it is active.
        //if (_colorChanger != null)
        //{
        //    _colorChanger.SetTargetRenderer(nextModel.GetComponentInChildren<Renderer>());
        //}
    }

    /// <summary>Resizes the CharacterController capsule. The pivot is at the feet.</summary>
    private void ApplyCapsule(BodyPartModel entry)
    {
        float radius = Mathf.Max(entry.capsuleRadius, minCapsuleSize);

        // The controller requires height >= 2 * radius.
        float height = Mathf.Max(entry.capsuleHeight, radius * 2f);

        // Order matters so the capsule is never briefly invalid:
        // growing -> height first, shrinking -> radius first.
        if (height >= _characterController.height)
        {
            _characterController.height = height;
            _characterController.radius = radius;
        }
        else
        {
            _characterController.radius = radius;
            _characterController.height = height;
        }

        // Center at half the height so the capsule's base sits on the pivot (the feet).
        _characterController.center = new Vector3(0f, height * 0.5f, 0f);
    }


    ///<summary>Tries to find the model corresponding to the body type given. Defaults to the base model (head) if none is found. </summary>
    private bool TryFindModel(BodyPartType partType, out BodyPartModel result)
    {
        foreach (BodyPartModel entry in _bodyPartModels)
        {
            if (entry.partType == partType && IsUsable(entry.model))
            {
                result = entry;
                return true;
            }
        }

        result = default;
        return false;
    }


    /// <summary>A model is usable only if it exists and is a child of the holder.</summary>
    private bool IsUsable(GameObject model)
    {
        return model != null && model.transform.IsChildOf(_modelHolder);
    }
        
    /// <summary>Warns (without changing anything) if a model is not at the holder's origin.</summary>
    private void WarnIfMisplaced(GameObject model)
    {
        Transform modelTransform = model.transform;

        bool hasPositionOffset = modelTransform.localPosition.sqrMagnitude > positionTolerance * positionTolerance;
        bool hasRotationOffset = Quaternion.Angle(modelTransform.localRotation, Quaternion.identity) > rotationTolerance;

        if (hasPositionOffset || hasRotationOffset)
        {
            Debug.LogWarning(
                $"{model.name} is not at the holder's origin " +
                $"(local position {modelTransform.localPosition}, local rotation {modelTransform.localEulerAngles}).",
                model);
        }
    }

    /// <summary>Warns about control issues if models have a collider.</summary>
    private void CollidersWarning(GameObject model)
    {
        if (model.GetComponentInChildren<Collider>(true) != null)
        {
            Debug.LogWarning($"{model.name} has colliders. Remove them: they would block the CharacterController.", model);
        }
    }

    /// <summary>Warns if the controller's step offset is higher than a model's capsule.</summary>
    private void OffsetWarning()
    {
        if (_bodyPartModels == null || !TryGetComponent(out CharacterController controller))
        {
            return;
        }

        foreach (BodyPartModel entry in _bodyPartModels)
        {
            if (controller.stepOffset > entry.capsuleHeight)
            {
                Debug.LogWarning(
                    $"Step offset ({controller.stepOffset}) is higher than the capsule height " +
                    $"({entry.capsuleHeight}) of the {entry.partType} model.",
                    this);
            }
        }
    }
}
