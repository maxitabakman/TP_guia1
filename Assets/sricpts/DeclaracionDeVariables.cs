using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeclaracionDeVariables : MonoBehaviour
{
    public int entero = 30;
    public float decimales =1;
    public string strings ="hola";
    public bool booleano = true;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log(entero);
        Debug.Log(decimales);
        Debug.Log(strings);
        Debug.Log(booleano);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
