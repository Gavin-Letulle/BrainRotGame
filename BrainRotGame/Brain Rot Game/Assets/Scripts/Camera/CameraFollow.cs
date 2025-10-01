using UnityEngine;

/**
Followed a tutorial for this code
https://www.youtube.com/watch?v=FXqwunFQuao
**/
public class CameraFollow : MonoBehaviour
{
   public float FollowSpeed = 2f;
   public float yOffset = 1f;
   public Transform player;


   // Update is called once per frame
   void Update()
   {
       Vector3 newpos = new Vector3(player.position.x, player.position.y + yOffset, -10f);
       transform.position = Vector3.Slerp(transform.position, newpos, FollowSpeed * Time.deltaTime);
   }
}
