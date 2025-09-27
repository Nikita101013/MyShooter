using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sounds : MonoBehaviour
{
    public AudioSource stepSounds;
    public AudioSource shootingSounds;
    public AudioSource damageSounds;
    public AudioSource dieSounds;
    public AudioSource reloadSound;

    public void ShootSound()
    {
        shootingSounds.Play();
    }

    public void DamageSound()
    {
        damageSounds.Play();
    }

    public void DieSound()
    {
        dieSounds.Play();
    }

    public void ReloadSound()
    {
        reloadSound.Play();
    }



    

}
