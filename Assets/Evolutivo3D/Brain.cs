using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.Characters.ThirdPerson;

[RequireComponent(typeof (ThirdPersonCharacter))]
public class Brain : MonoBehaviour
{
	public int DNALength = 3;
	public float timeAlive;
	public DNA3D dna;

    private ThirdPersonCharacter m_Character; 
    private Vector3 m_Move;
    private bool m_Jump; 
    public bool alive = true;
    private float initialPos;
    public float finalPos;

    public LayerMask obstaculos;

    private void Start() {
        initialPos = this.transform.position.z;
    }

    void OnCollisionEnter(Collision obj)
    {
    	if(obj.gameObject.tag == "dead")
    	{
    		alive = false;
    	}
    }
    
	public void Init()
	{
		//initialise DNA
        //0 adelante
        //1 atras
        //2 izquierda
        //3 derecha
        //4 brincar
        //5 agache
        dna = new DNA3D(DNALength,6);
		m_Character = GetComponent<ThirdPersonCharacter>();
        timeAlive = 0;
        alive = true;
	}

    private void Update() {
        if (alive) {
            finalPos = this.transform.position.z;
        }
        Debug.DrawLine(transform.position, transform.position + (transform.forward * 1.2f), Color.blue);
        Debug.DrawLine(transform.position, transform.position + (transform.forward * 1.2f) + new Vector3(0, 3, 0), Color.blue);
    }

    // Fixed update is called in sync with physics
    private void FixedUpdate(){
        // read DNA
        float h = 0;
        float v = 0;
        bool crouch = false;
        dna.setDistance(finalPos);        
        if(dna.GetGene(0) == 0) v = 1;
        else if(dna.GetGene(0) == 1) v = -1;
        else if(dna.GetGene(0) == 2) h = -1;
        else if(dna.GetGene(0) == 3) h = 1;
        else if(dna.GetGene(0) == 4) m_Jump = true;
        else if(dna.GetGene(0) == 5) crouch = true;

        RaycastHit raycastFront;
        if(Physics.Raycast(transform.position, transform.forward, out raycastFront, 1.2f, obstaculos))
        {
            if (dna.GetGene(1) == 0) v = 1;
            else if (dna.GetGene(1) == 1) v = -1;
            else if (dna.GetGene(1) == 2) h = -1;
            else if (dna.GetGene(1) == 3) h = 1;
            else if (dna.GetGene(1) == 4) m_Jump = true;
            else if (dna.GetGene(1) == 5) crouch = true;
        }
        RaycastHit raycastHead;
        if (Physics.Raycast(transform.position, transform.forward + new Vector3(0, 3, 0), out raycastHead, 1.2f, obstaculos))
        {
            if (dna.GetGene(2) == 0) v = 1;
            else if (dna.GetGene(2) == 1) v = -1;
            else if (dna.GetGene(2) == 2) h = -1;
            else if (dna.GetGene(2) == 3) h = 1;
            else if (dna.GetGene(2) == 4) m_Jump = true;
            else if (dna.GetGene(2) == 5) crouch = true;
        }

        m_Move = v*Vector3.forward + h*Vector3.right;
        m_Character.Move(m_Move, crouch, m_Jump);
        m_Jump = false;
        if(alive)
        	timeAlive += Time.deltaTime;

    }
}
