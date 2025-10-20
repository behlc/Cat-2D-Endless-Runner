using UnityEngine;

public class AudioScript : MonoBehaviour
{

    private GameObject[] musicObject;

    private void Awake()
    {
        musicObject = GameObject.FindGameObjectsWithTag("BGMusic");
        if (musicObject.Length >=2)
        {
            Destroy(musicObject[1]);
        }
        
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DontDestroyOnLoad(this);
    }

    // Update is called once per frame
    void Update()
    {
        
    }


}
