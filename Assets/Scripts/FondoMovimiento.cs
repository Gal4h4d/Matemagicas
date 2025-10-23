using UnityEngine;

public class FondoMovimiento : MonoBehaviour
{
   [SerializeField] private Vector2 velocidadMov;
   private Vector2 offset;
   private Material material;

   private void Awake()
   {
    material = GetComponent<SpriteRenderer>().material;
   }
    void Start()
    {
        
    }

    
    void Update()
    {
       offset = velocidadMov * Time.deltaTime;
       material.mainTextureOffset += offset;
    }
}
