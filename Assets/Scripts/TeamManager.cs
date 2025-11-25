using UnityEngine;
using System.Collections.Generic;

public class TeamManager : MonoBehaviour
{
    [System.Serializable]
    public class PlayerPosition
    {
        public Vector3 position;
        public string positionName;
    }
    
    [Header("Team Settings")]
    public bool isPlayerTeam = true;
    public Material teamMaterial;
    
    [Header("Formation (4-4-2)")]
    public List<PlayerPosition> formationPositions = new List<PlayerPosition>();
    
    [Header("Player Prefabs")]
    public GameObject aiPlayerPrefab;
    public GameObject humanPlayerPrefab;
    
    [Header("References")]
    public Transform ballTransform;
    
    private List<GameObject> teamPlayers = new List<GameObject>();
    
    void Start()
    {
        if (formationPositions.Count == 0)
        {
            SetupDefaultFormation();
        }
    }
    
    void SetupDefaultFormation()
    {
        float fieldWidth = 50f;
        float fieldLength = 100f;
        float side = isPlayerTeam ? -1f : 1f;
        
        formationPositions.Clear();
        
        formationPositions.Add(new PlayerPosition { 
            position = new Vector3(0, 0, side * 45f), 
            positionName = "Goalkeeper" 
        });
        
        formationPositions.Add(new PlayerPosition { 
            position = new Vector3(-15f, 0, side * 35f), 
            positionName = "Left Back" 
        });
        formationPositions.Add(new PlayerPosition { 
            position = new Vector3(-5f, 0, side * 35f), 
            positionName = "Center Back Left" 
        });
        formationPositions.Add(new PlayerPosition { 
            position = new Vector3(5f, 0, side * 35f), 
            positionName = "Center Back Right" 
        });
        formationPositions.Add(new PlayerPosition { 
            position = new Vector3(15f, 0, side * 35f), 
            positionName = "Right Back" 
        });
        
        formationPositions.Add(new PlayerPosition { 
            position = new Vector3(-15f, 0, side * 15f), 
            positionName = "Left Midfielder" 
        });
        formationPositions.Add(new PlayerPosition { 
            position = new Vector3(-5f, 0, side * 15f), 
            positionName = "Center Midfielder Left" 
        });
        formationPositions.Add(new PlayerPosition { 
            position = new Vector3(5f, 0, side * 15f), 
            positionName = "Center Midfielder Right" 
        });
        formationPositions.Add(new PlayerPosition { 
            position = new Vector3(15f, 0, side * 15f), 
            positionName = "Right Midfielder" 
        });
        
        formationPositions.Add(new PlayerPosition { 
            position = new Vector3(-7f, 0, side * 5f), 
            positionName = "Striker Left" 
        });
        formationPositions.Add(new PlayerPosition { 
            position = new Vector3(7f, 0, side * 5f), 
            positionName = "Striker Right" 
        });
    }
    
    [ContextMenu("Spawn Team")]
    public void SpawnTeam()
    {
        ClearTeam();
        
        if (formationPositions.Count == 0)
        {
            SetupDefaultFormation();
        }
        
        if (ballTransform == null)
        {
            GameObject ball = GameObject.FindGameObjectWithTag("Ball");
            if (ball != null) ballTransform = ball.transform;
        }
        
        for (int i = 0; i < formationPositions.Count; i++)
        {
            GameObject playerObj;
            
            if (isPlayerTeam && i == 9)
            {
                if (humanPlayerPrefab != null)
                {
                    playerObj = Instantiate(humanPlayerPrefab);
                }
                else
                {
                    playerObj = CreatePlayer(true);
                }
            }
            else
            {
                if (aiPlayerPrefab != null)
                {
                    playerObj = Instantiate(aiPlayerPrefab);
                }
                else
                {
                    playerObj = CreatePlayer(false);
                }
            }
            
            playerObj.transform.position = formationPositions[i].position;
            playerObj.transform.rotation = Quaternion.Euler(0, isPlayerTeam ? 0 : 180f, 0);
            playerObj.name = $"{(isPlayerTeam ? "Player" : "AI")}_{formationPositions[i].positionName.Replace(" ", "")}";
            
            if (isPlayerTeam)
            {
                playerObj.tag = i == 9 ? "Player" : "PlayerTeam";
            }
            else
            {
                playerObj.tag = "AI";
            }
            
            playerObj.transform.SetParent(this.transform);
            teamPlayers.Add(playerObj);
            
            SetupAIPlayer(playerObj, formationPositions[i], i == 9 && isPlayerTeam);
        }
        
        Debug.Log($"✅ Spawned {teamPlayers.Count} players for {(isPlayerTeam ? "PLAYER" : "AI")} team!");
    }
    
    GameObject CreatePlayer(bool isHuman)
    {
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.transform.localScale = new Vector3(1, 1, 1);
        
        MeshRenderer renderer = player.GetComponent<MeshRenderer>();
        if (teamMaterial != null)
        {
            renderer.material = teamMaterial;
        }
        
        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = player.AddComponent<Rigidbody>();
        }
        
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.mass = 70f;
        rb.linearDamping = 2f;
        
        if (isHuman)
        {
            player.AddComponent<UnityEngine.InputSystem.PlayerInput>();
            player.AddComponent<PlayerController_Complete>();
        }
        
        return player;
    }
    
    void SetupAIPlayer(GameObject player, PlayerPosition position, bool isHumanControlled)
    {
        if (isHumanControlled) return;
        
        UnityEngine.AI.NavMeshAgent agent = player.GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (agent == null)
        {
            agent = player.AddComponent<UnityEngine.AI.NavMeshAgent>();
        }
        
        agent.speed = 5f;
        agent.acceleration = 8f;
        agent.stoppingDistance = 2f;
        agent.radius = 0.5f;
        agent.height = 2f;
        
        TeamAI teamAI = player.GetComponent<TeamAI>();
        if (teamAI == null)
        {
            teamAI = player.AddComponent<TeamAI>();
        }
        
        teamAI.homePosition = position.position;
        teamAI.positionName = position.positionName;
        teamAI.isPlayerTeam = isPlayerTeam;
    }
    
    [ContextMenu("Clear Team")]
    public void ClearTeam()
    {
        foreach (GameObject player in teamPlayers)
        {
            if (player != null)
            {
                DestroyImmediate(player);
            }
        }
        teamPlayers.Clear();
    }
    
    public List<GameObject> GetTeamPlayers()
    {
        return teamPlayers;
    }
}
