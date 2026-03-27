using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class DiceUI : MonoBehaviour, IPointerClickHandler
{
    public int index;
    public Image image;
    public Sprite[] diceSprites; // 6 спрайтов
    public DiceRoller diceRoller;

   public void SetValue(int value)
{
    StopAllCoroutines();
    StartCoroutine(RollAnimation(value));
}
IEnumerator RollAnimation(int finalValue)
{
    float duration = 0.3f; // длительность броска
    float time = 0f;

    while (time < duration)
    {
        int randomValue = Random.Range(1, 7);
        image.sprite = diceSprites[randomValue - 1];

        yield return new WaitForSeconds(0.05f);
        time += 0.05f;
    }

    // финальное значение
    image.sprite = diceSprites[finalValue - 1];

    // небольшой акцент (опционально)
    transform.localScale = Vector3.one * 1.2f;
    yield return new WaitForSeconds(0.08f);
    transform.localScale = Vector3.one;
}
    public void SetLocked(bool locked)
    {
        image.color = locked ? Color.gray : Color.white;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        diceRoller.ToggleLock(index);
    }

    //111111111111111189
}
