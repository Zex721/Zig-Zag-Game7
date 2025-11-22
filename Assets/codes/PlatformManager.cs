using System.Collections.Generic;
using UnityEngine;

public class PlatformManager : MonoBehaviour
{
    public GameObject platformPrefab;   // Platform parçasý prefabý
    public Transform player;            // Player top
    public Transform plane;             // Zemin plane objesi

    private List<GameObject> platforms = new List<GameObject>();
    private Vector3 nextPosition;

    private int initialPlatforms = 15;

    void Start()
    {
        // Plane'in pozisyon ve ölçek bilgisi
        Vector3 planePos = plane.position;
        Vector3 planeScale = plane.localScale;

        // Plane Unity standart ölçüsü 10x10, ölçekle çarpýyoruz
        float planeWidth = 10f * planeScale.x;
        float planeLength = 10f * planeScale.z;

        // Platformlarýn baþlayacaðý nokta: Plane'in +z kenarý, biraz yukarda
        nextPosition = new Vector3(planePos.x, planePos.y + 0.1f, planePos.z + (planeLength / 2));

        // Baþlangýç platformlarýný oluþtur
        for (int i = 0; i < initialPlatforms; i++)
        {
            SpawnPlatform();
        }
    }

    void Update()
    {
        // Oyuncu ilerledikçe yeni platform yarat
        if (Vector3.Distance(player.position, nextPosition) < 15f)
        {
            SpawnPlatform();

            // Eski platformlarý temizle (performans için)
            if (platforms.Count > initialPlatforms)
            {
                Destroy(platforms[0]);
                platforms.RemoveAt(0);
            }
        }
    }

    void SpawnPlatform()
    {
        GameObject platform = Instantiate(platformPrefab, nextPosition, Quaternion.identity);
        platforms.Add(platform);

        Vector3 platformSize = platformPrefab.transform.localScale;

        // Zigzag yön deðiþtirme: saða veya ileri
        if (Random.value > 0.5f)
            nextPosition += new Vector3(platformSize.x, 0, 0);
        else
            nextPosition += new Vector3(0, 0, platformSize.z);
    }
}
