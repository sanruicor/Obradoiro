using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class FlexGrabInteractable : XRGrabInteractable
{
    public enum NonIndentifiedInteractorBehaviour {Accept, Reject, Default};
    [SerializeField] private List<string> acceptedTags;
    [SerializeField] private NonIndentifiedInteractorBehaviour nonIdentifiedBehavior;

    public override bool IsHoverableBy(IXRHoverInteractor interactorParam)
    {
        XRBaseInteractor interactor = (XRBaseInteractor)interactorParam;
        InteractorTag it = interactor.GetComponent<InteractorTag>();
        if (it != null)
        {
            return acceptedTags.Contains(it.label);
        }
        
        if (nonIdentifiedBehavior == NonIndentifiedInteractorBehaviour.Accept)
        {
            return true;
        }

        if (nonIdentifiedBehavior == NonIndentifiedInteractorBehaviour.Reject)
        {
            return false;
        }

        return base.IsHoverableBy(interactorParam);
    }

    public override bool IsSelectableBy(IXRSelectInteractor interactorParam)
    {
        XRBaseInteractor interactor = (XRBaseInteractor)interactorParam;
        InteractorTag it = interactor.GetComponent<InteractorTag>();
        if (it != null)
        {
            return acceptedTags.Contains(it.label);
        }

        if (nonIdentifiedBehavior == NonIndentifiedInteractorBehaviour.Accept)
        {
            return true;
        }

        if (nonIdentifiedBehavior == NonIndentifiedInteractorBehaviour.Reject)
        {
            return false;
        }

        return base.IsSelectableBy(interactorParam);
    }
}
