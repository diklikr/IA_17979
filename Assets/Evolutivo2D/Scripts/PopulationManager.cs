using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class PopulationManager : MonoBehaviour {

	public GameObject personPrefab;
	public int populationSize = 10;
	List<GameObject> population = new List<GameObject>();
	public static float elapsed = 0;
    int trialTime = 10;
    int generation = 1;

    GUIStyle guiStyle = new GUIStyle();
    void OnGUI() {
        guiStyle.fontSize = 50;
        guiStyle.normal.textColor = Color.white;
        GUI.Label(new Rect(10, 10, 100, 20), "Generation: " + generation, guiStyle);
        GUI.Label(new Rect(10, 65, 100, 20), "Trial Time: " + (int)elapsed, guiStyle);
    }

    // Use this for initialization
    void Start () {
		for(int i = 0; i < populationSize; i++)
		{
			Vector3 pos = new Vector3(Random.Range(-9,9),Random.Range(-3.5f,5.0f),0);
			GameObject go = Instantiate(personPrefab, pos, Quaternion.identity);
			go.GetComponent<DNA>().r = Random.Range(0.0f,1.0f);
			go.GetComponent<DNA>().g = Random.Range(0.0f,1.0f);
			go.GetComponent<DNA>().b = Random.Range(0.0f,1.0f);
            Vector3 tam = new Vector3(0.2f, Random.Range(0.1f, 0.51f), 0.2f);
            go.transform.localScale= tam;
			population.Add(go);
		}		
	}

    GameObject Breed(GameObject parent1, GameObject parent2) {
        Vector3 pos = new Vector3(Random.Range(-9, 9), Random.Range(-4.5f, 4.5f), 0);
        GameObject offspring = Instantiate(personPrefab, pos, Quaternion.identity);
        DNA dna1 = parent1.GetComponent<DNA>();
        DNA dna2 = parent2.GetComponent<DNA>();
        Vector3 nTam;
        //intercambia ADN de los padres *
        if(Random.Range(0, 100) < 90) {
            offspring.GetComponent<DNA>().r = Random.Range(0, 10) < 5 ? dna1.r : dna2.r;
            offspring.GetComponent<DNA>().g = Random.Range(0, 10) < 5 ? dna1.g : dna2.g;
            offspring.GetComponent<DNA>().b = Random.Range(0, 10) < 5 ? dna1.b : dna2.b;
            if (Random.Range(0, 10) < 5) {
                nTam = parent1.transform.localScale;
            } else {
                nTam = parent2.transform.localScale;
            }
            offspring.transform.localScale = nTam;
        } else {
            offspring.GetComponent<DNA>().r = Random.Range(0.0f, 1.0f);
            offspring.GetComponent<DNA>().g = Random.Range(0.0f, 1.0f);
            offspring.GetComponent<DNA>().b = Random.Range(0.0f, 1.0f);
            nTam = new Vector3(0.2f, Random.Range(0.1f, 0.51f), 0.2f);
            offspring.transform.localScale = nTam;
        }
        return offspring;
    }

    void BreedNewPopulation() {
        List<GameObject> newPopulation = new List<GameObject>();
        //nos deshacemos de los individuos que son menos aptos para sobrevivir
        List<GameObject> sortedList = population.OrderBy(o => o.GetComponent<DNA>().timeToDie).ToList();

        population.Clear();
        //reproducir la mitad superior de la lista ordenada
        for(int i = (int)( sortedList.Count / 2.0f ) - 1; i < sortedList.Count - 1; i++) {
            population.Add(Breed(sortedList[i], sortedList[i + 1]));
            population.Add(Breed(sortedList[i + 1], sortedList[i]));
        }

        //Destruye todos los padres y la poblacion previa
        for(int i = 0; i < sortedList.Count; i++) {
            Destroy(sortedList[i]);
        }
        generation++;
    }

    // Update is called once per frame
    void Update () {
        elapsed += Time.deltaTime;
        if(elapsed > trialTime) {
            BreedNewPopulation();
            elapsed = 0;
        }
    }
}
