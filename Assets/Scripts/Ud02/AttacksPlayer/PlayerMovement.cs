using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    //Zona de propiedades globales
    [SerializeField]
    private float _speed;
    [SerializeField]
    private float _turnSpeed;

    private float _horizontal;
    private float _vertical;


    private Animator _anim;

  
    
    private void Awake()
    {

        _anim = GetComponent<Animator>();

    }



    // Update is called once per frame
    void Update()
    {

        InputsPlayer();
        Move();
        Turn();
        Animating();

    }



    private void InputsPlayer()
    {

        _horizontal = Input.GetAxis("Horizontal");
        _vertical = Input.GetAxis("Vertical");

    }


    private void Move()
    {

        transform.Translate(Vector3.forward * _turnSpeed * _vertical * Time.deltaTime);

    }


    private void Turn()
    {

        transform.Rotate(Vector3.up * _turnSpeed * _horizontal * Time.deltaTime);

    }


    private void Animating()
    {

        if(_vertical != 0)//El personaje se está moviendo
        {

            _anim.SetBool("IsMoving", true);

        }
        else//El personaje está quieto
        {

            _anim.SetBool("IsMoving", false);

        }
    }


}
