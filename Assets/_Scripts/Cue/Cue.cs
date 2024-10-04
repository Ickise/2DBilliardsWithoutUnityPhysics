using UnityEngine;

public class Cue : MonoBehaviour
{
    [SerializeField] private WhiteBall whiteBall;

    [SerializeField] private Camera mainCamera;

    [SerializeField] private float minForce = 0f;
    [SerializeField] private float maxForce = 150f;
    [SerializeField] private float changeRate = 10f;

    private float currentForce;

    private bool isClicking;

    private Vector3 mousePosition;

    private Vector2 direction;
    private Vector2 normalizedDirection;

    private void Update()
    {
        if (whiteBall.velocity != Vector2.zero)
        {
            return;
        }

        LineManager.instance.EnableTrail(isClicking);

        if (Input.GetMouseButtonDown(0))
        {
            currentForce = minForce;

            isClicking = true;
        }

        if (isClicking && Input.GetMouseButton(0))
        {
            GetMousePosition();
        }

        if (Input.GetMouseButtonUp(0))
        {
            isClicking = false;
            AddForce();
            PlayerManager.instance.ChangeTurn();
        }

        ScoreManager.instance.UpdatePowerText(currentForce);
    }


    private void GetMousePosition()
    {
        mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);

        currentForce = Vector2.Distance(mousePosition, whiteBall.transform.position) * changeRate;
        currentForce = Mathf.Clamp(currentForce, minForce, maxForce);

        direction = mousePosition - whiteBall.transform.position;

        normalizedDirection = direction.normalized;
    }

    private void AddForce()
    {
        whiteBall.HitBall(-normalizedDirection *
                          currentForce); //pour donner un effet de "queue de billard" je dois mettre le - pour tirer à l'opposé d'où je clique avec la souris
        currentForce = minForce;
    }
}