using UnityEngine;


public class FlashlightBeam : MonoBehaviour
{


   public Collider2D flashlightBeamCollider;
   public PlayerController player;


   // Start is called once before the first execution of Update after the MonoBehaviour is created
   void Start()
   {
      player = GetComponentInParent<PlayerController>();
   }


   // Update is called once per frame
   void Update()
   {
       flashlightBeamCollider.enabled = player.flashlightOn;
   }
}
