using UnityEngine;

public class Drill : MonoBehaviour {
    private AudioSource audioSource;
    [SerializeField] Transform brocaTransform;
    private bool isDrillActive;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update() {
        if(isDrillActive) {
            brocaTransform.Rotate(Vector3.forward * -1000 * Time.deltaTime);
        }
    }

    public void ActivateDrill(bool isActive) {
        isDrillActive = isActive;
        if(isActive) {
            audioSource.Play();
        } else {
            audioSource.Stop();
        }
    }
}
