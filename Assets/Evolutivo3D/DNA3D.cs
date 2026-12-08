using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DNA3D {

	public List<int> genes = new List<int>();
	public int dnaLength = 0;
	int maxValues = 0;
	float distance = 0;

	public DNA3D(int l, int v)
	{
		dnaLength = l;
		maxValues = v;
		SetRandom();
	}

	public void SetRandom()
	{
		genes.Clear();
		for(int i = 0; i < dnaLength; i++)
		{
			genes.Add(Random.Range(0, maxValues));
		}
	}

	public void SetInt(int pos, int value)
	{
		genes[pos] = value;
	}

	public void Combine(DNA3D d1, DNA3D d2){
		for(int i = 0; i < dnaLength; i++){
			if(Random.Range(0, 10) < 5) {
				int c = d1.genes[i];
				genes[i] = c;
			} else {
				int c = d2.genes[i]; 
				genes[i] = c;
			}
		}
	}

	public void Mutate()
	{
		genes[Random.Range(0,dnaLength)] = Random.Range(0, maxValues);
	}

	public int GetGene(int pos)
	{
		return genes[pos];
	}

	public void setDistance(float distance) {
		this.distance = distance;
	}

}
