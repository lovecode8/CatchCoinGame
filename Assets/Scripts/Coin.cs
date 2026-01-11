using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.UI;
using System.Collections;

public class Coin: MonoBehaviour
{
    public Text coinCountText; // ������ʾ���ռ��Ľ���������ı�
    public float rotationSpeed = 50f; // ��ת�ٶ�
    public static int coinCount = 0; // ���ռ��Ľ������

    void Update()
    {
        // ������ת
        transform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);
    }

    // �����ץȡ�����ʱ����
    public void OnGrabbed()
    {
        // �������ٽ�ҵ�Э��
        StartCoroutine(DestroyCoin());
        GetComponent<AudioSource>().Play(); // ������Ч
    }

    // ���ٽ�Ҳ����½�������ı�
    private IEnumerator DestroyCoin()
    {
        yield return new WaitForSeconds(1f);  // �ȴ�ָ����ʱ��       
        Destroy(gameObject); // ���ٽ��    
        coinCount++; // �������ռ��Ľ������
        coinCountText.text = "���: " + coinCount; // ������ʾ�Ľ�������ı�
    }
}
