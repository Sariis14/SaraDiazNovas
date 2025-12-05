using UnityEngine;

public class EasterEgg : MonoBehaviour
{

    //Zona de variables globales
    [SerializeField]
    private GameObject _egg;

    
    
   

    // Update is called once per frame
    void Update()
    {

        CreateEgg();


    }

    private void CreateEgg()
    {

        if (Input.GetMouseButtonDown(0))
        {

            //Instanciamos 
            Instantiate(_egg,transform.position,Quaternion.identity);

        }

    }


}
