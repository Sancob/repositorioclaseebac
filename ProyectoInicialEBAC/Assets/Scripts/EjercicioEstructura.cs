using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EjercicioEstructura : MonoBehaviour
{
    public List<int> listaNumeros = new List<int>();
    public List<string> listaAnimales = new List<string>();
    public HashSet<string> hashSetAnimales = new HashSet<string>();
    public Stack<string> pilaSabores = new Stack<string>();
    public Queue<string> colaSabores = new Queue<string>();

    // Start is called before the first frame update
    void Start()
    {
        Ejercicio1(2, 10, 100);
        Ejercicio2(new int[10] { 50, 49, 67, 89, 4, 15, 23, 44, 12, 1 });
        LlenarListaAnimals(10);
        llenarPila();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Ejercicio1(int tamaño, int rangoInf, int rangoSup)
    {
        for (int i = 0; i<= tamaño; i++)
        {
            listaNumeros.Add(UnityEngine.Random.Range(rangoInf, rangoSup));
        }

        Debug.Log("EJERCICIO 1");
        Debug.Log(listaNumeros[0]);
        Debug.Log(listaNumeros[1]);
        Debug.Log(listaNumeros[2]);
    }

    public void Ejercicio2(int[] arregloDeInts)
    {
        int[] arregloOrdenado = arregloDeInts.OrderByDescending(p => p).ToArray();

        Debug.Log("EJERCICIO 2");
        for (int i = 0; i < arregloOrdenado.Length; i++)
        {
            Debug.Log(arregloOrdenado[i]);
        }
    }

    public void LlenarListaAnimals(int cantidad)
    {
        string[] animales = new string[] { "Perro", "Gato", "Oso", "Ajolote", "Iguana", "Gallina" };
        string[] resultado = new string[cantidad];
        Debug.Log("Lista Original");

        for (int i = 0; i <= cantidad; i++)
        {
            int indiceRandom = UnityEngine.Random.Range(0, animales.Length);
            listaAnimales.Add(animales[indiceRandom]);
            Debug.Log(listaAnimales[i]);
        }

        Ejercicio3(listaAnimales);
    }

    public void Ejercicio3(List<string> listaStringAnimales)
    {
        Debug.Log("EJERCICIO 3");
        for (int i = 0; i < listaStringAnimales.Count; i++)
        {
            hashSetAnimales.Add(listaStringAnimales[i]);
        }
        foreach (string animal in hashSetAnimales)
        {
                       Debug.Log(animal);
        }
    }

    public void llenarPila()
    {
        pilaSabores.Push("Chocolate");
        pilaSabores.Push("Fresa");
        pilaSabores.Push("Vainilla");
        pilaSabores.Push("Menta");
        pilaSabores.Push("Cereza");
        pilaSabores.Push("Maracuya");

        Ejercicio4(pilaSabores);
    }

    public void Ejercicio4(Stack<string> pilaSabores)
    {
        Debug.Log("EJERCICIO 4");

        while (pilaSabores.Count > 0)
        {
            colaSabores.Enqueue(pilaSabores.Pop());
        }

        while (colaSabores.Count > 0)
        {
            Debug.Log(colaSabores.Dequeue());
        }
    }
}
