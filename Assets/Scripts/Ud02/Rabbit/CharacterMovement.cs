using UnityEngine;

public class CharacterMovement : MonoBehaviour
{

    //Zona de variables globales
    [SerializeField]
    private float _speed;
    [SerializeField]
    private float _turnSpeed;


    [SerializeField]
    private Space _mySpace;
    [SerializeField]
    private KeyCode _myKeyCode;
    [SerializeField]
    private ForceMode _myForceMode;



 

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKey(KeyCode.W))
        {

            transform.Translate(Vector3.forward * _speed * Time.deltaTime);

        }


        if (Input.GetKey(KeyCode.S))
        {

            transform.Translate(-Vector3.forward * _speed * Time.deltaTime);

        }

        if (Input.GetKey(KeyCode.D))
        {

            transform.Translate(Vector3.right * _speed * Time.deltaTime);

        }

        if (Input.GetKey(KeyCode.A))
        {

            transform.Translate(Vector3.left * _speed * Time.deltaTime);

        }


    }
}
