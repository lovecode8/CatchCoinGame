using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.UI;
using System.Collections;

public class Coin: MonoBehaviour
{
    public float rotationSpeed = 50f; // 旋转速度

    void Update()
    {
        transform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.name == "Main Camera")
        {
            StartCoroutine(GetCoin());
        }
    }

    private IEnumerator GetCoin()
    {
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
        GameManager.Instance.AddCoin();
    }
}
