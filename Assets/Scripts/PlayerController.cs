using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public Transform arrowSpawnPoint;
    public GameObject arrowPrefab;
    public LineRenderer trajectoryLine;
    public Animator anim;

    [SerializeField] public float maxPower = 15.0f;
    [SerializeField] public float minPower = 3.0f;
    public float power;
    public float angle = 45.0f;
    [SerializeField] private float powerSensitivity = 0.3f;

    private Vector2 dragStartPost;
    private bool isAiming = false;

    private SoundManager sm;
    private void Start()
    {
        trajectoryLine = GetComponent<LineRenderer>();
        anim = GetComponent<Animator>();
        sm = FindAnyObjectByType<SoundManager>();
    }
    private void Update()
    {
        if (Time.timeScale == 0) return; // Cant Fire Arrows while game is paused
        if (GameManager.Instance.ArrowsRemaining == 0) return; // Out of arrows cant shoot 
        if (GameObject.FindWithTag("Arrow") != null) return; 

        if (Input.GetMouseButtonDown(0))
        {
            dragStartPost = Input.mousePosition; //Records starting mouse position on screen
            isAiming = true;
            sm.CreateSound(sm.bowDraw);
            anim.SetBool("IsAiming", true);
        }

        if (Input.GetMouseButton(0) && isAiming)
        {
            Vector2 currentMousePos = Input.mousePosition; //Get the current mouse position on screen
            Vector2 dragDelta = currentMousePos - dragStartPost; //Calculates the difference vector from drag start to current mouse position

            //Adjust the shooting angle based on the vertical mouse drag, starting from 45 degrees, clamped between -20 and 90 degrees
            angle = Mathf.Clamp(45f + dragDelta.y * 0.1f, -20f, 90f); 

            //Adjusts the shooting power based on the horizontal mouse drag- starts at 10, subtracts drag x to increase or decrease power and clamps within minPower and maxPower
            power = Mathf.Clamp(10f + -dragDelta.x * powerSensitivity, minPower, maxPower);

            DrawTrajectory();
        }

        if (Input.GetMouseButtonUp(0) && isAiming) // After Arrow Fires, Reset Animation and everything else 
        {
            isAiming = false;
            anim.SetBool("IsAiming", false);
            sm.CreateSound(sm.bowRelease);
            ShootArrow();
            power = 0f;
            angle = 0f;
            trajectoryLine.positionCount = 0;
        }
    }

    private void DrawTrajectory()
    {
        int points = 45; //Number of points to calculate and display for the trajectory line
        Vector3[] trajectoryPoints = new Vector3[points]; //arrow to hold the 3D positions for each point along the trajectory

        Vector2 startPos = arrowSpawnPoint.position;
        Vector2 velocity = GetArrowVelocity();

        for (int i = 0; i < points; i++)
        {
            float t = i * 0.1f; //Calculate the time offset for this point along the trajectory
            Vector2 pos = startPos + velocity * t + 0.5f * Physics2D.gravity * t * t; //projectile motion formula
            trajectoryPoints[i] = pos; //stores the calculated position in the trajectoryPoints array
        }

        trajectoryLine.positionCount = points;   //Set the number of points in the LineRenderer to match our calculated points
        trajectoryLine.SetPositions(trajectoryPoints); //Pass the array of positions to the LineRenderer to render the trajectory curve
    }

    private Vector2 GetArrowVelocity()
    {
        float rad = angle * Mathf.Deg2Rad; //Convert angle from degrees to radians for Mathf trig functions

        //Calc velocity vector components using cosine and sin of angle scaled by power to control speed
        return new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * power; 
    }

    private void ShootArrow()
    {
        GameManager.Instance.ArrowsRemaining--;
        GameObject arrow = Instantiate(arrowPrefab, arrowSpawnPoint.position, Quaternion.identity);

        Vector2 arrowVelocity = GetArrowVelocity();

        Arrow arrowScript = arrow.GetComponent<Arrow>();
        arrowScript.Launch(arrowVelocity);
    }
}
