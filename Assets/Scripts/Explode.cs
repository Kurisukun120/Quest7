using UnityEngine;

public class PlayEffexts : MonoBehaviour
{
    [SerializeField] private ParticleSystem[] _particleSystem;

    void Start()
    {

    }

    void Update()
    {

    } 
    public void Play()
    {
        //play all particle systems listed in the array
        foreach (ParticleSystem ps in _particleSystem)
        {
            ps.Play();
        }

    }

}

