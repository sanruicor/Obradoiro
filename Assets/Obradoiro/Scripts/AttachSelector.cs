using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class AttachSelector : MonoBehaviour
{
    [SerializeField] private List<string> tagList;
    [SerializeField] private List<Transform> attachList;
    [SerializeField] private Transform defaultAttach;
    XRGrabInteractable xrInteractable;

    void Start()
    {
        xrInteractable = GetComponent<XRGrabInteractable>();
        xrInteractable.selectEntered.AddListener(OnSelect);
    }

    private void OnSelect(SelectEnterEventArgs args)
    {
        Transform attach = defaultAttach;

        XRBaseInteractor interactor = (XRBaseInteractor) args.interactorObject;
        InteractorTag it = interactor.GetComponent<InteractorTag>();
        if (it != null)
        {
           if (tagList.Contains(it.label))
           {
                int index = tagList.IndexOf(it.label);
                attach = attachList[index];
           } 
        }

        xrInteractable.attachTransform = attach;
    }
}
