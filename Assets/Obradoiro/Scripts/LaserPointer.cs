using UnityEngine;

public class LaserPointer : MonoBehaviour {
    [SerializeField] private GameObject laserBeam;
    [SerializeField] private Transform debugBall;
    [SerializeField] private LineRenderer laserLineRenderer;
    private Vector3 endLaserPosition;

    private Vector3 startPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        endLaserPosition = laserLineRenderer.GetPosition(1);
    }

    // Update is called once per frame
    void Update()  {
        if(laserBeam.activeSelf)  {
            //Usamos a dirección up porque, tal e como está construído o obxecto é a dirección na que
            //sae o raio láser. O ideal sería modificar a orientación interna do LaserBeam e facer que 
            //saíra na dirección forward
            startPosition = transform.position + transform.up * 0.10f;
            if(Physics.Raycast(startPosition, transform.up, out RaycastHit hit, 10, 0xFFFF, QueryTriggerInteraction.Ignore)) {
                // Axustamos o final do raio laser ó punto de colision detectado
                debugBall.position = hit.point;
                //O valor de hit.point está en coordenadas globais, pero para o LineRenderer, temos que usar coordenadas locais
                //polo que hai que transformar as coordenadas de globais a locais
                laserLineRenderer.SetPosition(1, laserLineRenderer.transform.InverseTransformPoint(hit.point));
            } else {
                //Se o raycast non atopa nada, restauramos a posición final que ten o laser cando comeza o xogo.
                laserLineRenderer.SetPosition(1, endLaserPosition);
            }
        }
    }

    public void ActivateLaserBeam(bool isActive) {
        laserBeam.SetActive(isActive);
    }
}
