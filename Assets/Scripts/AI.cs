using UnityEngine;

public class AI : MonoBehaviour
{

   /* public float speed;
    public int MaxNum;
    int pointIndex;
    Transform movePoint;
    public Transform[] points;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pointIndex = 0;
        movePoint = points[pointIndex];
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, movePoint.position, speed * Time.deltaTime);
        if (Vector2.Distance(transform.position, movePoint.position) <= 0)
        {

            if (pointIndex > MaxNum)
            {
                pointIndex = 0;
            }

            pointIndex++;
            movePoint = points[pointIndex];
        }
        Vector2 pos =movePoint.position - transform.position;
        float angle=Mathf.Atan2(pos.y, pos.x) * Mathf.Rad2Deg;
        transform.rotation=Quaternion.Euler(0,0,angle-90);
    }*/
}
