using UnityEngine;
using UnityEngine.SceneManagement; // Sahne yönetimi için gerekli kütüphane

public class ButtonSceneChanger : MonoBehaviour
{
    
    // Sahne adýný direkt kodun içinde tanýmlayalým
    public string sceneName; // Sahne adýn "SampleScene"

    // Bu fonksiyon butona týklanýnca çalýþacak
    public void ChangeScene()
    {
        // Sahneyi deðiþtirmek için
        SceneManager.LoadScene(sceneName);
    }
}