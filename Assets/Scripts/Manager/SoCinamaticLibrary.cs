using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Assete", menuName = "CinematicLibrary", order = 0 )]
public class SOCinamatiqueLibrary : ScriptableObject 
{
    //Containe All Cinematics

    [SerializeField] public CinematicElements cinematicElements = new CinematicElements();
}


[System.Serializable]
public class CinematicElements
{
    // Containe All Objects conserned by an cinematic. 
    // A cinemeatic is a phase where the player Only watch. 
    public List<Transform> l;
    public void Play()
    {
        // Play All Animation
    }

}