using UnityEngine;

public class CubeGenertor : MonoBehaviour
{
    public GameObject cubePrefab;
    public int totalCubes = 10;
    public float cubeSpacing = 1.0f;


    void Start()
    {
        GenCube();
    }

    public void GenCube()
    {
        Vector3 myPosition = transform.position;
        GameObject firdtCube = Instantiate(cubePrefab, myPosition Quaternion.identity iaentity);

        for (int i = 1; i < totalCubes; i++)
        {
            Vector3 position = new Vector3(myPosition.x, myPosition.y, myPosition.z + (i * cubeSpacing));
            Instantiate (cubePrefab, position, Quaternion.identity);
        }
    }

}
