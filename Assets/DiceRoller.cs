using UnityEngine;
using System.Collections;

public class DiceRoller : MonoBehaviour
{
    public DiceUI[] diceUI;
    public AudioSource audioSource;
    public AudioClip diceSound;

    private bool[] locked;
    private int[] diceValues;

    void Start()
    {
        locked = new bool[diceUI.Length];
        diceValues = new int[diceUI.Length];
    }

    public void RollDice()
    {
        StartCoroutine(RollWithSound());
    }

    IEnumerator RollWithSound()
    {
        for (int i = 0; i < diceUI.Length; i++)
        {
            if (locked[i]) continue;

            int value = Random.Range(1, 7);
            diceValues[i] = value;
            diceUI[i].SetValue(value);

            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.PlayOneShot(diceSound, Random.Range(0.7f, 1f));

            yield return new WaitForSeconds(Random.Range(0.02f, 0.08f));
        }

        audioSource.pitch = 1f;
    }

    public void ToggleLock(int index)
    {
        locked[index] = !locked[index];
        diceUI[index].SetLocked(locked[index]);
    }
}
