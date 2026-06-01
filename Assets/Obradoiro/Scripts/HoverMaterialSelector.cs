using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class HoverMaterialSelector : MonoBehaviour
{
    [SerializeField] private Material hoverMaterial;
    private Material originalMaterial;
    private MeshRenderer meshRenderer;
    private XRBaseInteractable xrInteractable;
    private XRBaseInteractor interactor;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        if (meshRenderer == null)
        {
            meshRenderer = GetComponentInChildren<MeshRenderer>();
        }
        originalMaterial = meshRenderer.material;

        xrInteractable = GetComponent<XRBaseInteractable>();

        xrInteractable.selectEntered.AddListener(OnSelectEnter);
        xrInteractable.selectExited.AddListener(OnSelectExit);
        xrInteractable.hoverEntered.AddListener(OnHoverEnter);
        xrInteractable.hoverExited.AddListener(OnHoverExit);
    }

    private void OnHoverEnter(HoverEnterEventArgs args)
    {
        Debug.Log("[HoverMaterialSelector] OnHoverEnter " + gameObject.name);
        if (interactor != null && interactor == (XRBaseInteractor)args.interactorObject)
        {
            return;
        }
        meshRenderer.material = hoverMaterial;
    }

    private void OnHoverExit(HoverExitEventArgs args)
    {
        Debug.Log("[HoverMaterialSelector] OnHoverExit " + gameObject.name);
        meshRenderer.material = originalMaterial;
    }

    private void OnSelectEnter(SelectEnterEventArgs args)
    {
        Debug.Log("[HoverMaterialSelector] OnSelectEnter " + gameObject.name);
        interactor = (XRBaseInteractor)args.interactorObject;

        meshRenderer.material = originalMaterial;
    }

    private void OnSelectExit(SelectExitEventArgs args)
    {
        interactor = null;
    }
}
