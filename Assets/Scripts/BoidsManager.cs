using UnityEngine;
using Random = UnityEngine.Random;

public class BoidsManager : MonoBehaviour
{
    [SerializeField] private BoidsSettings settings;
    
    [SerializeField] private Vector3 position = Vector3.zero;
    [SerializeField] private Vector3 size = Vector3.one;
    
    [SerializeField] private Boid boidPrefab;
    [SerializeField] private int amount = 10;
    
    private Boid[] boids;
    
    void Start()
    {
        boids = new Boid[amount];
        for (int i = 0; i < amount; i++)
        {
            boids[i] = Instantiate(boidPrefab, GetRandomPosition(), Quaternion.identity, transform);
            boids[i].velocity = Random.insideUnitSphere * Random.Range(settings.minSpeed, settings.maxSpeed);
            boids[i].animator.Play(0, 0, Random.Range(0f, 1f));
        }
    }

    private void Update()
    {
        for (int i = 0; i < amount; i++)
        {
            Boid current = boids[i];
            
            Vector3 closeDelta = Vector3.zero;
            
            Vector3 avgVelocity = Vector3.zero;
            Vector3 avgPosition = Vector3.zero;
            int neighborsCount = 0;

            for (int j = 0; j < amount; j++)
            {
                if (i == j) continue;
                
                Boid neighbor = boids[j];

                Vector3 away = current.transform.position - neighbor.transform.position;
                if (away.sqrMagnitude < settings.separationRadius * settings.separationRadius)
                {
                    closeDelta += away;
                }
                else if (away.sqrMagnitude < settings.perceptionRadius * settings.perceptionRadius)
                {
                    avgVelocity += neighbor.velocity;
                    avgPosition += neighbor.transform.position;
                    neighborsCount++;
                }
            }

            if (neighborsCount > 0)
            {
                avgVelocity /= neighborsCount;
                avgPosition /= neighborsCount;
                current.velocity += (avgVelocity - current.velocity) * settings.alignmentWeight 
                                    + (avgPosition - current.transform.position) * settings.cohesionWeight;
            }

            current.velocity += closeDelta * settings.separationWeight;
            current.velocity += Random.insideUnitSphere * settings.randomness;
            
            CheckBorders(current);
            CheckSpeed(current);
            
            current.transform.position += current.velocity * Time.deltaTime;
            
            if (current.velocity.sqrMagnitude > 0.0001f)
            {
                current.transform.forward = current.velocity.normalized;
            }
        }
    }

    private void CheckBorders(Boid current)
    {
        if (current.transform.position.x < -size.x * 0.5f)
            current.velocity.x += settings.turnFactor;
        if (current.transform.position.x > size.x * 0.5f)
            current.velocity.x -= settings.turnFactor;
        if (current.transform.position.y < -size.y * 0.5f)
            current.velocity.y += settings.turnFactor;
        if (current.transform.position.y > size.y * 0.5f)
            current.velocity.y -= settings.turnFactor;
        if (current.transform.position.z < -size.z * 0.5f)
            current.velocity.z += settings.turnFactor;
        if (current.transform.position.z > size.z * 0.5f)
            current.velocity.z -= settings.turnFactor;
    }
    
    private void CheckSpeed(Boid current)
    {
        float sqrSpeed = current.velocity.sqrMagnitude;

        if (sqrSpeed > settings.maxSpeed * settings.maxSpeed)
        {
            current.velocity = current.velocity.normalized * settings.maxSpeed;
        }
        else if (sqrSpeed < settings.minSpeed * settings.minSpeed)
        {
            current.velocity = current.velocity.normalized * settings.minSpeed;
        }
        
        current.animator.speed = sqrSpeed / settings.maxSpeed;
    }

    private Vector3 GetRandomPosition()
    {
        float x = Random.Range(-size.x * 0.5f, size.x * 0.5f);
        float y = Random.Range(-size.y * 0.5f, size.y * 0.5f);
        float z = Random.Range(-size.z * 0.5f, size.z * 0.5f);
        return position + new Vector3(x, y, z);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(position, size);
    }
}
