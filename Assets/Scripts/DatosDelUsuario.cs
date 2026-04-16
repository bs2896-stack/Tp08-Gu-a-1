using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DatosDelUsuario : MonoBehaviour
{
    public string nombre = "";
    public int edad = 0;
    public float estatura = 0f;
    public bool esDonante = true;



    // Start is called before the first frame update
    void Start()
    {
         
    string esONoDonante = esDonante ? "verdad" : "mentira";
        Debug.Log("Mi nombre es " + nombre + ", tengo " + edad + ", mido " + estatura + " metros y es " + esONoDonante + " que soy donante de órganos.");

    }

    // Update is called once per frame
    void Update()
    {
         
    }
}
