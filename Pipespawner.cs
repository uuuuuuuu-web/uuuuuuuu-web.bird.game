 
public class Pipespawner : MonoBehaviour
{
   public GameObject Pipe 
{
    public float spawnRate = 2;
    private float timer = 0;
    public float maxHeight = 5;
    public float minHeight = -5;
}

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnPipe();
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < spawnRate)
        {
            timer = timer + Time.deltaTime;
        }else
        {
            spawnPipe();
            timer = 0;
        }
      
    }
    void spawnPipe();
    {

        instantiate(Pipe, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0), transform.rotation);
    

}