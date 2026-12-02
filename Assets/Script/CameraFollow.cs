using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;        // Çocuðu buraya sürükleyeceðiz peþine takýlacaðý kiþi 
    public float distance = 5f;     // Arkada ne kadar uzakta
    public float height = 2.5f;     // Ne kadar yukarýda
    public float smoothSpeed = 8f;  // Takip yumuþaklýðý

    void LateUpdate()  //önce çocuk sonra kamera hareketi için lateupdate 
    {
        if (target == null) return;

        // Çocuðun arkasýnda ve yukarýsýnda bir nokta hesapla çocuk burnu referans(forward)
        Vector3 desiredPosition = target.position
                                - target.forward * distance
                                + Vector3.up * height;

        // Oraya yumuþakça git
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );

        // Her zaman çocuða bak
        transform.LookAt(target.position + Vector3.up * 1f);
    }
}