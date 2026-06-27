
using UnityEngine;

public class Controller : MonoBehaviour



{
    [SerializeField] private float _speed;
    [SerializeField] private GameObject _player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void FixedUpdate()
    {
      float _move = Input.GetAxis("Horizontal");
      float h = Input.GetAxis("Vertical");
      _player.GetComponent<Transform>().position += new Vector3(_move, h, 0) * _speed * Time.deltaTime;  
    }
   

    
   
    
        
    
}
