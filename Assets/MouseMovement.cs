using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseMovement : MonoBehaviour
{
    public float speed = 5f;

    private bool isMoving = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            isMoving = !isMoving;
        }

        if (isMoving)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            Plane plane = new Plane(Vector3.up, transform.position);

            if (plane.Raycast(ray, out float distance))
            {
                Vector3 mousePosition = ray.GetPoint(distance);

                transform.position = Vector3.MoveTowards(
                    transform.position,
                    mousePosition,
                    speed * Time.deltaTime
                );
            }
        }
    }
}
