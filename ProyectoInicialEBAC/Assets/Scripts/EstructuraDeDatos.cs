using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EstructuraDeDatos : MonoBehaviour
{
    List<int> listaNumeros = new List<int>();
    List<string> listaStrings = new List<string>();
    HashSet<int> hashSetInts = new HashSet<int>();
    Queue<string>  colaStrings = new Queue<string>();
    Stack<string> pilaStrings = new Stack<string>();
    Dictionary<string, float> poderArmas = new Dictionary<string, float>();

    // Start is called before the first frame update
    void Start()
    {
        //DemoLista();
        //DemoDictionary("escopeta");
        //DemoDictionary("cuchillo");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DemoDictionary(string arma)
    {
        float temporal = 0;
        if (!poderArmas.ContainsKey("rifle"))
        {
            poderArmas.Add("rifle", 7.0f);
        }
        if (!poderArmas.ContainsKey("pistola"))
        {
            poderArmas.Add("pistola", 3.0f);
        }
        if (!poderArmas.ContainsKey("escopeta"))
        {
            poderArmas.Add("escopeta", 5.0f);
        }
        if (!poderArmas.ContainsKey("francotidaror"))
        {
            poderArmas.Add("francotirador", 7.0f);
        }
        if (!poderArmas.ContainsKey("cuchillo"))
        {
            poderArmas.Add("cuchillo", 2.0f);
        }


        poderArmas.Add("rifle", 7.0f);
        poderArmas.Add("pistola", 3.0f);
        poderArmas.Add("escopeta", 5.0f);
        poderArmas.Add("francotirador", 10.0f);
        poderArmas.Add("cuchillo", 2.0f);
        if (poderArmas.TryGetValue("escopeta", out temporal))
        {
            Debug.Log(temporal);
        }
        else
        {
            Debug.Log("Esa arma no existe");
        }
    }

    public void DemoLista()
    {
        for (int i = 0; i < 20; i++)
        {
            listaNumeros.Add(Random.Range(0, 20));
        }

        //El nombre numero se le asigna a la variable ahí mismo. Es la que almacenara los valores de la listaNumeros. Similar a la variable nombre
        foreach (var numero in listaNumeros)
        {
            Debug.Log(numero);
        }
        
        //listaNumeros.Sort();
        var listaOrdenada = listaNumeros.OrderBy(p => p).ToList();
        var listaConValoresGrandes = listaNumeros.Where(p => p > 10).ToList();
        var QueryLinq = listaNumeros.Average();
        Debug.Log("lista base");

        foreach (var numero in listaNumeros)
        {
            Debug.Log(numero);
        }

        /*listaStrings.Add("Diego");
        listaStrings.Add("Juan");
        listaStrings.Add("Pedro");
        listaStrings.Add("Sofia");
        listaStrings.Add("Maria");

        foreach (var nombre in listaStrings)
        {
            Debug.Log(nombre);
        }
        listaStrings.RemoveAt(2);
        foreach (var nombre in listaStrings)
        {
            Debug.Log(nombre);
        }*/
    }

    public void DemoHashSets()
    {
        //7Tiene menos funciones que la lista, pero es más rápido para buscar elementos. No permite elementos duplicados
        //Codesignal: Página para practicar algoritmos y estructuras de datos.

        for (int i = 0; i < 20; i++)
        {
            hashSetInts.Add(i);
        }
        if (hashSetInts.Contains(5))
        {
            hashSetInts.Remove(5);
        }
        else
        {
            Debug.Log("El HashSet no contiene este elemento");
        }
    }

    public void DemoColas()
    {
        //First in First out (FIFO)
        //First in Last out (FILO)

        colaStrings.Enqueue("Proyectil1");
        colaStrings.Enqueue("Proyectil2");
        colaStrings.Enqueue("Proyectil3");
        colaStrings.Enqueue("Proyectil4");
        colaStrings.Enqueue("Proyectil5");
        Debug.Log(colaStrings.Peek());
        colaStrings.Dequeue();
        Debug.Log(colaStrings.Peek());
        colaStrings.Dequeue();
        Debug.Log(colaStrings.Peek());
        colaStrings.Dequeue();
        Debug.Log(colaStrings.Peek());
    }

    public void DemoPilas()
    {
        pilaStrings.Push("As");
        pilaStrings.Push("CincoEspadas");
        pilaStrings.Push("TresCorazones");
        pilaStrings.Push("CuatroTreboles");
        pilaStrings.Push("ReyDiamantes");

        Debug.Log(pilaStrings.Peek());
        pilaStrings.Pop();
        Debug.Log(pilaStrings.Peek());
        pilaStrings.Pop();
        Debug.Log(pilaStrings.Peek());
        pilaStrings.Pop();
        Debug.Log(pilaStrings.Peek());
        pilaStrings.Pop();
        Debug.Log(pilaStrings.Peek());
        pilaStrings.Pop();
    }
}
